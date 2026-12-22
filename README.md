# FFXISwitchMon

FFXISwitchMon is a Windows tray utility for using a controller to switch between running Final Fantasy XI clients. This modernization of Xabis' Switch Monitor retains the original window list, radial menu, and magnifiers. It adds .NET 10, XInput support for compatible Xbox controllers, and refreshable window titles.

## Run the Windows x64 release

Download the Windows x64 ZIP from Releases, extract the whole folder, and run `FFXISwitchMon.exe`. The ZIP includes the .NET Desktop Runtime. Run SwitchMon at the same elevation as the FFXI clients.

Open **Options → Gamepad** from the tray icon to assign **Switch Next** or **Switch Previous**. In **Options → General**, right-click the list and select **Refresh Window List** to update the window titles. The app keeps settings in the current user's Windows registry.

Drag a row to another position, or right-click a row and select **Move Up** or **Move Down** to change the switching order. Within a SwitchMon session, the order survives refreshes. Closed clients leave vacant slots, which switching skips. Newly discovered clients fill the first available slot, or are appended when every slot is occupied. Window titles are for display only.

Controller switching was verified with four live FFXI clients and an Xbox Wireless Controller on Windows 10 22H2 x64.

## Build from source

Use the .NET 10 SDK on Windows. The production build uses SDK 10.0.405 and bundles .NET 10.0.16.

```powershell
dotnet restore FFXISwitchMon.sln --locked-mode
dotnet build FFXISwitchMon.sln -c Release --no-restore
dotnet publish FFXISwitchMon.csproj -c Release -r win-x64 --self-contained true -p:RuntimeFrameworkVersion=10.0.16 -p:NuGetLockFilePath=obj/publish-win-x64.lock.json -p:DebugType=None -p:DebugSymbols=false -o release/FFXISwitchMon-win-x64
```

The original documentation is in [Documentation](Documentation/index.html). The historical MSI project in `Setup` is preserved for reference. The modern solution builds the application with the .NET SDK.

## Source and license

This project is based on [Xabis' FFXISwitchMon source, SourceForge revision 84](https://sourceforge.net/p/ffxiswitchmon/code/84/tree/SwitchMon/trunk/). The modernization is dated December 4, 2026. See [GNU GPL version 2.0](LICENSE) and the [third-party notices](THIRD-PARTY-NOTICES.md).

Each Windows release belongs with the corresponding source at the same GitHub release tag.
