using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using RefugiAnimalsMarcArias.Models;

namespace RefugiAnimals.Models;

[Index(nameof(Nom), IsUnique = true)]   
public class Voluntari
{
    public int VoluntariID { get; set; }

    [Required]
    [MaxLength(50)]
    public string Nom { get; set; }

    public Torn Torn { get; set; }

    public int MinutsPasseig { get; set; }

    public virtual ICollection<Animal> Animals { get; set; }

    public Voluntari()
    {
        MinutsPasseig = 0;
        Animals = new HashSet<Animal>();
    }

    public override string ToString()
    {
        return $"ID: {VoluntariID}, Nom: {Nom}, Torn {Torn}, Minuts Passeig: {MinutsPasseig}, ";
    }
}