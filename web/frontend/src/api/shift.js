import http from './http.js'

export const shiftApi = {
  list:        (p)       => http.get('/shift', { params: p }),
  create:      (d)       => http.post('/shift', d),
  update:      (id, d)   => http.put(`/shift/${id}`, d),
  deleteBatch: (ids)     => http.delete('/shift/batch', { data: ids }),
}
