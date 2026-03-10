using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using ZapasPracticasJST.Models;

namespace ZapasPracticasJST.Data
{
    public class ZapatillasContext: DbContext
    {
        public ZapatillasContext(DbContextOptions<ZapatillasContext> options) : base(options) { }

        public DbSet<Zapatilla> Zapatillas { get; set; }
        public DbSet<ImagenZapatilla> Imagenes { get; set; }
    }
}
