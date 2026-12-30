using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace Models;
public class Producto
{
    public int Id {get; set;}
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres.")]
    public string? Nombre {get; set;}
    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(typeof(decimal), "0", "999999999", ErrorMessage = "El precio es invalido.")]
    public decimal? Precio {get; set;}
    [Required(ErrorMessage = "El stock es obligatorio.")]
    [Range(0, int.MaxValue, ErrorMessage= "El stock debe ser un valor positivo.")]
    public int? Stock {get; set;}

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(100, ErrorMessage = "La categoría no puede tener más de 100 caracteres.")]
    public string? Categoria {get; set;}

    [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
    public DateTime? FechaIngreso {get; set;}   

    [Timestamp]
    public byte[] RowVersion {get; set;} = null!;

}

public class InventarioContext : DbContext
{
    public InventarioContext()
    {
    }

    public InventarioContext(DbContextOptions<InventarioContext> options)
        : base(options)
    {
    }

    public DbSet<Producto> Productos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Producto>()
            .Property(p => p.Precio)
            .HasPrecision(18, 2);
    }
}


