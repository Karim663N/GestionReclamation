using System;

namespace gestiondereclamation.Models
{
    public class Commentaire
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public int IdUser { get; set; }
        public int IdRec { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}