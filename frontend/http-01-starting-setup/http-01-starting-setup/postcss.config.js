module.exports = {
  plugins: {
    autoprefixer: {},
  },
}

/* postcss.config.js è un file JS che contiene la configurazione di PostCSS, cioè indica a PostCSS quali strumenti deve utilizzare quando elabora i file CSS; In questo caso, nel mio progetto, viene indicato al file stesso di utilizzare Tailwind CSS e Autoprefixer durante l'elaborazione del CSS, e viene indicato dal blocco di istruzioni: 
module.exports = {
  plugins: {
    tailwindcss: {},
    autoprefixer: {},
  },
}
  Dopo aver configurato il file postcss.config.js per entrambi i plugin all'interno di module.exports, Tailwind CSS elabora le direttive Tailwind e genera le regole CSS necessarie per le classi utilizzate, mentre Autoprefixer aggiunge gli eventuali prefissi richiesti per la compatibilità con i browser */

/* PostCSS è uno strumento che elabora il CSS. Non è Tailwind e non è il CSS stesso, è una sorta di passaggio intermedio. In questo caso PostCSS utilizzerà due plugin, ovvero tailwindcss e autoprefixer */

/* Autoprefixer è uno strumento che aggiunge automaticamente al CSS i prefissi specifici dei browser quando sono necessari, per migliorare la compatibilità degli stili con i diversi browser. Autoprefixer utilizza inoltre le informazioni sui browser da supportare, normalmente ricavate dalla configurazione Browserslist del progetto */

/* Alcune proprietà CSS, soprattutto quelle più recenti, possono richiedere una variante con un prefisso specifico per determinati browser; alcuni prefissi che si possono incontrare sono: 
-webkit- → utilizzato per alcune funzionalità dei browser basati su WebKit e Blink;
-moz- → utilizzato per alcune funzionalità di Firefox;
-ms- → utilizzato storicamente per alcune funzionalità di Microsoft.
I prefissi vengono associati ad una proprietà come ad es. "user-select" che controlla se il testo può essere selezionato: 
.elemento {
  -webkit-user-select: none;
  -moz-user-select: none;
  user-select: none;
}

Nota - Non tutte le proprietà hanno bisogno di prefissi: dipende dalla proprietà e dai browser che si vogliono supportare */

