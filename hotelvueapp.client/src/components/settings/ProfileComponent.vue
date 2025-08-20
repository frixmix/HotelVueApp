<template>
  <div class="max-w-2xl mx-auto py-10 px-6 bg-white rounded-md shadow">
    <div class="flex items-start justify-between mb-6">
      <div>
        <h2 class="text-2xl font-bold">Mój profil</h2>
        <p class="text-gray-800 mt-1">{{ profile.firstName }} {{ profile.lastName }}</p>
      </div>
      <div v-if="profile.picture">
        <img :src="profile.picture" alt="Zdjęcie profilowe" class="h-24 w-24 object-cover rounded-full border" />
      </div>
    </div>

    <div class="space-y-4">
      <div>
        <label class="block text-sm font-medium text-gray-700">Email</label>
        <input v-model="profile.email" type="email" class="mt-1 block w-full border p-2 rounded" />
      </div>

      <div>
        <label class="block text-sm font-medium text-gray-700">Nowe hasło</label>
        <input v-model="newPassword" type="password" class="mt-1 block w-full border p-2 rounded" />
      </div>

      <div>
        <label class="block text-sm font-medium text-gray-700">Zdjęcie profilowe (URL)</label>
        <input v-model="profile.picture" type="text" class="mt-1 block w-full border p-2 rounded" />
      </div>

      <Button label="Zapisz zmiany" class="bg-blue-600 text-white px-4 py-2 rounded" @click="saveChanges" />
    </div>
  </div>
</template>


<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import axios from 'axios'
  import Button from 'primevue/button'

  const profile = ref({
    firstName: '',
    lastName: '',
    email: '',
    picture: ''
  })

  const newPassword = ref('')

  onMounted(async () => {
    try {
      const res = await axios.get('https://localhost:7091/api/employee/me', { withCredentials: true })
      profile.value = res.data
    } catch (err) {
      console.error('Nie udało się pobrać danych:', err)
    }
  })

  const saveChanges = async () => {
    try {
      await axios.put('https://localhost:7091/api/employee/update', {
        email: profile.value.email,
        newPassword: newPassword.value || undefined,
        picture: profile.value.picture
      }, { withCredentials: true })

      alert('Dane zostały zaktualizowane')
    } catch (err) {
      console.error('Błąd przy aktualizacji:', err)
      alert('Nie udało się zaktualizować danych.')
    }
  }
</script>
