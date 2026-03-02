import http from './http.js'

export const userApi = {
  list:        (p) => http.get('/User/list', { params: p }),
  create:      (d) => http.post('/User', d),
  update:      (id, d) => http.put(`/User/${id}`, d),
  deleteBatch: (ids) => http.delete('/User/batch', { data: { ids } }),
  resetPwd:    (id, pwd) => http.post(`/User/${id}/reset-password`, { newPassword: pwd }),
}
