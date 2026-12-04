using Microsoft.Web.WebView2.Core;
using System.IO;
using System.Text.Json;

namespace ImmichFrame_Screensaver
{
    internal sealed class MonitorPlaylists(int monitorCount, Uri frameUri)
    {
        // Keep ownership for this run, including old slides that may still be fading out.
        private readonly Dictionary<Guid, int> owners = new();
        private readonly string origin = GetOrigin(frameUri);
        private int nextMonitor;

        private static string GetOrigin(Uri uri) =>
            new UriBuilder(uri.Scheme, uri.IdnHost, uri.IsDefaultPort ? -1 : uri.Port).Uri.GetLeftPart(UriPartial.Authority);

        public async Task AttachAsync(CoreWebView2 view, int monitor)
        {
            view.WebMessageReceived += (_, e) =>
            {
                if (!Uri.TryCreate(e.Source, UriKind.Absolute, out var source) ||
                    (source.Scheme != Uri.UriSchemeHttp && source.Scheme != Uri.UriSchemeHttps) ||
                    GetOrigin(source) != origin)
                    return;

                PlaylistRequest request;
                try
                {
                    request = JsonSerializer.Deserialize<PlaylistRequest>(e.WebMessageAsJson);
                }
                catch (JsonException)
                {
                    return;
                }
                if (request?.AssetIds == null) return;

                // All views deliver messages on the same WPF dispatcher.
                var selected = new List<Guid>();
                foreach (var id in request.AssetIds)
                {
                    if (owners.TryAdd(id, nextMonitor))
                        nextMonitor = (nextMonitor + 1) % monitorCount;
                    if (owners[id] == monitor)
                        selected.Add(id);
                }
                view.PostWebMessageAsJson(JsonSerializer.Serialize(new { request.RequestId, Selected = selected }));
            };

            using var stream = typeof(MonitorPlaylists).Assembly.GetManifestResourceStream("ImmichFrame_Screensaver.MonitorPlaylist.js");
            using var reader = new StreamReader(stream);
            var script = await reader.ReadToEndAsync();
            await view.AddScriptToExecuteOnDocumentCreatedAsync($"({script})({JsonSerializer.Serialize(origin)})");
        }

        private sealed record PlaylistRequest(int RequestId, Guid[] AssetIds);
    }
}
