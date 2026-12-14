using LicoreriaLaU.Models;
using Microsoft.EntityFrameworkCore;

namespace LicoreriaLaU.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!await context.Categorias.AnyAsync())
        {
            var cervezas = new Categoria { Nombre = "Cervezas" };
            var singanis = new Categoria { Nombre = "Singanis y Destilados" };
            var gaseosas = new Categoria { Nombre = "Bebidas y Acompañantes" };

            context.Categorias.AddRange(cervezas, singanis, gaseosas);
            await context.SaveChangesAsync();

            context.Productos.AddRange(
                new Producto { Nombre = "Cerveza Paceña Pilsener 355ml", Precio = 10.00m, Stock = 30, CategoriaId = cervezas.Id },
                new Producto { Nombre = "Cerveza Huari Negra 620ml", Precio = 16.00m, Stock = 4, CategoriaId = cervezas.Id },
                new Producto { Nombre = "Singani Casa Real Etiqueta Negra", Precio = 105.00m, Stock = 12, CategoriaId = singanis.Id },
                new Producto { Nombre = "Ron Abuelo 7 Años", Precio = 140.00m, Stock = 3, CategoriaId = singanis.Id },
                new Producto { Nombre = "Coca-Cola Retornable 2L", Precio = 14.00m, Stock = 20, CategoriaId = gaseosas.Id }
            );

            await context.SaveChangesAsync();
        }
    }
}