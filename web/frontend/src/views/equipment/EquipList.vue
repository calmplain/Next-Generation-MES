<template>
<div class="eq-list-page">
  <!-- 搜索卡片 -->
  <div class="card">
    <div class="card-hd">
      <span class="card-t">
        <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:6px;vertical-align:-2px"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
        筛选查询
      </span>
      <span class="lnk" @click="handleReset">
        <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="1 4 1 10 7 10"/><path d="M3.51 15a9 9 0 102.13-9.36L1 10"/></svg>
        重置
      </span>
    </div>
    <div class="card-bd">
      <div class="filter-row">
        <div class="filter-item">
          <span class="fi-label">所属组织</span>
          <select v-model="query.orgId" class="fi-input fi-select">
            <option :value="null">全部</option>
            <option v-for="o in orgOptions" :key="o.id" :value="o.id">{{ o.orgFullName }}</option>
          </select>
        </div>
        <div class="filter-item">
          <span class="fi-label">设备编号</span>
          <input v-model="query.deviceNo" class="fi-input" placeholder="输入设备编号" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">设备名称</span>
          <input v-model="query.deviceName" class="fi-input" placeholder="输入设备名称" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">设备类型</span>
          <input v-model="query.deviceType" class="fi-input" placeholder="输入设备类型" @keyup.enter="handleSearch" />
        </div>
        <button class="btn btn-primary" @click="handleSearch">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
          查询
        </button>
      </div>
    </div>
  </div>

  <!-- 数据表格卡片 -->
  <div class="card">
    <div class="card-hd">
      <span class="card-t">设备列表</span>
      <div class="hd-actions">
        <span class="pill-c">{{ total }} 条记录</span>
        <button class="btn btn-primary btn-sm" @click="handleCreate">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/></svg>
          新建设备
        </button>
        <button class="btn btn-ghost btn-sm" @click="handleImport">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="17 8 12 3 7 8"/><line x1="12" y1="3" x2="12" y2="15"/></svg>
          导入
        </button>
        <button class="btn btn-ghost btn-sm" @click="handleExportData">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>
          导出
        </button>
        <input ref="importInputRef" type="file" accept=".xlsx,.xls" style="display:none" @change="onFileChange" />
        <button class="btn btn-ghost btn-sm" :disabled="!selectedIds.length" @click="handleBatchDelete">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14a2 2 0 01-2 2H8a2 2 0 01-2-2L5 6"/><path d="M10 11v6"/><path d="M14 11v6"/></svg>
          删除
        </button>
        <button class="btn btn-ghost btn-sm" @click="showColumnSetting = true">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="4" y1="21" x2="4" y2="14"/><line x1="4" y1="10" x2="4" y2="3"/><line x1="12" y1="21" x2="12" y2="12"/><line x1="12" y1="8" x2="12" y2="3"/><line x1="20" y1="21" x2="20" y2="16"/><line x1="20" y1="12" x2="20" y2="3"/><line x1="1" y1="14" x2="7" y2="14"/><line x1="9" y1="8" x2="15" y2="8"/><line x1="17" y1="16" x2="23" y2="16"/></svg>
          字段
        </button>
      </div>
    </div>
    <div class="tw" v-loading="loading">
      <table>
        <thead>
          <tr>
            <th style="width:40px"><input type="checkbox" class="ck" :checked="isAllChecked" @change="toggleAllCheck" /></th>
            <th style="width:50px">序号</th>
            <th style="width:60px">设备状态</th>
            <th style="width:64px">设备图片</th>
            <th v-if="vc.orgName">所属组织</th>
            <th v-if="vc.lineName">所属产线</th>
            <th v-if="vc.deviceNo">设备编号</th>
            <th v-if="vc.deviceName">设备名称</th>
            <th v-if="vc.deviceType">设备类型</th>
            <th v-if="vc.deviceModel">设备型号</th>
            <th v-if="vc.isScheduling">是否排产</th>
            <th v-if="vc.channel">采集通道</th>
            <th v-if="vc.channelCount">通道数量</th>
            <th v-if="vc.deviceIp">设备IP</th>
            <th v-if="vc.remark">备注</th>
            <th v-if="vc.createdBy">创建人</th>
            <th v-if="vc.createdAt">创建时间</th>
            <th v-if="vc.updatedAt">更新时间</th>
              <th style="width:100px">操作</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="!tableData.length">
            <td colspan="20" class="empty-td">
              <div class="empty-state">
                <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="3" width="18" height="18" rx="2"/><line x1="3" y1="9" x2="21" y2="9"/><line x1="9" y1="21" x2="9" y2="9"/></svg>
                <span>暂无数据</span>
              </div>
            </td>
          </tr>
          <tr v-for="(row, idx) in tableData" :key="row.id" :class="{ 'row-checked': selectedIds.includes(row.id) }">
            <td><input type="checkbox" class="ck" :checked="selectedIds.includes(row.id)" @change="toggleCheck(row.id)" /></td>
            <td class="td-idx">{{ (query.page - 1) * query.pageSize + idx + 1 }}</td>
            <td><span class="status-dot" :class="statusClass(row.deviceStatus)"><span class="sd"></span>{{ statusLabel(row.deviceStatus) }}</span></td>
            <td>
              <div class="device-img-cell">
                <img v-if="row.deviceImg" :src="row.deviceImg" class="device-thumb" @click="previewImg = row.deviceImg" />
                <div v-else class="device-img-empty">
                  <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="3" width="18" height="18" rx="2"/><circle cx="8.5" cy="8.5" r="1.5"/><polyline points="21 15 16 10 5 21"/></svg>
                </div>
              </div>
            </td>
            <td v-if="vc.orgName">{{ row.orgName || '—' }}</td>
            <td v-if="vc.lineName">{{ row.lineName || '—' }}</td>
            <td v-if="vc.deviceNo" class="td-code">{{ row.deviceNo }}</td>
            <td v-if="vc.deviceName" class="td-name">{{ row.deviceName }}</td>
            <td v-if="vc.deviceType"><span v-if="row.deviceType" class="type-pill">{{ row.deviceType }}</span><span v-else class="muted">—</span></td>
            <td v-if="vc.deviceModel">{{ row.deviceModel || '—' }}</td>
            <td v-if="vc.isScheduling"><span class="spill" :class="row.isScheduling ? 's-on' : 's-off'"><span class="sd"></span>{{ row.isScheduling ? '是' : '否' }}</span></td>
            <td v-if="vc.channel" class="td-mono">{{ row.channel ? '通道' + row.channel : '—' }}</td>
            <td v-if="vc.channelCount">{{ row.channelCount }}</td>
            <td v-if="vc.deviceIp" class="td-mono">{{ row.deviceIp || '—' }}</td>
            <td v-if="vc.remark" class="td-desc">{{ row.remark || '—' }}</td>
            <td v-if="vc.createdBy">{{ row.createdBy || '—' }}</td>
            <td v-if="vc.createdAt" class="td-time">{{ fmtDate(row.createdAt) }}</td>
            <td v-if="vc.updatedAt" class="td-time">{{ fmtDate(row.updatedAt) }}</td>
            <td class="td-actions">
              <span class="act-link" @click="handleEdit(row)">编辑</span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
    <div class="pager-bar">
      <div class="pager-info">共 <b>{{ total }}</b> 条，第 {{ query.page }} / {{ totalPages || 1 }} 页</div>
      <div class="pager-ctrl">
        <select v-model.number="query.pageSize" class="pager-size" @change="query.page = 1; fetchData()">
          <option :value="10">10条/页</option><option :value="20">20条/页</option><option :value="50">50条/页</option>
        </select>
        <button class="pager-btn" :disabled="query.page <= 1" @click="query.page--; fetchData()">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="15 18 9 12 15 6"/></svg>
        </button>
        <button v-for="p in pageNumbers" :key="p" class="pager-btn" :class="{ active: p === query.page }" @click="query.page = p; fetchData()">{{ p }}</button>
        <button class="pager-btn" :disabled="query.page >= totalPages" @click="query.page++; fetchData()">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
        </button>
      </div>
    </div>
  </div>

  <!-- 新建/编辑弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="dialogVisible" class="modal-mask" @click.self="dialogVisible = false">
        <div class="modal-box modal-xl">
          <div class="modal-hd">
            <span class="modal-title">{{ dialogMode === 'create' ? '新建设备' : '编辑设备' }}</span>
            <span class="modal-close" @click="dialogVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <!-- 设备图片上传 -->
            <div class="img-upload-row">
              <div class="img-preview" @click="triggerImgInput">
                <img v-if="form.deviceImgPreview || form.deviceImg" :src="form.deviceImgPreview || form.deviceImg" />
                <div v-else class="img-placeholder">
                  <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="3" width="18" height="18" rx="2"/><circle cx="8.5" cy="8.5" r="1.5"/><polyline points="21 15 16 10 5 21"/></svg>
                  <span>点击上传图片</span>
                </div>
              </div>
              <input ref="imgInputRef" type="file" accept="image/*" style="display:none" @change="onImgChange" />
              <div class="img-upload-tip">
                <p>支持 JPG / PNG / WebP，最大 4MB</p>
                <button v-if="form.deviceImgPreview || form.deviceImg" type="button" class="btn btn-ghost btn-xs" @click="form.deviceImgPreview='';form.deviceImgFile=null;form.deviceImg=''">移除图片</button>
              </div>
            </div>

            <div class="form-grid" style="margin-top:16px">
              <div class="form-group span-2">
                <label class="fg-label req">所属组织</label>
                <select v-model="form.orgId" class="fg-input fg-select" @change="onFormOrgChange">
                  <option :value="null">请选择所属组织</option>
                  <option v-for="o in orgOptions" :key="o.id" :value="o.id">{{ o.orgFullName }}</option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label">所属产线</label>
                <select v-model="form.lineId" class="fg-input fg-select" @change="onFormLineChange">
                  <option value="">请选择产线</option>
                  <option v-for="l in lineOptions" :key="l.id" :value="String(l.id)">
                    {{ l.workshopName }} — {{ l.lineName }}
                  </option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label req">设备编号</label>
                <input v-model="form.deviceNo" class="fg-input" placeholder="如 DEV-001" />
              </div>
              <div class="form-group">
                <label class="fg-label req">设备名称</label>
                <input v-model="form.deviceName" class="fg-input" placeholder="请输入设备名称" />
              </div>
              <div class="form-group">
                <label class="fg-label">设备类型</label>
                <input v-model="form.deviceType" class="fg-input" placeholder="如 CNC" />
              </div>
              <div class="form-group">
                <label class="fg-label">设备型号</label>
                <input v-model="form.deviceModel" class="fg-input" placeholder="如 FANUC-0i" />
              </div>
              <div class="form-group">
                <label class="fg-label">是否排产</label>
                <div class="fg-switch" @click="form.isScheduling = !form.isScheduling">
                  <div class="switch-track" :class="{ on: form.isScheduling }"><div class="switch-thumb"></div></div>
                  <span class="switch-text">{{ form.isScheduling ? '是' : '否' }}</span>
                </div>
              </div>
              <div class="form-group">
                <label class="fg-label">采集通道</label>
                <select v-model="form.channel" class="fg-input fg-select">
                  <option value="">请选择通道</option>
                  <option v-for="n in 5" :key="n" :value="String(n)">通道 {{ n }}</option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label">通道数量</label>
                <input v-model.number="form.channelCount" type="number" min="0" class="fg-input" placeholder="0" />
              </div>
              <div class="form-group">
                <label class="fg-label">设备IP</label>
                <input v-model="form.deviceIp" class="fg-input" placeholder="192.168.x.x" />
              </div>
              <div class="form-group span-2">
                <label class="fg-label">备注</label>
                <textarea v-model="form.remark" class="fg-input fg-textarea" rows="2" placeholder="备注信息"></textarea>
              </div>
            </div>

            <!-- 内嵌刀位管理 -->
            <div class="tool-section">
              <div class="tool-section-hd">
                <div class="tool-section-title">
                  <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px"><path d="M14.7 6.3a1 1 0 000 1.4l1.6 1.6a1 1 0 001.4 0l3.77-3.77a6 6 0 01-7.94 7.94l-6.91 6.91a2.12 2.12 0 01-3-3l6.91-6.91a6 6 0 017.94-7.94l-3.76 3.76z"/></svg>
                  刀位管理
                </div>
                <button type="button" class="btn btn-primary btn-xs" @click="addToolRow">
                  <svg width="11" height="11" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/></svg>
                  添加刀位
                </button>
              </div>
              <table class="tool-table">
                <thead>
                  <tr>
                    <th style="width:46px">序号</th>
                    <th>刀位名称</th>
                    <th>刀位号</th>
                    <th style="width:130px">通道</th>
                    <th style="width:120px">操作</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-if="!formTools.length && !newToolRows.length">
                    <td colspan="5" class="empty-td" style="padding:16px!important">
                      <div class="empty-state" style="gap:6px"><span style="font-size:12px">暂无刀位，点击上方「添加刀位」</span></div>
                    </td>
                  </tr>
                  <!-- 已有刀位 -->
                  <tr v-for="(row, idx) in formTools" :key="'t-' + row.id">
                    <td class="td-idx">{{ idx + 1 }}</td>
                    <td>
                      <span v-if="!row._editing">{{ row.toolName }}</span>
                      <input v-else v-model="row._toolName" class="fi-input" style="height:30px" placeholder="刀位名称" />
                    </td>
                    <td>
                      <span v-if="!row._editing">{{ row.toolNo }}</span>
                      <input v-else v-model="row._toolNo" class="fi-input" style="height:30px" placeholder="刀位号" />
                    </td>
                    <td>
                      <span v-if="!row._editing">{{ row.channel ? '通道'+row.channel : '—' }}</span>
                      <select v-else v-model="row._channel" class="fi-input fi-select" style="height:30px">
                        <option value="">不限</option>
                        <option v-for="n in 5" :key="n" :value="String(n)">通道 {{ n }}</option>
                      </select>
                    </td>
                    <td>
                      <template v-if="!row._editing">
                        <span class="act-link" @click="startEditTool(row)">编辑</span>
                        <span class="act-link act-danger" @click="deleteSavedTool(row)">删除</span>
                      </template>
                      <template v-else>
                        <span class="act-link" @click="saveExistingTool(row)">保存</span>
                        <span class="act-link act-danger" @click="cancelEditTool(row)">取消</span>
                      </template>
                    </td>
                  </tr>
                  <!-- 新增行 -->
                  <tr v-for="(row, idx) in newToolRows" :key="'new-' + idx" class="new-tool-row">
                    <td class="td-idx">{{ formTools.length + idx + 1 }}</td>
                    <td><input v-model="row.toolName" class="fi-input" style="height:30px" placeholder="刀位名称" /></td>
                    <td><input v-model="row.toolNo" class="fi-input" style="height:30px" placeholder="刀位号" /></td>
                    <td>
                      <select v-model="row.channel" class="fi-input fi-select" style="height:30px">
                        <option value="">不限</option>
                        <option v-for="n in 5" :key="n" :value="String(n)">通道 {{ n }}</option>
                      </select>
                    </td>
                    <td>
                      <span class="act-link" @click="saveNewTool(idx)">保存</span>
                      <span class="act-link act-danger" @click="newToolRows.splice(idx,1)">取消</span>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="dialogVisible = false">取消</button>
            <button class="btn btn-primary" :disabled="submitting" @click="handleSubmit">
              {{ submitting ? '保存中…' : '确认保存' }}
            </button>
          </div>
        </div>
      </div>
    </transition>

    <!-- 图片预览 -->
    <transition name="modal">
      <div v-if="previewImg" class="modal-mask" @click="previewImg = ''">
        <div class="img-preview-box">
          <img :src="previewImg" class="preview-img" @click.stop />
          <span class="preview-close" @click="previewImg = ''">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
          </span>
        </div>
      </div>
    </transition>

    <!-- 字段设置 -->
    <transition name="modal">
      <div v-if="showColumnSetting" class="modal-mask" @click.self="showColumnSetting = false">
        <div class="modal-box" style="max-width:380px">
          <div class="modal-hd"><span class="modal-title">字段设置</span><span class="modal-close" @click="showColumnSetting = false"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg></span></div>
          <div class="modal-bd"><p class="col-hint">勾选需要显示的字段</p>
            <div class="col-list">
              <label v-for="col in colDefs" :key="col.key" class="col-item">
                <input type="checkbox" class="ck" v-model="vc[col.key]" />{{ col.label }}
              </label>
            </div>
          </div>
          <div class="modal-ft"><button class="btn btn-primary" @click="showColumnSetting = false">确定</button></div>
        </div>
      </div>
    </transition>
  </teleport>
