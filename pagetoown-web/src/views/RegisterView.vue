<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const form = ref({ name: '', email: '', password: '' })
const error = ref('')

async function register() {
  error.value = ''
  const res = await fetch('/api/auth/register', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(form.value)
  })
  if (res.ok) return router.push('/login')
  error.value = res.status === 409
    ? 'That email is already registered.'
    : 'Could not register. Check your details.'
}
</script>

<template>
  <form @submit.prevent="register" style="max-width:340px; margin:48px auto; display:grid; grid-template-columns:1fr; gap:12px">
    <h2>Create account</h2>
    <input v-model="form.name" placeholder="Name" required />
    <input v-model="form.email" type="email" placeholder="Email" required />
    <input v-model="form.password" type="password" placeholder="Password (6+ characters)" minlength="6" required />
    <button>Register</button>
    <p v-if="error">{{ error }}</p>
  </form>
</template>