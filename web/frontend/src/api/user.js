import http from './http.js'

export const userApi = {
  list:         (p)        => http.get('/user', { params: p }),
  create:       (d)        => http.post('/user', d),
  update:       (id, d)    => http.put(`/user/${id}`, d),
  deleteBatch:  (ids)      => http.delete('/user/batch', { data: { ids } }),
  batchCertify: (ids)      => http.post('/user/certify', { ids }),
  resetPwd:     (id, pwd)  => http.put(`/user/${id}/password`, { newPassword: pwd }),
  uploadAvatar: (id, file) => {
    const fd = new FormData()
    fd.append('file', file)
    return http.post(`/user/${id}/avatar`, fd, { headers: { 'Content-Type': 'multipart/form-data' } })
  },
}
