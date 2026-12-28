<script setup>
import { ref, watch } from 'vue'
import { RouterLink, RouterView, useRoute, useRouter } from 'vue-router'

const route = useRoute()
const router = useRouter()
const loggedIn = ref(false)
watch(() => route.fullPath, () => (loggedIn.value = !!localStorage.getItem('token')), { immediate: true })

function logout() {
  localStorage.removeItem('token')
  loggedIn.value = false
  router.push('/login')
}
</script>

<template>
  <nav class="topbar">
    <RouterLink to="/" class="brand">PageToOwn</RouterLink>
    <div>
      <RouterLink to="/">Books</RouterLink>
      <RouterLink to="/rental">My rentals</RouterLink>
      <button v-if="loggedIn" @click="logout">Log out</button>
      <RouterLink v-else to="/login">Log in</RouterLink>
    </div>
  </nav>
  <RouterView :key="route.path" />
</template>

<style>
@import url('https://fonts.googleapis.com/css2?family=Figtree:wght@400;600&family=Young+Serif&display=swap');
body { margin: 0; background: #f3f6f8; color: #172033; font: 16px/1.5 Figtree, system-ui, sans-serif; }
.topbar { display: flex; flex-wrap: wrap; gap: 12px; justify-content: space-between; align-items: center; padding: 14px 24px; background: #172033; }
.topbar div { display: flex; gap: 20px; align-items: center; font-family: 'Young Serif', Georgia, serif;  }
.topbar a { color: #dbe3ee; text-decoration: none; }
.topbar div a.router-link-exact-active { color: #f2b33d; font-weight: 600; font-family: 'Young Serif', Georgia, serif; }
.topbar .brand { font: 1.6rem 'Young Serif', Georgia, serif; color: #fff; }
</style>