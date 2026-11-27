
/* var builder = WebApplication.CreateBuilder(args); crea l'applicazione ASP.NET Core */

using Http01StartingSetup.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

/* Il codice seguente builder.Services.AddCors(options =>
{
    options.AddPolicy("VuePolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:8080")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});  definisce una regola CORS, ovvero dice ad ASP.NET Core di creare una politica CORS chiamata "VuePolicy" */

/* .WithOrigins("http://localhost:8080") consente le richieste HTTP provenienti dall'URL in cui viene eseguita l'applicativo frontend di Vue http://localhost:8080 (NON si autorizza di ricevere richieste da qualsiasi URL, ma solo da Vue e da questo specifico URL */

/* .AllowAnyHeader() ordina a ASP.NET Core di accettare gli header della richiesta proveniente dall'origine autorizzata */

/* .AllowAnyMethod() permette tutti i metodi HTTP, per il progetto in questione permette i metodi GET e POST */

/* In poche parole, builder.Services.AddCors(...) definisce la policy, mentre app.UseCors("VuePolicy"); indica l'applicazione della policy all app Vue */

builder.Services.AddCors(options =>
{
    options.AddPolicy("VuePolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:8080")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

/* builder.Services.AddDbContext<AppDbContext>(options => fa conoscere DbContext all'applicazione */

builder.Services.AddDbContext<AppDbContext>(options =>

    /* options.UseMySql() dirà a Entity Framework Core che questo DbContext userà MySQL/MariaDB */

    /* Attenzione: il metodo si chiama "UseMySql" perché Pomelo è un provider MySQL/MariaDB, NON perché si debba usare un db diverso */


    /* UseNpgsql() indica a Entity Framework Core che il database utilizzato è PostgreSQL */

    options.UseNpgsql(

        /* builder.Configuration.GetConnectionString("DefaultConnection") indica all'applicazione di recuperare la connection string che si chiama DefaultConnection all'interno del file appsettings.json */

        builder.Configuration.GetConnectionString("DefaultConnection")

        /* ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("DefaultConnection")
        ) 
        dice al provider Pomelo di rilevare automaticamente la versione MariaDB a cui si deve connettere l'applicazione */

        /* Importante! Program.cs NON contiene il database, bensì configura l'applicazione affinché sappia usare il DbContext e quale database usare */

        
    )
);

// Add services to the container.

/* builder.Services.AddControllers(); dice ad ASP.NET Core: "Questa applicazione utilizzerà i controller." È grazie a questa riga che si potrà avere file come SurveyController.cs */

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

/* builder.Services.AddEndpointsApiExplorer(); permette a Swagger di trovare automaticamente le API. */

builder.Services.AddEndpointsApiExplorer();


/* builder.Services.AddSwaggerGen(); genera la documentazione Swagger, ovvero https://localhost:7175/swagger */

builder.Services.AddSwaggerGen();


/* var app = builder.Build(); costruisce l'applicazione */

var app = builder.Build();

// Configure the HTTP request pipeline.

/* L'istruzione condizionale: 
 * if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}  ,
se si è in modalità sviluppo, abilita Swagger
*/

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


/* app.UseHttpsRedirection(); reindirizza automaticamente da HTTP a HTTPS */

app.UseHttpsRedirection();

/* In poche parole, builder.Services.AddCors(...) definisce la policy, mentre app.UseCors("VuePolicy"); indica l'applicazione della policy all app Vue */

app.UseCors("VuePolicy");

/* app.UseAuthorization(); gestisce l'autorizzazione quando si ha l'autenticazione (per ora non avendola non fa nulla) */

app.UseAuthorization();



/* app.MapControllers(); dice: "Cerca tutti i controller presenti nella cartella Controllers e rendili raggiungibili tramite URL." 
 * È grazie a questa riga che, ad esempio, WeatherForecastController è raggiungibile */

app.MapControllers();



/* app.Run(); avvia il server */

app.Run();
