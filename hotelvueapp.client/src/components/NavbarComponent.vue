<script setup lang="ts">
  import {
    Disclosure,
    DisclosureButton,
    DisclosurePanel,
    Menu,
    MenuButton,
    MenuItem,
    MenuItems
  } from '@headlessui/vue'
  import { Bars3Icon, BellIcon, XMarkIcon } from '@heroicons/vue/24/outline'
  import { useRoute, useRouter } from 'vue-router'
  import { onMounted, ref } from 'vue'
  import axios from 'axios'
  import logoUrl from '../assets/logo.png'

  const route = useRoute()
  const router = useRouter()

  const navigation = [
    { name: 'Dashboard', to: '/dashboard' },
    { name: 'Pokoje', to: '/rooms' },
    { name: 'Rezerwacje', to: '/bookings' },
    { name: 'Klienci', to: '/clients' },
    { name: 'Płatności', to: '/payments' }
  ]

  const employee = ref<{ firstName: string, lastName: string, picture?: string } | null>(null)

  onMounted(async () => {
    try {
      const res = await axios.get('https://localhost:7091/api/employee/me', {
        withCredentials: true
      })
      employee.value = res.data
    } catch (err) {
      console.error('Błąd podczas pobierania danych pracownika:', err)
      employee.value = null
    }
  })

  const logout = async () => {
    await axios.post('https://localhost:7091/api/auth/logout', null, {
      withCredentials: true
    })
    router.push('/login')
  }
</script>

<template>
  <Disclosure as="nav" class="bg-white text-gray-800 shadow-sm" v-slot="{ open }">
    <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
      <div class="flex h-16 justify-between items-center">
        <div class="flex items-center sm:hidden">
          <DisclosureButton class="inline-flex items-center justify-center rounded-md p-2 text-gray-500 hover:bg-gray-100 hover:text-gray-800">
            <Bars3Icon v-if="!open" class="w-6 h-6" />
            <XMarkIcon v-else class="w-6 h-6" />
          </DisclosureButton>
        </div>

        <div class="flex items-center">
          <router-link to="/dashboard">
            <img :src="logoUrl" alt="Logo" class="h-25 w-auto" />
          </router-link>
          <div class="hidden sm:flex space-x-4 ml-6">
            <router-link v-for="item in navigation"
                         :key="item.name"
                         :to="item.to"
                         class="rounded-md px-3 py-2 text-sm font-medium"
                         :class="route.path === item.to
                ? 'bg-green-100 text-green-800'
                : 'text-gray-600 hover:bg-gray-100 hover:text-gray-900'">
              {{ item.name }}
            </router-link>
          </div>
        </div>

        <div class="flex items-center gap-3">
          <Menu as="div" class="relative">
            <MenuButton class="flex rounded-full bg-white focus:outline-none">
              <img class="h-8 w-8 rounded-full object-cover"
                   :src="employee?.picture || 'https://via.placeholder.com/80x80.png?text=User'"
                   alt="avatar" />
            </MenuButton>
            <transition enter-active-class="transition ease-out duration-100"
                        enter-from-class="transform opacity-0 scale-95"
                        enter-to-class="transform opacity-100 scale-100"
                        leave-active-class="transition ease-in duration-75"
                        leave-from-class="transform opacity-100 scale-100"
                        leave-to-class="transform opacity-0 scale-95">
              <MenuItems class="absolute right-0 z-10 mt-2 w-48 origin-top-right bg-white rounded-md shadow-lg ring-1 ring-black/5 focus:outline-none">
                <MenuItem v-slot="{ active }">
                  <router-link to="/profile" :class="[active ? 'bg-gray-100' : '', 'block px-4 py-2 text-sm text-gray-700']">
                    Profil
                  </router-link>
                </MenuItem>
                <MenuItem v-if="['Admin', 'Manager'].includes(employee?.role)" v-slot="{ active }">
                  <router-link to="/employees" :class="[active ? 'bg-gray-100' : '', 'block px-4 py-2 text-sm text-gray-700']">
                    Pracownicy
                  </router-link>
                </MenuItem>
                <MenuItem v-if="['Admin', 'Manager'].includes(employee?.role)" v-slot="{ active }">
                  <router-link to="/roomstype" :class="[active ? 'bg-gray-100' : '', 'block px-4 py-2 text-sm text-gray-700']">
                    Rodzaje pokojów
                  </router-link>
                </MenuItem>
                <MenuItem v-slot="{ active }">
                  <button @click="logout" :class="[active ? 'bg-gray-100' : '', 'block w-full text-left px-4 py-2 text-sm text-gray-700']">
                    Wyloguj się
                  </button>
                </MenuItem>
              </MenuItems>
            </transition>
          </Menu>
        </div>
      </div>
    </div>

    <DisclosurePanel class="sm:hidden bg-white text-gray-800">
      <div class="space-y-1 px-2 pt-2 pb-3">
        <router-link v-for="item in navigation"
                     :key="item.name"
                     :to="item.to"
                     class="block rounded-md px-3 py-2 text-base font-medium"
                     :class="route.path === item.to
            ? 'bg-green-100 text-green-800'
            : 'text-gray-600 hover:bg-gray-100 hover:text-gray-900'">
          {{ item.name }}
        </router-link>
      </div>
    </DisclosurePanel>
  </Disclosure>
</template>


