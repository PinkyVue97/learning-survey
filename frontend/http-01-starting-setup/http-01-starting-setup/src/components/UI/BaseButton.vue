<template>

  <!--In questo caso le classi sono le seguenti:

   1) Disposizione del pulsante
      - inline-flex: imposta il pulsante come elemento inline-flex: si comporta come un elemento in linea rispetto al contenuto circostante, ma usa Flexbox per disporre i suoi contenuti;
      - items-center: allinea verticalmente al centro gli elementi interni del pulsante;
      - justify-center: allinea orizzontalmente al centro gli elementi interni del pulsante.

    Le ultime due classi sono particolarmente utili se in futuro inserirai nel pulsante un'icona insieme al testo.

    2) Bordi, colore e dimensioni
     - rounded-lg: applica angoli arrotondati al pulsante;
     - border: aggiunge un bordo sottile;
     - border-forest: imposta il colore del bordo sul verde forest definito nel tuo tailwind.config.js;
     - bg-forest: imposta lo sfondo sul verde forest;
     - px-5: aggiunge padding orizzontale di 20 pixel, cioè a sinistra e a destra;
     - py-2.5: aggiunge padding verticale di 10 pixel, cioè sopra e sotto.

    I valori in pixel si riferiscono alla scala di spaziatura predefinita di Tailwind 3.3.5.

    Nota: border-forest e bg-forest funzionano perché abbiamo definito il colore personalizzato forest nella configurazione Tailwind.
    
    3) Testo e ombra
      - font-semibold: imposta il testo con uno spessore semibold, più marcato rispetto al testo normale;
      - text-white: imposta il colore del testo su bianco;
      - shadow-sm: ggiunge una piccola ombra al pulsante.
      
    Queste classi rendono il testo leggibile sullo sfondo verde e danno al pulsante un leggero effetto di profondità.

    4) Transizioni e passaggio del mouse
      - transition: attiva una transizione animata per le proprietà CSS interessate;
      - duration-200: imposta la durata della transizione a 200 millisecondi;
      - hover:border-forest-dark: quando il puntatore passa sopra il pulsante, cambia il colore del bordo nel verde scuro;
      - hover:bg-forest-dark: quando il puntatore passa sopra il pulsante, cambia lo sfondo nel verde scuro.

    Il prefisso hover: significa «applica questa classe quando il puntatore si trova sopra l'elemento».

    La transizione rende il cambiamento di colore graduale anziché immediato.

    5) Quando il pulsante riceve il focus
      - focus:outline-none: rimuove il contorno predefinito del browser quando il pulsante riceve il focus;
      - focus:ring-2: aggiunge un anello visivo di spessore 2 unità Tailwind intorno al pulsante quando è focalizzato;
      - focus:ring-forest: imposta il colore dell'anello sul verde forest;
      - focus:ring-offset-2: aggiunge uno spazio tra il pulsante e l'anello di focus.

    Queste classi aiutano a rendere evidente quale elemento è selezionato durante la navigazione da tastiera. In particolare, focus:outline-none va accompagnata da un indicatore alternativo ben visibile: in questo caso è l'anello verde.
  -->

  <button
    class="inline-flex items-center justify-center rounded-lg border border-forest bg-forest px-5 py-2.5 font-semibold text-white shadow-sm transition duration-200 hover:border-forest-dark hover:bg-forest-dark focus:outline-none focus:ring-2 focus:ring-forest focus:ring-offset-2"
  >

    <!-- La funzionalità di Vue <slot> permette al componente BaseButton.vue di ricevere il contenuto inserito tra i tag quando lo si utilizza altrove, ovvero in altri componenti con l'elemento personalizzato <base-button> -->

    <slot></slot>
  </button>
</template>

<style scoped>

</style>