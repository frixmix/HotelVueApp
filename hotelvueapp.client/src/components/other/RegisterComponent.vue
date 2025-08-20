<template>
  <main class="min-h-screen grid grid-cols-1 lg:grid-cols-2 bg-surface-100 text-surface-900">

    <div class="flex items-center justify-center p-8">
      <div class="w-full max-w-md p-6 rounded-xl shadow-lg bg-surface-0">
        <h2 class="text-2xl font-bold mb-2 text-center">Rejestracja</h2>
        <p class="text-sm text-color-secondary mb-6 text-center">
          Wprowadź dane, aby utworzyć konto
        </p>

        <div class="mb-4">
          <label class="block text-sm font-medium mb-1">Imię</label>
          <PvInputText v-model="firstName" class="w-full" />
        </div>

        <div class="mb-4">
          <label class="block text-sm font-medium mb-1">Nazwisko</label>
          <PvInputText v-model="lastName" class="w-full" />
        </div>

        <div class="mb-4">
          <label class="block text-sm font-medium mb-1">Email</label>
          <PvInputText v-model="email" class="w-full" />
        </div>

        <div class="mb-4">
          <label class="block text-sm font-medium mb-1">Hasło</label>
          <PvPassword v-model="password" toggleMask class="w-full" inputClass="w-full" />
        </div>

        <div class="mb-4">
          <label class="block text-sm font-medium mb-1">Rola</label>
          <select v-model="role" class="w-full border rounded px-3 py-2 text-sm">
            <option value="Admin">Admin</option>
            <option value="Reception">Reception</option>
            <option value="Manager">Manager</option>
          </select>
        </div>

        <PvButton label="Zarejestruj się"
                  icon="pi pi-user-plus"
                  class="w-full"
                  :loading="loading"
                  @click="handleRegister" />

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
        <img src="https://raw.githubusercontent.com/creativetimofficial/public-assets/master/argon-dashboard-pro/assets/img/signin-ill.jpg"
             alt="obrazek"
             class="absolute inset-0 w-full h-full object-cover" />
        <div class="absolute inset-0 bg-primary bg-opacity-40 z-0"></div>
        <div class="absolute inset-0 flex flex-col items-center justify-center text-center text-white px-8 z-10">
          <h4 class="text-2xl font-bold mb-4">"Register new team members"</h4>
          <p class="text-base max-w-md">
            Easily onboard admins and receptionists to your hotel system.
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

  const router = useRouter()

  const firstName = ref('')
  const lastName = ref('')
  const email = ref('')
  const password = ref('')
  const role = ref('Reception')

  const loading = ref(false)
  const successMsg = ref('')
  const errorMsg = ref('')

  const handleRegister = async () => {
    loading.value = true
    successMsg.value = ''
    errorMsg.value = ''

    try {
      await axios.post('https://localhost:7091/api/auth/register', {
        firstName: firstName.value,
        lastName: lastName.value,
        email: email.value,
        password: password.value,
        role: role.value
      }, {
        withCredentials: true
      })

      successMsg.value = 'Zarejestrowano pomyślnie!'
      setTimeout(() => router.push('/login'), 1500)
    } catch (err: any) {
      errorMsg.value = err.response?.data || 'Błąd rejestracji'
    } finally {
      loading.value = false
    }
  }
</script>
