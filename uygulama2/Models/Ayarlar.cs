using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace uygulama2.Models
{
    [Table("Ayarlar")]
    public class Ayarlar
    {
        [Key]
        public int Id { get; set; }
        public string? Adi { get; set; }
        public string? Aciklama { get; set; }
        public string? Logo { get; set; }
        public string? Favicon { get; set; }
        public string? Email { get; set; }
        public string? Telefon { get; set; }
        public string? Adres { get; set; }
        public string? Facebook { get; set; }
        public string? Twitter { get; set; }
        public string? Instagram { get; set; }
        public string? Linkedin { get; set; }
    }
}
