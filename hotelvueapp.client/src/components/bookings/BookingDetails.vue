<template>
  <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-6">
    <h2 class="text-2xl font-semibold text-gray-800 mb-6">Szczegóły rezerwacji</h2>

    <div v-if="details" class="grid grid-cols-1 md:grid-cols-2 gap-6 text-sm text-gray-700">

      <!-- Rezerwacja -->
      <div class="bg-white rounded-lg shadow-sm border border-gray-200 p-6 space-y-2">
        <h3 class="text-base font-semibold text-gray-900 mb-2">Rezerwacja</h3>
        <dl class="divide-y divide-gray-100">
          <div class="py-2 flex justify-between">
            <dt>ID</dt>
            <dd class="font-medium">{{ details.id }}</dd>
          </div>
          <div class="py-2 flex justify-between">
            <dt>Status</dt>
            <dd>{{ details.status }}</dd>
          </div>
          <div class="py-2 flex justify-between">
            <dt>Data zameldowania</dt>
            <dd>{{ format(details.checkInDate) }}</dd>
          </div>
          <div class="py-2 flex justify-between">
            <dt>Data wymeldowania</dt>
            <dd>{{ format(details.checkOutDate) }}</dd>
          </div>
        </dl>
      </div>

      <!-- Klient -->
      <div class="bg-white rounded-lg shadow-sm border border-gray-200 p-6 space-y-2">
        <h3 class="text-base font-semibold text-gray-900 mb-2">Dane klienta</h3>
        <dl class="divide-y divide-gray-100">
          <div class="py-2 flex justify-between">
            <dt>Imię</dt>
            <dd>{{ details.client?.firstName }}</dd>
          </div>
          <div class="py-2 flex justify-between">
            <dt>Nazwisko</dt>
            <dd>{{ details.client?.lastName }}</dd>
          </div>
          <div class="py-2 flex justify-between">
            <dt>Email</dt>
            <dd>{{ details.client?.email }}</dd>
          </div>
          <div class="py-2 flex justify-between">
            <dt>Telefon</dt>
            <dd>{{ details.client?.phone }}</dd>
          </div>
          <div class="py-2 flex justify-between">
            <dt>PESEL</dt>
            <dd>{{ details.client?.pesel }}</dd>
          </div>
        </dl>
      </div>

      <!-- Pokój -->
      <div class="bg-white rounded-lg shadow-sm border border-gray-200 p-6 space-y-2">
        <h3 class="text-base font-semibold text-gray-900 mb-2">Informacje o pokoju</h3>
        <dl class="divide-y divide-gray-100">
          <div class="py-2 flex justify-between">
            <dt>Numer</dt>
            <dd>{{ details.room?.number }}</dd>
          </div>
          <div class="py-2 flex justify-between">
            <dt>Piętro</dt>
            <dd>{{ details.room?.floor }}</dd>
          </div>
          <div class="py-2 flex justify-between">
            <dt>Typ</dt>
            <dd>{{ details.room?.roomTypeName }}</dd>
          </div>
          <div class="py-2 flex justify-between">
            <dt>Cena za noc</dt>
            <dd>{{ details.room?.pricePerDay }} zł</dd>
          </div>
        </dl>

        <div class="mt-4 flex gap-2 flex-wrap">
          <img v-for="(img, i) in [details.room?.image1, details.room?.image2, details.room?.image3]"
               v-if="img"
               :key="i"
               :src="img"
               class="w-28 h-20 object-cover rounded border"
               alt="Zdjęcie pokoju" />
        </div>
      </div>

      <!-- Płatność -->
      <div class="bg-white rounded-lg shadow-sm border border-gray-200 p-6 space-y-2">
        <h3 class="text-base font-semibold text-gray-900 mb-2">Płatność</h3>
        <div v-if="details.payment">
          <dl class="divide-y divide-gray-100">
            <div class="py-2 flex justify-between">
              <dt>Kwota</dt>
              <dd>{{ details.payment.amount.toFixed(2) }} zł</dd>
            </div>
            <div class="py-2 flex justify-between">
              <dt>Data płatności</dt>
              <dd>{{ format(details.payment.paymentDate) }}</dd>
            </div>
            <div class="py-2 flex justify-between">
              <dt>Metoda</dt>
              <dd>{{ details.payment.paymentMethodName }}</dd>
            </div>
          </dl>
        </div>
        <p v-else class="italic text-gray-400">Brak przypisanej płatności.</p>
      </div>
    </div>

    <div v-else class="text-gray-500 text-center mt-10"> Trwa ładowanie szczegółów rezerwacji...</div>
  </div>
</template>


<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import { useRoute } from 'vue-router'
  import axios from 'axios'
  import InputText from 'primevue/inputtext'

  const route = useRoute()
  const details = ref<any>(null)

  const format = (date: string | Date) =>
    new Date(date).toLocaleDateString('pl-PL', { day: '2-digit', month: '2-digit', year: 'numeric' })

  onMounted(async () => {
    const id = route.params.id
    try {
      const res = await axios.get(`https://localhost:7091/api/booking/bookingdetails/${id}`, {
        withCredentials: true
      })
      details.value = res.data
    } catch (err) {
      console.error('Błąd ładowania szczegółów rezerwacji:', err)
    }
  })
</script>

<style scoped>
  h3 {
    border-bottom: 1px solid #e5e7eb;
    padding-bottom: 0.5rem;
  }
</style>
