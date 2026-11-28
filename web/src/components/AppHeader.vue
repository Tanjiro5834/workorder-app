<script setup lang="ts">
import { computed } from "vue";
import { useRoute, useRouter } from "vue-router";
import { Bell, Menu, LogOut } from "lucide-vue-next";
import { authService } from "../services/authService";

defineProps<{
  onMenuClick?: () => void;
}>();

const route = useRoute();
const router = useRouter();
const user = authService.getUser();

const initials = computed(() => (user?.email ?? "?").slice(0, 2).toUpperCase());
const pageTitle = computed(() => route.meta.title || "Dashboard");

function logout() {
  authService.logout();
  router.push("/login");
}
</script>

<template>
  <header class="header">
    <div class="header-left">
      <button
        class="mobile-menu"
        @click="onMenuClick"
        aria-label="Open navigation"
      >
        <Menu :size="21" />
      </button>

      <div>
        <h1>{{ pageTitle }}</h1>
        <p>Manage your operations and activities.</p>
      </div>
    </div>

    <div class="header-right">
      <button class="icon-button" aria-label="Notifications">
        <Bell :size="20" />
      </button>

      <div class="header-divider"></div>

      <div class="header-user">
        <div class="header-avatar">{{ initials }}</div>

        <div class="header-user-text">
          <strong :title="user?.email">{{ user?.email }}</strong>
          <span class="role-badge" :class="user?.role?.toLowerCase()">{{
            user?.role
          }}</span>
        </div>

        <button
          type="button"
          class="logout-btn"
          title="Logout"
          aria-label="Logout"
          @click="logout"
        >
          <LogOut :size="18" />
        </button>
      </div>
    </div>
  </header>
</template>

<style scoped>
.header-user {
  display: flex;
  align-items: center;
  gap: 12px;
}

.header-avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  display: grid;
  place-items: center;
  background: #dbeafe;
  color: #1d4ed8;
  font-size: 14px;
  font-weight: 700;
  flex-shrink: 0;
}

.header-user-text {
  display: flex;
  flex-direction: column;
  gap: 2px;
  min-width: 0;
}

.header-user-text strong {
  font-size: 14px;
  color: #0f172a;
  max-width: 180px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.role-badge {
  align-self: flex-start;
  font-size: 11px;
  font-weight: 600;
  padding: 1px 8px;
  border-radius: 999px;
  background: #f1f5f9;
  color: #475569;
}

.role-badge.admin {
  background: #dbeafe;
  color: #1d4ed8;
}

.logout-btn {
  width: 36px;
  height: 36px;
  display: grid;
  place-items: center;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  background: #fff;
  color: #64748b;
  cursor: pointer;
  transition:
    background 0.15s,
    color 0.15s,
    border-color 0.15s;
}

.logout-btn:hover {
  background: #fef2f2;
  color: #dc2626;
  border-color: #fecaca;
}

@media (max-width: 640px) {
  .header-user-text {
    display: none;
  }
}
</style>
