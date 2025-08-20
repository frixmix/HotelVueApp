import { createApp } from 'vue'
import App from './App.vue'

import PrimeVue from 'primevue/config'
import Aura from '@primeuix/themes/aura'

import Button from 'primevue/button'
import Dialog from 'primevue/dialog'

import Password from 'primevue/password'
import Toast from 'primevue/toast'
import ConfirmDialog from 'primevue/confirmdialog'
import InputText from 'primevue/inputtext'
import InputNumber from 'primevue/inputnumber'
import Dropdown from 'primevue/dropdown'


import ToastService from 'primevue/toastservice'
import ConfirmationService from 'primevue/confirmationservice'

import 'primeicons/primeicons.css'
import './assets/main.css'

import router from './router'

const app = createApp(App)

app.use(PrimeVue, {
  theme: {
    preset: Aura,
    options: {
      prefix: 'p',
      darkModeSelector: 'false',
      cssLayer: false
    }
  }
})

app.use(router)
app.use(ToastService)
app.use(ConfirmationService)

// Komponenty globalne
app.component('PvButton', Button)
app.component('PvDialog', Dialog)
app.component('PvInputText', InputText)
app.component('PvPassword', Password)
app.component('AppToast', Toast)
app.component('AppConfirmDialog', ConfirmDialog)

app.component('PvInputNumber', InputNumber)
app.component('PvDropdown', Dropdown)
app.component('PvDialog', Dialog)
app.mount('#app')
