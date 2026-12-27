<script setup>
import { RouterLink, RouterView } from "vue-router";
</script>

<template>
  <nav style="display: flex; gap: 20px; justify-content: center; padding: 16px">
    <RouterLink to="/">Books</RouterLink>
    <RouterLink to="/rentals">My rentals</RouterLink>
  </nav>
  <RouterView />
</template>
