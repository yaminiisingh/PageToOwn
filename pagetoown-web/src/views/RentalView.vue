<script setup>
import { ref, onMounted } from 'vue'
import { authFetch } from '../api'

const rentals = ref([])
const loading = ref(true)
const error = ref('')

async function load() {
  error.value = ''
  try {
    const res = await authFetch('/api/rental')
    if (res.status === 401) error.value = 'Please log in to see your rentals.'
    else if (!res.ok) error.value = 'Rentals could not load.'
    else rentals.value = await res.json()
  } catch {
    error.value = 'Rentals could not load. Check that the API is running.'
  }
  loading.value = false
}

async function returnBook(id) {
  const res = await authFetch(`/api/rental/${id}/return`, { method: 'POST' })
  await load()
  if (!res.ok) error.value = 'The book was not returned.'
}

onMounted(load)
</script>

<template>
  <main class="shelf">
    <h2>My Rentals</h2>
    <p v-if="loading">Loading…</p>
    <p v-else-if="error" class="warn">{{ error }}</p>
    <p class="hint" v-else-if="!rentals.length">No rentals yet.
    <RouterLink to="/">Pick a book</RouterLink>.
    </p>
    <article v-for="r in rentals" :key="r.id">
      <div>
        <h3>{{ r.title }}</h3>
        <p>{{ r.days }} day(s) · ₹{{ r.charge }}</p>
      </div>
      <span v-if="r.returnedAt" class="tag">Returned</span>
      <span v-else-if="r.owned" class="tag own">Yours to keep</span>
      <button v-else @click="returnBook(r.id)">Return book</button>
    </article>
  </main>
</template>

<style scoped>
.shelf { max-width: 640px; margin: 0 auto; padding: 24px; }
h2, h3 { font-family: 'Young Serif', Georgia, serif; font-weight: 400; margin: 0 0 8px; }
article { display: flex; justify-content: space-between; align-items: center; gap: 16px; background: #fff; border-left: 8px solid #1f5c4a; border-radius: 8px; padding: 16px 20px; margin-top: 12px; }
article p { margin: 0; }
button { font: inherit; font-weight: 600; background: #f2b33d; border: 0; border-radius: 6px; padding: 8px 14px; cursor: pointer; }
.tag { font-weight: 600; color: #5a6478; }
.own { color: #1f5c4a; }
.warn { color: #a1202c; }
.hint { font-family: cursive}
</style>