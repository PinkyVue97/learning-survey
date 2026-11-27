using Http01StartingSetup.Api.Data;
using Http01StartingSetup.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Http01StartingSetup.Api.Controllers
{

    /* [ApiController] dice ad ASP.NET Core che questa classe c# (SurveyController.cs) è un Controller che gestisce API */

    [ApiController]

    /* [Route("api/[controller]")] stabilisce l'indirizzo base del Controller, ed essendo [controller] sostituito da Survey, l'indirizzo base /api/Survey (ad es. l'indirizzo URL sarà: https://localhost:7175/api/Survey  */

    [Route("api/[controller]")]

    /* public class SurveyController : ControllerBase crea la classe Controller. ControllerBase è una classe ASP.NET Core che fornisce le funzionalità necessarie per creare API */
    public class SurveyController : ControllerBase
    {
        /* private readonly AppDbContext _context; crea un riferimento alla classe c# AppDbContext.cs; Quindi il Controller avrà accesso al database attraverso la classe di Entity Framework Core DbContext */

        private readonly AppDbContext _context;


        /* public SurveyController(AppDbContext context)
        {
            _context = context;
        } 
          si chiama "Dependency Injetion", NON serve creare manualmente new AppDbContext(...)  perché, avendo già registrato la classe c# AppDbContext.cs all'interno della classe Program.cs, ASP.NET Core sa già come creare AppDbContext */

        public SurveyController(AppDbContext context)
        { 
            _context = context;
        }


        /**/

        [HttpPost]
        public async Task<IActionResult> AddSurvey(Survey survey)
        {
            _context.Surveys.Add(survey);

            await _context.SaveChangesAsync();

            return Ok(survey);
       
        }


        /* È importante inserire all'inizio "using Microsoft.EntityFrameworkCore;", in quanto ToListAsync() appartiene a Entity Framework Core */

        /* Il codice seguente indica il metodo utilizzato per salvare un nuovo sondaggio nel database. [HttpGet] indica che questo metodo risponde alle richieste HTTP GET */

        [HttpGet]
        public async Task<IActionResult> GetSurveys()

        /* L'istruzione var surveys = await _context.Surveys.ToListAsync(); dice al backend, tramite metodo HTTP GET, di andare nella raccolta/insieme di dati Surveys presente nel database e di recuperare tutti i sondaggi */

        {
            var surveys = await _context.Surveys.ToListAsync();

            /* L'istruzione return Ok(surveys); dice al backend di restituire questi sondaggi al frontend con una risposta HTTP 200 OK */

            return Ok(surveys);
        }

    }


}
