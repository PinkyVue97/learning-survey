
/* Visual Studio genera il namespace in base alla posizione del file */

namespace Http01StartingSetup.Api.Models
{
    public class Survey
    {
        /* All'interno di public class Survey vi sono 3 proprietà appartenenti all'insieme di dati Survey: UserName e Rating vengono forniti dal frontend, mentre l'ID, ovvero l'identificativo numerico che serve per distinguere un sondaggio (survey) dall'altro, verrà generato dal database */

        public int Id { get; set; }

        /* Dichiarare la stringa string senza "?" si sta dicendo al compilatore che queste proprietà non devono contenere il valore null. Il problema è che NON è stato assegnato loro un valore iniziale, generando di conseguenza l'avviso CS8618 */

        /* string.Empty rappresenta una stringa vuota (""), aggiungendoli alle due proprietà UserName e Rating di tipo stringa, li inizializza come stringa vuota anziché come valore null, eliminando l avviso CS8618 */

        public string UserName { get; set; } = string.Empty;

        public string Rating { get; set; } = string.Empty;

    }
}