</div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import * as XLSX from 'xlsx'
import { equipDeviceApi, equipOrgApi } from '@/api/equipment.js'
import { orgApi } from '@/api/organization.js'
import { useConfirm } from '@/composables/useConfirm.js'
import { useAuthStore } from '@/stores/auth.js'

const { confirm } = useConfirm()
const authStore = useAuthStore()
const currentUser = computed(() => authStore.userInfo?.realName || authStore.userInfo?.userName || '')

// ── 筛选 ─────────────────────────────────────────────────────
const query = reactive({ orgId: null, deviceNo: '', deviceName: '', deviceType: '', page: 1, pageSize: 20 })
const handleReset = () => { Object.assign(query, { orgId: null, deviceNo: '', deviceName: '', deviceType: '', page: 1 }); fetchData() }
const handleSearch = () => { query.page = 1; fetchData() }

// ── 组织选项 ─────────────────────────────────────────────────
const orgOptions = ref([])
async function loadOrgs() {
  try { const { data } = await orgApi.all(); orgOptions.value = data?.data || [] } catch {}
}

// ── 产线选项（来自设备组织） ──────────────────────────────────
const allOrgLines = ref([])
const lineOptions = computed(() => {
  if (!form.orgId) return allOrgLines.value
  // 用 == 做宽松比较，避免后端返回 number 而 form.orgId 是 string 时过滤失效
  return allOrgLines.value.filter(l => l.orgId == form.orgId)
})

