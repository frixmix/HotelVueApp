<template>
  <main class="min-h-screen grid grid-cols-1 lg:grid-cols-2 bg-surface-100 text-surface-900">
    <div class="flex items-center justify-center p-8">
      <div class="w-full max-w-md p-6 rounded-xl shadow-lg bg-surface-0">
        <h2 class="text-2xl font-bold mb-2 text-center">Logowanie</h2>
        <p class="text-sm text-color-secondary mb-6 text-center">
          Wprowadź email i hasło, aby się zalogować
        </p>

        <div class="mb-4">
          <label for="email" class="block text-sm font-medium mb-1">Email</label>
          <PvInputText v-model="email"
                       class="w-full"
                       :pt="{
              root: {
                class: 'bg-green-100 text-green-900 placeholder-green-700 border border-green-400 focus:ring-2 focus:ring-green-500 rounded-md'
              },
              input: {
                class: 'bg-green-100 text-green-900 placeholder-green-700'
              }
            }" />
        </div>

        <div class="mb-4">
          <label for="password" class="block text-sm font-medium mb-1">Hasło</label>
          <PvPassword id="password"
                      v-model="password"
                      toggleMask
                      :feedback="false"
                      inputClass="w-full dark:bg-white/10 dark:border-white/20 dark:text-white dark:placeholder-white/70"
                      class="w-full focus:ring-2 focus:ring-primary" />
        </div>

        <div class="flex items-center mb-4">
          <PvCheckbox v-model="rememberMe" inputId="rememberMe" binary />
          <label for="rememberMe" class="ml-2 text-sm text-color">Zapamiętaj mnie</label>
        </div>

        <PvButton label="Zaloguj się"
                  icon="pi pi-sign-in"
                  class="w-full"
                  :loading="loading"
                  @click="handleLogin" />
        <div v-if="successMsg" class="text-green-600 text-sm mt-4 text-center">
          {{ successMsg }}
        </div>
        <div v-if="errorMsg" class="text-red-600 text-sm mt-4 text-center">
          {{ errorMsg }}
        </div>
      </div>
    </div>

    <div class="hidden lg:flex items-center justify-center bg-transparent p-2">
      <div class="relative w-full h-[calc(100vh-32px)] m-2 rounded-2xl shadow-xl overflow-hidden max-w-full">
        <img :src="signinImage"
             alt="obrazek"
             class="absolute inset-0 w-full h-full object-cover brightness-70" />
        <div class="absolute inset-0 bg-primary bg-opacity-40 z-0"></div>
        <div class="absolute inset-0 flex flex-col items-center justify-center text-center text-white px-8 z-10">
          <h4 class="text-2xl font-bold mb-4">Twoja recepcja do sukcesu</h4>
          <p class="text-base max-w-md">
            Zaloguj się i niech goście będą szczęśliwi
          </p>
        </div>
      </div>
    </div>
  </main>
</template>

<script setup lang="ts">
  import { ref } from 'vue'
  import axios from 'axios'
  import { useRouter } from 'vue-router'
  import signinImage from '@/assets/hotel_lux.png'

  const router = useRouter()

  const email = ref('')
  const password = ref('')
  const rememberMe = ref(false)
  const loading = ref(false)
  const successMsg = ref('')
  const errorMsg = ref('')

  const handleLogin = async () => {
    loading.value = true
    successMsg.value = ''
    errorMsg.value = ''

    try {
      await axios.post(
        'https://localhost:7091/api/auth/login',
        {
          email: email.value,
          password: password.value
        },
        {
          withCredentials: true
        }
      )
      successMsg.value = 'Zalogowano pomyślnie!'

      router.push('/dashboard')
    } catch (err: any) {
      errorMsg.value = err.response?.data || 'Błąd logowania'
    } finally {
      loading.value = false
    }
  }
</script>
