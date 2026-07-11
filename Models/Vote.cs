using System;

namespace gestiondereclamation.Models
{
    public class Vote
    {
        public int Id { get; set; }
        public string Candidate { get; set; }  // New field for candidate name
        public string Proposition { get; set; }
        public int Yes { get; set; }
        public int No { get; set; }
    }
}