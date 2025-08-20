<script setup lang="ts">
  import { ref, onMounted } from 'vue'     
  import axios from 'axios'
  import { useRouter } from 'vue-router'
  import RoomSearchBar from '../dashboard/RoomSearchBar.vue';
  import EmployeeCountComponent from '../dashboard/EmployeeCountComponent.vue';
  import ClientCountComponent from '@/components/dashboard/ClientCountComponent.vue'
  import AvailableRoomsToday from '@/components/dashboard/AvailableRoomsToday.vue'
  import RoomCountComponent from '@/components/dashboard/RoomCountComponent.vue'
  import RevenueCard from '@/components/dashboard/RevenueComponent.vue'
  import RevenueChart from '@/components/dashboard/RevenueChart.vue'

  const router = useRouter()
  const role = ref('')

  onMounted(async () => {
    try {
      const res = await axios.get('https://localhost:7091/api/auth/me', { withCredentials: true })
      role.value = res.data.role
    } catch {
      role.value = ''
    }
  })
</script>


<template>
  <div class="space-y-6 px-4 py-6 max-w-screen-xl mx-auto">
    <RoomSearchBar />

    <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <EmployeeCountComponent />
      <ClientCountComponent />
      <AvailableRoomsToday />
      <RoomCountComponent />
    </div>
    <div v-if="role === 'Admin' || role === 'Manager'">
      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <RevenueCard title="Dzisiaj" suffix="z dzisiaj" :rangeDays="1" />
        <RevenueCard title="Ostatni tydzień" suffix="z ostatnich 7 dni" :rangeDays="7" />
        <RevenueCard title="Ostatni miesiąc" suffix="z ostatnich 30 dni" :rangeDays="30" />
        <RevenueCard title="Ostatni rok" suffix="z ostatniego roku" :rangeDays="365" />
      </div>
      <RevenueChart />
    </div>
  </div>
</template>
