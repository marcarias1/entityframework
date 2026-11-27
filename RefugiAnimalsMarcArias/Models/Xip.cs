using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RefugiAnimalsMarcArias.Models;


[Index(nameof(Codi), IsUnique = true)] 
public class Xip
{
    
    [Required]
    public int XipID { get; set; }
    
    [Required]
    public DateTime DataImplantacio { get; set; }
    
    [Required]
    public string Codi { get; set; }
    
    public virtual Animal? Animal { get; set; }


    public Xip()
    {
        DataImplantacio = DateTime.Now;
    }

    public override string ToString()
    {
        return $"ID: {XipID}, DataImplantacio: {DataImplantacio.ToString()}, Codi: {Codi}, Animal: {Animal}";
    }
}