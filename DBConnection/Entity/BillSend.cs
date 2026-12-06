using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBConnection.Entity
{
    // Historique des envois d'une facture (ou d'un avoir) au client : premier envoi et chaque renvoi.
    // BillHistory.SentDate garde la date du PREMIER envoi (échéances, rapports) ; cette table garde toutes les dates.
    [Table("BillSends")]
    public class BillSend
    {
        public Guid     BillSendId     { get; set; }
        public Guid     TenantId       { get; set; }
        /// <summary>BillHistory.billIdentifier (sans clé étrangère : l'historique ne bloque pas la suppression).</summary>
        public int      BillIdentifier { get; set; }
        public DateTime SentAt         { get; set; }   // UTC
        /// <summary>« email » = envoyée par courriel depuis TimeGuard ; « status » = statut mis à jour sans courriel ;
        /// null = envoi antérieur à cet historique (repris de SentDate).</summary>
        public string?  Channel        { get; set; }
        /// <summary>Destinataires du courriel (séparés par « ; »).</summary>
        public string?  Recipients     { get; set; }
        public string?  CreatedBy      { get; set; }
    }
}
