@echo off
chcp 65001 >nul
rem Сборка portable-версии для флешки (запускать из папки проекта)
cd /d "%~dp0"
if exist dist\MedicalEquipment rmdir /s /q dist\MedicalEquipment
dotnet publish MyMvcApp.csproj -c Release -r win-x64 -o dist\MedicalEquipment || exit /b 1
copy /y "ПРОЧТИ.txt" dist\MedicalEquipment\ >nul
echo.
echo Готово: dist\MedicalEquipment\MedicalEquipment.exe
echo На флешку копируйте всю папку dist\MedicalEquipment (без UserData, если она появилась после тестов).
