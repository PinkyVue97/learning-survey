<template>
  <section>
    <base-card>

      <!-- Le classi presenti all'interno di <h2> sono le seguenti:
          - text-2xl: imposta la dimensione del testo a 24px;
          - font-bold: imposta il testo in grassetto;
          - tracking-tight: riduce leggermente lo spazio tra le lettere;
          - text-slate-900: applica un colore grigio-blu molto scuro;
          - sm:text-3xl: da 640px di larghezza dello schermo, aumenta il testo a 30px. 
      -->

      <h2 class="text-2xl font-bold tracking-tight text-slate-900 sm:text-3xl">
        Submitted Experiences
      </h2>

      <!-- Le classi presenti all'interno del contenitore del pulsante, ovvero l'elemento <div>, sono le seguenti:
          - mt-5: imposta un margine superiore di 20px;
          - flex: attiva il layout Flexbox;
          - flex-wrap: consente agli elementi di andare a capo quando manca spazio;
          - justify-start: allinea gli elementi all'inizio dell'asse principale, a sinistra nel layout orizzontale.
          
        La direttiva Vue @click="loadExperiences" rimane invariata: richiama il metodo che effettua la richiesta GET al backend.
      -->

      <div class="mt-5 flex flex-wrap justify-start">
        <!-- All'interno della direttiva v-on assieme al suo argomento che crea un evento di click, :click, quindi all'interno di v-on:click (o abbrevviato in @click) del pulsante "Load Submitted Experiences" viene puntato nel metodo loadExperiences() che, cliccandoci, recupera i dati ricevuti dal backend -->
        <base-button @click="loadExperiences">Load Submitted Experiences</base-button>
      </div>

      <!-- All'interno del componente UserExperiences.vue è presente, nell'elemento degli elenchi non ordinati <ul>, l'elemento personalizzato <survey-result> appartenente al componente del sondaggio di apprendimento, SurveyResult.vue. Il suo scopo è quello di visualizzare i singoli elementi dell'elenco -->

      <!-- <p v-if="isLoading">Loading...</p> indica il messaggio, ovvero "Loadiing..." (Caricamento...), che comparirà nella pagina mentre Vue caricherà i dati. È un'indicazione visiva per l'utente che i dati sono in fase di caricamento.  -->

      <!-- La direttiva v-if="isLoading" all'interno dell'elemento <p> si comporta in modo opposto rispetto alla direttiva v-if="!isLoading" all'interno dell'elemento <ul> per via dell'operatore NOT (!); ovvero quando isLoading risulta true, verrà mostrato il messaggio "Loading..." e, diventando false per <ul>, verrà nascosto l'elenco dati(Caricamento dati in corso); mentre viceversa, quando isLoading risulta false, verrà nascosto il messaggio "Loading..." e, diventando true per <ul>, verrà mostrato l'elenco dati (Caricamento dati completato) -->

      <!-- Le classi presenti all'interno del messaggio di caricamento, ovvero l'elemento <p>, sono le seguenti:
          - mt-5: margine superiore di 20px;
          - rounded-lg: applica angoli arrotondati;
          - bg-mint: applica lo sfondo verde chiaro personalizzato;
          - px-4: padding orizzontale di 16px;
          - py-3: padding verticale di 12px;
          - text-sm: dimensione del testo di 14px;
          - text-forest-dark: applica il colore verde scuro personalizzato al testo.
      -->

      <!-- role sono attributi HTML, utilizzati per migliorare l'accessibilità dell'interfaccia, in particolare per le tecnologie assistive come gli screen reader.-->

      <!-- role="status" comunica alle tecnologie assistive che il contenuto è uno stato informativo, per esempio che è in corso il caricamento dei dati. -->

      <p 
        v-if="isLoading"
        class="mt-5 rounded-lg bg-mint px-4 py-3 text-sm text-forest-dark"
        role="status"
      >
        Loading...
      </p>


      <!-- Le classi presenti all'interno del messaggio di errore, ovvero l'elemento <p>, sono le seguenti:
          - mt-5: margine superiore di 20px;
          - rounded-lg: angoli arrotondati;
          - border: aggiunge un bordo di 1px;
          - border-red-200: colora il bordo di rosso chiaro;
          - bg-red-50: colora il bordo di rosso chiaro;
          - px-4: padding orizzontale di 16px;
          - py-3: padding verticale di 12px;
          - text-sm: dimensione del testo di 14px;
          - text-red-700: colora il testo di rosso più intenso. 
      -->

      <!-- role="alert" omunica che il contenuto è un messaggio importante, come una segnalazione di errore, che deve essere annunciato tempestivamente dagli screen reader. -->


      <p 
        v-else-if="error"
        class="mt-5 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
        role="alert"
      >
        {{ error }}
      </p>


      <!-- Nell'istruzione seguente dice che se non sta caricando (v-else-if) e results non esiste oppure results è un array vuoto, mostra il seguente messaggio di errore: "No saved experiences found. Start adding some survey results first." (Nessuna esperienza salvata. Inizia ad aggiungere i risultati di un sondaggio.) -->


      <!-- Le classi all'interno del messaggio di quando non ci sono i risultati, ovvero l'elemento <p>, sono le seguenti:
        - mt-5: margine superiore di 20px;
        - rounded-lg: applica angoli arrotondati;
        - border: aggiunge un bordo di 1px;
        - border-dashed: trasforma il bordo in una linea tratteggiata;
        - border-mint-border: applica il colore verde chiaro personalizzato al bordo;
        - bg-cream: applica lo sfondo color crema personalizzato;
        - px-4: padding orizzontale di 16px;
        - py-6: padding verticale di 24px;
        - text-sm: dimensione del testo di 14px;
        - leading-6: altezza della riga di 24px;
        - text-slate-600: colora il testo con una tonalità grigio-blu. 
      -->

      <p 
        v-else-if="!results || results.length === 0"
        class="mt-5 rounded-lg border border-dashed border-mint-border bg-cream px-4 py-6 text-sm leading-6 text-slate-600"
      >
        No saved experiences found. Start adding some survey results first.
      </p>

      <!-- All'interno dell'elemento dell'elenco non ordinato <ul>, viene inserita la direttiva Vue v-if con l'istruzione: v-if="!isLoading", che dice a Vue di mostrare l'elenco delle valutazioni solo quando non sta più caricando i dati. -->

      <!-- In altre parole, quando parte il metodo loadExperiences() isLoading diventa true e indica che sta caricando i dati, contemporaneamente con il valore booleano di isLoading invertito dall operatore NOT (!) all'interno dell'elenco <ul> (!isLoading), isLoading sarà per <ul> false come valore, indicando che <ul> non viene mostrato; Poi quando Vue finisce di caricare i dati facendo ritornare isLoading a false, contemporaneamente all'interno dell'elenco <ul>, per via del valore booleano invertito dall'operatore NOT, isLoading sarà per <ul> true come valore, indicando che <ul> può essere mostrato  -->

      <!-- Essendo v-if="!isLoading" il valore opposto di v-if="isLoading", basta sostituirlo con la direttiva Vue v-else all'interno di <ul>, che ha la sua stessa logica, ovvero se v-if risulta false verrà mostrato l'elenco di dati <ul> -->

      <!-- Le classi presenti all'interno dell'elenco delle esperienze, ovvero <ul>, sono le seguenti:
        - mt-5: imposta un margine superiore di 20px;
        - space-y-3: inserisce uno spazio verticale di 12px tra gli elementi figli diretti dell'elenco. 
      -->
        
      <ul v-else class="mt-5 space-y-3">
        <survey-result
          v-for="result in results"
          :key="result.id"
          :name="result.userName"
          :rating="result.rating"
        ></survey-result>
      </ul>
    </base-card>
  </section>