async function loadOrgLines() {
  try {
    const { data } = await equipOrgApi.list({ page: 1, pageSize: 9999 })
    // 保留所有有产线名的记录（同一车间下可能有多条产线）
    allOrgLines.value = (data?.data?.items || []).filter(l => l.lineName)
  } catch {}
}

// ── 列表 ─────────────────────────────────────────────────────
const loading    = ref(false)
const tableData  = ref([])
const total      = ref(0)
const totalPages = computed(() => Math.ceil(total.value / query.pageSize) || 1)
const pageNumbers = computed(() => {
  const pages = [], cur = query.page, tp = totalPages.value
  let s = Math.max(1, cur - 2), e = Math.min(tp, cur + 2)
  if (e - s < 4) { s = Math.max(1, e - 4); e = Math.min(tp, s + 4) }
  for (let i = s; i <= e; i++) pages.push(i)
  return pages
})

async function fetchData() {
  loading.value = true
  try {
    const { data } = await equipDeviceApi.list({ ...query })
    tableData.value = data?.data?.items || []
    total.value     = data?.data?.total || 0
  } catch (e) { ElMessage.error(e.message) }
  finally { loading.value = false }
}

// ── 勾选 ─────────────────────────────────────────────────────
const selectedIds  = ref([])
const isAllChecked = computed(() => tableData.value.length > 0 && tableData.value.every(r => selectedIds.value.includes(r.id)))
function toggleCheck(id)  { selectedIds.value.includes(id) ? selectedIds.value = selectedIds.value.filter(i=>i!==id) : selectedIds.value.push(id) }
function toggleAllCheck() { isAllChecked.value ? selectedIds.value = [] : selectedIds.value = tableData.value.map(r=>r.id) }

