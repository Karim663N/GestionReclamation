using System;

namespace gestiondereclamation.Models
{
    public class Admin
    {
        public int Id { get; set; }
        public string Gmail { get; set; }
        public string Password { get; set; }
        public string RecoveryCode { get; set; }
        public DateTime? RecoveryCodeExpiry { get; set; }
    }
}