<script setup>
import { ref, onMounted } from "vue";

const rentals = ref([]);
const error = ref("");

async function load() {
  const res = await fetch("/api/rentals");
  if (!res.ok) {
    error.value = "Failed to load rentals";
  } else {
    rentals.value = await res.json();
  }
}

async function returnBook(id) {
  const res = await fetch(`/api/rentals/${id}/return`, { method: "POST" });
  if (!res.ok) {
    error.value = "Failed to return book";
  } else {
    await load();
  }
}

onMounted(load);
</script>

<template>
  <div class="page">
    <h2>My rentals</h2>
    <p v-if="error" class="error">{{ error }}</p>
    <p v-if="!rentals.length">No rentals yet.</p>
    <p v-for="r in rentals" :key="r.id">
      <strong>{{ r.title }}</strong> · {{ r.readerName }} · {{ r.days }} day(s)
      · ₹{{ r.charge }}
      <span v-if="r.returnedAt"> · Returned</span>
      <span v-else-if="r.owned"> · Yours to keep</span>
      <button v-else @click="returnBook(r.id)">Return book</button>
    </p>
  </div>
</template>
