var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMvc(); //Primero agg esto

var app = builder.Build();

app.MapDefaultControllerRoute(); //mapeo por defecto     DINAMICO
app.UseStaticFiles(); // archivos estaticos obligatorios  ESTATICO

app.Run();
