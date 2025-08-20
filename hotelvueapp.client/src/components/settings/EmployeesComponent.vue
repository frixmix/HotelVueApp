<template>
  <div class="mx-auto max-w-5xl px-4 py-6">
    <h2 class="text-xl font-bold mb-4">Pracownicy</h2>

    <div class="mb-4 text-right">
      <Button label="Dodaj pracownika" icon="pi pi-plus" class="bg-blue-600 text-white" @click="openAddDialog" />
    </div>

    <DataTable :value="employees" dataKey="id" responsiveLayout="scroll">
      <Column header="Zdjęcie">
        <template #body="{ data }">
          <img :src="data.picture" class="h-14 w-14 object-cover rounded-full border" v-if="data.picture" />
          <div v-else class="h-14 w-14 rounded-full bg-gray-200 flex items-center justify-center text-gray-500">Brak</div>
        </template>
      </Column>
      <Column field="firstName" header="Imię" />
      <Column field="lastName" header="Nazwisko" />
      <Column field="role" header="Rola" />
      <Column field="email" header="Email" />
      <Column header="Akcje">
        <template #body="{ data }">
          <div class="flex gap-2">
            <Button icon="pi pi-pencil" severity="info" rounded @click="editEmployee(data)" />
            <Button icon="pi pi-trash" severity="danger" rounded @click="confirmDelete(data)" />
          </div>
        </template>
      </Column>
    </DataTable>

    <Dialog v-model:visible="showDialog" modal header="Pracownik" :style="{ width: '500px' }">
      <div class="flex flex-col gap-3">
        <InputText v-model="form.firstName" placeholder="Imię" />
        <InputText v-model="form.lastName" placeholder="Nazwisko" />
        <InputText v-model="form.email" placeholder="Email" />
        <InputText v-model="form.picture" placeholder="Link do zdjęcia" />
        <Dropdown v-model="form.role"
                  :options="roleOptions"
                  optionLabel="label"
                  optionValue="value"
                  placeholder="Rola pracownika" />
        <InputText v-model="form.password" type="password" placeholder="Hasło" />

        <div class="flex justify-end gap-2 pt-4">
          <Button label="Anuluj" text @click="showDialog = false" />
          <Button label="Zapisz" icon="pi pi-check" @click="saveEmployee" />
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
  import Dropdown from 'primevue/dropdown'

  import { useConfirm } from 'primevue/useconfirm'
  import { useToast } from 'primevue/usetoast'

  const employees = ref([])
  const showDialog = ref(false)
  const isEditing = ref(false)

  const form = ref({
    id: 0,
    firstName: '',
    lastName: '',
    email: '',
    picture: '',
    password: '',
    role: 'Pracownik'
  })

  const toast = useToast()
  const confirm = useConfirm()

  const fetchEmployees = async () => {
    const res = await axios.get('https://localhost:7091/api/employee', { withCredentials: true })
    employees.value = res.data
  }

  onMounted(fetchEmployees)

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
      picture: '',
      password: '',
      role: 'Pracownik'
    }
  }

  const roleOptions = [
    { label: 'Pracownik', value: 'Pracownik' },
    { label: 'Manager', value: 'Manager' },
    { label: 'Admin', value: 'Admin' }
  ]

  const saveEmployee = async () => {
    try {
      const existingEmail = employees.value.find(
        (e: any) =>
          e.email.toLowerCase() === form.value.email.toLowerCase() &&
          e.id !== form.value.id
      )

      if (existingEmail) {
        toast.add({
          severity: 'warn',
          summary: 'Adres e-mail zajęty',
          detail: 'Użytkownik z tym adresem e-mail już istnieje.',
          life: 4000
        })
        return
      }

      const data = { ...form.value }
      if (!data.password) delete data.password

      if (form.value.id) {
        await axios.put(`https://localhost:7091/api/employee/${form.value.id}`, data, { withCredentials: true })
        toast.add({ severity: 'success', summary: 'Zaktualizowano', detail: 'Pracownik zaktualizowany', life: 3000 })
      } else {
        await axios.post('https://localhost:7091/api/employee', data, { withCredentials: true })
        toast.add({ severity: 'success', summary: 'Dodano', detail: 'Pracownik dodany', life: 3000 })
      }

      showDialog.value = false
      await fetchEmployees()
    } catch (err) {
      console.error('Błąd:', err)
      toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się zapisać danych', life: 3000 })
    }
  }

  const editEmployee = (emp: any) => {
    form.value = { ...emp, password: '' }
    showDialog.value = true
  }

  const confirmDelete = (emp: any) => {
    confirm.require({
      message: `Czy na pewno chcesz usunąć '${emp.firstName} ${emp.lastName}'?`,
      header: 'Potwierdzenie',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Tak',
      rejectLabel: 'Nie',
      acceptClass: 'p-button-danger',
      accept: async () => {
        try {
          await axios.delete(`https://localhost:7091/api/employee/${emp.id}`, { withCredentials: true })
          toast.add({ severity: 'success', summary: 'Usunięto', detail: 'Pracownik usunięty', life: 3000 })
          await fetchEmployees()
        } catch (err) {
          toast.add({ severity: 'error', summary: 'Błąd', detail: 'Nie udało się usunąć', life: 3000 })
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
