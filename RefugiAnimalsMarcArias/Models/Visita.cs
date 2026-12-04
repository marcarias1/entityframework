using System.ComponentModel.DataAnnotations;

namespace RefugiAnimalsMarcArias.Models;

public class Visita
{
    
    [Required]
    public int VisitaID { get; set; }

    [Required]
    public DateTime Data { get; set; }

    
    [Required]
    public Motiu Motiu { get; set; }
    
    [Required]
    public int Cost { get; set; }
    
    public virtual Animal Animal { get; set; }
    
    public Visita()
    {
    }
}