<template>
  <Card>
    <template #title>Przychód według typu pokoju</template>
    <template #content>
      <Chart type="bar" :data="chartData" :options="chartOptions" style="height: 350px" />
    </template>
  </Card>
</template>

<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import axios from 'axios'
  import Chart from 'primevue/chart'
  import Card from 'primevue/card'

  const chartData = ref({})
  const chartOptions = ref({})

  onMounted(async () => {
    try {
      const { data } = await axios.get('https://localhost:7091/api/payment', {
        withCredentials: true
      })

      const quarters = { Q1: {}, Q2: {}, Q3: {}, Q4: {} }

      data.forEach(p => {
        const date = new Date(p.paymentDate)
        const month = date.getMonth()
        const quarter = month < 3 ? 'Q1' : month < 6 ? 'Q2' : month < 9 ? 'Q3' : 'Q4'
        const roomType = p.roomTypeName ?? 'Inny'

        if (!quarters[quarter][roomType]) quarters[quarter][roomType] = 0
        quarters[quarter][roomType] += p.amount
      })

      const roomTypes = [...new Set(Object.values(quarters).flatMap(q => Object.keys(q)))]

      chartData.value = {
        labels: ['Q1', 'Q2', 'Q3', 'Q4'],
        datasets: roomTypes.map((type, i) => ({
          label: type,
          data: ['Q1', 'Q2', 'Q3', 'Q4'].map(q => quarters[q][type] || 0),
          backgroundColor: getColor(i)
        }))
      }

      chartOptions.value = {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: {
            position: 'top'
          }
        },
        scales: {
          x: { stacked: true },
          y: {
            stacked: true,
            ticks: {
              callback: value => value.toLocaleString('pl-PL') + ' zł'
            }
          }
        }
      }
    } catch (err) {
      console.error('Błąd przy pobieraniu płatności:', err)
    }
  })

  function getColor(index) {
    const colors = ['#10b981', '#34d399', '#6ee7b7', '#93c5fd', '#a78bfa', '#facc15']
    return colors[index % colors.length]
  }
</script>
