function installMonitorPlaylist(origin) {
    if (window !== window.top || location.origin !== origin) return;

    const pending = new Map();
    let nextRequestId = 0;
    window.chrome.webview.addEventListener("message", ({ data }) => {
        if (!Array.isArray(data?.Selected)) return;
        const resolve = pending.get(data.RequestId);
        if (resolve) {
            pending.delete(data.RequestId);
            resolve(new Set(data.Selected));
        }
    });

    function selectAssets(assets) {
        const RequestId = ++nextRequestId;
        return new Promise(resolve => {
            pending.set(RequestId, resolve);
            window.chrome.webview.postMessage({ RequestId, AssetIds: assets.map(asset => asset.id) });
        });
    }

    const fetch = window.fetch.bind(window);
    const guid = /^[0-9a-f]{8}-(?:[0-9a-f]{4}-){3}[0-9a-f]{12}$/i;
    let lastPlaylist = [];
    window.fetch = async (input, init) => {
        const method = init?.method ?? input?.method ?? "GET";
        const url = new URL(input instanceof Request ? input.url : input, location.href);
        if (method !== "GET" || url.origin !== origin || !/\/api\/asset\/?$/i.test(url.pathname))
            return fetch(input, init);

        // A server batch can contain only IDs already assigned to other screens.
        for (let attempt = 1; ; attempt++) {
            const response = await fetch(input, init);
            if (!response.ok || !response.headers.get("content-type")?.includes("json")) return response;
            const assets = await response.clone().json();
            if (!Array.isArray(assets) || !assets.length || !assets.every(asset => guid.test(asset?.id)))
                return response;

            const selected = await selectAssets(assets);
            const playlist = assets.filter(asset => selected.has(asset.id.toLowerCase()));
            if (playlist.length) lastPlaylist = playlist;
            if (playlist.length || attempt === 3) {
                // Keep a populated screen playing if all retry batches belong to its neighbours.
                return new Response(JSON.stringify(lastPlaylist), {
                    status: response.status, headers: { "Content-Type": "application/json" }
                });
            }
        }
    };
}
