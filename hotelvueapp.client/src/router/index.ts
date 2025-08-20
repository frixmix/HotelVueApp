import { createRouter, createWebHistory } from 'vue-router'
import Login from '@/components/login/LoginComponent.vue'
import Register from '@/components/other/RegisterComponent.vue'
import MainLayout from '@/layouts/MainLayout.vue'
import Dashboard from '@/components/dashboard/DashboardComponent.vue'
import Rooms from '@/components/rooms/RoomsComponent.vue'
import ProfileView from '@/components/settings/ProfileComponent.vue'
import RoomsType from '@/components/rooms/RoomsTypeComponent.vue'
import Employees from '@/components/settings/EmployeesComponent.vue'
import Payments from '@/components/payments/PaymentsComponent.vue'
import Clients from '@/components/clients/ClientsComponent.vue'
import Bookings from '@/components/bookings/BookingsComponent.vue'
import BookingDetails from '@/components/bookings/BookingDetails.vue'
import AccessDenied from '@/components/errors/AccessDenied.vue'

import axios from 'axios'

const routes = [
  { path: '/', redirect: '/login' },
  { path: '/login', component: Login },
  { path: '/register', component: Register },
  {
    path: '/',
    component: MainLayout,
    meta: { requiresAuth: true },
    children: [
      { path: 'dashboard', component: Dashboard },
      { path: 'rooms', component: Rooms },
      { path: 'profile', component: ProfileView },
      {
        path: 'roomstype',
        component: RoomsType,
        meta: { requiresAuth: true, requiresRole: ['Admin', 'Manager'] }
      },
      {
        path: 'employees',
        component: Employees,
        meta: { requiresAuth: true, requiresRole: ['Admin', 'Manager'] }
      },
      { path: 'payments', component: Payments },
      { path: 'clients', component: Clients },
      { path: 'bookings', component: Bookings },
      { path: 'booking/bookingdetails/:id', component: BookingDetails }
    ]
  },
  {
    path: '/403',
    component: AccessDenied
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach(async (to, from, next) => {
  if (to.meta.requiresAuth) {
    try {
      const res = await axios.get('https://localhost:7091/api/auth/me', {
        withCredentials: true
      })
      const userRole = res.data.role

      if (to.meta.requiresRole) {
        const allowedRoles = Array.isArray(to.meta.requiresRole)
          ? to.meta.requiresRole
          : [to.meta.requiresRole]

        if (!allowedRoles.includes(userRole)) {
          return next('/403')
        }
      }

      next()
    } catch {
      next('/login')
    }
  } else {
    next()
  }
})

export default router