// ── 字段设置 ─────────────────────────────────────────────────
const colDefs = [
  { key: 'orgName', label: '所属组织' }, { key: 'lineName', label: '所属产线' },
  { key: 'deviceNo', label: '设备编号' }, { key: 'deviceName', label: '设备名称' },
  { key: 'deviceType', label: '设备类型' }, { key: 'deviceModel', label: '设备型号' },
  { key: 'isScheduling', label: '是否排产' }, { key: 'channel', label: '采集通道' },
  { key: 'channelCount', label: '通道数量' }, { key: 'deviceIp', label: '设备IP' },
  { key: 'remark', label: '备注' }, { key: 'createdBy', label: '创建人' },
  { key: 'createdAt', label: '创建时间' }, { key: 'updatedAt', label: '更新时间' },
]
const vc = reactive(Object.fromEntries(colDefs.map(c => [c.key, true])))
const showColumnSetting = ref(false)

// ── 状态 ─────────────────────────────────────────────────────
function statusClass(s) { if (s==='running') return 's-run'; if (s==='alarm') return 's-alarm'; return 's-off' }
function statusLabel(s) { if (s==='running') return '运行中'; if (s==='alarm') return '报警'; return '离线' }

// ── 图片 ─────────────────────────────────────────────────────
const previewImg  = ref('')
const imgInputRef = ref(null)
function triggerImgInput() { imgInputRef.value?.click() }
function onImgChange(e) {
  const file = e.target.files?.[0]; if (!file) return; e.target.value = ''
  form.deviceImgFile = file
  const reader = new FileReader(); reader.onload = ev => { form.deviceImgPreview = ev.target.result }; reader.readAsDataURL(file)
}

// ── 刀位（弹窗内嵌） ─────────────────────────────────────────
const formTools   = ref([])  // 已保存的刀位（含编辑状态）
const newToolRows = ref([])  // 新增待保存行
let   dialogDeviceId = null

function addToolRow() {
  newToolRows.value.push({ toolName: '', toolNo: '', channel: '', sortOrder: formTools.value.length + newToolRows.value.length })
}

async function saveNewTool(idx) {
  const row = newToolRows.value[idx]
  if (!row.toolName.trim()) return ElMessage.warning('请输入刀位名称')
  if (!row.toolNo.trim())   return ElMessage.warning('请输入刀位号')
  if (!dialogDeviceId) {
    // 新建设备尚无ID，暂存到内存等设备保存后批量提交
    row._pending = true
    ElMessage.success('刀位已暂存，保存设备后自动写入')
    formTools.value.push({ ...row, id: 'pending_' + Date.now(), _editing: false })
    newToolRows.value.splice(idx, 1)
    return
  }
  try {
    const { data } = await equipDeviceApi.saveTool(dialogDeviceId, null, { toolName: row.toolName, toolNo: row.toolNo, channel: row.channel || null, sortOrder: row.sortOrder })
    await reloadTools()
    newToolRows.value.splice(idx, 1)
    ElMessage.success('保存成功')
  } catch (e) { ElMessage.error(e.message) }
}

