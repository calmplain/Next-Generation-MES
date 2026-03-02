import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

const DEV_BYPASS = import.meta.env.VITE_DEV_BYPASS === 'true'

// 开发绕过模式的 mock 用户
const MOCK_USER = { userId: 1, userName: 'admin', realName: '系统管理员', role: 'admin' }

export const useAuthStore = defineStore('auth', () => {
  const token    = ref(DEV_BYPASS ? 'dev-token' : (sessionStorage.getItem('token') ?? ''))
  const userStr  = sessionStorage.getItem('user')
  const userInfo = ref(DEV_BYPASS ? MOCK_USER : (userStr ? JSON.parse(userStr) : null))

  const isLoggedIn = computed(() => !!token.value)

  function setLogin(tk, info) {
    token.value    = tk
    userInfo.value = info
    sessionStorage.setItem('token', tk)
    sessionStorage.setItem('user', JSON.stringify(info))
  }

  function logout() {
    token.value    = ''
    userInfo.value = null
    sessionStorage.clear()
  }

  return { token, userInfo, isLoggedIn, setLogin, logout }
})
