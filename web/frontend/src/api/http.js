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
  res => res,
  err => {
    if (!err.response) {
      // 网络不通 / 后端未启动
      showErr('无法连接服务器，请确认后端已启动')
      return Promise.reject(new Error('网络错误'))
    }
    const status = err.response.status
    const msg    = err.response.data?.message || err.response.data?.Message || err.message
    if (status === 401) {
      sessionStorage.clear()
      window.location.href = '/login'
    } else if (status === 500) {
      showErr('服务器内部错误，请联系管理员')
    } else {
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
