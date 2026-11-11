using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBConnection.Entity
{
    // Historique de communication d'une compagnie ou d'un employé (page « Communications ») :
    // courriels envoyés par TimeGuard (enregistrés automatiquement) et entrées saisies à la main
    // (appel, rencontre, courriel externe, texto…).
    [Table("Communications")]
    public class Communication
    {
        public Guid   CommunicationId { get; set; }
        public Guid   TenantId        { get; set; }
        /// <summary>« company » ou « employee ».</summary>
        public string TargetType      { get; set; } = string.Empty;
        /// <summary>CompanyId ou EmployeeId selon TargetType (pas de clé étrangère : deux tables possibles).</summary>
        public Guid   TargetId        { get; set; }
        public DateTime OccurredAt    { get; set; }   // UTC
        /// <summary>« email », « call », « meeting », « sms » ou « other ».</summary>
        public string Channel         { get; set; } = string.Empty;
        /// <summary>« out » (vers la compagnie / l'employé) ou « in » (reçu).</summary>
        public string Direction       { get; set; } = string.Empty;
        /// <summary>Destinataires du courriel ou interlocuteur.</summary>
        public string? Contact        { get; set; }
        public string  Subject        { get; set; } = string.Empty;
        public string? Body           { get; set; }
        public string? Attachment     { get; set; }
        /// <summary>Vrai = enregistré par TimeGuard lors d'un envoi (non modifiable).</summary>
        public bool    IsAutomatic    { get; set; }
        /// <summary>Envoi automatique échoué : message d'erreur ; null = réussi.</summary>
        public string? Error          { get; set; }
        public DateTime CreatedAt     { get; set; }   // UTC
        public string?  CreatedBy     { get; set; }
        /// <summary>Courriel reçu, lu dans la boîte de l'entreprise : son identifiant (« Message-ID »), pour ne
        /// pas l'ajouter deux fois ; null pour toute autre entrée.</summary>
        public string?  ExternalId    { get; set; }

        // ── Accusé de lecture d'un courriel envoyé depuis Communications ; null pour toute autre entrée ──
        /// <summary>« Message-ID » du courriel envoyé (sans les chevrons) : relie l'accusé reçu à ce courriel.</summary>
        public string?   MessageId     { get; set; }
        /// <summary>null = pas demandé ; « requested » (demandé, en attente) ; « read » (lu) ; « deleted »
        /// (supprimé sans être lu).</summary>
        public string?   ReadReceipt   { get; set; }
        /// <summary>Date du premier accusé reçu (UTC).</summary>
        public DateTime? ReadReceiptAt { get; set; }
        /// <summary>Adresses des destinataires qui ont renvoyé un accusé (séparées par « ; »).</summary>
        public string?   ReadReceiptBy { get; set; }

        // ── Appel passé depuis TimeGuard (téléphonie Twilio) ; null pour toute autre entrée ──
        /// <summary>Numéro composé, au format E.164 (+15145550123).</summary>
        public string? CallNumber      { get; set; }
        /// <summary>Identifiant Twilio de l'appel ; null tant que l'appel n'a pas démarré.</summary>
        public string? CallSid         { get; set; }
        /// <summary>« pending », « completed », « no-answer », « busy », « failed » ou « canceled ».</summary>
        public string? CallStatus      { get; set; }
        public int?    DurationSeconds { get; set; }
        /// <summary>Nom du fichier d'enregistrement sur disque ; null = pas d'enregistrement (ou supprimé).</summary>
        public string? RecordingFile   { get; set; }
    }
}
