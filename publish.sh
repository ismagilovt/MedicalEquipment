#!/usr/bin/env bash
# Сборка Windows-версии на macOS/Linux (EnableWindowsTargeting). Запускать exe — только на Windows.
set -euo pipefail
cd "$(dirname "$0")"


OUT=dist/MedicalEquipment
rm -rf "$OUT" dist/MedicalEquipment-win-x64.zip
dotnet publish MyMvcApp.csproj -c Release -r win-x64 -o "$OUT"
cp "ПРОЧТИ.txt" "$OUT/"
(cd dist && zip -qr MedicalEquipment-win-x64.zip MedicalEquipment)

echo
echo "Готово: $OUT  (и архив dist/MedicalEquipment-win-x64.zip)"
echo "Скопируйте папку MedicalEquipment на флешку целиком."
