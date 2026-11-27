/** @type {import('tailwindcss').Config} */

/* Il file Javascript tailwind.config.js contiene le configurazioni relative a Tailwind CSS, mentre "@type {import('tailwindcss').Config}" è un'annotazione che aiuta l'editor, come in questo caso VS Code, a capire che tipo di oggetto si sta configurando */

/* La sintassi che contiene "@type {import('tailwindcss').Config}" non è il solito commento di blocco che ha / / e * * , bensì un commento speciale Javascript chiamato JSDoc, che ha / / e * * *, e può contenere informazioni utilizzabili anche dall'editor come VS Code */

/* "@type" significa che il valore che viene definito qui ha questo tipo, ovvero dice a VS Code di considerare questa confugurazione come una configurazione di Tailwind; "import('tailwindcss')" significa che si sta facendo riferimento al pacchetto tailwindcss, non è un'importazione vera e propria, bensì una semplice annotazione */

/* .config dice a VS Code che l'oggetto che segue deve essere interpretato come una configurazione di Tailwind CSS */

/* module.exports è il modo utilizzato da CommonJS, il sistema di moduli JavaScript utilizzato da questo tipo di file di configurazione. In parole semplici, module.exports esporta tale oggetto (ovvero tutto il codice contenuto all'interno delle parentesi graffe {} ) come configurazione del file tailwind.config.js */

module.exports = {

  /* "content" dice a Tailwind dove cercare/in quale file si trova il CSS per generare solo quello necessario; è un array (ha le parentesi quadre []), ovvero un elenco di elementi; al momento ha un solo elemento, ma può averne più di uno, seguito da una virgola , */

  /* il codice all'interno di "content" dice a Tailwind di cercare, partendo dalla cartella src, in tutti i file .vue, .js, .jsx, .ts e .tsx, comprese le eventuali sottocartelle */

  content: [
     "./src/**/*.{vue,js,jsx,ts,tsx}",
  ],

  /* all'interno di "theme" (tema) è possibile configurare gli aspetti grafici che Tailwind mette a disposizione, ad essempio: colori, font, dimensioni, spaziature, breakpoint, ecc...  */

  theme: {

    /* "extend" è facoltativo e serve per estendere/aggiungere (NON sostituire) altre configurazioni di aspetti grafici (del tema) oltre a quelli già impostati all'interno di "theme" */

    extend: {

      /* Il codice seguente all'interno di "extend" determina l'aggiunta di alcuni colori personalizzati alla configurazione esistente. 
      Da questo momento si potrà scrivere:
      - bg-cream per lo sfondo crema;
      - bg-forest per il verde principale;
      - hover:bg-forest-dark per il verde più scuro al passaggio del mouse;
      - bg-mint per lo sfondo verde tenue;
      - border-mint-border per il bordo verde chiaro.

      Il vantaggio è che si può riutilizzare gli stessi nomi in tutti i componenti, invece di inserire ogni volta i codici esadecimali. */

      colors: {
        cream: "#F7F5ED",
        forest: {
          DEFAULT: "#28734D",
          dark: "#205A3D",
        },
        mint: "#E8F3EA",
        "mint-border": "#C9DEC9",
      },

    },
  },


  /* "plugins" è un array (ha le parentesi quadre []) e serve per aggiungere funzionalità o comportamenti a Tailwind che non sono semplicemente un elemento CSS; In altre parole, è possibile installare o scrivere plugin che introducono nuove utility, componenti o altre funzionalità per Tailwind */

  plugins: [],
}

