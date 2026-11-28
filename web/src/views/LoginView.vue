<script setup lang="ts">
import { ref } from "vue";
import { useRouter } from "vue-router";
import { authService } from "../services/authService";
import { getApiErrorMessage } from "../services/api";

const router = useRouter();
const email = ref("");
const password = ref("");
const error = ref("");
const loading = ref(false);

async function submit() {
  if (loading.value) return;
  loading.value = true;
  error.value = "";
  try {
    await authService.login(email.value.trim(), password.value);
    router.push("/");
  } catch (e) {
    error.value = getApiErrorMessage(e, "Login failed. Please try again.");
  } finally {
    loading.value = false;
  }
}
</script>

<template>
  <div style="min-height: 100vh; display: grid; place-items: center">
    <form
      class="content-card"
      style="width: 360px; padding: 28px"
      @submit.prevent="submit"
    >
      <h2>Sign in</h2>
      <div class="form-group">
        <label for="email">Email</label>
        <input
          id="email"
          v-model="email"
          type="email"
          required
          autocomplete="username"
        />
      </div>
      <div class="form-group">
        <label for="password">Password</label>
        <input
          id="password"
          v-model="password"
          type="password"
          required
          autocomplete="current-password"
        />
      </div>
      <div v-if="error" class="form-error">{{ error }}</div>
      <button
        class="primary-button"
        :disabled="loading"
        style="width: 100%; margin-top: 12px"
      >
        {{ loading ? "Signing in..." : "Sign in" }}
      </button>
    </form>
  </div>
</template>
