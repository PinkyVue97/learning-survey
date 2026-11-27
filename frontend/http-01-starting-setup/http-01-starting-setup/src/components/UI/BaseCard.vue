<template>

  <!-- Qui verrà sostituito il CSS presente dentro <style scoped> con le classi Tailwind CSS -->

  <!-- In questo caso le classi sono le seguenti:
   - mx-auto: imposta i margini orizzontali automatici. Se la scheda è più stretta del contenitore, la centra;
   - w-full: imposta la larghezza al 100% del contenitore/della scheda disponibile (lavora in sinergia con max-w-[40rem]);
   - max-w-[40rem]: imposta una larghezza massima di 40rem, cioè normalmente 640 pixel, in altre parole il contenitore/la scheda non può essere più larga di 640 pixel (lavora in sinergia con w-full);
   - rounded-2xl: arrotonda gli angoli della scheda, rendendoli più morbidi;
   - border: aggiunge un bordo sottile;
   - border-slate-200: Imposta il colore del bordo su una tonalità di grigio chiaro;
   - bg-white: imposta lo sfondo bianco;
   - p-6: aggiunge spazio interno su tutti e quattro i lati: normalmente 24 pixel;
   - shadow-sm: aggiunge un'ombra leggera, per dare alla scheda un effetto di profondità;
   - sm:p-8: da 640 pixel di larghezza dello schermo in su, aumenta il padding a 32 pixel
  -->

  <!-- Queste due classi lavorano insieme:
    - w-full: la scheda cerca di occupare tutto lo spazio disponibile.
    - max-w-[40rem]: però non può diventare più larga di 640 pixel.

    Per esempio, se lo schermo è largo 400 pixel, la scheda può occupare 400 pixel. Se lo schermo è largo 1200 pixel, la scheda rimane al massimo di 640 pixel e, grazie a mx-auto, viene centrata. 

    Il risultato è una scheda che si adatta agli schermi piccoli, ma non diventa eccessivamente larga su quelli grandi.
  -->

  <div class="mx-auto w-full max-w-[40rem] rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
    <slot></slot>
  </div>
</template>

<style scoped>

</style>