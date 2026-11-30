using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RefugiAnimalsMarcArias.Models;

[Index(nameof(DNI), IsUnique = true)] 
public class Adoptant
{
    
    [Required]
    public int AdoptantID{ get; set; }

    [Required]
    [MaxLength(9)]
    public string DNI { get; set; } = null!;
    
    [Required]
    [MaxLength(50)]
    public string Nom { get; set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string Cognoms { get; set; } = null!;

    [Required]
    public bool TeJardi{ get; set; }

    [Required]
    public DateTime DataRegistre{ get; set; }
    
    public virtual ICollection<Animal> Animals{ get; set; }


    public Adoptant()
    {
        DataRegistre = DateTime.Today;
        Animals = new HashSet<Animal>();
    }

    public override string ToString()
    {
        return $"ID: {AdoptantID}, DNI: {DNI}, Nom: {Nom}, Cognoms: {Cognoms} ,{(TeJardi ? "Amb Jardi" : "Sense Jardi")}, " +
               $"DataRegistre: {DataRegistre.ToString()}";
    }   
}