<template>
  <div>
    <Navbar />
    <main class="p-4">
      <router-view />
    </main>

  </div>
</template>

<script setup lang="ts">
import Navbar from '@/components/NavbarComponent.vue'
</script>
