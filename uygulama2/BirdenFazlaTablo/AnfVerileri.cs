using uygulama2.Models;

namespace uygulama2.BirdenFazlaTablo
{
    public class AnfVerileri
    {
        public Ayarlar? ayr { get; set; }
        public List<Hizmetler> Hizmetveri { get; set; } = new List<Hizmetler>();

    }
}
