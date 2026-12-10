using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class MedicalEquipmentController : Controller
    {
        // Подпапки внутри UserData\docs
        private const string ManualsFolder = "manuals";
        private const string RegistrationDocumentsFolder = "registration-documents";
        private const string MaintenanceContractsFolder = "maintenance-contracts";
        private const string MaintenanceActsFolder = "maintenance-acts";

        private readonly ApplicationDbContext _context;
        private readonly AppPaths _paths;

        public MedicalEquipmentController(ApplicationDbContext context, AppPaths paths)
        {
            _context = context;
            _paths = paths;
        }

        // GET: MedicalEquipment
        public async Task<IActionResult> Index()
        {
            var russian = StringComparer.Create(new System.Globalization.CultureInfo("ru-RU"), ignoreCase: true);
            var equipmentList = (await _context.MedicalEquipments.AsNoTracking().ToListAsync())
                .OrderBy(e => e.Name, russian)
                .ToList();

            return View(equipmentList);
        }

        // GET: MedicalEquipment/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var equipment = await _context.MedicalEquipments.FindAsync(id);
            if (equipment == null)
                return NotFound();

            return View(equipment);
        }

        // GET: MedicalEquipment/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MedicalEquipment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Komplect,Manufacturer,Model,CountryOfOrigin,InventoryType,RegistrationNumber,SerialNumber,InventoryNumber,Barcode,ClassRisk,OkofCode,TechnicalSpecification,ReleaseDate,CommissioningDate,DecommissioningDate,Location,ResponsiblePerson,LastMaintenanceDate,NextMaintenanceDate,MaintenanceNotes,MaintenanceOrganization,MaintenanceContractNumber,MaintenanceContractValidUntil,IsActive,Notes")] MedicalEquipment equipment,
            IFormFile? manualFile,
            IFormFile? certificateFile,
            IFormFile? maintenanceContractFile,
            IFormFile? maintenanceActFile)
        {
            if (!string.IsNullOrWhiteSpace(equipment.InventoryNumber))
            {
                equipment.InventoryNumber = equipment.InventoryNumber.Trim();
                var existingNumbers = await _context.MedicalEquipments.AsNoTracking()
                    .Where(e => e.InventoryNumber != null)
                    .Select(e => e.InventoryNumber)
                    .ToListAsync();
                var inventoryNumberExists = existingNumbers.Any(number =>
                    string.Equals(number?.Trim(), equipment.InventoryNumber, StringComparison.OrdinalIgnoreCase));
                if (inventoryNumberExists)
                    ModelState.AddModelError(nameof(equipment.InventoryNumber), "Оборудование с таким инвентарным номером уже существует.");
            }

            if (!ModelState.IsValid)
                return View(equipment);

            equipment.ManualFilePath = await SaveFileAsync(manualFile, ManualsFolder);
            equipment.CertificateFilePath = await SaveFileAsync(certificateFile, RegistrationDocumentsFolder);
            equipment.MaintenanceContractFilePath = await SaveFileAsync(maintenanceContractFile, MaintenanceContractsFolder);
            equipment.MaintenanceActFilePath = await SaveFileAsync(maintenanceActFile, MaintenanceActsFolder);

            try
            {
                _context.Add(equipment);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Запись не сохранилась — не оставляем «осиротевшие» файлы
                DeleteDocFile(equipment.ManualFilePath);
                DeleteDocFile(equipment.CertificateFilePath);
                DeleteDocFile(equipment.MaintenanceContractFilePath);
                DeleteDocFile(equipment.MaintenanceActFilePath);
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: MedicalEquipment/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var equipment = await _context.MedicalEquipments.FindAsync(id);
            if (equipment == null)
                return NotFound();

            return View(equipment);
        }

        // POST: MedicalEquipment/Edit/5
        // Пути к файлам НЕ принимаются из формы (их нет в Bind): берём текущие из базы.
        // Иначе любое сохранение без нового файла затирало бы ссылки на РЭ и сертификат.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,Komplect,Manufacturer,Model,CountryOfOrigin,InventoryType,RegistrationNumber,SerialNumber,InventoryNumber,Barcode,ClassRisk,OkofCode,TechnicalSpecification,ReleaseDate,CommissioningDate,DecommissioningDate,Location,ResponsiblePerson,LastMaintenanceDate,NextMaintenanceDate,MaintenanceNotes,MaintenanceOrganization,MaintenanceContractNumber,MaintenanceContractValidUntil,IsActive,Notes")] MedicalEquipment equipment,
            IFormFile? manualFile,
            IFormFile? certificateFile,
            IFormFile? maintenanceContractFile,
            IFormFile? maintenanceActFile)
        {
            if (id != equipment.Id)
                return NotFound();

            var stored = await _context.MedicalEquipments.AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new
                {
                    e.ManualFilePath,
                    e.CertificateFilePath,
                    e.MaintenanceContractFilePath,
                    e.MaintenanceActFilePath
                })
                .FirstOrDefaultAsync();
            if (stored == null)
                return NotFound();

            equipment.ManualFilePath = stored.ManualFilePath;
            equipment.CertificateFilePath = stored.CertificateFilePath;
            equipment.MaintenanceContractFilePath = stored.MaintenanceContractFilePath;
            equipment.MaintenanceActFilePath = stored.MaintenanceActFilePath;

            if (!string.IsNullOrWhiteSpace(equipment.InventoryNumber))
            {
                equipment.InventoryNumber = equipment.InventoryNumber.Trim();
                var existingNumbers = await _context.MedicalEquipments.AsNoTracking()
                    .Where(e => e.Id != id && e.InventoryNumber != null)
                    .Select(e => e.InventoryNumber)
                    .ToListAsync();
                var inventoryNumberExists = existingNumbers.Any(number =>
                    string.Equals(number?.Trim(), equipment.InventoryNumber, StringComparison.OrdinalIgnoreCase));
                if (inventoryNumberExists)
                    ModelState.AddModelError(nameof(equipment.InventoryNumber), "Оборудование с таким инвентарным номером уже существует.");
            }

            if (!ModelState.IsValid)
                return View(equipment);

            var newManual = await SaveFileAsync(manualFile, ManualsFolder);
            var newCertificate = await SaveFileAsync(certificateFile, RegistrationDocumentsFolder);
            var newMaintenanceContract = await SaveFileAsync(maintenanceContractFile, MaintenanceContractsFolder);
            var newMaintenanceAct = await SaveFileAsync(maintenanceActFile, MaintenanceActsFolder);
            if (newManual != null) equipment.ManualFilePath = newManual;
            if (newCertificate != null) equipment.CertificateFilePath = newCertificate;
            if (newMaintenanceContract != null) equipment.MaintenanceContractFilePath = newMaintenanceContract;
            if (newMaintenanceAct != null) equipment.MaintenanceActFilePath = newMaintenanceAct;

            try
            {
                _context.Update(equipment);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Сохранение не удалось — убираем только что загруженные файлы, старые не трогаем
                DeleteDocFile(newManual);
                DeleteDocFile(newCertificate);
                DeleteDocFile(newMaintenanceContract);
                DeleteDocFile(newMaintenanceAct);

                if (ex is DbUpdateConcurrencyException && !MedicalEquipmentExists(equipment.Id))
                    return NotFound();
                throw;
            }

            // Старые файлы удаляем только ПОСЛЕ успешного сохранения
            if (newManual != null) DeleteDocFile(stored.ManualFilePath);
            if (newCertificate != null) DeleteDocFile(stored.CertificateFilePath);
            if (newMaintenanceContract != null) DeleteDocFile(stored.MaintenanceContractFilePath);
            if (newMaintenanceAct != null) DeleteDocFile(stored.MaintenanceActFilePath);

            return RedirectToAction(nameof(Index));
        }

        // POST: MedicalEquipment/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var equipment = await _context.MedicalEquipments.FindAsync(id);
            if (equipment == null)
                return NotFound();

            _context.MedicalEquipments.Remove(equipment);
            await _context.SaveChangesAsync();

            // Файлы удаляем после успешного удаления записи
            DeleteDocFile(equipment.ManualFilePath);
            DeleteDocFile(equipment.CertificateFilePath);
            DeleteDocFile(equipment.MaintenanceContractFilePath);
            DeleteDocFile(equipment.MaintenanceActFilePath);

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Сохраняет файл в UserData\docs\{subFolder} и возвращает относительный путь
        /// с прямыми слешами (например "manuals/Паспорт_3f2a9c1d.pdf").
        /// </summary>
        private async Task<string?> SaveFileAsync(IFormFile? file, string subFolder)
        {
            if (file == null || file.Length == 0)
                return null;

            var originalName = Path.GetFileName(file.FileName);
            var baseName = Path.GetFileNameWithoutExtension(originalName);
            if (baseName.Length > 100) baseName = baseName[..100]; // длинные имена ломают пути Windows
            var suffix = Guid.NewGuid().ToString("N")[..8];        // защита от одинаковых имён
            var fileName = $"{baseName}_{suffix}{Path.GetExtension(originalName)}";

            var directory = Path.Combine(_paths.DocsDirectory, subFolder);
            Directory.CreateDirectory(directory);

            await using (var stream = new FileStream(Path.Combine(directory, fileName), FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }

            return $"{subFolder}/{fileName}";
        }

        /// <summary>Удаляет файл, только если он лежит внутри UserData\docs.</summary>
        private void DeleteDocFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            var docsRoot = Path.GetFullPath(_paths.DocsDirectory) + Path.DirectorySeparatorChar;
            var fullPath = Path.GetFullPath(Path.Combine(docsRoot, relativePath));
            if (!fullPath.StartsWith(docsRoot, StringComparison.OrdinalIgnoreCase) || !System.IO.File.Exists(fullPath))
                return;

            try { System.IO.File.Delete(fullPath); }
            catch { /* файл открыт в другой программе — оставляем */ }
        }

        private bool MedicalEquipmentExists(int id)
        {
            return _context.MedicalEquipments.Any(e => e.Id == id);
        }
    }
}