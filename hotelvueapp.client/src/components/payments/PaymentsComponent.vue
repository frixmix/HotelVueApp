<template>
  <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-6">
    <h2 class="text-xl font-bold mb-4">💳 Lista płatności</h2>

    <DataTable :value="payments" dataKey="id" responsiveLayout="scroll">
      <Column field="id" header="ID" />
      <Column field="bookingId" header="Rezerwacja">
        <template #body="{ data }">
          #{{ data.bookingId }}
        </template>
      </Column>
      <Column field="clientFullName" header="Klient" />
      <Column field="pesel" header="PESEL" />
      <Column field="amount" header="Kwota (zł)">
        <template #body="{ data }">
          {{ data.amount.toFixed(2) }} zł
        </template>
      </Column>
      <Column field="paymentDate" header="Data płatności">
        <template #body="{ data }">
          {{ new Date(data.paymentDate).toLocaleDateString() }}
        </template>
      </Column>
      <Column field="paymentMethodName" header="Metoda płatności" />
    </DataTable>
  </div>
</template>

<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import axios from 'axios'

  import DataTable from 'primevue/datatable'
  import Column from 'primevue/column'

  const payments = ref([])

  const fetchPayments = async () => {
    try {
      const res = await axios.get('https://localhost:7091/api/payment', {
        withCredentials: true
      })
      payments.value = res.data
    } catch (err) {
      console.error('Błąd podczas pobierania płatności:', err)
    }
  }

  onMounted(fetchPayments)
</script>
