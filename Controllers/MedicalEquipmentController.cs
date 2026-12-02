using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class MedicalEquipmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MedicalEquipmentController(ApplicationDbContext context)
        {
            _context = context;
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
            [Bind("Name,Komplect,Manufacturer,Model,CountryOfOrigin,InventoryType,RegistrationNumber,SerialNumber,InventoryNumber,Barcode,ClassRisk,OkofCode,TechnicalSpecification,CommissioningDate,DecommissioningDate,Location,ResponsiblePerson,LastMaintenanceDate,NextMaintenanceDate,MaintenanceNotes,IsActive,Notes")] MedicalEquipment equipment,
            IFormFile? manualFile,
            IFormFile? certificateFile)
        {
            if (!ModelState.IsValid)
                return View(equipment);

            var docsRoot = Path.Combine(Directory.GetCurrentDirectory(), "UserData", "docs");

            equipment.ManualFilePath = await SaveFileAsync(manualFile, docsRoot) ?? equipment.ManualFilePath;
            equipment.CertificateFilePath = await SaveFileAsync(certificateFile, docsRoot) ?? equipment.CertificateFilePath;

            _context.Add(equipment);
            await _context.SaveChangesAsync();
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,Komplect,Manufacturer,Model,CountryOfOrigin,InventoryType,RegistrationNumber,SerialNumber,InventoryNumber,Barcode,ClassRisk,OkofCode,TechnicalSpecification,CommissioningDate,DecommissioningDate,Location,ResponsiblePerson,LastMaintenanceDate,NextMaintenanceDate,MaintenanceNotes,ManualFilePath,CertificateFilePath,IsActive,Notes")] MedicalEquipment equipment,
            IFormFile? manualFile,
            IFormFile? certificateFile)
        {
            if (id != equipment.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var docsRoot = Path.Combine(Directory.GetCurrentDirectory(), "UserData", "docs");

                    var newManual = await SaveFileAsync(manualFile, docsRoot);
                    if (newManual != null)
                    {
                        DeleteOldFile(equipment.ManualFilePath, docsRoot);
                        equipment.ManualFilePath = newManual;
                    }

                    var newCertificate = await SaveFileAsync(certificateFile, docsRoot);
                    if (newCertificate != null)
                    {
                        DeleteOldFile(equipment.CertificateFilePath, docsRoot);
                        equipment.CertificateFilePath = newCertificate;
                    }

                    _context.Update(equipment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicalEquipmentExists(equipment.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(equipment);
        }

        // POST: MedicalEquipment/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var equipment = await _context.MedicalEquipments.FindAsync(id);
            if (equipment == null)
                return NotFound();

            var docsRoot = Path.Combine(Directory.GetCurrentDirectory(), "UserData", "docs");
            DeleteOldFile(equipment.ManualFilePath, docsRoot);
            DeleteOldFile(equipment.CertificateFilePath, docsRoot);

            _context.MedicalEquipments.Remove(equipment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Сохраняет файл в UserData\docs\РЗ\аппар и возвращает относительный путь
        private static async Task<string?> SaveFileAsync(IFormFile? file, string docsRoot)
        {
            if (file == null || file.Length == 0)
                return null;

            var safeName = Path.GetFileName(file.FileName);
            var fileName = $"{Path.GetFileNameWithoutExtension(safeName)}_{Guid.NewGuid():N}{Path.GetExtension(safeName)}";

            var subFolder = Path.Combine("РЗ", "аппар");
            var dir = Path.Combine(docsRoot, subFolder);
            Directory.CreateDirectory(dir);

            using var stream = new FileStream(Path.Combine(dir, fileName), FileMode.Create);
            await file.CopyToAsync(stream);

            return Path.Combine(subFolder, fileName);
        }

        // Удаляет старый файл, если он лежит внутри UserData\docs (защита от случайного удаления чужого пути)
        private static void DeleteOldFile(string? relativePath, string docsRoot)
        {
            if (string.IsNullOrEmpty(relativePath))
                return;

            var fullPath = Path.GetFullPath(Path.Combine(docsRoot, relativePath));
            if (fullPath.StartsWith(docsRoot, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(fullPath))
            {
                try { System.IO.File.Delete(fullPath); } catch { /* файл занят — оставляем */ }
            }
        }

        private bool MedicalEquipmentExists(int id)
        {
            return _context.MedicalEquipments.Any(e => e.Id == id);
        }
    }
}