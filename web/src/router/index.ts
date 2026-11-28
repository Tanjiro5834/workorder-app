import { createRouter, createWebHistory } from "vue-router";

import DashboardLayout from "../layouts/DashboardLayout.vue";
import DashboardView from "../views/DashboardView.vue";
import WorkOrdersView from "../views/WorkOrdersView.vue";
import IncidentReportsView from "../views/IncidentReportsView.vue";
import BranchesView from "../views/BranchesView.vue";
import { authService } from "../services/authService";

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: "/login",
      name: "login",
      component: () => import("../views/LoginView.vue"),
    },
    {
      path: "/",
      component: DashboardLayout,
      children: [
        {
          path: "",
          name: "dashboard",
          component: DashboardView,
          meta: { title: "Dashboard" },
        },
        {
          path: "work-orders",
          name: "work-orders",
          component: WorkOrdersView,
          meta: { title: "Work Orders" },
        },
        {
          path: "incidents",
          name: "incidents",
          component: IncidentReportsView,
          meta: { title: "Incident Reports" },
        },
        {
          path: "branches",
          name: "branches",
          component: BranchesView,
          meta: { title: "Branches" },
        },
        {
          path: "settings",
          name: "settings",
          component: () => import("../views/SettingsView.vue"),
          meta: { title: "Settings" },
        },
      ],
    },
  ],
});

router.beforeEach((to) => {
  const loggedIn = authService.isLoggedIn();
  console.log("guard:", to.path, "loggedIn:", loggedIn);
  if (to.path !== "/login" && !loggedIn) return "/login";
  if (to.path === "/login" && loggedIn) return "/";
});

export default router;
