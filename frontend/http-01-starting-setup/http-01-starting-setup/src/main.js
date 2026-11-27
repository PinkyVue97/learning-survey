import { createApp } from 'vue';

/* L'istruzione "import './style.css';" dice al sistema di compilazione di includere il foglio di stile (style.css) nell'applicazione/nel progetto. */

import './tailwind-output.css';


import BaseCard from './components/UI/BaseCard.vue';
import BaseButton from './components/UI/BaseButton.vue';
import App from './App.vue';

const app = createApp(App);

app.component('base-card', BaseCard);
app.component('base-button', BaseButton);

app.mount('#app');
