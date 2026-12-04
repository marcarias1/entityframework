using RefugiAnimalsMarcArias.Data;
using RefugiAnimalsMarcArias.Models;

namespace RefugiAnimalsMarcArias.Service;

public class AnimalService
{
    private readonly RefugiContext _context;

    public AnimalService(RefugiContext context)
    {
        _context = context;
    }


    public List<Animal> GetDisponibles(Especie especie)
    {
        return _context.Animal
            .Where(a => a.Adoptant == null && a.Especie == especie)
            .OrderBy(a => a.DataEntrada)
            .ToList();
    }

    public List<Animal> CercaPerNom(string text)
    {
        List<Animal> animals = _context.Animal.Where(a => a.Nom.ToLower().Contains(text.ToLower())).ToList();
        return animals;
    }

    public void MostraAnimal(string codiXip)
    {
        Animal? a = _context.Animal.FirstOrDefault(x => x.Xip.Codi == codiXip);
        if (a == null)
        {
            Console.WriteLine($"No existeix l'animal amb codi {codiXip}");
            return;
        }
        Console.WriteLine($"\n\nMostrem animal amb xip {a.Xip.Codi}:");
        Console.WriteLine($"> {a.Nom} ({a.Especie}) xip - {a.Xip.Codi}");
        Console.WriteLine($"> Mare: {a.Mare?.Nom ?? "sense mare"}");
        if (a.Cries.Count == 0)
        {
            Console.WriteLine("> Cries: cap");
        }
        else
        {
            Console.WriteLine("> Cries:");
            foreach (Animal c in a.Cries)
                Console.WriteLine($"  - {c.Nom} - xip {c.Xip.Codi}");
        }
    }

    public bool CanviarMare(string codiXip, string? codiXipMare)
    {
        Animal? animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);
        if (animal == null)
        {
            Console.WriteLine($"No existeix l'animal amb xip {codiXip}");
            return false;
        }

        Animal? novaMare = null;
        if (codiXipMare != null)
        {
            novaMare = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXipMare);
            if (novaMare == null)
            {
                Console.WriteLine($"No existeix l'animal amb xip {codiXipMare}");
                return false;
            }

            if (novaMare == animal)
            {
                Console.WriteLine("Un animal no pot ser la seva propia mare");
                return false;
            }

            if (!novaMare.EsFemella)
            {
                Console.WriteLine($"{novaMare.Nom} es mascle: no pot ser mare");
                return false;
            }
        }

        if (animal.Mare == novaMare)
        {
            Console.WriteLine($"La cria {animal.Nom} ja te aquesta mare");
            return false;
        }

        string? mareAnterior = animal.Mare?.Nom;
        animal.Mare = novaMare;

        _context.SaveChanges();
        if (novaMare != null)
        {
            Console.WriteLine($"La cria {animal.Nom} te una nova mare: {novaMare.Nom}");
        }
        else
        {
            Console.WriteLine($"La cria {animal.Nom} ja no te mare (abans: {mareAnterior})");
        }

        return true;
    }


    public void EstadistiquesPerEspecie()
    {
        var perEspecie = _context.Animal
            .Where(a => a.Especie != null)                             
            .GroupBy(a => a.Especie)                               
            .Select(g => new 
                { Especie = g.Key,
                    Animals = g.Count(),
                    Adoptats = g.Count(a=> a.EstaAdoptat),
                    Disponibles = g.Count(a=> !a.EstaAdoptat ),
                    PesMitja = g.Average(a => a.Pes),
                    
                })
            .OrderByDescending(x=>x.Animals)
            .ToList();

        foreach (var x in perEspecie)
            Console.WriteLine($"{x.Especie}: {x.Animals} Animals, {x.Adoptats} Adoptats, {x.Disponibles} Disponibles, Pes mitjà: {x.PesMitja} ");
        }
    
    
    public void ResumEspecies(double pesMinim)
    {
        var perEspecie = _context.Animal
            .Where(a => a.Especie != null)                            
            .GroupBy(a => a.Especie)                                
            .Where(g => g.Sum(a => a.Pes) > pesMinim)  
            .Select(g => new
            {
                Nom   = g.Key,
                Animals = g.Count(),
                Pes  = g.Sum(a => a.Pes),
            })
            .OrderByDescending(x => x.Pes)                       
            .ToList();                                               

        foreach (var x in perEspecie)
            Console.WriteLine($"{x.Nom} - animals: {x.Animals} - Pes total: {x.Pes} KG ");
    }
    
    
    public List<Animal> AnimalPendents(){
        List<Animal> animals = _context.Animal.Where(a=>!a.EstaAdoptat || a.Cries.Any(c=>!c.EstaAdoptat)).ToList();
        
        return animals;
    }
}