using System;

namespace gestiondereclamation.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string type_utilisateur { get; set; }
        public string nom { get; set; }
        public string prenom { get; set; }
        public string gmail { get; set; }
        public string numtel { get; set; }
        public string Password { get; set; }
        public string RecoveryCode { get; set; }
        public DateTime? RecoveryCodeExpiry { get; set; }
    }
}