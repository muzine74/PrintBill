using DBConnection.Entity;

namespace DBConnection.Entity
{
    public class EmployeeFile
    {
        public Guid     EmployeeFileId { get; set; } = Guid.NewGuid();
        public Guid     EmployeeId     { get; set; }
        public string   FileName       { get; set; } = string.Empty;   // nom sur disque
        public string   OriginalName   { get; set; } = string.Empty;   // nom d'origine
        public DateTime UploadedAt     { get; set; } = DateTime.UtcNow;
        /// <summary>Visible dans Mon travail → Session employé → Documents (script 20261224000000_AddEmployeeFileVisibility).</summary>
        public bool     VisibleToEmployee { get; set; }

        public virtual Employee Employee { get; set; } = null!;
    }
}
