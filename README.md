# Serial Finder

![License](https://img.shields.io/badge/License-MIT-orange)

A small Windows 11 tool that shows your Windows product keys and lets you copy them with one click.

## What it shows

| Field | Source | Description |
|-------|--------|-------------|
| **Product Key** | `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\DigitalProductId` | The key currently installed in Windows (decoded from the registry). |
| **Backup Key** | `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\SoftwareProtectionPlatform\BackupProductKeyDefault` | Backup copy of the key stored by the Windows licensing service. |
| **Firmware Key** | WMI: `SoftwareLicensingService.OA3xOriginalProductKey` | OEM key embedded in the BIOS/UEFI by the manufacturer (Dell, HP, Lenovo, etc.). |

If a key cannot be found, its field shows **Not found** and its **Copy** button is disabled.

## Notes

- **Generic keys:** Many Windows 11 PCs are activated with a *digital license* linked to the hardware (or a Microsoft account). In that case Windows uses a generic key that is the same for everyone (e.g. `VK7JG-NPHTM-C97JM-9MPGT-3V66T` for Windows 11 Pro). It only identifies the edition, not your license.
- **Product Key and Backup Key may differ**, for example after changing editions or installing Windows without a key. Run `slmgr /dli` to see the last 5 characters of the key Windows is actually using.
- **Firmware Key** is usually only present on laptops and brand-name PCs that shipped with Windows. Custom-built PCs and virtual machines normally don't have one.
