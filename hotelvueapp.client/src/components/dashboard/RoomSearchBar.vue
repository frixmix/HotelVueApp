<template>
  <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-6">
    <div class="w-full p-4 bg-white rounded-full shadow-md flex flex-wrap items-center gap-2 mb-6">
      <div class="flex items-center gap-2">
        <span class="pi pi-map-marker text-gray-500"></span>
        <Dropdown v-model="selection" :options="options" placeholder="Ilość osób" class="min-w-[220px]" />
      </div>

      <Calendar v-model="arrival" placeholder="Data przybycia" showIcon class="w-80" />
      <Calendar v-model="departure" placeholder="Data odjazdu" showIcon class="w-80" />

      <Button icon="pi pi-search" label="Szukaj..." class="ml-auto bg-blue-600 text-white px-5 w-60" @click="handleSearch" />
    </div>

    <div v-if="availableRooms.length > 0" class="grid gap-4 md:grid-cols-2">
      <div v-for="room in availableRooms" :key="room.id" class="p-4 bg-white rounded-md shadow-md border">
        <h3 class="text-lg font-semibold mb-1">Pokój nr {{ room.number }}</h3>
        <p class="text-sm text-gray-600">Piętro: {{ room.floor }}</p>
        <p class="text-sm text-gray-600">Typ: {{ room.roomTypeName }}</p>
        <p class="text-sm text-gray-600">Cena: {{ room.pricePerDay }} zł / noc</p>
        <div class="flex gap-2 mt-3">
          <img v-if="room.image1" :src="room.image1" class="w-20 h-14 object-cover rounded shadow" />
          <img v-if="room.image2" :src="room.image2" class="w-20 h-14 object-cover rounded shadow" />
          <img v-if="room.image3" :src="room.image3" class="w-20 h-14 object-cover rounded shadow" />
          <Button label="Zarezerwuj" icon="pi pi-check" class="mt-4 bg-green-600 text-white" @click="openReservationForm(room)" />
        </div>
      </div>
    </div>

    <div v-else-if="searched" class="text-gray-600 mt-6">Brak dostępnych pokoi w wybranym terminie.</div>

    <Dialog v-model:visible="showForm" modal header="Rezerwacja pokoju" class="w-[30rem]">
      <div class="space-y-4">
        <p><strong>Pokój nr:</strong> {{ selectedRoom?.number }}</p>
        <p><strong>Typ:</strong> {{ selectedRoom?.roomTypeName }}</p>
        <p><strong>Cena:</strong> {{ selectedRoom?.pricePerDay }} zł / noc</p>

        <Dropdown v-model="clientOption" :options="['Nowy klient', 'Istniejący klient']" placeholder="Wybierz opcję klienta" class="w-full" />

        <div v-if="clientOption === 'Nowy klient'" class="space-y-2">
          <input v-model="newClient.firstName" class="w-full p-2 border rounded" placeholder="Imię" />
          <input v-model="newClient.lastName" class="w-full p-2 border rounded" placeholder="Nazwisko" />
          <input v-model="newClient.email" class="w-full p-2 border rounded" placeholder="Email" />
          <input v-model="newClient.phone" class="w-full p-2 border rounded" placeholder="Telefon" />
          <input v-model="newClient.pesel" class="w-full p-2 border rounded" placeholder="PESEL" />
        </div>

        <div v-if="clientOption === 'Istniejący klient'" class="space-y-2">
          <AutoComplete v-model="selectedClient"
                        :suggestions="filteredClients"
                        optionLabel="email"
                        placeholder="Wpisz lub wybierz email klienta"
                        @complete="searchClient"
                        dropdown
                        class="w-full" />
        </div>

        <Button label="Zatwierdź rezerwację" class="w-full bg-blue-600 text-white" @click="submitReservation" />
      </div>
    </Dialog>

    <Toast />
  </div>
</template>


