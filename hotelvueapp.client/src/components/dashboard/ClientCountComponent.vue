<template>
  <div class="flex items-center justify-between p-4 rounded-xl shadow bg-white">
    <div>
      <p class="text-sm text-gray-500 font-medium">Klienci</p>
      <h2 class="text-3xl font-bold text-gray-900">{{ clientCount }}</h2>
      <p class="text-sm text-gray-400 mt-1">Ilość zarejestrowanych klientów</p>
    </div>
    <div class="w-12 h-12 rounded-lg bg-blue-100 flex items-center justify-center">
      <i class="pi pi-user text-blue-600 text-xl"></i>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import axios from 'axios'

  const clientCount = ref('0')

  onMounted(async () => {
    try {
      const { data } = await axios.get('https://localhost:7091/api/client', {
        withCredentials: true
      })
      //console.log('Klienci:', data)
      clientCount.value = Array.isArray(data) ? data.length : '0'
    } catch (err) {
      console.error('Błąd ładowania klientów:', err)
      clientCount.value = '0'
    }
  })
</script>
