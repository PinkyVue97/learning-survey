<template>
  <section>

    <!-- C'è un problema di base sul progetto: quando vengono invaiti i dati vengono caricati e visualizzati nella sezione in basso "Submitted Experiences", quando si ricarica/refresha la pagina, vengono persi tutti i dati. Questo avviene perché i dati vengono salvati nel computer dell'utente, a livello locale, ma quei dati vengono persi ogni volta che il sito web viene ricaricato/refreshato. -->

    <!-- Ovviamnete ci sono progetti/applicazioni in cui i dati devono essere salvati e archiviati sul server appartenente al programmatore, come avviene per un sito di e-commerce, tipo Amazon, in cui i prodotti elencati sul sito vengono archiviati sul server del sito stesso; In altre parole, le applicazioni devono connettersi ai server e recuperare i dati da lì, o inviare dati ai server -->

    <!-- Nel caso del progetto in questione dedicato ai sondaggi, non dovrebbe essere limitato a visualizzare i risultati del sondaggio all'interno della sezione "Submitted Experiences", ma dovrebbero anche essere inviati al proprio server per essere salvati. -->
    <base-card>

    <!-- Le classi all'interno di <h2> sono le seguenti:
        - text-2xl: imposta una dimensione del testo abbastanza grande;
        - font-bold: imposta il testo in grassetto;
        - tracking-tight: riduce leggermente la spaziatura tra le lettere;
        - text-slate-900: imposta un grigio molto scuro per il testo;
        - sm:text-3xl: da 640 px di larghezza dello schermo in su, aumenta la dimensione del testo a 3xl.
        
        Il titolo, quindi, è grande e marcato, con una dimensione che aumenta sugli schermi più larghi
    -->

      <h2 class="text-2xl font-bold tracking-tight text-slate-900 sm:text-3xl">
        How was you learning experience?
      </h2>

      <!-- All'interno del componente LearningSurvey.vue, ovvero il componente del sondaggio di apprendimento, contiene l'elemento input di testo, il campo del nome, che viene associato alla proprietà dati "enteredName" (inserisci il nome) tramite la direttiva vue v-model; -->

      <!-- Inoltre ci sono i 3 elementi di input che determinano i pulsanti di opzioni (radio button) delle 3 valutazioni e ciascun pulsante di opzioni viene associato, tramite la direttiva Vue v-model, alla stessa prorpietà dati "chosenRating" (selezionare la valutazione) -->

      <!-- È importante inserire dopo la direttiva Vue di ascolto evento di invio di dati (ad es. quando un utente preme il pulsante "Invio" di un form), ovvero @submit (abbreviazione di v-on:submit), il modificatore di eventi .prevent, che serve per evitare che il browser invii la richiesta HTTP predefinita all'indirizzo URL del progetto stesso (ricaricando la pagina), quando la dovrà inviare al backend  -->

      <!-- Per le classi all'interno di <form>:
          - mt-6: aggiunge un margine superiore di 24 px;
          - space-y-5: inserisce uno spazio verticale di 20 px tra gli elementi figli diretti del form. 
      -->

      <!-- form @submit.prevent è una sintassi Vue e serve a intercettare l'invio del form e a chiamare il metodo submitSurvey, impedendo il ricaricamento predefinito della pagina. -->
      
      <form @submit.prevent="submitSurvey" class="mt-6 space-y-5">

        <!-- Per la classe all'interno di <div>, space-y-2 aggiunge 8 px di spazio verticale tra gli elementi figli diretti, in questo caso l'etichetta e il campo di input -->

        <div class="space-y-2">

          <!-- Per le classi all'interno di <label>: 
              - block: fa occupare all'etichetta una riga propria, come un elemento di tipo blocco;
              - text-sm: imposta il testo piccolo;
              - font-semibold: imposta uno spessore semibold, più marcato del normale;
              - text-slate-700: imposta il testo su un grigio scuro. 
          -->

          <!-- for="name" è un attributo HTML che collega l'etichetta all'input con id="name". Cliccando sull'etichetta, l'utente può portare il focus sul campo associato. -->

          <label 
            for="name"
            class="block text-sm font-semibold text-slate-700"
            >
            Your Name
          </label>

          <!-- Le classi all'interno di <input> sono le seguenti:

            1) Dimensione e forma
              - block: visualizza l'input come elemento di blocco;
              - w-full: imposta la larghezza al 100% dello spazio disponibile;
              - rounded-lg: arrotonda gli angoli;
              - border: aggiunge un bordo sottile;
              - border-slate-300: imposta il bordo su un grigio chiaro;
              - bg-white: imposta lo sfondo bianco;
              - px-4: padding orizzontale di 16 px;
              - py-3: padding verticale di 12 px.

            2) Testo e transizioni
              - text-slate-900: colore del testo digitato: grigio molto scuro;
              - outline-none: rimuove il contorno predefinito del browser;
              - transition: permette transizioni graduali per le proprietà interessate;
              - placeholder:text-slate-400: imposta il colore grigio chiaro del testo segnaposto, cioè "Enter your name";

            3) Quando l'input riceve il focus
              - focus:border-forest: cambia il colore del bordo in verde;
              - focus:ring-2: aggiunge un anello visivo di spessore 2 unità Tailwind;
              - focus:ring-mint: imposta il colore dell'anello sul verde chiaro mint;
              - sm:max-w-md:d a 640 px di larghezza dello schermo in su, limita la larghezza massima dell'input a 28rem, normalmente 448 px.
          -->

          <input 
            type="text" 
            id="name" 
            name="name" 
            v-model.trim="enteredName" 
            placeholder="Enter your name"
            class="block w-full rounded-lg border border-slate-300 bg-white px-4 py-3 text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-forest focus:ring-2 focus:ring-mint sm:max-w-md"
            />
        </div>

        <!-- L'elemento HTML <fieldset> che raggruppa i campi correlati -->

        <!-- Per la classe all'interno di <fieldset>, space-y-3 crea uno spazio verticale di 12 px tra i figli diretti -->

        <fieldset class="space-y-3">

          <!-- Per le classi all'interno di <legend> sono le seguenti:
              - mb-3: aggiunge un margine inferiore di 12 px;
              - text-base: imposta la dimensione standard del testo;
              - font-semibold: rende il testo semibold;
              - text-slate-800: imposta un grigio scuro.
          -->

          <!-- <legend> identifica il titolo del gruppo/dell'insieme dei campi correlati -->

          <legend class="mb-3 text-base font-semibold text-slate-800">My learning experience was ...</legend>

          <!-- Per le classi all'interno di <div> sono le seguenti:
              - flex: utilizza Flexbox per disporre gli elementi interni in una riga;
              - items-center: allinea verticalmente al centro gli elementi interni;
              - gap-3: inserisce 12 px di spazio tra gli elementi interni;
              - rounded-lg: arrotonda gli angoli del contenitore;
              - border: aggiunge un bordo;
              - px-4: padding orizzontale di 16 px;
              - py-3: padding verticale di 12 px;
              - transition: rende graduali i cambiamenti delle proprietà interessate;
              - hover:border-forest: quando il puntatore passa sopra l'opzione, il bordo diventa verde.
          -->

          <!-- All' interno di :class="chosenRating === 'poor'... è presente un'associazione dinamica di classi Tailwind tramite Vue e tramite l'operatore ternario: se chosenRating === 'poor' è vero, il bordo diventa verde (border-forest) e lo sfondo verde chiaro (bg-mint); Altrimenti, il bordo è grigio chiaro (border-slate-200) e lo sfondo è bianco (bg-white).
          -->

          <div :class="chosenRating === 'poor'
              ? 'border-forest bg-mint'
              : 'border-slate-200 bg-white'"
            class="flex items-center gap-3 rounded-lg border px-4 py-3 transition hover:border-forest">

            <!-- Per le classi all'interno di <input> del radio button sono le seguenti:
                - h-4: altezza di 16 px;
                - w-4: larghezza di 16 px;
                - accent-forest: imposta sul radio button il colore di accento verde. 
            -->

            <input 
              type="radio" 
              id="rating-poor" 
              value="poor" 
              name="rating" 
              v-model="chosenRating"
              class="h-4 w-4 accent-forest" 
            />

            <!-- Per le classi all'interno del testo associato al radio button, <label>, sono le seguenti:
              - flex-1: permette al testo di occupare lo spazio disponibile nella riga Flexbox;
              - cursor-pointer: mostra il cursore a forma di mano quando si passa sul testo;
              - text-sm: imposta un testo piccolo;
              - font-medium: usa uno spessore medio;
              - text-slate-700: imposta il testo su grigio scuro.
            -->

            <label 
              for="rating-poor"
              class="flex-1 cursor-pointer text-sm font-medium text-slate-700"
            >Poor</label>
          </div>

          <!-- Per le classi all'interno di <div> sono le seguenti:
              - flex: utilizza Flexbox per disporre gli elementi interni in una riga;
              - items-center: allinea verticalmente al centro gli elementi interni;
              - gap-3: inserisce 12 px di spazio tra gli elementi interni;
              - rounded-lg: arrotonda gli angoli del contenitore;
              - border: aggiunge un bordo;
              - px-4: padding orizzontale di 16 px;
              - py-3: padding verticale di 12 px;
              - transition: rende graduali i cambiamenti delle proprietà interessate;
              - hover:border-forest: quando il puntatore passa sopra l'opzione, il bordo diventa verde.
          -->

          <!-- All' interno di :class="chosenRating === 'average'... è presente un'associazione dinamica di classi Tailwind tramite Vue e tramite l'operatore ternario: se chosenRating === 'average' è vero, il bordo diventa verde (border-forest) e lo sfondo verde chiaro (bg-mint); Altrimenti, il bordo è grigio chiaro (border-slate-200) e lo sfondo è bianco (bg-white).
          -->

          <div  :class="chosenRating === 'average'
              ? 'border-forest bg-mint'
              : 'border-slate-200 bg-white'"
            class="flex items-center gap-3 rounded-lg border px-4 py-3 transition hover:border-forest">

            <!-- Per le classi all'interno di <input> del radio button sono le seguenti:
                - h-4: altezza di 16 px;
                - w-4: larghezza di 16 px;
                - accent-forest: imposta sul radio button il colore di accento verde. 
            -->

            <input
              type="radio"
              id="rating-average"
              value="average"
              name="rating"
              v-model="chosenRating"
              class="h-4 w-4 accent-forest"
            />

            <!-- Per le classi all'interno del testo associato al radio button, <label>, sono le seguenti:
              - flex-1: permette al testo di occupare lo spazio disponibile nella riga Flexbox;
              - cursor-pointer: mostra il cursore a forma di mano quando si passa sul testo;
              - text-sm: imposta un testo piccolo;
              - font-medium: usa uno spessore medio;
              - text-slate-700: imposta il testo su grigio scuro.
            -->

            <label 
              for="rating-average"
              class="flex-1 cursor-pointer text-sm font-medium text-slate-700"
            >Average</label>
          </div>

          <!-- Per le classi all'interno di <div> sono le seguenti:
              - flex: utilizza Flexbox per disporre gli elementi interni in una riga;
              - items-center: allinea verticalmente al centro gli elementi interni;
              - gap-3: inserisce 12 px di spazio tra gli elementi interni;
              - rounded-lg: arrotonda gli angoli del contenitore;
              - border: aggiunge un bordo;
              - px-4: padding orizzontale di 16 px;
              - py-3: padding verticale di 12 px;
              - transition: rende graduali i cambiamenti delle proprietà interessate;
              - hover:border-forest: quando il puntatore passa sopra l'opzione, il bordo diventa verde.
          -->

          <!-- All' interno di :class="chosenRating === 'great'... è presente un'associazione dinamica di classi Tailwind tramite Vue e tramite l'operatore ternario: se chosenRating === 'great' è vero, il bordo diventa verde (border-forest) e lo sfondo verde chiaro (bg-mint); Altrimenti, il bordo è grigio chiaro (border-slate-200) e lo sfondo è bianco (bg-white).
          -->

          <div :class="chosenRating === 'great'
              ? 'border-forest bg-mint'
              : 'border-slate-200 bg-white'"
            class="flex items-center gap-3 rounded-lg border px-4 py-3 transition hover:border-forest">

            <!-- Per le classi all'interno di <input> del radio button sono le seguenti:
                - h-4: altezza di 16 px;
                - w-4: larghezza di 16 px;
                - accent-forest: imposta sul radio button il colore di accento verde. 
            -->

            <input 
              type="radio" 
              id="rating-great" 
              value="great" 
              name="rating" 
              v-model="chosenRating"
              class="h-4 w-4 accent-forest"
            />

            <!-- Per le classi all'interno del testo associato al radio button, <label>, sono le seguenti:
              - flex-1: permette al testo di occupare lo spazio disponibile nella riga Flexbox;
              - cursor-pointer: mostra il cursore a forma di mano quando si passa sul testo;
              - text-sm: imposta un testo piccolo;
              - font-medium: usa uno spessore medio;
              - text-slate-700: imposta il testo su grigio scuro.
            -->

            <label 
              for="rating-great"
              class="flex-1 cursor-pointer text-sm font-medium text-slate-700"
            >Great</label>
          </div>
        </fieldset>

        <!-- All'interno del paragrafo <p> con la direttiva vue v-if è presente un messaggio di errore per il lato client che compare nel caso in cui non si riesca a convalidare uno o più campo di input -->
          
        <!-- Le classi all'interno di <p> sono le seguenti:
            - rounded-lg: arrotonda gli angoli;
            - border: aggiunge un bordo;
            - border-red-200: imposta un bordo rosso chiaro;
            - bg-red-50: imposta uno sfondo rosso molto tenue;
            - px-4: padding orizzontale di 16 px;
            - py-3: padding verticale di 12 px;
            - text-sm: imposta il testo piccolo;
            - text-red-700: imposta il testo su rosso scuro; 
        -->

        <p
          v-if="invalidInput"
          class="rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
        >One or more input fields are invalid. Please check your provided data.</p>

        <!-- Per la classe all'interno di <div>, pt-2 aggiunge un padding superiore di 8 px. Serve a separare leggermente il pulsante dal contenuto precedente. -->

        <div class="pt-2">

          <!-- In questo modulo, al suo interno è presente il pulsante "Submit", il pulsante di invio. Si vuole impedire il suo comportamento predefinito, ovvero inviare la richiesta HTTP non ad un back-end, bensì al suo stesso url utilizzato per servire la pagina web, soprattutto se viene rimosso il modificatore di eventi "prevent" -->

          <!-- Inoltre, non è questa la pagina che dovrebbe gestire la richiesta HTTP: essendo il proprio computer locale, quest'ultimo non ha alcun codice in grado di gestire tale richiesta, di conseguenza la richiesta HTTP predefinita verrà ignorata. -->

          <!-- Anche se il comportamento predefinito del browser può andar bene nel caso in cui l'app Vue venga servita dallo stesso server che dovrebbe gestire la richiesta HTTP, nella maggior parte dei casi il server è separato dal front-end (in questo caso dall'app Vue), e fornisce l'app Vue / il front-end all'utente, in modo da poter gestire liberamente i dati degli utenti -->

          <!-- Dunque, in alternativa al comportamento predefinito del browser, verranno gestiti i dati in Javascript con Vue,anche solo ad es. per convalidarli e mostrare un messaggio di errore lato client e, una volta convalidati i dati, si desidera prenderli e inviarli al server prescelto, non necessariamente allo stesso server che ospita l'app Vue -->
          <base-button >Submit</base-button>
        </div>
      </form>
    </base-card>
  </section>
