using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using postgreapp.Context;
using postgreapp.Data;
using postgreapp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace postgreapp.Controllers
{
    public class AssignmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AssignmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Assignments
        public async Task<IActionResult> Index(
            int? employeeId,
            int? equipmentId,
            DateTime? fromDate,
            DateTime? toDate,
            bool onlyActive = false)
        {
            var query = _context.Assignment
                .Include(a => a.Employee)
                .Include(a => a.Equipment)
                .AsQueryable();

            if (employeeId.HasValue)
                query = query.Where(a => a.EmployeeId == employeeId.Value);

            if (equipmentId.HasValue)
                query = query.Where(a => a.EquipmentId == equipmentId.Value);

            if (fromDate.HasValue)
            {
                var from = DateTime.SpecifyKind(fromDate.Value, DateTimeKind.Utc);
                query = query.Where(a => a.AssignmentDate >= from);
            }

            if (toDate.HasValue)
            {
                var to = DateTime.SpecifyKind(toDate.Value, DateTimeKind.Utc);
                query = query.Where(a => a.AssignmentDate <= to);
            }

            if (onlyActive)
            {
                var now = DateTime.UtcNow;
                query = query.Where(a => !a.ReturnDate.HasValue || a.ReturnDate > now);
            }


            ViewBag.Employees = await _context.Employees
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = e.FullName
                })
                .ToListAsync();

            ViewBag.Equipments = await _context.Equipment
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = e.Name
                })
                .ToListAsync();

            ViewBag.CurrentFilters = new
            {
                employeeId,
                equipmentId,
                fromDate,
                toDate,
                onlyActive
            };

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var assignment = await _context.Assignment
                .Include(a => a.Employee)
                .Include(a => a.Equipment)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (assignment == null) return NotFound();

            return View(assignment);
        }

        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName");
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EmployeeId,EquipmentId,AssignmentDate,ReturnDate")] Assignment assignment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(assignment);
                assignment.AssignmentDate = DateTime.SpecifyKind(assignment.AssignmentDate, DateTimeKind.Utc);
                if (assignment.ReturnDate.HasValue)
                {
                    assignment.ReturnDate = DateTime.SpecifyKind(assignment.ReturnDate.Value, DateTimeKind.Utc);
                }
                else
                {
                    assignment.ReturnDate = null;
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            


            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", assignment.EmployeeId);
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Name", assignment.EquipmentId);
            return View(assignment);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var assignment = await _context.Assignment.FindAsync(id);
            if (assignment == null) return NotFound();

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", assignment.EmployeeId);
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Name", assignment.EquipmentId);
            return View(assignment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EmployeeId,EquipmentId,AssignmentDate,ReturnDate")] Assignment assignment)
        {
            if (id != assignment.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(assignment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AssignmentExists(assignment.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", assignment.EmployeeId);
            ViewData["EquipmentId"] = new SelectList(_context.Equipment, "Id", "Name", assignment.EquipmentId);
            return View(assignment);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var assignment = await _context.Assignment
                .Include(a => a.Employee)
                .Include(a => a.Equipment)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (assignment == null) return NotFound();

            return View(assignment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var assignment = await _context.Assignment.FindAsync(id);
            _context.Assignment.Remove(assignment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AssignmentExists(int id)
        {
            return _context.Assignment.Any(e => e.Id == id);
        }
    }
}