<script setup lang="ts">
  import { ref } from 'vue'
  import Calendar from 'primevue/calendar'
  import Dropdown from 'primevue/dropdown'
  import Button from 'primevue/button'
  import Dialog from 'primevue/dialog'
  import AutoComplete from 'primevue/autocomplete'
  import Toast from 'primevue/toast'
  import { useToast } from 'primevue/usetoast'
  import axios from 'axios'

  const toast = useToast()

  const arrival = ref<Date | null>(null)
  const departure = ref<Date | null>(null)
  const selection = ref('')
  const availableRooms = ref<any[]>([])
  const searched = ref(false)

  const showForm = ref(false)
  const selectedRoom = ref<any>(null)

  const clientOption = ref('')
  const existingClients = ref<any[]>([])
  const filteredClients = ref<any[]>([])
  const selectedClient = ref<any>(null)

  const newClient = ref({
    firstName: '',
    lastName: '',
    email: '',
    phone: '',
    pesel: ''
  })

  const options = ['1 osoba', '2 osoby', '3 osoby', '4 osoby']

  const BookingStatus = {
    Potwierdzony: 1,
    Oczekujący: 0,
    Anulowany: 2,
    Zakończony: 3
  }

  const PaymentMethod = {
    Karta: 1,
    Przelew: 2,
    Gotówka: 3,
    Blik: 4,
    Inne: 5
  }

  const openReservationForm = async (room: any) => {
    selectedRoom.value = room
    showForm.value = true

    try {
      const res = await axios.get('https://localhost:7091/api/client', { withCredentials: true })
      existingClients.value = res.data
    } catch (err) {
      toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się pobrać klientów', life: 3000 })
    }
  }

  const searchClient = (event: any) => {
    const query = event.query.toLowerCase()
    filteredClients.value = existingClients.value.filter((client: any) =>
      client.email.toLowerCase().includes(query)
    )
  }

  const handleSearch = async () => {
    if (!arrival.value || !departure.value || !selection.value) {
      toast.add({ severity: 'warn', summary: 'Uwaga', detail: 'Wypełnij wszystkie pola', life: 3000 })
      return
    }

    if (arrival.value >= departure.value) {
      toast.add({ severity: 'error', summary: 'Nieprawidłowa data', detail: 'Data odjazdu musi być późniejsza niż przybycia', life: 3000 })
      return
    }

    const guestMatch = selection.value.match(/(\d+)/) // ciag cyfr
    const guests = guestMatch ? parseInt(guestMatch[1]) : 1

    try {
      const response = await axios.get('https://localhost:7091/api/room/available', {
        params: {
          from: arrival.value?.toISOString(),
          to: departure.value?.toISOString(),
          guests
        },
        withCredentials: true
      })
      availableRooms.value = response.data
      searched.value = true
    } catch (err) {
      toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się pobrać pokoi', life: 3000 })
    }
  }

  const submitReservation = async () => {
    if (!arrival.value || !departure.value || arrival.value >= departure.value) {
      toast.add({ severity: 'warn', summary: 'Uwaga', detail: 'Wybierz poprawny zakres dat', life: 3000 })
      return
    }

    try {
      let clientId: number

      if (clientOption.value === 'Nowy klient') {
        const resClient = await axios.post('https://localhost:7091/api/client', newClient.value)
        clientId = resClient.data.id
      } else if (clientOption.value === 'Istniejący klient') {
        if (!selectedClient.value?.id) {
          toast.add({ severity: 'warn', summary: 'Uwaga', detail: 'Wybierz istniejącego klienta', life: 3000 })
          return
        }
        clientId = selectedClient.value.id
      } else {
        toast.add({ severity: 'warn', summary: 'Uwaga', detail: 'Wybierz opcję klienta', life: 3000 })
        return
      }

      const bookingRes = await axios.post('https://localhost:7091/api/booking', {
        clientId,
        roomId: selectedRoom.value.id,
        checkInDate: arrival.value,
        checkOutDate: departure.value,
        status: BookingStatus.Potwierdzony
      })

      const nights = Math.ceil((departure.value.getTime() - arrival.value.getTime()) / (1000 * 60 * 60 * 24))
      const totalAmount = nights * selectedRoom.value.pricePerDay

      await axios.post('https://localhost:7091/api/payment', {
        bookingId: bookingRes.data.id,
        amount: totalAmount,
        paymentDate: new Date(),
        paymentMethodId: PaymentMethod.Karta
      })

      await axios.put(
        `https://localhost:7091/api/room/status/${selectedRoom.value.id}`,
        { status: 1 },
        { withCredentials: true }
      )

      toast.add({ severity: 'success', summary: 'Sukces', detail: 'Rezerwacja utworzona', life: 3000 })
      showForm.value = false
      handleSearch()
    } catch (err) {
      toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się zarezerwować pokoju', life: 3000 })
    }
  }
</script>

<style scoped>
  .p-calendar,
  .p-dropdown {
    border: 1px solid #ccc;
    border-radius: 0.375rem;
    padding-left: 0.75rem;
  }
</style>