</template>

<script>
export default {
  data() {
    return {
      enteredName: '',
      chosenRating: null,
      invalidInput: false,
    };
  },
  emits: ['survey-submit'],
  methods: {

    /* All'interno del metodo submitSurvey() (Invia il sondaggio) è presente un'istruzione condizionale che mostra un evento personalizzato, ovvero un mess di errore ("One or more input fields are invalid. Please check your provided data. / Non sono validi uno o più campi. Verificare di nuovo i dati forniti."), nel momento in cui si sta convalidando l'input, se uno o più campi input non sono validi. */

    submitSurvey() {
      if (this.enteredName === '' || !this.chosenRating) {
        this.invalidInput = true;
        return;
      }
      this.invalidInput = false;

      /* Nella fase di invio del sondaggio, viene emesso tramite il comando di Vue $emit (che serve per invaire/emettere un evento personalizzato dal componente figlio, in questo caso LearnigSurvey.vue, al componente padre, ovvero App.vue) l'evento personalizzato di invio del sondaggio, ovvero "survey-submit", che contiene il nome e la valutazione inseriti (userName: this.enteredName e rating: this.chosenRating,); Successivamente, l'evento personalizzato "survey-submit" viene passato/intercettato al/dal componente padre App.vue */

      this.$emit('survey-submit', {
        userName: this.enteredName,
        rating: this.chosenRating,
      });


      /* In questo progetto, per gestire le richieste HTTP verrà utilizzata la funzione integrata nel browser fetch() */

      // Url backend ASP.NET Core: https://localhost:7175 

      /* https://localhost:7175/api/Survey è l'URL backend ASP.NET Core specifico del Controller Survey, ovvero della classe c# SurveyController.cs, l'indirizzo URL https://localhost:7175 è l'URL di base del backend ASP.NET Core, per capire qual è l'URL esatto del Controller Survey è sufficiente guardare sulla pagina Swagger l'endpoint del Controller Survey su Swagger, chiamato semplicemente Survey, dove al suo interno si potrà vedere il pezzo spcifico di URL, ovvero /api/Survey  */

      /* Aggiungere il metodo POST all'interno di fetch() è importante, in quanto influenzerà il tipo di richiesta HTTP */

      /* Esistono diversi tipi di metodo di richiesta HTTP, i due più importanti sono: il metodo GET, che serve per recuperare i dati, e il metodo POST, che serve per inviare i dati. Tuttavia, esistono anche altri tipi di metodo di richiesta, come ad esempio: il metodo PATCH, che serve per aggiornare i dati, e il metodo DELETE, che serve per eliminare i dati */

      /* L'intestazione 'Content-Type': 'application/json', a sua volta all'interno di fetch(), serve per indicare al server che si aggiungerà dei dati a questa richiesta HTTP metodo POST in formato JSON */

      /* All'interno di fetch() è presente il body in cui saranno presenti i dati che si vogliono mostrare nei risultati del sondaggio, questo processo avverrà tramite JSON.stringify() , ovvero una funzione Javascript che serve a trasformare un oggetto Javascript in una stringa JSON, in modo che possa essere inviata al backend tramite in questo caso fetch()   */


      console.log(this.enteredName);
      console.log(this.chosenRating);


      /* In altre parole, con fetch() e 'Content-Type': 'application/json', viene inviato al server il contenuto frontend in formato JSON */

      fetch('https://localhost:7175/api/Survey', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          userName: this.enteredName,
          rating: this.chosenRating,
        })
      });


      this.enteredName = '';
      this.chosenRating = null;
    },
  },
};
</script>

<style scoped>

</style>