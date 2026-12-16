#!/usr/bin/env bash
# Read-only hardware inventory. No sudo or package installation required.
set -u
section() { printf '\n=== %s ===\n' "$1"; }
run() { if command -v "$1" >/dev/null 2>&1; then "$@" 2>&1; else printf '%s unavailable\n' "$1"; fi; }
dmi() { local value; value=$(cat "/sys/class/dmi/id/$2" 2>/dev/null) || value=Unavailable; printf '%s: %s\n' "$1" "$value"; }
report() {
  section 'Computer'
  dmi Manufacturer sys_vendor
  dmi Model product_name
  dmi Version product_version
  dmi SKU product_sku
  dmi Motherboard board_name
  dmi BIOS bios_version
  section 'Operating system'; run cat /etc/os-release
  section 'Kernel'; run uname -srmo
  section CPU; run lscpu
  section Memory; run free -h
  section 'PCI hardware and drivers'; run lspci -nnk
  section 'USB hardware'; run lsusb
  section 'Disks (no serial numbers)'; run lsblk -d -o NAME,SIZE,TYPE,MODEL,ROTA,TRAN
  return 0
}
if report | tee lenovo-hardware-report.txt; then
  printf '\nSaved to: %s/lenovo-hardware-report.txt\n\a' "$PWD"
fi
