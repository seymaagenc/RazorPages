using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPages.Data.Repos;
using RazorPages.Data.Models;
namespace RazorPages.Pages.Personen
{
    public class IndexModel : PageModel
    {
        private readonly  IPersonenRepo personenRepo;
        public IndexModel(IPersonenRepo personenRepo)
        {
            this.personenRepo = personenRepo;
        }
        public IEnumerable<Persoon> Personen { get; set; } = null!;
        [BindProperty(SupportsGet =true)]
        public string ZoekTerm { get; set; }
        public string MailBoodschap {  get; set; }
        [BindProperty(SupportsGet =true)]
        public string Email { get; set; }
        /*
         public void OnGet()
        {
            if (string.IsNullOrEmpty(ZoekTerm))
                Personen = personenRepo.GetAllePersonen();
            else
                Personen = personenRepo.ZoekPersoon(ZoekTerm);
        }
        */
        //Multiple form handlers
        public void OnGet()
        {
            VulPersonenLijst();
        }
        public void OnGetSendEmail()
        {
            VulPersonenLijst();
            MailBoodschap = $"De lijst werd verstuurd naar {Email}";
        }
        void VulPersonenLijst()
        {
            if (string.IsNullOrEmpty(ZoekTerm))
                Personen = personenRepo.GetAllePersonen();
            else
                Personen = personenRepo.ZoekPersoon(ZoekTerm);
        }
        [TempData]
        public string Boodschap { get; set; }
    }
}
