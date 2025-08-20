<template>
  <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-6">
    <div class="flex justify-between items-center mb-4">
      <h2 class="text-xl font-semibold text-gray-800">📅 Rezerwacje</h2>
      <!--<Button label="Dodaj rezerwację" icon="pi pi-plus" class="bg-blue-600 text-white" @click="openAddDialog" />-->
    </div>

    <DataTable :value="bookings" dataKey="id" tableStyle="min-width: 100%">
      <Column field="clientFullName" header="Klient" />
      <Column field="roomNumber" header="Numer Pokoju" />
      <Column field="checkInDate" header="Zameldowanie">
        <template #body="{ data }">
          {{ new Date(data.checkInDate).toLocaleDateString() }}
        </template>
      </Column>
      <Column field="checkOutDate" header="Wymeldowanie">
        <template #body="{ data }">
          {{ new Date(data.checkOutDate).toLocaleDateString() }}
        </template>
      </Column>
      <Column field="status" header="Status" />
      <Column header="Akcje" style="width: 160px">
        <template #body="{ data }">
          <div class="flex justify-center gap-2">
            <Button icon="pi pi-eye" severity="help" rounded @click="viewDetails(data)" />
            <Button icon="pi pi-pencil" severity="info" rounded @click="editBooking(data)" />
            <Button icon="pi pi-trash" severity="danger" rounded @click="confirmDelete(data)" />
          </div>
        </template>
      </Column>
    </DataTable>

    <Dialog v-model:visible="showDialog" modal header="Rezerwacja" :style="{ width: '500px' }">
      <div class="flex flex-col gap-4">
        <InputNumber v-model="form.clientId" placeholder="ID Klienta" />
        <InputNumber v-model="form.roomNumber" placeholder="Nr Pokoju" />
        <Calendar v-model="form.checkInDate" placeholder="Data zameldowania" showIcon />
        <Calendar v-model="form.checkOutDate" placeholder="Data wymeldowania" showIcon />
        <Dropdown v-model="form.status" :options="statusOptions" optionLabel="label" optionValue="value" placeholder="Status" />

        <div class="flex justify-end gap-2 pt-2">
          <Button label="Anuluj" text @click="showDialog = false" />
          <Button label="Zapisz" icon="pi pi-check" @click="saveBooking" />
        </div>
      </div>
    </Dialog>

    <ConfirmDialog />
    <Toast />
  </div>
</template>


<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import axios from 'axios'
  import DataTable from 'primevue/datatable'
  import Column from 'primevue/column'
  import InputNumber from 'primevue/inputnumber'
  import Calendar from 'primevue/calendar'
  import Dropdown from 'primevue/dropdown'
  import Button from 'primevue/button'
  import Dialog from 'primevue/dialog'
  import ConfirmDialog from 'primevue/confirmdialog'
  import Toast from 'primevue/toast'
  import { useConfirm } from 'primevue/useconfirm'
  import { useToast } from 'primevue/usetoast'
  import { useRouter } from 'vue-router'

  const router = useRouter()
  const bookings = ref([])
  const showDialog = ref(false)
  const form = ref({
    id: 0,
    clientId: 0,
    roomId: 0,
    checkInDate: new Date(),
    checkOutDate: new Date(),
    status: 'Oczekujący'
  })

  const statusOptions = [
    { label: 'Oczekujący', value: 0 },
    { label: 'Potwierdzony', value: 1 },
    { label: 'Anulowany', value: 2 },
    { label: 'Zakończony', value: 3 }
  ]

  const toast = useToast()
  const confirm = useConfirm()

  const fetchBookings = async () => {
    const res = await axios.get('https://localhost:7091/api/booking', { withCredentials: true })
    bookings.value = res.data
  }

  onMounted(fetchBookings)

  //const openAddDialog = () => {
  //  resetForm()
  //  showDialog.value = true
  //}

  const viewDetails = (booking: any) => {
    if (!booking || !booking.id) {
      console.warn('Brak ID rezerwacji:', booking)
      return
    }
    router.push(`/booking/bookingdetails/${booking.id}`)
  }


  const resetForm = () => {
    form.value = {
      id: 0,
      clientId: 0,
      roomId: 0,
      checkInDate: new Date(),
      checkOutDate: new Date(),
      status: 'Oczekujący'
    }
  }

  const saveBooking = async () => {
    try {
      const payload = { ...form.value }
      if (form.value.id) {
        await axios.put(`https://localhost:7091/api/booking/${form.value.id}`, payload, { withCredentials: true })
        toast.add({ severity: 'success', summary: 'Zaktualizowano', detail: 'Rezerwacja zaktualizowana', life: 3000 })
      } else {
        await axios.post('https://localhost:7091/api/booking', payload, { withCredentials: true })
        toast.add({ severity: 'success', summary: 'Dodano', detail: 'Rezerwacja dodana', life: 3000 })
      }
      showDialog.value = false
      await fetchBookings()
    } catch (err) {
      console.error('❌ Błąd:', err)
      toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się zapisać rezerwacji', life: 3000 })
    }
  }

  const editBooking = (booking: any) => {
    form.value = { ...booking }
    showDialog.value = true
  }

  const confirmDelete = (booking: any) => {
    confirm.require({
      message: `Czy na pewno chcesz usunąć rezerwację o nr ID ${booking.id}?`,
      header: 'Potwierdzenie',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Tak',
      rejectLabel: 'Nie',
      acceptClass: 'p-button-danger',
      accept: async () => {
        try {
          await axios.delete(`https://localhost:7091/api/booking/${booking.id}`, { withCredentials: true })
          toast.add({ severity: 'success', summary: 'Usunięto', detail: 'Rezerwacja usunięta', life: 3000 })
          await fetchBookings()
        } catch (err) {
          toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się usunąć', life: 3000 })
        }
      }
    })
  }
</script>

<style scoped>
  .p-dialog .p-inputtext,
  .p-dialog .p-inputnumber,
  .p-dialog .p-calendar,
  .p-dialog .p-dropdown {
    width: 100%;
  }
</style>