</template>

<script>
import SurveyResult from './SurveyResult.vue';

/* props: ['results'] viene rimosso da export default perché results diventerà
   un dato locale del componente UserExperiences.vue all'interno della sua
   proprietà dati data(), sempre con il nome di results, ma sotto forma di
   un array inizialmente vuoto */

export default {

  components: {
    SurveyResult,
  },

  data() {
    return {

      results: [],

      /* La proprietà dati "isLoading" (in caricamento) indica se è in corso
         una richiesta al backend. Il suo valore booleano predefinito è "false",
         ovvero inizialmente non è in corso nessuna richiesta. */

      isLoading: false,

      /* La proprietà dati "error" indica la presenza o meno di un errore
         durante il recupero dei dati dal backend. In questo caso il valore
         predefinito è "null", ovvero inizialmente non è presente nessun errore. */

      error: null

    }
  },

  /* Il metodo loadExperiences() serve per recuperare dal backend i sondaggi
     che sono già archiviati nel database. Il metodo viene richiamato dal
     pulsante "Load Submitted Experiences". */

  /* Con il mio backend ASP.NET Core in C#, all'interno del metodo
     loadExperiences() viene effettuata una richiesta GET al mio endpoint,
     con lo scopo di recuperare i dati archiviati nel database.
     Nota: NON è necessario inserire "method: 'GET'" all'interno di fetch(),
     in quanto GET è il metodo utilizzato da fetch() per impostazione
     predefinita. */

  /* Inoltre non serve nemmeno inserire gli headers e il body perché si sta
     semplicemente chiedendo al backend di restituire dei dati e quindi
     questa richiesta GET non deve inviare un body. */

  /* "response" è il parametro della funzione freccia e rappresenta
     l'oggetto Response contenente la risposta HTTP ricevuta dal backend. */

  methods: {

    loadExperiences() {

      console.log('loadExperiences è stato eseguito');

      /* L'istruzione "this.isLoading = true;" all'interno del metodo
         loadExperiences() modifica il valore booleano di "isLoading",
         passando da false a true nel momento in cui Vue avvia la richiesta
         per caricare i dati dal backend. */

      this.isLoading = true;

      /* L'istruzione "this.error = null;" all'interno del metodo
         loadExperiences() serve a resettare il valore della proprietà
         "error". Se una richiesta precedente aveva prodotto un errore,
         quando si effettua un nuovo tentativo non si vuole continuare
         a mostrare il vecchio messaggio di errore. */

      this.error = null;

      fetch('https://localhost:7175/api/Survey')

        /* ATTENZIONE: response contiene l'oggetto risposta HTTP,
           NON direttamente l'array contenente i dati dei sondaggi. */

        .then(response => {

          /* response.json() legge il contenuto del body della risposta HTTP,
             che contiene i dati in formato JSON, e lo converte in un dato
             JavaScript che il frontend Vue può utilizzare. */

          /* L'istruzione condizionale "if (!response.ok)" controlla se la
            risposta HTTP ricevuta dal backend indica un errore.

            Se il backend esegue "return Ok(surveys)", ASP.NET Core restituisce
            una risposta HTTP 200 OK e "response.ok" vale true.

            Di conseguenza "!response.ok" vale false e il blocco if non viene
           eseguito.

            Se invece la risposta HTTP ha uno status che indica un errore,
            "response.ok" vale false e "!response.ok" diventa true.
            In questo caso viene eseguito "throw new Error(...)" e l'errore
            viene passato al metodo catch(). */

          if (!response.ok) {

            throw new Error('Error retrieving data'); /* "Impossibile recuperare i dati dal database" */

          }

          /* Se la risposta HTTP ricevuta dal backend è valida, verrà eseguita la seguente istruzione "return response.json();": prende il contenuto JSON della risposta e lo trasforma in un dato JavaScript; infine quel risultato viene passato  a .then(data => { */

          return response.json();

        })

        /* In data contiene i dati veri e propri dei sondaggi */

        .then(data => {

          /* Essendo che response.json() ha convertito il body della risposta
             in un dato JavaScript, il risultato viene passato al successivo
             ".then(data => {})", dove "data" rappresenta i dati ricevuti
             dal backend. */

          /* "this.results = data;" assegna i dati ricevuti dal backend
             alla proprietà "results" del componente Vue, sostituendo
             l'array inizialmente vuoto con i dati restituiti dal backend. */

          this.results = data;

          /* "this.isLoading = false;" indica che la richiesta al backend
             è terminata. Non significa necessariamente che esistano dei
             dati: la richiesta può essere terminata sia con una risposta
             contenente dati sia con una risposta corretta ma senza risultati. */

          this.isLoading = false;

        })

        /* Il metodo "catch()" viene eseguito quando si verifica un errore
           nella catena di Promise. In questo caso può gestire, per esempio,
           l'errore generato da "throw new Error(...)" oppure un errore di
           rete che impedisce a fetch() di ricevere una risposta dal backend. */

        .catch(error => {

          console.log(error);

          /* "this.error = 'Unable to retrieve data. Please try again later.';" (Si è verificato un errore nel caricamento dei dati. Riprova più tardi.)
             memorizza nella proprietà "error" il messaggio che verrà mostrato
             nell'interfaccia all'utente. */

          this.error = 'Unable to retrieve data. Please try again later.'; /* Impossibile caricare i dati. Riprova tra poco. */

          /* "this.isLoading = false;" dice a Vue che la richiesta è terminata,
             anche se è terminata con un errore. In questo modo l'interfaccia
             non rimane nello stato "Loading..." */

          this.isLoading = false;

        });

    },

  },

  /* mounted() è una funzione del ciclo di vita del componente (lifecycle hook),
    che viene eseguita quando Vue ha montato il componente nella pagina.

    Nel caso specifico, una volta che il componente UserExperiences.vue
    è stato montato da Vue, viene eseguita la funzione mounted() al suo interno,
    ovvero "this.loadExperiences();", facendo partire automaticamente
    la richiesta HTTP al backend. */

  /* Senza la funzione mounted(), il caricamento dei dati avverrebbe SOLO
    quando l'utente clicca sul pulsante.

    Con la funzione mounted(), invece, viene effettuato automaticamente
    un primo caricamento dei dati quando il componente viene montato.
    Successivamente, l'utente può richiamare nuovamente loadExperiences()
    tramite il pulsante "Load Submitted Experiences". */

  /* mounted() {

    this.loadExperiences();

  } */

};
</script>

<style scoped>


</style>