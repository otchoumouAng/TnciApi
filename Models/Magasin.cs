namespace odm_api.Models
{
    public class Magasin
    {
        public int ID { get; set; }
        public string Designation { get; set; }
        public string? Description { get; set; }
        public string? MagasinLocalisation { get; set; }
        public bool EstInterne { get; set; }
        public bool EstPrincipale { get; set; }
        public bool Desactive { get; set; }
        public string CreationUtilisateur { get; set; }
        public DateTime CreationDate { get; set; }
        public string? ModificationUtilisateur { get; set; }
        public DateTime? ModificationDate { get; set; }
        public byte[]? RowVersionKey { get; set; }
    }
}
