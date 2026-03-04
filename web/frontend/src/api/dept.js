import http from './http.js'

export const deptApi = {
  tree:        ()        => http.get('/dept/tree'),
  list:        (p)       => http.get('/dept', { params: p }),
  create:      (d)       => http.post('/dept', d),
  update:      (id, d)   => http.put(`/dept/${id}`, d),
  deleteBatch: (ids)     => http.delete('/dept/batch', { data: ids }),
}
