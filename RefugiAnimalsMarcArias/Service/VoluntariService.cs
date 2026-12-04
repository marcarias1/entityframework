using RefugiAnimals.Models;
using RefugiAnimalsMarcArias.Data;
using RefugiAnimalsMarcArias.Models;

namespace RefugiAnimalsMarcArias.Service;

public class VoluntariService
{
    
    private readonly RefugiContext _context;

    public VoluntariService(RefugiContext context)
    {
        _context = context;
    }


    public bool AssignarAnimal(string nomVoluntari, string codiXip)
    {
        Voluntari? voluntari = _context.Voluntari.FirstOrDefault(vol => vol.Nom == nomVoluntari );

        if (voluntari == null)
        {
            Console.WriteLine("El voluntari no existeix");
            return false;
        }

        if (voluntari.Animals.Count >= 4)
        {
            Console.WriteLine("El voluntari ja té 4 animals!");
            return false;
        }
        
        Animal? animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);
        if (animal == null)
        {
            Console.WriteLine("El animal no existeix"); 
            return false;
        }

        if (animal.EstaAdoptat)
        {
            Console.WriteLine("Aquest animal ja esta adoptat"); 
            return false;
        }

        if (voluntari.Animals.Contains(animal))
        {
            Console.WriteLine("El VOluntari ja fa de voluntari per a aquest animal");
            return false;
        }
        
        
        Console.WriteLine("El Voluntari ara fa de voluntari per a aquest animal");
        voluntari.Animals.Add(animal);
        
        _context.SaveChanges();
        return true;
    }
    
    


    public bool DesassignarAnimal(string nomVoluntari, string codiXip)
    {
        Voluntari? voluntari = _context.Voluntari.FirstOrDefault(vol => vol.Nom == nomVoluntari );

        if (voluntari == null)
        {
            Console.WriteLine("El voluntari no existeix");
            return false;
        }
        
        Animal? animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);
        if (animal == null)
        {
            Console.WriteLine("El animal no existeix"); 
            return false;
        }
        
        if (!voluntari.Animals.Contains(animal))
        {
            Console.WriteLine("El Voluntari no fa de voluntari per a aquest animal");
            return false;
        }
        
        voluntari.Animals.Remove(animal);
        Console.WriteLine("El Voluntari ara ja no fa de voluntari per a aquest animal");

        _context.SaveChanges();
        return true;
    }


    public void LlistaVoluntaris(int minAnimals)
    {
        
            var llista = _context.Voluntari
                .Where(v => v.Animals.Count >= minAnimals)               
                .OrderByDescending(v =>  v.Animals.Count)                  
                .Select(v => new { v.Nom, v.Torn, Animals = v.Animals.Count })
                .ToList();

            int n = 1;
            foreach (var x in llista)
            {
                Console.WriteLine($"{n}. {x.Nom} - Torn: ({x.Torn}) - Animals: {x.Animals}");
                n++;
            }
        }

    public List<Voluntari> VoluntariDeSeniors()
    {
        DateTime dataLimit = DateTime.Today.AddYears((-8));
        List<Voluntari> voluntaris = _context.Voluntari.Where(v => v.Animals.Any( a=>a.DataNaixement <= dataLimit)).ToList();
        return voluntaris;
    }
    

    
    
    
    
}