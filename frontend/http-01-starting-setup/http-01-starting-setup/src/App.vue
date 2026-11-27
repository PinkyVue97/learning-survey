<template>

  <!-- Con Tailwind CSS configurato per modificare lo stile del progetto, il codice CSS presente dentro <style> verrà sostituito dalle classi Tailwind CSS. Ogni classe serve a impostare una determinata proprietà visiva, come l'altezza, la spaziatura o il padding. -->

  <!-- In questo caso le classi sono le seguenti:
   - min-h-screen: imposta l'altezza minima del contenitore pari all'altezza della finestra del browser;
   - space-y-8: aggiunge uno spazio verticale tra gli elementi figli di <main>, in questo caso tra il sondaggio e le esperienze inviate;
   - px-4: aggiunge spazio interno a sinistra e a destra del contenitore;
   - py-8: aggiunge spazio interno sopra e sotto il contenitore;
   - sm:py-12: quando lo schermo raggiunge la dimensione sm (640 pixel o più, nella configurazione standard di Tailwind), aumenta il padding verticale a 12. -->

   <!-- Tailwind utilizza una scala di spaziatura. Nella configurazione predefinita, ogni unità corrisponde a 0,25 rem, cioè normalmente 4 pixel; Quindi, in questo caso per le seguenti cifre: 4 = 16 pixel, 8 = 32 pixel e 12 = 48 pixel -->

  <main class="min-h-screen space-y-8 px-4 py-8 sm:py-12">

    <!-- All'interno del <template> contiene gli elementi personalizzati <learning-survey> e <user-experiences> dei componenti rispetti LearningSurvey.vue e UserExperiences.vue, il primo è dedicato al sondaggio, il secondo visualizza i risultati alla fine in App.vue -->

    <!-- All'interno dell'elemento personalizzato <learning-survey> è presente il metodo di memorizzazione del sondaggio, storeSurvey(), mentre all'interno dell'elemento personalizzato <user-experiences> è presente come proprietà dati l'array "savedSurveyResults" -->

      <!-- L'elemento personalizzato <user-experiences> visualizza tutti i risulltati del sondaggio tramite direttiva Vue v-for nel componente UserExperiences.vue -->

      <!--Vengono tolti il collegamento a storeSurvey, ovvero @survey-submit="storeSurvey", dall'elemento personalizzato <learning-survey> e il collegamento all'App.vue tramite results, ovvero :results="savedSurveyResults", dall'elemento personalizzato <user-experiences>, in quanto App.vue non dovrà più fare il salvataggio per recuperare i dati a livello locale ma lo stesso processo avverrà direttamente dal backend -->

    <learning-survey></learning-survey>
    <user-experiences></user-experiences>
  </main>
</template>

<script>

/* In questo progetto, dentro App.vue, vengono importati i componenti LearningSurvey.vue e UserExperiences.vue, che si trovano all'interno della cartella "survey" (sondaggio) */
import LearningSurvey from './components/survey/LearningSurvey.vue';
import UserExperiences from './components/survey/UserExperiences.vue';

export default {
  components: {
    LearningSurvey,
    UserExperiences,
  },
  
  /* methods: {
  storeSurvey(surveyData) {
    const surveyResult = {
      name: surveyData.userName,
      rating: surveyData.rating,
      id: new Date().toISOString(),
    };

    this.savedSurveyResults.push(surveyResult);
    console.log(surveyResult);
  },
},

  questo codice all'interno del metodo non serve più perché faceva parte del vecchio salvataggio dati a livello locale. Adesso è il datatbase a svolgere tale lavoro */
  
};
</script>

<style>

</style>