using RefugiAnimalsMarcArias.Data;
using RefugiAnimalsMarcArias.Models;

namespace RefugiAnimalsMarcArias.Service;

public class VisitaService
{
    private readonly RefugiContext _context;

    public VisitaService(RefugiContext context)
    {
        _context = context;
    }

    public void GenerarVisites(int quantes)
    {
        List<Animal> animals = _context.Animal.ToList();
        if (animals.Count == 0)
        {
            Console.WriteLine("No hi ha animals");
            return;
        }

        Random random = new Random();
        Motiu[] motius = Enum.GetValues<Motiu>();

        for (int i = 0; i < quantes; i++)
        {
            Animal animal = animals[random.Next(animals.Count)];
            DateTime data = DateTime.Today.AddDays(-random.Next(1, 366));       // dins dels últims 365 dies
            Motiu motiu = motius[random.Next(motius.Length)];
            int cost = random.Next(20, 201);                                    // entre 20 i 200 euros

            _context.Visita.Add(new Visita() { Data = data, Motiu = motiu, Cost = cost, Animal = animal });
            Console.WriteLine($"{animal.Nom} · {data:dd/MM/yyyy} · {motiu} · {cost} €");
        }

        _context.SaveChanges();
    }

    public void EstadistiquesPerMotiu()
    {
        var perMotiu = _context.Visita
            .GroupBy(a => a.Motiu)                               
            .Select(g => new 
            { Motiu = g.Key,
                Visites = g.Count(),
                Total = g.Sum(a=> a.Cost),
                Mitja = Math.Round(g.Average(a=> a.Cost ),2),
            })
            .OrderByDescending(x=>x.Total)
            .ToList();

        int n = 1;
        foreach (var x in perMotiu)
        {
            Console.WriteLine($"{n}. {x.Motiu} - Numero Visites: ({x.Visites}) - Cost Total: {x.Total} - Cost mitjà: {x.Mitja}");
            n++;
        }
    }
    
    public void EstadistiquesPerMes()
    {
        var perMotiu = _context.Visita
            .GroupBy(v => new {v.Data.Year, v.Data.Month})                               
            .Select(g => new 
            { Data = g.Key,
                Visites = g.Count(),
                Total = g.Sum(a=> a.Cost),
                Mitja = Math.Round(g.Average(a=> a.Cost ),2),
            })
            .OrderByDescending(x=>x.Total)
            .ToList();

        foreach (var x in perMotiu)
        {
            Console.WriteLine($"{x.Data} - Numero Visites: ({x.Visites}) - Cost Total: {x.Total} - Cost mitjà: {x.Mitja}");
        }
    }
}