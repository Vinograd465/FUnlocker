FUnlocker — Windows Recovery Environment
========================================

WinRE cannot be assumed to contain .NET Framework 4.8 or Windows Forms. The
original desktop FUnlocker.exe therefore is not a reliable WinRE executable.
This project now builds a separate native Win32 x64 GUI named:

    WinRE\FUnlocker.exe

It is compiled with the Visual C++ static runtime (/MT), uses Win32 controls,
and does not require .NET, PowerShell, or a separately installed runtime.
Use the x64 binary on x64 Windows PE/WinRE. The normal desktop application is
packaged separately as FUnlocker-Windows.exe.

In WinRE:
1. Boot to Command Prompt or use a file manager available in the recovery image.
2. Locate the USB drive containing the FUnlocker package.
3. Run WinRE\FUnlocker.exe.
4. Select the drive letter containing the offline Windows installation.
5. For Offline SFC, fill in the separate EFI/System boot volume if it has a drive
   letter (for example S:). If the system partition is not mounted, assign a
   temporary letter with DiskPart before running SFC. Leaving it blank uses
   the Windows volume root, which is suitable for many BIOS layouts.

Included operations:
- Detect mounted Windows installations.
- Offline SFC.
- DISM ScanHealth and RestoreHealth.
- DISM RevertPendingActions (with confirmation).
- CHKDSK /f (with confirmation).
- Reset offline font-cache files. Protected font binaries are repaired by SFC
  and DISM, not by downloading third-party font files.
- Inspect BCD and WinRE registration.
- Export a BCD backup to the selected Windows volume.
- Rebuild boot files with BCDBoot /f ALL (with confirmation).
- Open a command prompt.

Important technical limits:
- This native WinRE app is an x64 binary. An x86 WinRE image needs a separately
  compiled x86 build; ARM64 WinRE needs an ARM64 build.
- The app cannot unlock BitLocker automatically. Unlock the volume through
  manage-bde after obtaining the recovery key, then rescan drives.
- DISM RestoreHealth may require matching installation media as a repair
  source. Edition, language, architecture and build should match the offline OS.
- BCDBoot writes boot files to the firmware-selected system partition. Confirm
  that the selected Windows installation is the intended installation.
- HVCI and vulnerable-driver-blocklist hardening do not guarantee prevention
  of a bugcheck deliberately triggered by code already executing in kernel
  mode. WinRE is an offline repair environment, not a kernel anti-malware shield.

Build:
- Open WinRE\FUnlockerWinRE.vcxproj in Visual Studio with the C++ desktop
  workload and build Release|x64.
- The repository GitHub Actions workflow builds the desktop app and native
  WinRE executable and publishes them together as the FUnlocker-complete
  artifact.
