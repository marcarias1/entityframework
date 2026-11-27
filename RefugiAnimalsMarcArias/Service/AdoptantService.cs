using RefugiAnimalsMarcArias.Data;
using RefugiAnimalsMarcArias.Models;

namespace RefugiAnimalsMarcArias.Service;

public class AdoptantService
{
    
    private readonly RefugiContext _context;

    private const int MAX_ANIMALS = 3;
    public AdoptantService(RefugiContext context)
    {
        _context = context;
    }

    public List<Adoptant> GetAdoptants()
    {
        List<Adoptant> adoptants = _context.Adoptant.ToList();
        return adoptants;
    }


    public bool Adoptar(string dni, string codiXip)
    {
        Adoptant? adoptant = _context.Adoptant.FirstOrDefault(a => a.DNI == dni);
        if (adoptant == null)
        {
            Console.WriteLine($"No existeix un adoptant amb aquest DNI: {dni}");
            return false;
        }
        

        Animal? animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);
        if (animal == null)
        {
            Console.WriteLine($"No existeix un animal amb aquest xip: {codiXip}");
            return false;
        }

        if (animal.adoptant != null)
        {
            Console.WriteLine("Aquest animal ja ha estat adoptat");
            return false;
        }

        if (!adoptant.TeJardi && animal.Especie == Especie.GOS)
        {
            Console.WriteLine("Un gos només es pot adoptar amb jardí!");
            return false;
        }
        
        var animalsAdoptant = adoptant.Animals.ToList();
        if (animalsAdoptant.Count >= MAX_ANIMALS)
        {
            Console.WriteLine("Un adoptant nomes pot tenir 3 animals!");
            return false;
        }

        animal.adoptant = adoptant;
        animal.EstaAdoptat = true;
        animal.DataAdopcio = DateTime.Now;
        _context.SaveChanges();
        return true;
    }


    public bool Retornar(string codiXip)
    {
        Animal? animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);
        
        if (animal == null)
        {
            Console.WriteLine($"No existeix un animal amb aquest xip: {codiXip}");
            return false;
        }

        if (animal.adoptant == null && !animal.EstaAdoptat)
        {
            Console.WriteLine("Aquest no ha estat adoptat");
            return false;
        }
        
        animal.EstaAdoptat = true;
        animal.DataAdopcio = null;
        animal.DataEntrada = DateTime.Now;
        Adoptant a = animal.adoptant;
        a.Animals.Remove(animal);
        _context.SaveChanges();
        return true;
    }

    public List<Adoptant> LlistatAdoptants(int minAnimals)
    {
        List<Adoptant> Adoptants = _context.Adoptant.Where(a => a.Animals.Count >= minAnimals).ToList();
        return Adoptants;
    }
    
    
    
}