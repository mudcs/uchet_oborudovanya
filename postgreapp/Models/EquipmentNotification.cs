namespace postgreapp.Models
{
    public class EquipmentNotification
    {
        public string Name { get; set; } = null!;
        public string SerialNumber { get; set; } = null!;
        public DateTime ReplacementDate { get; set; }
        public DateTime LastMaintenanceDate { get; set; }
        public DateTime NextMaintenanceDate { get; set; }
        public string? NotificationMessage { get; set; }
    }
}
