using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace uygulama2.Models
{
    [Table("Kullanicilar")]
    public class Kullanicilar
    {

        [Key]
        public int Id { get; set; }
        [Required]
        public string kullaniciAdi { get; set; }
        [Required]
        [MaxLength(16)]
        public string sifre { get; set; } 
       
        public bool Durum { get; set; } = true;
        public DateTime kayitTarihi { get; set; } = DateTime.Now;


    }
}
