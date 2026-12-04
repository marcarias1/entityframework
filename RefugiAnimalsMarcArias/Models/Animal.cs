using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using RefugiAnimals.Models;

namespace RefugiAnimalsMarcArias.Models;

public class Animal
{
    [Required]
    public int AnimalID { get; set; }

    [Required]
    [MaxLength(50)]
    public string Nom { get; set; } = null!;

    [Required]
    public Especie Especie { get; set; }

    [Required]
    public bool EsFemella { get; set; }

    [Required]
    public DateTime DataNaixement { get; set; }

    [Required]
    public DateTime DataEntrada { get; set; }

    [Range(0.1, 100)]
    public double Pes { get; set; }

    public bool EstaAdoptat { get; set; }

    public DateTime? DataAdopcio { get; set; }

    [Precision(8, 2)]
    public decimal QuotaAdopcio { get; set; }

    [Required]
    public virtual Xip Xip { get; set; } = null!;
    
    public virtual Adoptant? Adoptant { get; set; }
    
    public virtual Animal? Mare { get; set; }
    
    public virtual ICollection<Animal>  Cries { get; set; }
    
    public virtual ICollection<Voluntari> Voluntaris { get; set; }

    public virtual ICollection<Visita> Visites { get; set; }

    
    

    public Animal()
    {
        DataEntrada = DateTime.Today;
        EstaAdoptat = false;
        QuotaAdopcio = 0;
        Cries = new HashSet<Animal>();
        Voluntaris = new HashSet<Voluntari>();
        Visites = new HashSet<Visita>();
    }

    public override string ToString()
    {
        return $"ID: {AnimalID}, nom: {Nom}, espècie: {Especie}, sexe: {(EsFemella ? "Femella" : "Mascle")}, " +
               $"naixement: {DataNaixement.ToString()}, entrada: {DataEntrada.ToString()}, pes: {Pes} kg, " +
               $"adoptat: {(EstaAdoptat ? "Sí" : "No")}, data d'adopció: {DataAdopcio?.ToString() ?? "—"}, quota: {QuotaAdopcio}";
    }
}