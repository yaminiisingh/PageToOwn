<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const email = ref('')
const password = ref('')
const error = ref('')

async function login() {
  error.value = ''
  try {
    const res = await fetch('/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email: email.value, password: password.value })
    })
    if (!res.ok) return (error.value = 'Wrong email or password.')
    localStorage.setItem('token', (await res.json()).token)
    router.push('/')
  } catch {
    error.value = 'Could not log in. Check that the API is running.'
  }
}
</script>

<template>
  <form class="card" @submit.prevent="login">
    <h2>Welcome back</h2>
    <label>Email <input v-model="email" type="email" required /></label>
    <label>Password <input v-model="password" type="password" required /></label>
    <button>Log in</button>
    <p v-if="error" class="warn">{{ error }}</p>
    <RouterLink to="/register">New here? Create an account</RouterLink>
  </form>
</template>

<style scoped>
.card { display: grid; grid-template-columns: 1fr; gap: 14px; max-width: 340px; margin: 48px auto; padding: 28px; background: #fff; border-radius: 12px; }
h2 { font-family: 'Young Serif', Georgia, serif; font-weight: 400; margin: 0; }
input { box-sizing: border-box; width: 100%; font: inherit; padding: 10px; border: 1px solid #b9c3cf; border-radius: 6px; }
button { font: inherit; font-weight: 600; background: #f2b33d; border: 0; border-radius: 6px; padding: 10px; cursor: pointer; }
.warn { color: #a1202c; margin: 0; }
</style>