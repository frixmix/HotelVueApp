<template>
  <div class="flex items-center justify-between p-4 rounded-xl shadow bg-white">
    <div>
      <p class="text-sm text-gray-500 font-medium">Pracownicy</p>
      <h2 class="text-3xl font-bold text-gray-900">{{ employeeCount }}</h2>
      <p class="text-sm text-gray-400 mt-1">Ilość pracowników zatrudnionych</p>
    </div>
    <div class="w-12 h-12 rounded-lg bg-green-100 flex items-center justify-center">
      <i class="pi pi-users text-green-600 text-xl"></i>
    </div>
  </div>
</template>

<script setup>
  import { ref, onMounted } from 'vue'
  import axios from 'axios'

  const employeeCount = ref('0')

  onMounted(async () => {
    try {
      const { data } = await axios.get('https://localhost:7091/api/employee', {
        withCredentials: true
      })
      //console.log('pracownicy:', data)
      employeeCount.value = Array.isArray(data) ? data.length : '0'
    } catch (err) {
      console.error('Błąd ładowania pracowników:', err)
      employeeCount.value = '0'
    }
  })
</script>
