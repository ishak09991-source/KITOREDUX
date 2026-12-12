# KITOREDUX

A standalone Windows Forms visual overlay demo. It does not inject into a game, inspect process memory, or alter gameplay.

## Build on GitHub
1. Upload the contents of this folder to the root of your GitHub repository (keep `.github/workflows/build.yml`).
2. Open **Actions** → **Build KITOREDUX** → **Run workflow**.
3. When the run succeeds, open it and download the `KITOREDUX-windows-x64` artifact.

The artifact contains a self-contained Windows x64 executable; users do not need to install .NET separately.

## Controls
- F1: hide/show the window
- Esc: close

The cat background is optional. If the embedded resource is missing, the app uses the dark purple background instead.
