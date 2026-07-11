using System;

namespace gestiondereclamation.Models
{
    public class Reclamation
    {
        public int Id { get; set; }
        public string objet { get; set; }
        public DateTime? date { get; set; }
        public int resolue { get; set; }
        public int? userid { get; set; } // Changed from UserId to match database
        public string description { get; set; } // Added description property
    }
}