using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPages.Data.Models;
using RazorPages.Data.Repos;
namespace RazorPages.Pages.Personen
{
    public class EditModel : PageModel
    {
        private readonly IPersonenRepo _personenRepo;
        [BindProperty] //
        public Persoon? Persoon { get; set; }
        public EditModel(IPersonenRepo personenRepo)
        {
            _personenRepo = personenRepo;
        }
        public IActionResult OnGet(int id)
        { 
            Persoon=_personenRepo.GetPersoon(id);
            if (Persoon == null)
                return RedirectToPage(nameof(NotFound));
            return Page();
        }
        public IActionResult OnPost()//(Persoon persoon) Je kan de property Persoon voorzien van een attribuut [BindProperty]. De method OnPost() behoeft dan geen parameter
        {
            if (ModelState.IsValid)
            {
                _personenRepo.UpdatePersoon(Persoon);
                TempData["Boodschap"] = $"de gegevens van {Persoon.Voornaam} {Persoon.Familienaam} werden gewijzigd";
                return RedirectToPage(nameof(Index));
            }
            return Page();
        }
    }
}
