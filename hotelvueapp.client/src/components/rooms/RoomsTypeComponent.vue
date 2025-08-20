<template>
  <div class="mx-auto max-w-5xl px-4 py-6">
    <h2 class="text-xl font-bold mb-4">🛏️ Rodzaje pokoi</h2>

    <div class="mb-4 text-right">
      <Button label="Dodaj nowy" icon="pi pi-plus" class="bg-blue-600 text-white" @click="openAddDialog" />
    </div>

    <DataTable :value="roomTypes" dataKey="id">
      <Column field="name" header="Nazwa" />
      <Column field="pricePerDay" header="Cena (zł)" />
      <Column field="bedCount" header="Łóżka" />
      <Column field="bedType" header="Typ łóżka" />
      <Column field="roomSize" header="Rozmiar pokoju" />
      <Column field="isWifi" header="Wi-Fi">
        <template #body="{ data }">
          {{ data.isWifi ? '✔️' : '❌' }}
        </template>
      </Column>
      <Column field="isTV" header="TV">
        <template #body="{ data }">
          {{ data.isTV ? '✔️' : '❌' }}
        </template>
      </Column>
      <Column header="Akcje">
        <template #body="{ data }">
          <div class="flex gap-2">
            <Button icon="pi pi-pencil" severity="info" rounded @click="editType(data)" />
            <Button icon="pi pi-trash" severity="danger" rounded @click="confirmDelete(data)" />
          </div>
        </template>
      </Column>
    </DataTable>


    <Dialog v-model:visible="showAddDialog" modal header="Rodzaj pokoju" :style="{ width: '500px' }">
      <div class="flex flex-col gap-3">
        <InputText v-model="form.name" placeholder="Nazwa" />
        <InputNumber v-model="form.pricePerDay" placeholder="Cena za dzień" mode="decimal" />
        <InputText v-model="form.roomSize" placeholder="Rozmiar pokoju (np. 25m²)" />
        <InputNumber v-model="form.bedCount" placeholder="Liczba łóżek" :min="1" />

        <Dropdown v-model="form.bedType" :options="bedTypeOptions" optionLabel="label" optionValue="value" placeholder="Typ łóżka" />
        <Textarea v-model="form.description" placeholder="Opis pokoju" autoResize />

        <h3 class="font-semibold">Linki do zdjęć</h3>
        <InputText v-model="form.image1" placeholder="Link do zdjęcia 1" />
        <InputText v-model="form.image2" placeholder="Link do zdjęcia 2" />
        <InputText v-model="form.image3" placeholder="Link do zdjęcia 3" />
        <InputText v-model="form.image4" placeholder="Link do zdjęcia 4" />
        <InputText v-model="form.image5" placeholder="Link do zdjęcia 5" />

        <div class="grid grid-cols-2 gap-2">
          <div v-for="option in featureOptions" :key="option.key" class="flex items-center gap-2">
            <Checkbox v-model="form[option.key]" :binary="true" />
            <label>{{ option.label }}</label>
          </div>
        </div>

        <div class="flex justify-end gap-2 pt-4">
          <Button label="Anuluj" text @click="showAddDialog = false" />
          <Button label="Zapisz" icon="pi pi-check" @click="saveType" />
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
  import InputText from 'primevue/inputtext'
  import InputNumber from 'primevue/inputnumber'
  import Textarea from 'primevue/textarea'
  import Dropdown from 'primevue/dropdown'
  import Checkbox from 'primevue/checkbox'
  import Button from 'primevue/button'
  import Dialog from 'primevue/dialog'
  import ConfirmDialog from 'primevue/confirmdialog'
  import Toast from 'primevue/toast'

  import { useConfirm } from 'primevue/useconfirm'
  import { useToast } from 'primevue/usetoast'

  const roomTypes = ref([])
  const showAddDialog = ref(false)
  const isEditing = ref(false)

  const form = ref({
    id: 0,
    name: '',
    pricePerDay: 0,
    roomSize: '',
    bedCount: 1,
    bedType: null,
    description: '',
    isTV: false,
    isAirConditioning: false,
    isWifi: false,
    isMinibar: false,
    isBalcony: false,
    isSafe: false,
      image1: '',
      image2: '',
      image3: '',
      image4: '',
      image5: ''
  })

  const toast = useToast()
  const confirm = useConfirm()

  const bedTypeOptions = [
    { label: 'Pojedyncze', value: 0 },
    { label: 'Podwójne', value: 1 },
    { label: 'Królewskie', value: 2 }
  ]

  const featureOptions = [
    { key: 'isTV', label: 'TV' },
    { key: 'isWifi', label: 'Wi-Fi' },
    { key: 'isAirConditioning', label: 'Klimatyzacja' },
    { key: 'isMinibar', label: 'Minibar' },
    { key: 'isBalcony', label: 'Balkon' },
    { key: 'isSafe', label: 'Sejf' }
  ]

  const fetchRoomTypes = async () => {
    const res = await axios.get('https://localhost:7091/api/roomtypes', { withCredentials: true })
    roomTypes.value = res.data
  }

  onMounted(fetchRoomTypes)

  const openAddDialog = () => {
    resetForm()
    showAddDialog.value = true
  }

  const resetForm = () => {
    form.value = {
      id: 0,
      name: '',
      pricePerDay: 0,
      roomSize: '',
      bedCount: 1,
      bedType: null,
      description: '',
      isTV: false,
      isAirConditioning: false,
      isWifi: false,
      isMinibar: false,
      isBalcony: false,
      isSafe: false,
        image1: '',
        image2: '',
        image3: '',
        image4: '',
        image5: ''
    }
  }

  const saveType = async () => {
    try {
      if (form.value.id) {
        await axios.put(`https://localhost:7091/api/roomtypes/${form.value.id}`, form.value, { withCredentials: true })
        toast.add({ severity: 'success', summary: 'Zaktualizowano', detail: 'Rodzaj pokoju zaktualizowany', life: 3000 })
      } else {
        await axios.post('https://localhost:7091/api/roomtypes', form.value, { withCredentials: true })
        toast.add({ severity: 'success', summary: 'Dodano', detail: 'Nowy rodzaj pokoju dodany', life: 3000 })
      }
      showAddDialog.value = false
      await fetchRoomTypes()
    } catch (err) {
      console.error('Błąd:', err)
      toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się zapisać danych', life: 3000 })
    }
  }

  const editType = (type: any) => {
    form.value = { ...type }
    showAddDialog.value = true
  }

  const confirmDelete = (type: any) => {
    confirm.require({
      message: `Czy na pewno chcesz usunąć '${type.name}'?`,
      header: 'Potwierdzenie',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Tak',
      rejectLabel: 'Nie',
      acceptClass: 'p-button-danger',
      accept: async () => {
        try {
          await axios.delete(`https://localhost:7091/api/roomtypes/${type.id}`, { withCredentials: true })
          toast.add({ severity: 'success', summary: 'Usunięto', detail: 'Rodzaj pokoju usunięty', life: 3000 })
          await fetchRoomTypes()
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
  .p-dialog .p-dropdown,
  .p-dialog .p-textarea {
    width: 100%;
  }
</style>
