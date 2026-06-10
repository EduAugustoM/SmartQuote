using Microsoft.EntityFrameworkCore;
using Models.Entidades;

public static class SeedData
{
    public static void EnsurePopulated(IApplicationBuilder app)
    {
        using (var scope = app.ApplicationServices.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Database.Migrate();

            if (!context.Administradores.Any())
            {
                Console.WriteLine("Criando Administrador Padrão...");

                var admin = new Administrador
                {
                    nomeAdmin = "Administrador Master",
                    email = "admin@smartquote.com",
                    senha = PasswordHasher.HashPassword("123456") 
                };

                context.Administradores.Add(admin);
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Administrador já existe.");
            }
        }
    }
}