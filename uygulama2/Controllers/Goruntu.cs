using Microsoft.AspNetCore.Mvc;
using uygulama2.BirdenFazlaTablo;
using uygulama2.Data;

namespace uygulama2.Controllers
{
    public class Goruntu : Controller
    {
        private readonly AppDbContext db;
        public Goruntu(AppDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            var ayrl= db.Ayarlar.FirstOrDefault(x => x.Id == 1);
            var hzm = db.Hizmetler.ToList();

            var model = new AnfVerileri();
            model.ayr = ayrl;
            model.Hizmetveri=hzm;
            return View(model);
        }
    }
}
