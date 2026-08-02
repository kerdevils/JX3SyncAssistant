# Repository Guide

## Build
- This is one legacy WPF solution (`JX3SyncAssistant.sln`) targeting .NET Framework 4.8.1, with Debug and Release `Any CPU` configurations.
- From a Visual Studio Developer Command Prompt, restore before building because dependencies use `packages.config` and the ignored `packages/` directory is not committed:
  ```powershell
  .\nuget.exe restore .\JX3SyncAssistant.sln
  MSBuild.exe .\JX3SyncAssistant.sln /p:Configuration=Debug /p:Platform="Any CPU"
  ```
- `FodyWeavers.xml` enables Costura embedding; the project fails its build when required restored package targets are missing.

## Structure And Safety
- `App.xaml` starts `MainWindow.xaml`; `MainWindow.xaml.cs` implements the UI workflow. `Helper.cs` discovers JX3 installations and creates/extracts sync archives; `Profile.cs` is the archive `profile.json` model.
- Sync operations read and overwrite selected JX3 `userdata` and `interface` files. They create temporary `__userdata.zip` and `profile.json`, and can create `backup.zip`; manually test changes only with disposable or backed-up game data.
- There is no automated test suite or CI configuration. Verify changes with a successful Debug build and manual Windows/JX3-data testing when the behavior touches sync operations.
