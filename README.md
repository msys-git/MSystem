<p align="center">
  <img src="MSystem/Assets/MLogo.png" width="120" alt="MSystem Logo">
</p>

<h1 align="center">MSystem</h1>

A small desktop tool that shows you what is actually inside your machine.

I am not going to pretend the world was waiting for this one. HWiNFO, CPU-Z, GPU-Z, AIDA64 and a
dozen others have done this well for years. MSystem exists mostly because I am curious about
where all of this information actually comes from inside the system, and because building it
myself is fun.

There is one thing about the established tools that genuinely bothers me, though. The moment you
want anything beyond the standard Windows interfaces, meaning temperatures, voltages, fan speeds
or the SPD data of your memory modules, you simply cannot reach it from user mode. Practically
all of them solve this the same way: they ship a signed driver that loads into the kernel. Some
bring their own, like [CPU-Z and its `cpuz.sys`](https://www.cpuid.com/softwares/cpu-z.html).
Others shared a single open source driver called WinRing0, among them LibreHardwareMonitor,
FanControl and OpenRGB.

The pattern is the same either way. The driver exposes very generic primitives, reading and
writing physical memory, port I/O and MSR access. WinRing0 is simply the best documented case of
how that goes wrong. It shipped its device object with a NULL DACL, so any local user, including
a low integrity process, could open it and issue IOCTLs, map `\Device\PhysicalMemory` and walk
straight to SYSTEM. That is
[CVE-2020-14979](https://www.cvedetails.com/cve/CVE-2020-14979/), filed against EVGA Precision X1
through 1.0.6, which shipped WinRing0 1.2.0, rather than against the driver itself, since nobody
releases it as a product on its own. The interesting part is that the flaw was the missing access
control, not the hardware access itself. Since 2025 Defender flags the driver as
[`VulnerableDriver:WinNT/Winring0`](https://support.microsoft.com/en-us/windows/microsoft-defender-antivirus-alert-vulnerabledriver-winnt-winring0-eb057830-d77b-41a2-9a34-015a5d203c42),
also reported as `HackTool:Win32/Winring0`, which
[broke a whole set of monitoring and fan control tools at once](https://www.neowin.net/news/windows-1110-is-flagging-winring0-on-your-pc-monitoring-fan-control-apps-heres-why/).

The three above have since moved on, all within five days of each other in September 2025. OpenRGB
went first with [1.0rc2 on the 14th](https://openrgb.org/releases.html), although it still ships an
alternative WinRing0 build next to it. LibreHardwareMonitor
[merged the swap on the 16th](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/pull/1857),
and FanControl picked that up two days later in
[V238](https://github.com/Rem0o/FanControl.Releases/releases/tag/V238), which is also the version
that stopped shipping WinRing0 at all. What all of them moved to is PawnIO, a signed driver that
runs verified bytecode modules and exposes those as IOCTLs, instead of handing out raw physical
memory and MSR access to whoever asks. That is a real improvement, and it is still a driver in the
kernel.

To be fair about it: this is not malice, none of those tools are malware, and the driver exists
for precisely that purpose. I still think the attack surface is too large for something that, at
its core, just displays numbers.

So MSystem deliberately goes the other way: **no driver, no service, no installer, no admin
rights.** Only what Windows hands out on its own.

The catch is that temperatures, fans, voltages and anything else behind a sensor will **never**
show up in MSystem. That is not an open item on a roadmap, it is the ceiling this approach has.
If you need those values, HWiNFO will serve you better, and that is perfectly fine.

## What it does today

There are two tabs right now.

**System** shows the Windows version, product name, build (including UBR), install date and the
registered owner, all of it straight out of
`HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion`. The publisher shown next to them is the one
exception: it is hardcoded to `Microsoft Corporation` and does not come from anywhere.

**GPU** shows the adapter name, description, status and video processor, the amount of video
memory and the maximum supported, current resolution and refresh rate range, driver version and
date, memory type, architecture, video mode, install date, device ID, PNP device ID, system name
and the installed driver files.

A quick note on the video memory.
[`Win32_VideoController.AdapterRAM`](https://learn.microsoft.com/en-us/windows/win32/cimwin32prov/win32-videocontroller)
is documented as a `uint32` mapping to the registry value `HardwareInformation.MemorySize`, so
anything above 4 GB does not fit. The value does not wrap around, it gets capped: the 8 GB RTX 3070
I am writing this on reports 4293918720 bytes, which is exactly 4095 MiB. Modern WDDM drivers also
write a 64 bit `HardwareInformation.qwMemorySize` next to it, and that one gives the honest
8589934592, so MSystem reads it from the display class key first and only falls back to WMI when it
is not there.

At the moment only the first adapter found gets displayed. On laptops with an iGPU and a dGPU
that is not great yet. It is on the list.

## Where this is going

Two things, in this order.

**1. A lot more information.** Two tabs is barely a start. Things I want to add:

- CPU: model, cores and threads, clock speed, cache
- Memory: total size, but also the individual modules with their speed and manufacturer
- Motherboard and BIOS/UEFI
- Drives: model, capacity, usage (SMART status only if that works without elevation)
- Network adapters
- All GPUs instead of just the first one
- Connected displays with their EDID data

**2. Linux, eventually.** Everything is firmly tied to Windows right now, since WMI and the
registry do not exist over there. The architecture is already built with this in mind: the
services sit behind interfaces (`IOperatingSystemService`, `IVideoControllerService`) and the
Windows implementations live in `Services/Windows/`. Linux would get a `Services/Linux/` next to
it, reading `/proc`, `/sys` and `lspci` instead of querying WMI. The view models and views would
not change at all.

Being honest about it, some of this still needs cleaning up before Linux support makes sense:

- The two Windows implementations are named inconsistently. One is `WindowsOperatingSystemService`,
  the other is just `VideoControllerService`, even though both sit in the same folder.
- The services get instantiated with plain `new` in `App.axaml.cs` rather than through any kind
  of platform check.
- `VideoController` is platform neutral in name only. Its shape still follows WMI: fields
  like `VideoArchitecture`, `VideoMemoryType` and `VideoMode` are raw WMI enum values typed as
  `ushort`, and `InstalledDisplayDrivers` and `PNPDeviceID` have no meaningful equivalent on
  Linux. Those need to become proper types before a second implementation can fill them.

macOS is not on the table for now. I simply do not have the hardware to test it on.

## Under the hood

- **.NET 10** and **C#**
- **Avalonia 12** for the UI, chosen already because it runs on Windows, Linux and macOS
- **[Semi.Avalonia](https://github.com/irihitech/Semi.Avalonia)** for the styling
- **CommunityToolkit.Mvvm** for MVVM
- **System.Management** for the WMI queries (Windows only)

The layout is plain MVVM. `Models` are pure records, `Services` fetch the data, `ViewModels`
prepare it for display and `Views` are AXAML. The `ViewLocator` wires each view model to its view
automatically based on the naming convention.

## Building and running

```bash
dotnet run --project MSystem
```

The .NET 10 SDK is all you need to build it. Running it does not require admin rights, so if a
field turns up empty, that is not missing elevation. It means Windows does not report that value
for your hardware.

## Status

A hobby project, built whenever I feel like it and have the time. None of this is stable, and
class names and structure may change at any point.

## Sources

Everything claimed above about WMI and the driver situation, in case you want to read it yourself:

- [Win32_VideoController class](https://learn.microsoft.com/en-us/windows/win32/cimwin32prov/win32-videocontroller), Microsoft Learn. The property table is where `AdapterRAM` is pinned to `uint32` with its `HardwareInformation.MemorySize` mapping, and where `VideoArchitecture` and `VideoMemoryType` turn out to be `uint16` enums. `VideoMode` is a `uint16` as well, just without any documented value table.
- [CVE-2020-14979](https://www.cvedetails.com/cve/CVE-2020-14979/), and [Matt Hand's writeup](https://medium.com/@matterpreter/cve-2020-14979-local-privilege-escalation-in-evga-precisionx1-cf63c6b95896) explaining the NULL DACL and the path to SYSTEM.
- [Microsoft Defender Antivirus alert: VulnerableDriver:WinNT/Winring0](https://support.microsoft.com/en-us/windows/microsoft-defender-antivirus-alert-vulnerabledriver-winnt-winring0-eb057830-d77b-41a2-9a34-015a5d203c42), Microsoft's own page on the detection.
- [Neowin](https://www.neowin.net/news/windows-1110-is-flagging-winring0-on-your-pc-monitoring-fan-control-apps-heres-why/) and [XDA](https://www.xda-developers.com/windows-flagging-monitoring-malware-reason/) on which tools the flagging actually hit.
- What those projects switched to afterwards: the [LibreHardwareMonitor pull request](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/pull/1857) that did the actual swap, the [FanControl V238 release notes](https://github.com/Rem0o/FanControl.Releases/releases/tag/V238), and the [OpenRGB release notes](https://openrgb.org/releases.html) for 1.0rc2. [Replacing WinRing0 in Fan Control with PawnIO](https://poorlydocumented.com/2025/09/replacing-winring0-in-fan-control-with-pawnio/) describes the manual route from before V238 made it unnecessary. The OpenRGB [merge request](https://gitlab.com/CalcProgrammer1/OpenRGB/-/merge_requests/2833) that first proposed PawnIO is, at the time of writing, still open.
- [CPU-Z](https://www.cpuid.com/softwares/cpu-z.html) at CPUID, for the kernel driver it installs.
