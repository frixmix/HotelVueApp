<template>
  <div class="flex items-center justify-between p-4 rounded-xl shadow bg-white">
    <div>
      <p class="text-sm text-gray-500 font-medium">{{ title }}</p>
      <h2 class="text-3xl font-bold text-gray-900">{{ total }} zł</h2>
      <p class="text-sm text-gray-400 mt-1">Przychód {{ suffix }}</p>
    </div>
    <div class="w-12 h-12 rounded-lg bg-emerald-100 flex items-center justify-center">
      <i class="pi pi-dollar text-emerald-600 text-xl"></i>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import axios from 'axios'

  const props = defineProps({
    title: String,
    suffix: String,
    rangeDays: Number
  })

  const total = ref('0')

  onMounted(async () => {
    try {
      const { data } = await axios.get('https://localhost:7091/api/payment', {
        withCredentials: true
      })

      const now = new Date()
      const startDate = new Date()
      startDate.setDate(now.getDate() - props.rangeDays)

      const sum = data
        .filter(p => {
          const date = new Date(p.paymentDate)
          return date >= startDate && date <= now
        })
        .reduce((acc, cur) => acc + cur.amount, 0)

      total.value = sum.toFixed(2)
    } catch (err) {
      console.error('Błąd ładowania płatności:', err)
      total.value = '0'
    }
  })
</script>
