<template>
  <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-6">
    <div class="flex justify-between items-center mb-4">
      <h3 class="text-lg font-semibold text-gray-800">🛏️ Lista pokoi</h3>
      <div class="flex gap-2">
        <Button v-if="role === 'Admin' || role === 'Manager'"
                label="Dodaj pokój"
                icon="pi pi-plus"
                text
                @click="createRoom" />
        <Button icon="pi pi-plus" label="Rozwiń wszystko" text @click="expandAll" />
        <Button icon="pi pi-minus" label="Zwiń wszystko" text @click="collapseAll" />
      </div>
    </div>

    <DataTable v-model:expandedRows="expandedRows" :value="rooms" dataKey="id" tableStyle="min-width: 100%">
      <Column expander style="width: 3rem" />
      <Column field="number" header="Numer pokoju" />
      <Column field="floor" header="Piętro" />
      <Column field="roomTypeName" header="Typ pokoju" />
      <Column field="pricePerDay" header="Cena / dzień (zł)" />
      <Column field="status" header="Status">
        <template #body="slotProps">
          <Tag :value="slotProps.data.status" :severity="getStatusSeverity(slotProps.data.status)" />
        </template>
      </Column>
      <Column v-if="role === 'Admin' || role === 'Manager'" header="Akcje" style="width: 150px; text-align: center">
        <template #body="slotProps">
          <div class="flex justify-center gap-2">
            <Button icon="pi pi-pencil" severity="info" rounded @click="editRoom(slotProps.data)" />
            <Button icon="pi pi-trash" severity="danger" rounded @click="confirmDeleteRoom(slotProps.data)" />
          </div>
        </template>
      </Column>

      <template #expansion="slotProps">
        <div class="p-4 bg-gray-50 rounded-md">
          <h4 class="text-md font-semibold mb-2 text-gray-700">
            Szczegóły pokoju nr {{ slotProps.data.number }}
          </h4>

          <div class="mb-2 text-sm text-gray-700">
            <p><strong>Piętro:</strong> {{ slotProps.data.floor }}</p>
            <p><strong>Typ pokoju:</strong> {{ slotProps.data.roomTypeName }}</p>
            <p><strong>Opis:</strong> {{ slotProps.data.fullRoomType.description }}</p>
            <p><strong>Rozmiar:</strong> {{ slotProps.data.fullRoomType.roomSize }} m²</p>
            <p><strong>Łóżka:</strong> {{ slotProps.data.fullRoomType.bedCount }} x {{ formatBedType(slotProps.data.fullRoomType.bedType) }}</p>
          </div>

          <div class="mb-2">
            <strong>Wyposażenie:</strong>
            <ul class="list-disc list-inside ml-4 text-sm">
              <li v-if="slotProps.data.fullRoomType.isTV">📺 TV</li>
              <li v-if="slotProps.data.fullRoomType.isWifi">📶 Wi-Fi</li>
              <li v-if="slotProps.data.fullRoomType.isAirConditioning">❄️ Klimatyzacja</li>
              <li v-if="slotProps.data.fullRoomType.isMinibar">🍸 Minibar</li>
              <li v-if="slotProps.data.fullRoomType.isBalcony">🌇 Balkon</li>
              <li v-if="slotProps.data.fullRoomType.isSafe">🔐 Sejf</li>
            </ul>
          </div>

          <Carousel :value="getImages(slotProps.data)"
                    :numVisible="3"
                    :numScroll="1"
                    circular
                    :responsiveOptions="[
                      { breakpoint: '1024px', numVisible: 2 },
                      { breakpoint: '600px', numVisible: 1 }
                    ]"
                    class="mt-6"
                    style="max-width: 100%; margin: 0 auto">
            <template #item="slot">
              <div class="px-2">
                <img :src="slot.data" class="w-full h-56 object-cover rounded-lg shadow-md" />
              </div>
            </template>
          </Carousel>
        </div>
      </template>
    </DataTable>

    <Dialog v-model:visible="editDialogVisible" :header="isEditMode ? 'Edytuj pokój' : 'Dodaj pokój'" modal :style="{ width: '400px' }">
      <div class="flex flex-col gap-4">
        <label>Numer pokoju</label>
        <InputText v-model="editedRoom.number" />

        <label>Piętro</label>
        <InputNumber v-model="editedRoom.floor" />

        <label>Typ pokoju</label>
        <Dropdown v-model="editedRoom.roomTypeId"
                  :options="roomTypes"
                  optionLabel="name"
                  optionValue="id"
                  placeholder="Wybierz typ"
                  class="w-full" />

        <label>Status</label>
        <Dropdown v-model="editedRoom.status"
                  :options="roomStatusOptions"
                  optionLabel="label"
                  optionValue="value"
                  placeholder="Wybierz status"
                  class="w-full" />

        <div class="flex justify-end gap-2 mt-4">
          <Button label="Anuluj" text @click="editDialogVisible = false" />
          <Button label="Zapisz" icon="pi pi-check" @click="saveRoom" />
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
  import Tag from 'primevue/tag'
  import Button from 'primevue/button'
  import Dialog from 'primevue/dialog'
  import InputText from 'primevue/inputtext'
  import InputNumber from 'primevue/inputnumber'
  import Dropdown from 'primevue/dropdown'
  import ConfirmDialog from 'primevue/confirmdialog'
  import Toast from 'primevue/toast'
  import Carousel from 'primevue/carousel'
  import { useConfirm } from 'primevue/useconfirm'
  import { useToast } from 'primevue/usetoast'

  const rooms = ref([])
  const roomTypes = ref([])
  const expandedRows = ref([])
  const confirm = useConfirm()
  const toast = useToast()

  const editDialogVisible = ref(false)
  const editedRoom = ref<any>({})
  const isEditMode = ref(false)
  const role = ref('')

  const roomStatusOptions = [
    { label: 'Dostępny', value: 'Dostępny' },
    { label: 'Zajęty', value: 'Zajęty' },
    { label: 'Sprzątanie', value: 'Sprzątanie' }
  ]

  onMounted(async () => {
    try {
      const res = await axios.get('https://localhost:7091/api/auth/me', { withCredentials: true })
      role.value = res.data.role
    } catch {
      role.value = ''
    }

    const [roomRes, typesRes, bookingsRes] = await Promise.all([
      axios.get('https://localhost:7091/api/room', { withCredentials: true }),
      axios.get('https://localhost:7091/api/roomtypes', { withCredentials: true }),
      axios.get('https://localhost:7091/api/booking', { withCredentials: true })
    ])

    const today = new Date()
    today.setHours(0, 0, 0, 0)

    const bookings = bookingsRes.data

    rooms.value = roomRes.data.map(room => {
      const isOccupiedToday = bookings.some(b => {
        if (
          b.roomId !== room.id ||
          b.status === 'Anulowany' // dodalem status
        ) return false

        const checkIn = new Date(b.checkInDate)
        const checkOut = new Date(b.checkOutDate)
        const todayDate = today.toISOString().split('T')[0]
        return checkIn.toISOString().split('T')[0] <= todayDate &&
          todayDate < checkOut.toISOString().split('T')[0]
      })

      return {
        ...room,
        status: isOccupiedToday ? 'Zajęty' : (room.status === 'Zajęty' ? 'Dostępny' : room.status),
        fullRoomType: typesRes.data.find(t => t.id === room.roomTypeId) || {}
      }
    })

    roomTypes.value = typesRes.data
  })

  const expandAll = () => {
    expandedRows.value = [...rooms.value]
  }

  const collapseAll = () => {
    expandedRows.value = []
  }

  const formatBedType = (bedType: number | null | undefined) => {
    switch (bedType) {
      case 0: return 'pojedyncze'
      case 1: return 'podwójne'
      case 2: return 'królewskie'
      default: return ''
    }
  }

  const getStatusSeverity = (status: string) => {
    switch (status.toLowerCase()) {
      case 'dostępny': return 'success'
      case 'zajęty': return 'danger'
      case 'sprzątanie': return 'warning'
      default: return 'info'
    }
  }

  const createRoom = () => {
    if (role.value !== 'Admin' && role.value !== 'Manager') return
    editedRoom.value = {
      number: '',
      floor: 1,
      roomTypeId: roomTypes.value[0]?.id || null,
      status: 'Dostępny'
    }
    isEditMode.value = false
    editDialogVisible.value = true
  }

  const editRoom = (room: any) => {
    if (role.value !== 'Admin' && role.value !== 'Manager') return
    editedRoom.value = {
      id: room.id,
      number: room.number,
      floor: room.floor,
      roomTypeId: room.roomTypeId,
      status: typeof room.status === 'string' ? room.status : room.status.toString()
    }
    isEditMode.value = true
    editDialogVisible.value = true
  }

  const saveRoom = async () => {
    if (role.value !== 'Admin' && role.value !== 'Manager') return

    const payload = {
      id: editedRoom.value.id,
      number: editedRoom.value.number,
      floor: editedRoom.value.floor,
      roomTypeId: editedRoom.value.roomTypeId,
      roomStatus: editedRoom.value.status
    }

    try {
      if (isEditMode.value) {
        await axios.put(`https://localhost:7091/api/room/${payload.id}`, payload, { withCredentials: true })
        const index = rooms.value.findIndex(r => r.id === payload.id)
        if (index !== -1) rooms.value[index] = { ...rooms.value[index], ...editedRoom.value }
      } else {
        const res = await axios.post(`https://localhost:7091/api/room`, payload, { withCredentials: true })
        rooms.value.push(res.data)
      }

      toast.add({
        severity: 'success',
        summary: isEditMode.value ? 'Zaktualizowano' : 'Dodano',
        detail: isEditMode.value ? 'Pokój został zaktualizowany' : 'Pokój został dodany',
        life: 3000
      })

      editDialogVisible.value = false
    } catch (err: any) {
      console.error('Błąd zapisu:', err)
      toast.add({
        severity: 'error',
        summary: 'Błąd',
        detail: 'Nie udało się zapisać pokoju',
        life: 3000
      })
    }
  }

  const confirmDeleteRoom = (room: any) => {
    if (role.value !== 'Admin' && role.value !== 'Manager') return

    confirm.require({
      message: `Czy na pewno chcesz usunąć pokój nr ${room.number}?`,
      header: 'Potwierdzenie usunięcia',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Tak',
      rejectLabel: 'Nie',
      acceptClass: 'p-button-danger',
      accept: async () => {
        try {
          await axios.delete(`https://localhost:7091/api/room/${room.id}`, { withCredentials: true })
          rooms.value = rooms.value.filter(r => r.id !== room.id)
          toast.add({ severity: 'success', summary: 'Usunięto', detail: 'Pokój został usunięty', life: 3000 })
        } catch {
          toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się usunąć pokoju', life: 3000 })
        }
      }
    })
  }

  const getImages = (room: any): string[] => {
    return [room.image1, room.image2, room.image3, room.fullRoomType?.image4, room.fullRoomType?.image5]
      .filter(img => !!img)
  }
</script>
