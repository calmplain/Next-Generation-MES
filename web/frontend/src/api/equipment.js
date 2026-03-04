import http from './http.js'

export const equipOrgApi = {
  tree:        (orgId)      => http.get('/equip/org/tree', { params: orgId ? { orgId } : {} }),
  list:        (p)          => http.get('/equip/org', { params: p }),
  getById:     (id)         => http.get(`/equip/org/${id}`),
  create:      (d)          => http.post('/equip/org', d),
  update:      (id, d)      => http.put(`/equip/org/${id}`, d),
  deleteBatch: (ids)        => http.delete('/equip/org/batch', { data: ids }),
}

export const equipDeviceApi = {
  list:        (p)          => http.get('/equip/device', { params: p }),
  all:         ()           => http.get('/equip/device/all'),
  create:      (d)          => http.post('/equip/device', d),
  update:      (id, d)      => http.put(`/equip/device/${id}`, d),
  deleteBatch: (ids)        => http.delete('/equip/device/batch', { data: ids }),
  uploadImage: (id, file)   => {
    const fd = new FormData(); fd.append('file', file)
    return http.post(`/equip/device/${id}/image`, fd, { headers: { 'Content-Type': 'multipart/form-data' } })
  },
  getTools:    (deviceId)   => http.get(`/equip/device/${deviceId}/tools`),
  saveTool:    (deviceId, toolId, d) => http.post(`/equip/device/${deviceId}/tools${toolId ? '?toolId=' + toolId : ''}`, d),
  deleteTool:  (toolId)     => http.delete(`/equip/device/tools/${toolId}`),
}
