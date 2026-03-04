import axios from 'axios'
import { ElMessage } from 'element-plus'

const http = axios.create({
  baseURL: '/api',
  timeout: 15000
})

// 请求拦截器：自动带上 Token
http.interceptors.request.use(config => {
  const token = sessionStorage.getItem('token')
  if (token) config.headers['Authorization'] = `Bearer ${token}`
  return config
})

// 响应拦截器：统一错误提示（防重复弹框）
let _errTimer = null
function showErr(msg) {
  if (_errTimer) return
  ElMessage.error(msg)
  _errTimer = setTimeout(() => { _errTimer = null }, 2000)
}

http.interceptors.response.use(
  // HTTP 2xx 状态码：透传原始响应，由业务层自行判断 code 字段
  res => res,
  err => {
    if (!err.response) {
      showErr('无法连接服务器，请确认后端已启动')
      return Promise.reject(new Error('网络错误'))
    }
    const status = err.response.status
    const msg    = err.response.data?.message || err.response.data?.Message || err.message
    // 401 HTTP 状态码：Token 失效，强制跳转登录
    if (status === 401) {
      // 如果当前就在登录页则不跳转（避免循环）
      if (!window.location.pathname.includes('/login')) {
        sessionStorage.clear()
        window.location.href = '/login'
      }
    } else if (status === 500) {
      showErr('服务器内部错误，请联系管理员')
    } else if (status !== 400) {
      // 400 由业务层处理，其他错误统一提示
      showErr(msg || `请求失败(${status})`)
    }
    return Promise.reject(new Error(msg || String(status)))
  }
)

export default http

/** 登录 */
export const login = (data) => http.post('/Auth/login', data)

/** 退出 */
export const logout = () => {
  sessionStorage.clear()
}
