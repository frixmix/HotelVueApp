<template>
  <div class="p-4">
    <h2 class="text-lg font-bold mb-4">Dodaj nowy pokój</h2>
    <form @submit.prevent="submitRoom">
      <div class="mb-2">
        <label>Numer pokoju:</label>
        <input v-model="room.number" type="text" class="border p-1 w-full" required />
      </div>

      <div class="mb-2">
        <label>Piętro:</label>
        <input v-model.number="room.floor" type="number" class="border p-1 w-full" required />
      </div>

      <div class="mb-2">
        <label>Typ pokoju (ID):</label>
        <input v-model.number="room.roomTypeId" type="number" class="border p-1 w-full" required />
      </div>

      <div class="mb-2">
        <label>Status pokoju:</label>
        <select v-model="room.status" class="border p-1 w-full">
          <option value="Available">Available</option>
          <option value="Occupied">Occupied</option>
          <option value="Maintenance">Maintenance</option>
        </select>
      </div>

      <button type="submit" class="bg-blue-600 text-white px-4 py-2 mt-2">Zapisz</button>
    </form>

    <div v-if="responseMsg" class="mt-4 text-green-600">{{ responseMsg }}</div>
    <div v-if="errorMsg" class="mt-4 text-red-600">{{ errorMsg }}</div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref } from 'vue'
import axios from 'axios'

interface Room {
  number: string
  floor: number
  roomTypeId: number
  status: 'Available' | 'Occupied' | 'Maintenance'
}

export default defineComponent({
  name: 'AddRoom',
  setup() {
    const room = ref<Room>({
      number: '',
      floor: 1,
      roomTypeId: 1,
      status: 'Available',
    })

    const responseMsg = ref('')
    const errorMsg = ref('')

    const submitRoom = async () => {
      try {
        const res = await axios.post('https://localhost:7091/api/room', room.value)
        responseMsg.value = `Pokój dodany! ID: ${res.data.id}`
        errorMsg.value = ''
      } catch (err: any) {
        console.error('Blad:', err);
        if (err.response) {
          console.error('Status:', err.response.status);
          console.error('Data:', err.response.data); 
        }
      }
    }

    return {
      room,
      responseMsg,
      errorMsg,
      submitRoom,
    }
  },
})
</script>
