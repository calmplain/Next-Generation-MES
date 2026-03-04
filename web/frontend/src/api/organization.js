import http from './http'

export const orgApi = {
  list:        (params)    => http.get('/org', { params }),
  getById:     (id)        => http.get(`/org/${id}`),
  create:      (data)      => http.post('/org', data),
  update:      (id, data)  => http.put(`/org/${id}`, data),
  deleteBatch: (ids)       => http.delete('/org/batch', { data: ids }),
  all:         ()          => http.get('/org/all')
}
