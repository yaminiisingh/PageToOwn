<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { authFetch, isAdmin } from '../api'

const router = useRouter()
const admin = isAdmin()
const books = ref([])
const search = ref('')
const genre = ref('')
const author = ref('')
const options = (key) => [...new Set(books.value.map((b) => b[key]).filter(Boolean))].sort()
const filter = ref('All')
const days = ref(7)
const selected = ref(null)
const dialog = ref(null)
const loading = ref(true)
const toast = ref('')
const showForm = ref(false)
const emptyBook = () => ({ title: '', author: '', price: null, rentPerDay: null, totalCopies: 1, summary: '', genre: ''})
const form = ref(emptyBook())
const covers = ['#1f5c4a', '#8c2f39', '#27457a', '#5b3a70']

const cost = (b) => Math.min(days.value * b.rentPerDay, b.price)
const progress = (b) => Math.round((cost(b) / b.price) * 100)
const shown = computed(() =>
  books.value.filter(
    (b) =>
      b.title.toLowerCase().includes(search.value.trim().toLowerCase()) &&
      (!genre.value || b.genre === genre.value) &&
      (!author.value || b.author === author.value) &&
      (filter.value === 'All' || b.isAvailable)
  )
)

let timer
function notify(message) {
  toast.value = message
  clearTimeout(timer)
  timer = setTimeout(() => (toast.value = ''), 3000)
}

async function loadBooks() {
  try {
    const res = await fetch('/api/books')
    if (!res.ok) throw new Error()
    books.value = await res.json()
  } catch {
    notify('Books could not load. Check that the API is running.')
  }
  loading.value = false
}

async function send(url, body) {
  try {
    return await authFetch(url, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    })
  } catch {
    return { ok: false }
  }
}

function openBook(book) {
  selected.value = book
  days.value = 7
  dialog.value.showModal()
}

async function rentBook(book) {
  dialog.value.close()
  const res = await send('/api/rental', { bookId: book.id })
  if (res.status === 401) return router.push('/login')
  if (res.status === 409) notify('No copies available right now.')
  else notify(res.ok ? `Enjoy “${book.title}”!` : 'The book was not rented.')
  await loadBooks()
}

async function addBook() {
  const res = await send('/api/books', form.value)
  if (!res.ok) return notify('The book was not added.')
  form.value = emptyBook()
  showForm.value = false
  notify('Book added.')
  await loadBooks()
}

onMounted(loadBooks)
</script>

<template>
  <main class="page">
    <section class="hero">
      <h1>Rent it. Read it.<br />Love it? Keep it.</h1>
    </section>

    <div class="tools">
      <input v-model="search" type="search" placeholder="Search by title" aria-label="Search by title" />
      <select v-model="genre" aria-label="Filter by genre">
        <option value="">All genres</option>
        <option v-for="g in options('genre')" :key="g">{{ g }}</option>
      </select>
      <select v-model="author" aria-label="Filter by author">
         <option value="">All authors</option>
         <option v-for="a in options('author')" :key="a">{{ a }}</option>
      </select>
      <button v-for="f in ['All', 'Available']" :key="f" :class="['chip', { on: filter === f }]" @click="filter = f">{{ f }}</button>
      <button v-if="admin" @click="showForm = !showForm">{{ showForm ? 'Close' : 'Add book' }}</button>
    </div>

    <form v-if="showForm" class="add" @submit.prevent="addBook">
      <label>Title <input v-model="form.title" required /></label>
      <label>Author <input v-model="form.author" required /></label>
      <label>Price (₹) <input v-model.number="form.price" type="number" min="1" required /></label>
      <label>Rent per day (₹) <input v-model.number="form.rentPerDay" type="number" min="1" required /></label>
      <label>Copies <input v-model.number="form.totalCopies" type="number" min="1" required /></label>
      <label>Summary <textarea v-model="form.summary" rows="2"></textarea></label>
      <label>Genre <input v-model="form.genre" required /></label>
      <button>Save book</button>
    </form>

    <p v-if="loading">Loading books…</p>
    <p v-else-if="!shown.length">No books match. Try another search.</p>

    <TransitionGroup tag="ul" name="book">
      <li v-for="b in shown" :key="b.id" :class="{ out: !b.isAvailable }">
        <div class="cover" :style="{ background: covers[b.id % covers.length] }">
          <span>{{ b.title }}</span>
          <small>{{ b.author }}</small>
        </div>
        <p><strong>₹{{ b.rentPerDay }}</strong> a day</p>
        <button @click="openBook(b)">View book</button>
        <p v-if="!b.isAvailable">All copies rented out</p>
      </li>
    </TransitionGroup>

    <dialog ref="dialog" aria-labelledby="book-title">
      <form v-if="selected" @submit.prevent="rentBook(selected)">
        <button type="button" class="close" @click="dialog.close()" aria-label="Close">✕</button>
        <h2 id="book-title">{{ selected.title }}</h2>
        <p v-if="selected.author">by {{ selected.author }}</p>
        <p>{{ selected.summary || 'No summary added yet.' }}</p>
        <ul class="facts">
          <li>Price to own: ₹{{ selected.price }}</li>
          <li>Rent: ₹{{ selected.rentPerDay }} a day</li>
          <li>Yours after {{ Math.ceil(selected.price / selected.rentPerDay) }} days</li>
          <li>Return any time and pay only for the days used</li>
        </ul>
        <label>
          I’ll read for <strong>{{ days }} days</strong>
          <input v-model.number="days" type="range" min="1" max="90" />
        </label>
        <progress :value="progress(selected)" max="100"></progress>
        <p>Estimated rent: <strong>₹{{ cost(selected) }}</strong> ({{ progress(selected) }}% to owning it)</p>
        <button :disabled="!selected.isAvailable">{{ selected.isAvailable ? 'Submit and rent' : 'All copies rented out' }}</button>
      </form>
    </dialog>

    <div v-if="toast" class="toast" role="status">{{ toast }}</div>
  </main>
