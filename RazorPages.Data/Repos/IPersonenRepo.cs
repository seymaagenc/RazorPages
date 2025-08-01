using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RazorPages.Data.Models;
namespace RazorPages.Data.Repos;
public interface IPersonenRepo
{
    IEnumerable<Persoon> GetAllePersonen();
    Persoon? GetPersoon(int id);
    void UpdatePersoon(Persoon updatedPersoon);
    void AddPersoon(Persoon newPersoon);
    void DeletePersoon(int id);
    IEnumerable<Persoon> ZoekPersoon(string zoekTerm);
}