function startEditTool(row)  { row._editing = true; row._toolName = row.toolName; row._toolNo = row.toolNo; row._channel = row.channel }
function cancelEditTool(row) { row._editing = false }

async function saveExistingTool(row) {
  if (!row._toolName.trim()) return ElMessage.warning('请输入刀位名称')
  if (!row._toolNo.trim())   return ElMessage.warning('请输入刀位号')
  if (String(row.id).startsWith('pending_')) {
    row.toolName = row._toolName; row.toolNo = row._toolNo; row.channel = row._channel; row._editing = false
    return
  }
  try {
    await equipDeviceApi.saveTool(dialogDeviceId, row.id, { toolName: row._toolName, toolNo: row._toolNo, channel: row._channel || null, sortOrder: row.sortOrder })
    row.toolName = row._toolName; row.toolNo = row._toolNo; row.channel = row._channel; row._editing = false
    ElMessage.success('保存成功')
  } catch (e) { ElMessage.error(e.message) }
}

async function deleteSavedTool(row) {
  try {
    await confirm({ title: '删除确认', message: `确定删除刀位「${row.toolName}」？`, type: 'danger', confirmText: '删除' })
    if (!String(row.id).startsWith('pending_')) {
      await equipDeviceApi.deleteTool(row.id)
    }
    formTools.value = formTools.value.filter(t => t.id !== row.id)
    ElMessage.success('删除成功')
  } catch (e) { if (e) ElMessage.error(e.message) }
}

async function reloadTools() {
  if (!dialogDeviceId) return
  try {
    const { data } = await equipDeviceApi.getTools(dialogDeviceId)
    formTools.value = (data?.data || []).map(t => ({ ...t, _editing: false, _toolName: t.toolName, _toolNo: t.toolNo, _channel: t.channel }))
  } catch {}
}

// ── 弹窗 ─────────────────────────────────────────────────────
const dialogVisible = ref(false)
const dialogMode    = ref('create')
const submitting    = ref(false)
const form = reactive({
  id: null, orgId: null, orgName: '', lineId: '', lineName: '',
  deviceNo: '', deviceName: '', deviceType: '', deviceModel: '',
  deviceImg: '', deviceImgPreview: '', deviceImgFile: null,
  isScheduling: false, channel: '', channelCount: 0, deviceIp: '', remark: ''
})

function resetForm() {
  Object.assign(form, { id: null, orgId: null, orgName: '', lineId: '', lineName: '',
    deviceNo: '', deviceName: '', deviceType: '', deviceModel: '',
    deviceImg: '', deviceImgPreview: '', deviceImgFile: null,
    isScheduling: false, channel: '', channelCount: 0, deviceIp: '', remark: '' })
  formTools.value = []; newToolRows.value = []; dialogDeviceId = null
}

function handleCreate() { resetForm(); dialogMode.value = 'create'; dialogVisible.value = true }

async function handleEdit(row) {
  resetForm(); dialogMode.value = 'edit'; dialogDeviceId = row.id
  Object.assign(form, {
    id: row.id, orgId: row.orgId, orgName: row.orgName || '',
    lineId: row.lineId || '', lineName: row.lineName || '',
    deviceNo: row.deviceNo, deviceName: row.deviceName,
    deviceType: row.deviceType || '', deviceModel: row.deviceModel || '',
    deviceImg: row.deviceImg || '',
    isScheduling: row.isScheduling, channel: row.channel || '',
    channelCount: row.channelCount, deviceIp: row.deviceIp || '', remark: row.remark || ''
  })
  await reloadTools()
  dialogVisible.value = true
}

function onFormOrgChange() {
  const o = orgOptions.value.find(x => x.id === form.orgId)
  form.orgName = o?.orgFullName || ''
  form.lineId = ''; form.lineName = ''
}

function onFormLineChange() {
  const l = allOrgLines.value.find(x => String(x.id) === form.lineId)
  form.lineName = l?.lineName || ''
}

async function handleSubmit() {
  if (!form.deviceNo.trim()) return ElMessage.warning('请输入设备编号')
  if (!form.deviceName.trim()) return ElMessage.warning('请输入设备名称')
  submitting.value = true
  try {
    const payload = {
      orgId: form.orgId, orgName: form.orgName,
      lineId: form.lineId || null, lineName: form.lineName || null,
      deviceNo: form.deviceNo, deviceName: form.deviceName,
      deviceType: form.deviceType || null, deviceModel: form.deviceModel || null,
      isScheduling: form.isScheduling, channel: form.channel || null,
      channelCount: form.channelCount, deviceIp: form.deviceIp || null,
      remark: form.remark || null, createdBy: currentUser.value
    }
    let deviceId = form.id
    if (dialogMode.value === 'create') {
      const res = await equipDeviceApi.create(payload)
      deviceId = res?.data?.data
      ElMessage.success('创建成功')
    } else {
      await equipDeviceApi.update(form.id, payload)
      ElMessage.success('更新成功')
    }

    // 上传图片
    if (form.deviceImgFile && deviceId) {
      try { await equipDeviceApi.uploadImage(deviceId, form.deviceImgFile) } catch { ElMessage.warning('设备已保存，但图片上传失败') }
    }

    // 保存暂存的刀位（新建设备时的 pending 刀位）
    if (deviceId) {
      const pendingTools = formTools.value.filter(t => String(t.id).startsWith('pending_'))
      for (const t of pendingTools) {
        try { await equipDeviceApi.saveTool(deviceId, null, { toolName: t.toolName, toolNo: t.toolNo, channel: t.channel || null, sortOrder: t.sortOrder }) } catch {}
      }
    }

    dialogVisible.value = false; fetchData()
  } catch (e) { ElMessage.error(e.message) }
  finally { submitting.value = false }
}

