<template>
  <div class="flex items-center justify-between p-4 rounded-xl shadow bg-white">
    <div>
      <p class="text-sm text-gray-500 font-medium">Pokoje</p>
      <h2 class="text-3xl font-bold text-gray-900">{{ roomCount }}</h2>
      <p class="text-sm text-gray-400 mt-1">Ilość ogólna pokoi</p>
    </div>
    <div class="w-12 h-12 rounded-lg bg-indigo-100 flex items-center justify-center">
      <i class="pi pi-home text-indigo-600 text-xl"></i>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import axios from 'axios'

  const roomCount = ref('0')

  onMounted(async () => {
    try {
      const { data } = await axios.get('https://localhost:7091/api/room', {
        withCredentials: true
      })
      //console.log('Pokoje:', data)
      roomCount.value = Array.isArray(data) ? data.length : '0'
    } catch (err) {
      console.error('Błąd ładowania pokoi:', err)
      roomCount.value = '0'
    }
  })
</script>
