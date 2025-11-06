using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using postgreapp.Context;
using postgreapp.Models;

namespace postgreapp.Controllers
{
    public class MaintenanceRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MaintenanceRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MaintenanceRecords
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.MaintenanceRecord.Include(m => m.Employee).Include(m => m.Equipment);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: MaintenanceRecords/Create
        public IActionResult Create(int? equipmentId, DateTime? maintenanceDate)
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName");

            ViewData["EquipmentId"] = new SelectList(
                _context.Equipment.Select(e => new
                {
                    e.Id,
                    DisplayName = e.Name + " (S/N: " + e.SerialNumber + ")"
                }),
                "Id",
                "DisplayName",
                equipmentId
            );

            var record = new MaintenanceRecord();

            if (maintenanceDate.HasValue)
            {
                // Используем UTC для согласованности с POST
                record.MaintenanceDate = DateTime.SpecifyKind(maintenanceDate.Value, DateTimeKind.Utc);
            }

            return View(record);
        }



        // POST: MaintenanceRecords/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EquipmentId,MaintenanceDate,Description,EmployeeId")] MaintenanceRecord maintenanceRecord)
        {
            if (ModelState.IsValid)
            {
                maintenanceRecord.MaintenanceDate = DateTime.SpecifyKind(maintenanceRecord.MaintenanceDate, DateTimeKind.Utc);
                _context.Add(maintenanceRecord);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", maintenanceRecord.EmployeeId);
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Name", maintenanceRecord.EquipmentId);
            return View(maintenanceRecord);
        }

        // GET: MaintenanceRecords/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var maintenanceRecord = await _context.MaintenanceRecord
                .Include(m => m.Employee)
                .Include(m => m.Equipment)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (maintenanceRecord == null)
            {
                return NotFound();
            }

            return View(maintenanceRecord);
        }

       

        // GET: MaintenanceRecords/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var maintenanceRecord = await _context.MaintenanceRecord
    .Include(m => m.Employee)
    .Include(m => m.Equipment)
    .FirstOrDefaultAsync(m => m.Id == id);

            if (maintenanceRecord == null)
            {
                return NotFound();
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", maintenanceRecord.EmployeeId);
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Name", maintenanceRecord.EquipmentId);
            return View(maintenanceRecord);
        }

        // POST: MaintenanceRecords/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EquipmentId,MaintenanceDate,Description,EmployeeId")] MaintenanceRecord maintenanceRecord)
        {
            if (id != maintenanceRecord.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    maintenanceRecord.MaintenanceDate = DateTime.SpecifyKind(maintenanceRecord.MaintenanceDate, DateTimeKind.Utc);
                    _context.Update(maintenanceRecord);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MaintenanceRecordExists(maintenanceRecord.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "Id", maintenanceRecord.EmployeeId);
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Id", maintenanceRecord.EquipmentId);
            return View(maintenanceRecord);
        }

        // GET: MaintenanceRecords/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var maintenanceRecord = await _context.MaintenanceRecord
                .Include(m => m.Employee)
                .Include(m => m.Equipment)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (maintenanceRecord == null)
            {
                return NotFound();
            }

            return View(maintenanceRecord);
        }

        // POST: MaintenanceRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var maintenanceRecord = await _context.MaintenanceRecord.FindAsync(id);
            if (maintenanceRecord != null)
            {
                _context.MaintenanceRecord.Remove(maintenanceRecord);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MaintenanceRecordExists(int id)
        {
            return _context.MaintenanceRecord.Any(e => e.Id == id);
        }
    }
}
