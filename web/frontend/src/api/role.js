import http from './http.js'

export const roleApi = {
  list:           (p)       => http.get('/role', { params: p }),
  all:            ()        => http.get('/role/all'),
  create:         (d)       => http.post('/role', d),
  update:         (id, d)   => http.put(`/role/${id}`, d),
  setPermissions: (id, p)   => http.put(`/role/${id}/permissions`, { permissions: p }),
  deleteBatch:    (ids)     => http.delete('/role/batch', { data: ids }),
}
