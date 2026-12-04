<div align="center">
  <a href="https://github.com/immichFrame/ImmichFrame_Screensaver">
    <img src="AppIcon.ico" alt="Logo" width="200" height="200">
  </a>

  <h3 align="center">ImmichFrame Windows Screensaver</h3>

  <p align="center">
    Windows screensaver for <a href="https://github.com/immichFrame/ImmichFrame">ImmichFrame</a>
    <br />
    <br />
    <a href="https://immichframe.dev/docs/overview">ImmichFrame Docs</a>
  <p>
</div>

## 📄 Documentation
### Installation


1. **Download the latest version**  
   Visit the [Releases](https://github.com/immichFrame/ImmichFrame_Screensaver/releases) page and download the latest `.scr` file.

2. **Move the `.scr` file**  
   Copy the downloaded `.scr` file to a location accessible to all users. Recommended locations:  
   - `C:\`  
   - `C:\Users\Public\Documents`  

3. **Install the screensaver**  
   - Right-click the `.scr` file and select **Install**.  
   - The Windows Screensaver settings window will open.

4. **Configure your URL**  
   - Click **Settings** in the Screensaver window.  
   - Enter your ImmichFrame backend URL. For example:  
     ```
     http://192.168.0.100:8080
     ```   
   - Click **Save**, then **OK**.

5. **Enable the screensaver**  
   - Choose the ImmichFrame screensaver in the Windows Screensaver settings.  
   - Set the desired wait time and other preferences.

---

### Notes


- In full-screen mode, each monitor on the extended Windows desktop runs its own slideshow using the configured URL. For ImmichFrame slideshows, each photo or video ID belongs to one monitor for the duration of the session. Include at least as many distinct assets as monitors. Windows display duplication mirrors the same image.
- Move the mouse, click, touch a screen or press a key to exit the screensaver on all monitors.

- The screensaver must have access to the network or Internet to fetch images from your backend.  
- Recommended to use a globally accessible location for the `.scr` file to avoid permission issues.  

---

### Troubleshooting

- If the screensaver does not appear in the list, make sure the `.scr` file is in a public or system folder.  
- Ensure your backend URL is correct and reachable from your machine.  
- On Windows 10/11, you may need administrative privileges to install in certain locations.

---

### Uninstallation

- Navigate to `C:\Windows\System32` or the folder where the `.scr` file is located.  
- Delete the `.scr` file.  
- The screensaver will be removed from the Windows Screensaver settings list.

## Recommended IDE Setup

- [VS Code](https://code.visualstudio.com/)  
- [Visual Studio](https://visualstudio.microsoft.com/) 
