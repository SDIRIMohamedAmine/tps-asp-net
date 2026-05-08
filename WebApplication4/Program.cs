using Microsoft.EntityFrameworkCore;
using RestoManager_X.Models.RestosModel;

var builder = WebApplication.CreateBuilder(args); // <--- La déclaration doit être TOUT EN HAUT

// 1. Ajouter les services au conteneur
builder.Services.AddControllersWithViews();

// 2. Configurer le DbContext (C'est ici qu'on utilise 'builder')
builder.Services.AddDbContext<RestosDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RestosConnection")));

var app = builder.Build();

// 3. Configurer le pipeline des requêtes HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Définition de la route par défaut (on pourra la changer en Partie E)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Proprietaires}/{action=Index}/{id?}"); // 'Home' devient 'Proprietaires'

app.Run();