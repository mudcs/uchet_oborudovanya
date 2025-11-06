using Microsoft.AspNetCore.Mvc;
using postgreapp.Context;
using postgreapp.Models;
using Microsoft.EntityFrameworkCore;

public class NotificationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public NotificationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var now = DateTime.Now;

        var equipments = _context.Equipment.Include(e => e.MaintenanceRecords).ToList();


        var equipmentIds = new Dictionary<string, int>();

        var notifications = equipments.Select(e =>
        {
            var notification = new EquipmentNotification
            {
                Name = e.Name,
                SerialNumber = e.SerialNumber,
                ReplacementDate = e.replacement_date,
                LastMaintenanceDate = e.last_maintenance_date,
                NextMaintenanceDate = e.next_maintenance_date,
                NotificationMessage = GenerateNotificationMessage(e, now)
            };

            equipmentIds[e.SerialNumber] = e.Id; // сохранить ID по серийному номеру
            return notification;
        }).ToList();

        ViewBag.EquipmentIds = equipmentIds;

        return View(notifications);
    }

    private string? GenerateNotificationMessage(Equipment equipment, DateTime now)
    {
        bool needsReplacement = equipment.replacement_date <= now;
        bool needsMaintenance = equipment.next_maintenance_date <= now;

        if (needsReplacement && needsMaintenance)
        {
            return "Требуется замена и техническое обслуживание";
        }
        else if (needsReplacement)
        {
            return "Требуется замена оборудования";
        }
        else if (needsMaintenance)
        {
            return "Требуется техническое обслуживание";
        }

        return null;
    }
}
