using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using postgreapp.Context;
using postgreapp.Models;

namespace postgreapp.Controllers
{
    public class EquipmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquipmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Equipments
        public async Task<IActionResult> Index()
        {
            var equipments = await _context.Equipment
                .Include(e => e.Status)
                .Include(e => e.Employee)
                .Include(e => e.Category)
                .Include(e => e.Location)
                .Include(e => e.Manufacturer)
                .ToListAsync();

            return View(equipments);
        }

        // GET: Equipments/Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var equipment = await _context.Equipment
                .Include(e => e.Status)
                .Include(e => e.Employee)
                .Include(e => e.Location)
                .Include(e => e.Category)
                .Include(e => e.Manufacturer)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (equipment == null) return NotFound();

            return View(equipment);
        }

        // GET: Equipments/Create
        public IActionResult Create()
        {
            ViewData["StatusList"] = new SelectList(_context.Status, "Id", "Name");
            ViewData["CategoryList"] = new SelectList(_context.Category, "Id", "Name");
            ViewData["LocationList"] = new SelectList(_context.Location, "Id", "Name");
            ViewData["EmployeeList"] = new SelectList(_context.Employees, "Id", "FullName");
            ViewData["ManufacturerList"] = new SelectList(_context.Manufacturer, "Id", "Name");

            return View();
        }

        // POST: Equipments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,SerialNumber,purchase_date,warranty_period,last_maintenance_date,next_maintenance_date,StatusId,replacement_date,replacement_reason,LocationId,CategoryId,EmployeeId,ManufacturerId")] Equipment equipment)
        {
            if (ModelState.IsValid)
            {
                // Проверка на уникальность серийного номера для одного названия
                bool duplicateSerial = await _context.Equipment
                    .AnyAsync(e => e.Name == equipment.Name && e.SerialNumber == equipment.SerialNumber);

                if (duplicateSerial)
                {
                    ModelState.AddModelError("SerialNumber", "Серийный номер уже используется для оборудования с таким названием.");
                }

                equipment.purchase_date = DateTime.SpecifyKind(equipment.purchase_date, DateTimeKind.Utc);
                equipment.last_maintenance_date = DateTime.SpecifyKind(equipment.last_maintenance_date, DateTimeKind.Utc);
                equipment.next_maintenance_date = DateTime.SpecifyKind(equipment.next_maintenance_date, DateTimeKind.Utc);

                // Автоматический расчет даты замены
                equipment.replacement_date = equipment.purchase_date.AddMonths(equipment.warranty_period);
                equipment.replacement_date = DateTime.SpecifyKind(equipment.replacement_date, DateTimeKind.Utc);

                _context.Add(equipment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["StatusList"] = new SelectList(_context.Status, "Id", "Name", equipment.StatusId);
            ViewData["CategoryList"] = new SelectList(_context.Category, "Id", "Name", equipment.CategoryId);
            ViewData["LocationList"] = new SelectList(_context.Location, "Id", "Name", equipment.LocationId);
            ViewData["EmployeeList"] = new SelectList(_context.Employees, "Id", "FullName", equipment.EmployeeId);
            ViewData["ManufacturerList"] = new SelectList(_context.Manufacturer, "Id", "Name");

            return View(equipment);
        }


        // GET: Equipments/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment == null) return NotFound();

            ViewData["StatusList"] = new SelectList(_context.Status, "Id", "Name", equipment.StatusId);
            ViewData["CategoryList"] = new SelectList(_context.Category, "Id", "Name", equipment.CategoryId);
            ViewData["LocationList"] = new SelectList(_context.Location, "Id", "Name", equipment.LocationId);
            ViewData["EmployeeList"] = new SelectList(_context.Employees, "Id", "FullName", equipment.EmployeeId);
            ViewData["ManufacturerList"] = new SelectList(_context.Manufacturer, "Id", "Name");

            return View(equipment);
        }

        // POST: Equipments/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,SerialNumber,purchase_date,warranty_period,last_maintenance_date,next_maintenance_date,StatusId,replacement_date,replacement_reason,LocationId,CategoryId,EmployeeId,ManufacturerId")] Equipment equipment)
        {
            if (id != equipment.Id) return NotFound();

            if (ModelState.IsValid)
            {

                try
                {
                    bool duplicateSerial = await _context.Equipment
    .AnyAsync(e => e.Name == equipment.Name && e.SerialNumber == equipment.SerialNumber && e.Id != equipment.Id);

                    if (duplicateSerial)
                    {
                        ModelState.AddModelError("SerialNumber", "Серийный номер уже используется для оборудования с таким названием.");
                    }                    
                    equipment.purchase_date = DateTime.SpecifyKind(equipment.purchase_date, DateTimeKind.Utc);
                    equipment.last_maintenance_date = DateTime.SpecifyKind(equipment.last_maintenance_date, DateTimeKind.Utc);
                    equipment.next_maintenance_date = DateTime.SpecifyKind(equipment.next_maintenance_date, DateTimeKind.Utc);
                    equipment.replacement_date = DateTime.SpecifyKind(equipment.replacement_date, DateTimeKind.Utc);

                    _context.Update(equipment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EquipmentExists(equipment.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }


            ViewData["StatusList"] = new SelectList(_context.Status, "Id", "Name", equipment.StatusId);
            ViewData["CategoryList"] = new SelectList(_context.Category, "Id", "Name", equipment.CategoryId);
            ViewData["LocationList"] = new SelectList(_context.Location, "Id", "Name", equipment.LocationId);
            ViewData["EmployeeList"] = new SelectList(_context.Employees, "Id", "FullName", equipment.EmployeeId);
            ViewData["ManufacturerList"] = new SelectList(_context.Manufacturer, "Id", "Name");

            return View(equipment);
        }

        // GET: Equipments/Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var equipment = await _context.Equipment
                .Include(e => e.Status)
                .Include(e => e.Employee)
                .Include(e => e.Location)
                .Include(e => e.Category)
                .Include(e => e.Manufacturer)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (equipment == null) return NotFound();

            return View(equipment);
        }

        // POST: Equipments/Delete

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment != null)
            {
                _context.Equipment.Remove(equipment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EquipmentExists(int id)
        {
            return _context.Equipment.Any(e => e.Id == id);
        }
    }
}