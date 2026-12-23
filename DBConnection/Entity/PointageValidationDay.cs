using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBConnection.Entity
{
    /// <summary>
    /// Journée validée séparément (employé + compagnie + date) dans une semaine qui n'est pas entièrement validée.
    /// Une semaine entièrement validée n'a AUCUNE ligne ici : elle est décrite par PointageValidation.
    /// </summary>
    [Table("PointageValidationDays")]
    public class PointageValidationDay
    {
        public Guid     TenantId           { get; set; }
        public Guid     EmployeeId         { get; set; }
        public Guid     CompanyId          { get; set; }
        public DateOnly WorkDate           { get; set; }
        public DateTime ValidatedAt        { get; set; }
        public Guid     ValidatedByAdminId { get; set; }
    }
}
