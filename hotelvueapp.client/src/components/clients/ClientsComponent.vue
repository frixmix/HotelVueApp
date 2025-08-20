<template>
  <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-6">
    <div class="flex justify-between items-center mb-4">
      <h2 class="text-xl font-semibold text-gray-800">👤 Klienci</h2>
      <Button label="Dodaj klienta" icon="pi pi-plus" class="bg-blue-600 text-white" @click="openAddDialog" />
    </div>

    <DataTable :value="clients" dataKey="id" tableStyle="min-width: 100%">
      <Column field="firstName" header="Imię" />
      <Column field="lastName" header="Nazwisko" />
      <Column field="email" header="Email" />
      <Column field="phone" header="Telefon" />
      <Column field="pesel" header="PESEL" />
      <Column header="Akcje" style="width: 160px">
        <template #body="{ data }">
          <div class="flex justify-center gap-2">
            <Button icon="pi pi-pencil" severity="info" rounded @click="editClient(data)" />
            <Button icon="pi pi-trash" severity="danger" rounded @click="confirmDelete(data)" />
          </div>
        </template>
      </Column>
    </DataTable>

    <Dialog v-model:visible="showDialog" modal header="Klient" :style="{ width: '500px' }">
      <div class="flex flex-col gap-4">
        <InputText v-model="form.firstName" placeholder="Imię" />
        <InputText v-model="form.lastName" placeholder="Nazwisko" />
        <InputText v-model="form.email" placeholder="Email" />
        <InputText v-model="form.phone" placeholder="Telefon" />
        <InputText v-model="form.pesel" placeholder="PESEL" />

        <div class="flex justify-end gap-2 pt-4">
          <Button label="Anuluj" text @click="showDialog = false" />
          <Button label="Zapisz" icon="pi pi-check" @click="saveClient" />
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
  import Button from 'primevue/button'
  import Dialog from 'primevue/dialog'
  import ConfirmDialog from 'primevue/confirmdialog'
  import Toast from 'primevue/toast'

  import { useConfirm } from 'primevue/useconfirm'
  import { useToast } from 'primevue/usetoast'

  const clients = ref([])
  const showDialog = ref(false)
  const form = ref({
    id: 0,
    firstName: '',
    lastName: '',
    email: '',
    phone: '',
    pesel: ''
  })

  const toast = useToast()
  const confirm = useConfirm()

  const fetchClients = async () => {
    const res = await axios.get('https://localhost:7091/api/client', { withCredentials: true })
    clients.value = res.data
  }

  onMounted(fetchClients)

  const openAddDialog = () => {
    resetForm()
    showDialog.value = true
  }

  const resetForm = () => {
    form.value = {
      id: 0,
      firstName: '',
      lastName: '',
      email: '',
      phone: '',
      pesel: ''
    }
  }

  const saveClient = async () => {
    try {
      if (form.value.id) {
        const { id, ...dto } = form.value
        await axios.put(`https://localhost:7091/api/client/${id}`, dto, { withCredentials: true })
        toast.add({ severity: 'success', summary: 'Zapisano', detail: 'Klient zaktualizowany', life: 3000 })
      } else {
        await axios.post('https://localhost:7091/api/client', form.value, { withCredentials: true })
        toast.add({ severity: 'success', summary: 'Dodano', detail: 'Klient dodany', life: 3000 })
      }
      showDialog.value = false
      await fetchClients()
    } catch (err) {
      console.error('Błąd:', err)
      toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się zapisać klienta', life: 3000 })
    }
  }


  const editClient = (client: any) => {
    form.value = { ...client }
    showDialog.value = true
  }

  const confirmDelete = (client: any) => {
    confirm.require({
      message: `Czy na pewno chcesz usunąć klienta ${client.firstName} ${client.lastName}?`,
      header: 'Potwierdzenie',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Tak',
      rejectLabel: 'Nie',
      acceptClass: 'p-button-danger',
      accept: async () => {
        try {
          await axios.delete(`https://localhost:7091/api/client/${client.id}`, { withCredentials: true })
          toast.add({ severity: 'success', summary: 'Usunięto', detail: 'Klient usunięty', life: 3000 })
          await fetchClients()
        } catch (err) {
          toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się usunąć klienta', life: 3000 })
        }
      }
    })
  }
</script>

<style scoped>
  .p-dialog .p-inputtext {
    width: 100%;
  }
</style>
