using System.ComponentModel.DataAnnotations;

namespace uygulama2.Models
{
    public class Hizmetler
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Adi { get; set; }
        public string? Aciklama { get; set; }
        public string? Resim { get; set; }

    }
}