</template>

<style>
button { font: inherit; font-weight: 600; background: #f2b33d; color: #172033; border: 0; border-radius: 6px; padding: 9px 16px; cursor: pointer; font-family:cursive}
input { box-sizing: border-box; font: inherit; padding: 10px 12px; border: 1px solid black; border-radius: 12px; }
button:focus-visible, input:focus-visible { outline: 3px solid #27457a; outline-offset: 2px; }
</style>

<style scoped>
.page { max-width: 1000px; margin: 0 auto; padding: 24px; }
h1, .cover span { font-family: 'Young Serif', Georgia, serif; font-weight: 400; }
.hero { display: flex; flex-wrap: wrap; gap: 24px; justify-content: space-between; align-items: end; padding: 24px 0; }
h1 { font-size: clamp(2rem, 6vw, 3.2rem); line-height: 1.15; margin: 0; }
.tools { display: flex; flex-wrap: wrap; gap: 10px; }
.chip { background: #dde4ec; }
.chip.on { background: #172033; color: #fff; }
.add { display: grid; grid-template-columns: repeat(auto-fit, minmax(160px, 1fr)); gap: 12px; align-items: end; margin-top: 16px; }
.add input { width: 100%; }
ul { list-style: none; padding: 0; display: grid; grid-template-columns: repeat(auto-fill, minmax(170px, 1fr)); gap: 36px 28px; margin-top: 32px; }
li p { margin: 6px 0; }
.cover { aspect-ratio: 2 / 3; box-sizing: border-box; display: flex; flex-direction: column; justify-content: space-between; padding: 20px 14px 14px 24px; color: #fff; border-radius: 3px 8px 8px 3px; box-shadow: inset 10px 0 0 rgba(0,0,0,.25), 0 6px 14px rgba(23,32,51,.2); transition: transform .25s; overflow-wrap: anywhere; font-family: cursive;}
.cover span { font-size: 1.25rem; }
li:hover .cover { transform: perspective(600px) rotateY(-12deg) translateY(-6px); }
.out .cover { filter: grayscale(1); opacity: .5; transform: none; }
progress { width: 100%; accent-color: #1f5c4a; }
.hint { font-size: .9rem; color: #5a6478; }
dialog { width: min(700px, 92vw); border: 0; border-radius: 16px; padding: 24px; color: #172033; }
dialog::backdrop { background: rgba(23,32,51,.6); }
dialog h2 { font-family: 'Young Serif', Georgia, serif; font-weight: 400; margin: 0; }
dialog input, dialog progress { width: 100%; accent-color: #1f5c4a; }
.facts { display: block; margin: 12px 0; padding-left: 20px; list-style: disc; }
.close { float: right; background: transparent; }
button:disabled { opacity: .5; cursor: default; }
textarea { width: 100%; font: inherit; }
.toast { position: fixed; bottom: 24px; left: 50%; transform: translateX(-50%); background: #172033; color: #fff; padding: 12px 20px; border-radius: 8px; }
.book-enter-from, .book-leave-to { opacity: 0; transform: translateY(12px); }
.book-enter-active, .book-leave-active { transition: all .3s; }
@media (prefers-reduced-motion: reduce) { .cover, .book-enter-active, .book-leave-active { transition: none; } }
select { font: inherit; padding: 10px 12px; border: 1px solid black; border-radius: 12px; background: #fff;}
</style>