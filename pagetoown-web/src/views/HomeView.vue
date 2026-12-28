<script setup>
import { ref, computed, onMounted } from "vue";
import {authFetch, isAdmin} from "../api";

const books = ref([]);
const search = ref("");
const loading = ref(true);
const loadError = ref("");
const formError = ref("");
const showForm = ref(false);
const emptyBook = () => ({ title: "", price: null, rentPerDay: null });
const form = ref(emptyBook());
const admin = ref(isAdmin());

const covers = ["#1f5c4a", "#8c2f39", "#27457a", "#5b3a70"];
const daysToOwn = (b) => Math.ceil(b.price / b.rentPerDay);
const shown = computed(() =>
  books.value.filter((b) =>
    b.title.toLowerCase().includes(search.value.trim().toLowerCase()),
  ),
);

async function loadBooks() {
  loadError.value = "";
  try {
    const res = await fetch("/api/books");
    if (!res.ok) throw new Error();
    books.value = await res.json();
  } catch {
    loadError.value = "Books could not load. Check that the API is running.";
  } finally {
    loading.value = false;
  }
}

async function addBook() {
  formError.value = "";
  try {
    const res = await fetch("/api/books", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(form.value),
    });
    if (!res.ok) throw new Error();
    form.value = emptyBook();
    showForm.value = false;
    await loadBooks();
  } catch {
    formError.value =
      "The book was not added. Check the details and that the API is running.";
  }
}

async function rentBook(b) {
  try {
    const readerName = prompt("Enter your name to rent this book:");
    if (!readerName) return;
    const res = await authFetch(`/api/rental`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ bookId: b.id, readerName }),
    });
    if (res.status === 401) return alert('Please log in first, at /login.')
    if (!res.ok) throw new Error();
    alert(`You rented ${b.title} at ₹${b.rentPerDay} a day.`);
  } catch {
    alert(`The book could not be rented. Check that the API is running.`);
  }
}

onMounted(loadBooks);
</script>

<template>
  <div class="page">
    <header>
      <button v-if="admin" @click="showForm = !showForm">
        {{ showForm ? "Close" : "Add book" }}
      </button>
    </header>

    <section class="hero">
      <h1>Rent it. Read it.<br />Love it? Keep it.</h1>
      <p>
        Pay by the day. Once your rent reaches the book’s price, it’s yours.
      </p>
    </section>

    <form v-if="showForm" @submit.prevent="addBook">
      <label>Title <input v-model="form.title" required /></label>
      <label
        >Price (₹)
        <input v-model.number="form.price" type="number" min="1" required
      /></label>
      <label>Author <input v-model="form.author" /></label>
      <label
        >Rent per day (₹)
        <input v-model.number="form.rentPerDay" type="number" min="1" required
      /></label>
      <button>Add book</button>
      
      <p v-if="formError" class="error">{{ formError }}</p>
    </form>

    <input
      v-model="search"
      class="search"
      type="search"
      placeholder="Search by title"
      aria-label="Search by title"
    />

    <p v-if="loading">Loading books…</p>
    <p v-else-if="loadError" class="error">{{ loadError }}</p>
    <p v-else-if="!shown.length">
      No books found. Try another title or add one.
    </p>

    <ul v-else>
      <li v-for="b in shown" :key="b.id">
        <div
          class="cover"
          :style="{ background: covers[b.id % covers.length] }"
        >
          {{ b.title }}
        </div>
        <p class="rent">
          <strong>₹{{ b.rentPerDay }}</strong> a day
        </p>
        <p>Yours after {{ daysToOwn(b) }} days (₹{{ b.price }})</p>
       <button v-if="b.isAvailable" @click="rentBook(b)">Rent book</button>
       <p v-else>All copies rented out</p>
      </li>
    </ul>
  </div>
</template>

<style>
@import url("https://fonts.googleapis.com/css2?family=Figtree:wght@400;600&family=Young+Serif&display=swap");

:root {
  color-scheme: light;
}
body {
  margin: 0;
  background: #f3f6f8;
  color: #172033;
  font:
    16px/1.5 Figtree,
    system-ui,
    sans-serif;
}
#app {
  max-width: none;
  margin: 0;
  padding: 0;
  display: block;
}
.page {
  max-width: 960px;
  margin: 0 auto;
  padding: 24px;
}
header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.logo,
h1,
.cover {
  font-family: "Young Serif", Georgia, serif;
}
.logo {
  font-size: 1.3rem;
}
.hero {
  padding: 48px 0 32px;
}
h1 {
  font-size: clamp(2rem, 6vw, 3.5rem);
  line-height: 1.15;
  font-weight: 400;
  margin: 0 0 12px;
}
button {
  font: inherit;
  font-weight: 600;
  background: #f2b33d;
  color: #172033;
  border: 0;
  border-radius: 6px;
  padding: 10px 18px;
  cursor: pointer;
}
input {
  font: inherit;
  box-sizing: border-box;
  width: 100%;
  padding: 10px 12px;
  border: 1px solid #b9c3cf;
  border-radius: 6px;
  background: #fff;
  color: inherit;
}
button:focus-visible,
input:focus-visible {
  outline: 3px solid #27457a;
  outline-offset: 2px;
}
form {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(180px, 1fr));
  gap: 12px;
  align-items: end;
  margin-bottom: 24px;
}
.search {
  max-width: 360px;
}
ul {
  list-style: none;
  padding: 0;
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(170px, 1fr));
  gap: 32px 24px;
  margin-top: 32px;
}
li p {
  margin: 4px 0;
}
.cover {
  aspect-ratio: 2 / 3;
  box-sizing: border-box;
  padding: 20px 14px 14px 24px;
  color: #fff;
  font-size: 1.25rem;
  overflow-wrap: anywhere;
  border-radius: 3px 8px 8px 3px;
  box-shadow: inset 10px 0 0 rgba(0, 0, 0, 0.25);
  margin-bottom: 10px;
}
.rent strong {
  font-size: 1.3rem;
}
.error {
  color: #a1202c;
}
.unavailable .cover { filter: grayscale(1); opacity: 0.5; }
</style>
