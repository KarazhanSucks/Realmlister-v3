Copyright (C) 2014 FrostLords <http://www.frostlords.com/>
  
This program is free software; you can redistribute it and/or
modify it under the terms of the GNU General Public License
as published by the Free Software Foundation; either version 2
of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program; If not, visit [GNU Website](http://www.gnu.org/licenses/gpl-2.0.html).

=====================

### WoW Realmlister v3

A Windows desktop utility for managing multiple World of Warcraft private-server
realmlists and launching the game client with one click. Supported client
versions: <= 4.3.4 (Cataclysm).

### Features

- Save any number of realms, each with its own realmlist address, `realmlist.wtf`
  path and game client executable path.
- Add, edit and delete realms from a simple list.
- One-click **Let's Play**: writes `Set realmlist <address>` to the selected
  realm's `realmlist.wtf` and starts the configured game client.
- Optional **Client Args** per realm (e.g. `-vulkan`), passed to the configured
  client executable on its command line at launch.
- Optional **Clear cache**: deletes the `Cache` folder next to the configured
  client executable before launching.
- Optional **Auto account login**: stores accounts (passwords Base64-encoded in
  `wrs_config.xml`) and types the selected account's credentials into the game
  login screen after launch. The login automation waits for the client window to
  be ready and sends a harmless warm-up key before typing, so the first
  character of the account name is not lost while the login UI initializes.
- Update check against the version published in `VERSION.txt`.

### Client executable names

The client executable is configured per realm (`wPath` in `wrs_config.xml`) and
is **not** limited to `Wow.exe`. Any client executable can be selected in the
UI (the file picker accepts `*.exe`), for example `Wow.exe`, `WowClient64.exe`,
`Waystone.exe`, etc. The `Cache` folder is resolved from the directory of the
configured executable, so cache clearing works regardless of the executable's
name.

### Configuration

Realm and account data is stored in `wrs_config.xml`, created next to the
application on first run:

```xml
<ServerInfo>
  <Realm>
    <Name>My Localhost Server</Name>
    <Realmlist>127.0.0.1</Realmlist>
    <rPath>C:\wow\realmlist.wtf</rPath>
    <wPath>C:\wow\Wow.exe</wPath>
    <Args>-vulkan</Args>
  </Realm>
  <Account>
    <Username>Test</Username>
    <Password>VGVzdA==</Password>
  </Account>
</ServerInfo>
```

`<Args>` is optional and holds raw command-line arguments for that realm's
client executable (for example `-vulkan` or `-vulkan -windowed`). Configurations
created by older versions do not have it, in which case the client is launched
without arguments as before. It can be edited in the Add/Edit Realm dialog
(`Client Args` field).

### Building

Requirements:

- Visual Studio 2013+ (or MSBuild 12+), or the .NET SDK (`dotnet build`)
- .NET Framework 4.5

From Visual Studio, open `WoW Realmlister v3.sln` and build as usual. From the
command line with the .NET SDK:

```bat
dotnet build "WoW Realmlister v3.sln"
```

If the .NET Framework 4.5 targeting pack (Developer Pack) is not installed, the
build fails with `MSB3644`. Either install the .NET Framework 4.5 Developer
Pack, or build against the installed .NET Framework runtime assemblies:

```bat
dotnet build "WoW Realmlister v3.sln" -p:FrameworkPathOverride="C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
```

The output executable is placed in `WoW Realmlister v3\bin\Debug\` (or
`bin\Release\` for Release builds).

### Versioning

The application version is stored in three places and must be kept in sync:

- `VERSION.txt` (`Version = <number>`, checked by the in-app update checker)
- `app_version` in `WoW Realmlister v3\App.config` /
  `WoW Realmlister v3\Properties\Settings.settings` (and its generated
  `Settings.Designer.cs`)
- `AssemblyVersion` / `AssemblyFileVersion` in
  `WoW Realmlister v3\Properties\AssemblyInfo.cs`

The numeric version format is `XYZ` for `X.Y.Z` (for example `302` = 3.0.2).

### Changelog

#### v3.0.5

- Added optional per-realm client launch arguments (`<Args>` in `wrs_config.xml`,
  `Client Args` field in the Add/Edit Realm dialog), e.g. `-vulkan`, passed to
  the configured client executable on launch.

#### v3.0.4

- Redirected the version check and update URLs to the
  `KarazhanSucks/Realmlister-v3` repository.

#### v3.0.3

- Fixed auto account login occasionally dropping the first character of the
  account name by waiting for the game window to exist and priming the login UI
  before typing.
- Corrected key event ordering (`WM_KEYDOWN` before `WM_KEYUP`) for Tab and
  Enter.

### Website

[Frostlords Website] (http://www.frostlords.com)
