using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RefugiAnimalsMarcArias.Models;

[Index(nameof(DNI), IsUnique = true)] 
public class Adoptant
{
    
    [Required]
    public int AdoptantID{ get; set; }

    [Required]
    [StringLength(9)]
    public string DNI{ get; set; }
    
    [Required]
    [StringLength(50)]
    public string Nom{ get; set; }
    
    [Required]
    [StringLength(100)]
    public string Cognoms{ get; set; }

    [Required]
    public bool TeJardi{ get; set; }

    [Required]
    public DateTime DataRegister{ get; set; }
    
    public virtual ICollection<Animal> Animals{ get; set; }


    public Adoptant()
    {
        DataRegister = DateTime.Now;
        Animals = new HashSet<Animal>();
    }

    public override string ToString()
    {
        return $"ID: {AdoptantID}, DNI: {DNI}, Nom: {Nom}, Cognoms: {Cognoms} ,{(TeJardi ? "Amb Jardi" : "Sense Jardi")}, " +
               $"DataRegister: {DataRegister.ToString()}, Animals: {string.Join(",", Animals)}";
    }   
}