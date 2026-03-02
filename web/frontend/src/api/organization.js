import http from './http'

export const orgApi = {
  list: (params) => http.get('/Organization', { params }),
  getById: (id) => http.get(`/Organization/${id}`),
  create: (data) => http.post('/Organization', data),
  update: (id, data) => http.put(`/Organization/${id}`, data),
  deleteBatch: (ids) => http.delete('/Organization', { data: ids }),
  all: () => http.get('/Organization/all')
}
