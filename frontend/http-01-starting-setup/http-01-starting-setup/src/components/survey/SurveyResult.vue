<template>

  <!-- Le classi presenti all'interno di <li> sono le seguenti:
      - rounded-xl: Arrotonda gli angoli del contenitore. Il raggio è maggiore rispetto a quello di rounded-lg;
      - border: aggiunge un bordo sottile al contenitore;
      - border-mint-border: imposta il colore del bordo usando il colore personalizzato mint-border, definito nel file tailwind.config.js con il valore #C9DEC9;
      - bg-white: imposta lo sfondo del contenitore sul bianco;
      - px-4: aggiunge un padding orizzontale di 16 px, a sinistra e a destra;
      - py-3: aggiunge un padding verticale di 12 px, sopra e sotto.
      
      Ogni esperienza viene visualizzata in una piccola scheda bianca, con angoli arrotondati, bordo verde chiaro e spazio interno sufficiente a rendere il testo leggibile.

  -->

  <li class="rounded-xl border border-mint-border bg-white px-4 py-3">

    <!-- Le classi presenti all'interno di <p> sono le seguenti:
        - text-sm: imposta una dimensione del testo piccola, normalmente 14 px;
        - leading-6: imposta l'altezza della riga a 24 px;
        - text-slate-700: imposta il colore del testo su un grigio scuro.
        
      La classe leading-6 controlla l'altezza della riga, non la dimensione dei caratteri.
      Questa combinazione permette di mantenere il testo compatto, ma con una spaziatura verticale che ne facilita la lettura.
    -->

    <p class="text-sm leading-6 text-slate-700">

      <!-- Le classi presenti all'interno di <span> sono le seguenti:
          - font-semibold: imposta lo spessore del carattere su semibold, rendendolo più marcato del testo normale;
          - text-slate-900: imposta il colore del nome su un grigio molto scuro, quasi nero.

          Per esempio, se la proprietà name contiene il valore Lucrezia, il risultato sarà un nome evidenziato in grassetto semibold e con un colore più scuro rispetto al resto della frase. 
      -->

      <span class="font-semibold text-slate-900">{{ name }}</span> rated the learning experience
      <span :class="ratingClass">{{ rating }}</span>.
    </p>
  </li>
</template>

<script>
export default {
  props: ['name', 'rating'],
  computed: {
    ratingClass() {
      return 'highlight rating--' + this.rating;
    },
  },
};
</script>

<style scoped>

  /* I selettori del CSS presenti all'interno di <style scoped> sono stati sostituiti dalle classi Tailwind CSS presenti all'interno dei singoli elementi HTML; Tuttavia, vengono mantenuti i CSS delle classi relative all'aspetto cromato delle valutazioni "poor", "average" e "great", ovvero .rating--poor, .rating--average e .rating--great, in quanto sono ancora utilizzate dalla proprietà calcolata ratingClass */

  .rating--poor {
    color: #b80056;
  }

  .rating--average {
    color: #330075;
  }

  .rating--great {
    color: #008327;
  }
</style>