// ── 删除 ─────────────────────────────────────────────────────
async function handleBatchDelete() {
  try {
    await confirm({ title: '批量删除', message: `确定删除选中的 ${selectedIds.value.length} 台设备？`, type: 'danger', confirmText: '删除' })
    await equipDeviceApi.deleteBatch(selectedIds.value)
    ElMessage.success('删除成功'); selectedIds.value = []; fetchData()
  } catch (e) { if (e) ElMessage.error(e.message) }
}

// ── 导出导入 ─────────────────────────────────────────────────
function handleExportData() {
  if (!tableData.value.length) return ElMessage.warning('当前无数据可导出')
  const rows = tableData.value.map(r => ({
    '所属组织': r.orgName||'', '所属产线': r.lineName||'', '设备编号': r.deviceNo, '设备名称': r.deviceName,
    '设备类型': r.deviceType||'', '设备型号': r.deviceModel||'', '是否排产': r.isScheduling?'是':'否',
    '采集通道': r.channel?'通道'+r.channel:'', '通道数量': r.channelCount, '设备IP': r.deviceIp||'', '备注': r.remark||''
  }))
  const ws = XLSX.utils.json_to_sheet(rows); ws['!cols'] = Object.keys(rows[0]).map(() => ({ wch: 18 }))
  const wb = XLSX.utils.book_new(); XLSX.utils.book_append_sheet(wb, ws, '设备列表')
  XLSX.writeFile(wb, `设备列表_${fmtFileName()}.xlsx`); ElMessage.success('导出成功')
}

const importInputRef = ref(null)
function handleImport() { importInputRef.value?.click() }
async function onFileChange(e) {
  const file = e.target.files?.[0]; if (!file) return; e.target.value = ''
  const buf = await file.arrayBuffer()
  const wb = XLSX.read(buf, { type: 'array' })
  const rows = XLSX.utils.sheet_to_json(wb.Sheets[wb.SheetNames[0]], { defval: '' })
  if (!rows.length) return ElMessage.warning('文件中无数据行')
  let ok = 0, fail = 0
  for (const row of rows) {
    if (!row['设备编号'] || !row['设备名称']) { fail++; continue }
    try {
      await equipDeviceApi.create({ orgId: null, orgName: row['所属组织']||null, lineId: null, lineName: row['所属产线']||null, deviceNo: row['设备编号'], deviceName: row['设备名称'], deviceType: row['设备类型']||null, deviceModel: row['设备型号']||null, isScheduling: row['是否排产']==='是', channel: row['采集通道']||null, channelCount: Number(row['通道数量'])||0, deviceIp: row['设备IP']||null, remark: row['备注']||null, createdBy: currentUser.value }); ok++
    } catch { fail++ }
  }
  ElMessage.success(`导入完成：成功 ${ok} 条${fail ? `，跳过 ${fail} 条` : ''}`); fetchData()
}

// ── 工具 ─────────────────────────────────────────────────────
function fmtDate(v) {
  if (!v) return '—'
  const d = new Date(v), p = n => String(n).padStart(2,'0')
  return `${d.getFullYear()}-${p(d.getMonth()+1)}-${p(d.getDate())} ${p(d.getHours())}:${p(d.getMinutes())}`
}
function fmtFileName() {
  const d = new Date(), p = n => String(n).padStart(2,'0')
  return `${d.getFullYear()}${p(d.getMonth()+1)}${p(d.getDate())}_${p(d.getHours())}${p(d.getMinutes())}`
}

onMounted(() => { loadOrgs(); loadOrgLines(); fetchData() })
</script>

