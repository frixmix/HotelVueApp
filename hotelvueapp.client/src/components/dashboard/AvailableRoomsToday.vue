<template>
  <div class="flex items-center justify-between p-4 rounded-xl shadow bg-white">
    <div>
      <p class="text-sm text-gray-500 font-medium">Wolne pokoje</p>
      <h2 class="text-3xl font-bold text-gray-900">{{ roomCount }}</h2>
      <p class="text-sm text-gray-400 mt-1">Dostępne na {{ currentDate }}</p>
    </div>
    <div class="w-12 h-12 rounded-lg bg-purple-100 flex items-center justify-center">
      <i class="pi pi-calendar text-purple-600 text-xl"></i>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import axios from 'axios'

  const roomCount = ref('0')
  const currentDate = new Date().toLocaleDateString('pl-PL')

  onMounted(async () => {
    try {
      const { data } = await axios.get('https://localhost:7091/api/room/available/today', {
        withCredentials: true
      })
      roomCount.value = typeof data === 'number' ? data : '0'
    } catch (err) {
      console.error('Błąd ładowania dostępnych pokoi:', err)
      roomCount.value = '0'
    }
  })
</script>
