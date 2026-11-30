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
}