<style scoped>
.eq-list-page { display: flex; flex-direction: column; gap: 14px; }
.device-img-cell { width: 44px; height: 44px; }
.device-thumb { width: 44px; height: 44px; object-fit: cover; border-radius: 6px; cursor: zoom-in; border: 1px solid var(--border); transition: transform .15s; }
.device-thumb:hover { transform: scale(1.08); }
.device-img-empty { width: 44px; height: 44px; display: flex; align-items: center; justify-content: center; border-radius: 6px; background: var(--bg); border: 1px dashed var(--border); }
.img-upload-row { display: flex; align-items: flex-start; gap: 16px; }
.img-preview { width: 100px; height: 100px; border-radius: 8px; border: 1.5px dashed var(--border); overflow: hidden; cursor: pointer; display: flex; align-items: center; justify-content: center; transition: border-color .15s; background: var(--bg); flex-shrink: 0; }
.img-preview:hover { border-color: var(--primary); }
.img-preview img { width: 100%; height: 100%; object-fit: cover; }
.img-placeholder { display: flex; flex-direction: column; align-items: center; gap: 6px; color: var(--text-muted); font-size: 11px; }
.img-upload-tip { display: flex; flex-direction: column; gap: 6px; font-size: 12px; color: var(--text-muted); padding-top: 8px; }
.img-preview-box { position: relative; display: flex; align-items: center; justify-content: center; }
.preview-img { max-width: 90vw; max-height: 85vh; border-radius: 8px; box-shadow: 0 20px 60px rgba(0,0,0,0.3); }
.preview-close { position: absolute; top: -16px; right: -16px; width: 36px; height: 36px; background: rgba(255,255,255,0.9); border-radius: 50%; display: flex; align-items: center; justify-content: center; cursor: pointer; }
.status-dot { display: inline-flex; align-items: center; gap: 4px; font-size: 11.5px; font-weight: 600; padding: 2px 8px; border-radius: 20px; white-space: nowrap; }
.s-run { background: var(--success-light); color: var(--success); }
.s-run .sd { background: var(--success); width:6px; height:6px; border-radius:50%; }
.s-alarm { background: #FEE2E2; color: var(--danger); }
.s-alarm .sd { background: var(--danger); width:6px; height:6px; border-radius:50%; }
.s-off { background: var(--bg); color: var(--text-muted); }
.s-off .sd { background: var(--text-muted); width:6px; height:6px; border-radius:50%; }
.type-pill { display: inline-block; padding: 2px 8px; border-radius: 4px; font-size: 11.5px; font-weight: 500; background: var(--teal-light); color: var(--teal); }

/* 内嵌刀位 */
.tool-section { margin-top: 20px; border: 1.5px solid var(--border); border-radius: var(--rsm); overflow: hidden; }
.tool-section-hd { display: flex; align-items: center; justify-content: space-between; padding: 10px 14px; background: var(--bg); border-bottom: 1px solid var(--border); }
.tool-section-title { display: flex; align-items: center; font-size: 13px; font-weight: 700; color: var(--text-primary); }
.tool-table { width: 100%; border-collapse: collapse; font-size: 13px; }
.tool-table th { text-align: left; padding: 8px 12px; font-size: 10.5px; font-weight: 700; color: var(--text-muted); background: var(--bg); border-bottom: 1px solid var(--border); }
.tool-table td { padding: 8px 12px; border-bottom: 1px solid var(--border); color: var(--text-secondary); }
.tool-table tr:last-child td { border-bottom: none; }
.new-tool-row td { background: rgba(59,91,252,0.02); }

/* 公共 */
.card { background: var(--card-bg); border-radius: var(--rlg); box-shadow: var(--shadow); overflow: hidden; }
.card-hd { padding: 13px 16px; border-bottom: 1px solid var(--border); display: flex; align-items: center; justify-content: space-between; }
.card-t { font-size: 14px; font-weight: 700; display: flex; align-items: center; }
.card-bd { padding: 14px 16px; }
.hd-actions { display: flex; align-items: center; gap: 8px; flex-wrap: wrap; }
.pill-c { background: var(--primary-light); color: var(--primary); padding: 3px 10px; border-radius: 20px; font-size: 11px; font-weight: 600; }
.lnk { font-size: 12px; color: var(--primary); cursor: pointer; display: flex; align-items: center; gap: 3px; }
.btn { display: inline-flex; align-items: center; gap: 4px; padding: 7px 14px; border-radius: var(--rsm); font-size: 13px; font-weight: 600; cursor: pointer; border: 1.5px solid transparent; transition: all .15s; font-family: inherit; }
.btn-primary { background: var(--primary); color: #fff; border-color: var(--primary); }
.btn-primary:hover { opacity: .9; }
.btn-primary:disabled { opacity: .5; cursor: not-allowed; }
.btn-ghost { background: var(--card-bg); color: var(--text-secondary); border-color: var(--border); }
.btn-ghost:hover { color: var(--primary); border-color: var(--primary); background: var(--primary-light); }
.btn-ghost:disabled { opacity: .4; cursor: not-allowed; }
.btn-sm { padding: 5px 10px; font-size: 12px; }
.btn-xs { padding: 3px 8px; font-size: 11px; }
.filter-row { display: flex; align-items: flex-end; gap: 12px; flex-wrap: wrap; }
.filter-item { display: flex; flex-direction: column; gap: 4px; min-width: 160px; flex: 1; max-width: 220px; }
.fi-label { font-size: 11px; font-weight: 600; color: var(--text-muted); text-transform: uppercase; letter-spacing: .05em; }
.fi-input { height: 34px; padding: 0 10px; border: 1.5px solid var(--border); border-radius: var(--rsm); font-size: 13px; font-family: inherit; background: var(--card-bg); color: var(--text-primary); outline: none; transition: border .15s; width: 100%; box-sizing: border-box; }
.fi-input:focus { border-color: var(--primary); box-shadow: 0 0 0 3px rgba(59,91,252,0.1); }
.fi-select { appearance: none; background-image: url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat: no-repeat; background-position: right 10px center; padding-right: 28px; }
.tw { overflow-x: auto; }
table { width: 100%; border-collapse: collapse; font-size: 13px; }
th { text-align: left; padding: 9px 14px; font-size: 10.5px; font-weight: 700; color: var(--text-muted); background: var(--bg); border-bottom: 1px solid var(--border); white-space: nowrap; }
td { padding: 9px 14px; border-bottom: 1px solid var(--border); color: var(--text-secondary); white-space: nowrap; max-width: 180px; overflow: hidden; text-overflow: ellipsis; vertical-align: middle; }
tr:last-child td { border-bottom: none; }
tr:hover td { background: rgba(59,91,252,0.02); }
tr.row-checked td { background: var(--primary-light); }
.td-idx { color: var(--text-muted); font-size: 12px; text-align: center; }
.td-code { font-weight: 600; color: var(--primary); font-family: 'SF Mono', monospace; font-size: 12.5px; }
.td-name { font-weight: 600; color: var(--text-primary); }
.td-mono { font-family: 'SF Mono', monospace; font-size: 12.5px; }
.td-time { font-size: 12px; color: var(--text-muted); }
.td-desc { max-width: 160px; }
.muted { color: var(--text-muted); }
.ck { width: 15px; height: 15px; accent-color: var(--primary); cursor: pointer; }
.empty-td { text-align: center; padding: 40px !important; }
.empty-state { display: flex; flex-direction: column; align-items: center; gap: 8px; color: var(--text-muted); font-size: 13px; }
.td-actions { display: flex; gap: 6px; flex-wrap: nowrap; align-items: center; white-space: nowrap; }
.act-link { font-size: 12.5px; font-weight: 500; color: var(--primary); cursor: pointer; padding: 2px 6px; border-radius: 4px; transition: background .15s; display: inline-flex; align-items: center; }
.act-link:hover { background: var(--primary-light); }
.act-danger { color: var(--danger); }
.act-danger:hover { background: #FEE2E2; }
.spill { display: inline-flex; align-items: center; gap: 5px; padding: 2px 9px; border-radius: 20px; font-size: 11.5px; font-weight: 600; }
.sd { width: 6px; height: 6px; border-radius: 50%; }
.s-on { background: var(--success-light); color: var(--success); } .s-on .sd { background: var(--success); }
.s-off { background: var(--bg); color: var(--text-muted); } .s-off .sd { background: var(--text-muted); }
.pager-bar { display: flex; align-items: center; justify-content: space-between; padding: 10px 16px; border-top: 1px solid var(--border); }
.pager-info { font-size: 12px; color: var(--text-muted); } .pager-info b { color: var(--text-primary); font-weight: 700; }
.pager-ctrl { display: flex; align-items: center; gap: 4px; }
.pager-size { height: 30px; padding: 0 24px 0 8px; border: 1.5px solid var(--border); border-radius: 6px; font-size: 12px; font-family: inherit; background: var(--card-bg); color: var(--text-secondary); outline: none; appearance: none; background-image: url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat: no-repeat; background-position: right 6px center; cursor: pointer; margin-right: 4px; }
.pager-btn { width: 30px; height: 30px; display: flex; align-items: center; justify-content: center; border-radius: 6px; border: 1.5px solid var(--border); background: var(--card-bg); color: var(--text-secondary); font-size: 12px; font-weight: 600; cursor: pointer; transition: all .15s; font-family: inherit; }
.pager-btn:hover:not(:disabled) { border-color: var(--primary); color: var(--primary); background: var(--primary-light); }
.pager-btn.active { background: var(--primary); color: #fff; border-color: var(--primary); }
.pager-btn:disabled { opacity: .35; cursor: not-allowed; }
.modal-mask { position: fixed; inset: 0; background: rgba(0,0,0,0.35); z-index: 2000; display: flex; align-items: center; justify-content: center; backdrop-filter: blur(2px); }
.modal-box { background: var(--card-bg); border-radius: var(--rlg); width: 100%; max-width: 560px; box-shadow: 0 20px 60px rgba(0,0,0,0.2); overflow: hidden; max-height: 90vh; display: flex; flex-direction: column; }
.modal-xl { max-width: 800px; }
.modal-hd { padding: 16px 20px; border-bottom: 1px solid var(--border); display: flex; align-items: center; justify-content: space-between; flex-shrink: 0; }
.modal-title { font-size: 15px; font-weight: 700; }
.modal-close { cursor: pointer; color: var(--text-muted); display: flex; padding: 4px; border-radius: 6px; transition: all .15s; }
.modal-close:hover { background: #FEE2E2; color: var(--danger); }
.modal-bd { padding: 20px; overflow-y: auto; }
.modal-ft { padding: 14px 20px; border-top: 1px solid var(--border); display: flex; justify-content: flex-end; gap: 8px; flex-shrink: 0; }
.form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 14px; }
.form-group { display: flex; flex-direction: column; gap: 4px; }
.form-group.span-2 { grid-column: span 2; }
.fg-label { font-size: 12px; font-weight: 600; color: var(--text-secondary); }
.fg-label.req::after { content: ' *'; color: var(--danger); }
.fg-input { height: 36px; padding: 0 10px; border: 1.5px solid var(--border); border-radius: var(--rsm); font-size: 13px; font-family: inherit; background: var(--card-bg); color: var(--text-primary); outline: none; transition: border .15s; width: 100%; box-sizing: border-box; }
.fg-input:focus { border-color: var(--primary); box-shadow: 0 0 0 3px rgba(59,91,252,0.1); }
.fg-textarea { height: auto; padding: 8px 10px; resize: vertical; }
.fg-select { appearance: none; background-image: url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat: no-repeat; background-position: right 10px center; padding-right: 28px; cursor: pointer; }
.fg-switch { display: flex; align-items: center; gap: 8px; cursor: pointer; height: 36px; }
.switch-track { width: 40px; height: 22px; border-radius: 11px; background: var(--border); position: relative; transition: background .2s; }
.switch-track.on { background: var(--primary); }
.switch-thumb { width: 18px; height: 18px; border-radius: 50%; background: #fff; position: absolute; top: 2px; left: 2px; transition: transform .2s; box-shadow: 0 1px 3px rgba(0,0,0,0.15); }
.switch-track.on .switch-thumb { transform: translateX(18px); }
.switch-text { font-size: 13px; color: var(--text-secondary); }
.col-hint { font-size: 12px; color: var(--text-muted); margin-bottom: 10px; }
.col-list { display: grid; grid-template-columns: 1fr 1fr; gap: 6px; }
.col-item { display: flex; align-items: center; gap: 6px; padding: 6px 8px; border-radius: 6px; cursor: pointer; font-size: 13px; color: var(--text-secondary); }
.modal-enter-active { transition: opacity .2s ease; }
.modal-enter-active .modal-box { animation: modal-in .25s ease; }
.modal-leave-active { transition: opacity .15s ease; }
.modal-leave-active .modal-box { animation: modal-in .15s ease reverse; }
@keyframes modal-in { from { transform: translateY(-20px) scale(.97); opacity: 0 } to { transform: none; opacity: 1 } }
</style>
