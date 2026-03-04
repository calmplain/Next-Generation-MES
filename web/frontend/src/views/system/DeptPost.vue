<template>
<div class="page">
  <!-- 搜索卡片 -->
  <div class="card">
    <div class="card-hd">
      <span class="card-t">
        <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:6px;vertical-align:-2px">
          <circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/>
        </svg>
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
          <span class="fi-label">岗位名称</span>
          <input v-model="query.postName" class="fi-input" placeholder="输入岗位名称" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">部门名称</span>
          <input v-model="query.deptName" class="fi-input" placeholder="输入部门名称" @keyup.enter="handleSearch" />
        </div>
        <button class="btn btn-primary" @click="handleSearch">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
          查询
        </button>
      </div>
    </div>
  </div>

  <!-- 双栏主区域 -->
  <div class="dual-layout">
    <!-- 左侧：树形结构 -->
    <div class="card tree-panel">
      <div class="card-hd">
        <span class="card-t">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px;vertical-align:-2px">
            <line x1="8" y1="6" x2="21" y2="6"/><line x1="8" y1="12" x2="21" y2="12"/><line x1="8" y1="18" x2="21" y2="18"/>
            <line x1="3" y1="6" x2="3.01" y2="6"/><line x1="3" y1="12" x2="3.01" y2="12"/><line x1="3" y1="18" x2="3.01" y2="18"/>
      </svg>
          组织架构树
        </span>
        <span class="lnk" @click="expandAll">全展开</span>
      </div>
      <div class="tree-body" v-loading="treeLoading">
        <div v-if="!treeData.length" class="tree-empty">
          <svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="7" width="6" height="6" rx="1"/><rect x="16" y="7" width="6" height="6" rx="1"/><rect x="9" y="2" width="6" height="6" rx="1"/><line x1="12" y1="8" x2="12" y2="13"/><line x1="5" y1="10" x2="5" y2="13"/><line x1="19" y1="10" x2="19" y2="13"/><line x1="5" y1="13" x2="19" y2="13"/></svg>
          <span>暂无数据</span>
        </div>
        <tree-node
          v-for="node in treeData"
          :key="node.id"
          :node="node"
          :selected-id="selectedNodeId"
          :expanded-ids="expandedIds"
          @select="onNodeSelect"
          @toggle="onNodeToggle"
        />
      </div>
    </div>

    <!-- 右侧：列表 -->
    <div class="card list-panel">
      <div class="card-hd">
        <span class="card-t">
          {{ selectedNodeName || '部门岗位列表' }}
          <span v-if="selectedNodeName" class="node-path-badge">{{ selectedNodePath }}</span>
        </span>
        <div class="hd-actions">
          <span class="pill-c">{{ total }} 条记录</span>
          <button class="btn btn-primary btn-sm" @click="handleCreate">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/></svg>
            新建部门岗位
          </button>
          <button class="btn btn-ghost btn-sm" :disabled="!selectedIds.length" @click="handleBatchDelete">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14a2 2 0 01-2 2H8a2 2 0 01-2-2L5 6"/><path d="M10 11v6"/><path d="M14 11v6"/></svg>
            删除
          </button>
          <button class="btn btn-ghost btn-sm" :disabled="!selectedIds.length" @click="openPermDialog">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="11" width="18" height="11" rx="2" ry="2"/><path d="M7 11V7a5 5 0 0110 0v4"/></svg>
            权限设置
          </button>
          <button class="btn btn-ghost btn-sm" @click="showColumnSetting = true">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="4" y1="21" x2="4" y2="14"/><line x1="4" y1="10" x2="4" y2="3"/><line x1="12" y1="21" x2="12" y2="12"/><line x1="12" y1="8" x2="12" y2="3"/><line x1="20" y1="21" x2="20" y2="16"/><line x1="20" y1="12" x2="20" y2="3"/><line x1="1" y1="14" x2="7" y2="14"/><line x1="9" y1="8" x2="15" y2="8"/><line x1="17" y1="16" x2="23" y2="16"/></svg>
            字段设置
          </button>
        </div>
      </div>
      <div class="tw" v-loading="loading">
        <table>
          <thead>
            <tr>
              <th style="width:40px"><input type="checkbox" class="ck" :checked="isAllChecked" @change="toggleAllCheck" /></th>
              <th v-if="vc.deptCode">部门编号</th>
              <th v-if="vc.deptName">部门名称</th>
              <th v-if="vc.parentName">上级部门</th>
              <th v-if="vc.manager">部门负责人</th>
              <th v-if="vc.deptType">部门类型</th>
              <th v-if="vc.postName">岗位名称</th>
              <th v-if="vc.orgName">所属组织</th>
              <th v-if="vc.remark">备注</th>
              <th style="width:160px">操作</th>
            </tr>
          </thead>
          <tbody>
            <tr v-if="!tableData.length">
              <td :colspan="visibleCount + 2" class="empty-td">
                <div class="empty-state">
                  <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="7" width="6" height="6" rx="1"/><rect x="16" y="7" width="6" height="6" rx="1"/><rect x="9" y="2" width="6" height="6" rx="1"/><line x1="12" y1="8" x2="12" y2="16"/></svg>
                  <span>{{ selectedNodeId ? '该节点下暂无数据' : '请在左侧选择部门节点' }}</span>
                </div>
              </td>
            </tr>
            <tr v-for="row in tableData" :key="row.id" :class="{ 'row-checked': selectedIds.includes(row.id) }">
              <td><input type="checkbox" class="ck" :checked="selectedIds.includes(row.id)" @change="toggleCheck(row.id)" /></td>
              <td v-if="vc.deptCode" class="td-code">{{ row.deptCode }}</td>
              <td v-if="vc.deptName" class="td-name">{{ row.deptName }}</td>
              <td v-if="vc.parentName">{{ row.parentName || '—' }}</td>
              <td v-if="vc.manager">{{ row.manager || '—' }}</td>
              <td v-if="vc.deptType"><span class="spill" :class="'dt-' + row.deptType">{{ deptTypeLabel(row.deptType) }}</span></td>
              <td v-if="vc.postName">{{ row.postName || '—' }}</td>
              <td v-if="vc.orgName">{{ row.orgName || '—' }}</td>
              <td v-if="vc.remark" class="td-desc">{{ row.remark || '—' }}</td>
              <td class="td-actions">
                <span class="act-link" @click="handleDetail(row)">查看</span>
                <span class="act-link" @click="handleEdit(row)">编辑</span>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
      <!-- 分页 -->
      <div class="pager-bar">
        <div class="pager-info">共 <b>{{ total }}</b> 条，第 {{ query.page }} / {{ totalPages || 1 }} 页</div>
        <div class="pager-ctrl">
          <select v-model.number="query.pageSize" class="pager-size" @change="query.page = 1; fetchList()">
            <option :value="10">10条/页</option>
            <option :value="20">20条/页</option>
            <option :value="50">50条/页</option>
            <option :value="100">100条/页</option>
          </select>
          <button class="pager-btn" :disabled="query.page <= 1" @click="query.page--; fetchList()">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="15 18 9 12 15 6"/></svg>
          </button>
          <button v-for="p in pageNumbers" :key="p" class="pager-btn" :class="{ active: p === query.page }" @click="query.page = p; fetchList()">{{ p }}</button>
          <button class="pager-btn" :disabled="query.page >= totalPages" @click="query.page++; fetchList()">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
          </button>
        </div>
      </div>
    </div>
  </div>

  <!-- 新建/编辑弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="dialogVisible" class="modal-mask" @click.self="dialogVisible = false">
        <div class="modal-box">
          <div class="modal-hd">
            <span class="modal-title">{{ dialogMode === 'create' ? '新建部门岗位' : '编辑部门岗位' }}</span>
            <span class="modal-close" @click="dialogVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="form-grid">
              <div class="form-group">
                <label class="fg-label req">部门编号</label>
                <input v-model="form.deptCode" class="fg-input" placeholder="如 DEPT-001" :disabled="dialogMode === 'edit'" />
              </div>
              <div class="form-group">
                <label class="fg-label req">部门名称</label>
                <input v-model="form.deptName" class="fg-input" placeholder="部门/科室/岗位名称" />
              </div>
              <div class="form-group">
                <label class="fg-label">上级部门</label>
                <select v-model="form.parentId" class="fg-input fg-select">
                  <option :value="null">无（顶级部门）</option>
                  <option v-for="opt in parentOptions" :key="opt.id" :value="opt.id">{{ opt.label }}</option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label">部门类型</label>
                <select v-model="form.deptType" class="fg-input fg-select">
                  <option v-for="t in deptTypes" :key="t.value" :value="t.value">{{ t.label }}</option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label">部门负责人</label>
                <input v-model="form.manager" class="fg-input" placeholder="负责人姓名" />
              </div>
              <div class="form-group">
                <label class="fg-label">岗位名称</label>
                <input v-model="form.postName" class="fg-input" placeholder="岗位名称（岗位节点填写）" />
              </div>
              <div class="form-group span-2">
                <label class="fg-label">所属组织</label>
                <input v-model="form.orgName" class="fg-input" placeholder="所属组织名称" />
              </div>
              <div class="form-group span-2">
                <label class="fg-label">备注</label>
                <textarea v-model="form.remark" class="fg-input fg-textarea" rows="2" placeholder="备注信息"></textarea>
              </div>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="dialogVisible = false">取消</button>
            <button class="btn btn-primary" :disabled="submitting" @click="handleSubmit">
              {{ submitting ? '提交中...' : '确定' }}
            </button>
          </div>
        </div>
      </div>
    </transition>
  </teleport>

  <!-- 详情弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="detailVisible" class="modal-mask" @click.self="detailVisible = false">
        <div class="modal-box" style="max-width:540px">
          <div class="modal-hd">
            <span class="modal-title">部门岗位详情</span>
            <span class="modal-close" @click="detailVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="detail-grid">
              <div class="dg-item"><span class="dg-label">部门编号</span><span class="dg-value td-code">{{ detail.deptCode }}</span></div>
              <div class="dg-item"><span class="dg-label">部门类型</span><span class="dg-value"><span class="spill" :class="'dt-' + detail.deptType">{{ deptTypeLabel(detail.deptType) }}</span></span></div>
              <div class="dg-item span-2"><span class="dg-label">部门名称</span><span class="dg-value td-name">{{ detail.deptName }}</span></div>
              <div class="dg-item"><span class="dg-label">上级部门</span><span class="dg-value">{{ detail.parentName || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">部门负责人</span><span class="dg-value">{{ detail.manager || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">岗位名称</span><span class="dg-value">{{ detail.postName || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">所属组织</span><span class="dg-value">{{ detail.orgName || '—' }}</span></div>
              <div class="dg-item span-2"><span class="dg-label">备注</span><span class="dg-value">{{ detail.remark || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">创建人</span><span class="dg-value">{{ detail.createdBy || '—' }}</span></div>
              <div class="dg-item"><span class="dg-label">创建时间</span><span class="dg-value td-time">{{ fmtDate(detail.createdAt) }}</span></div>
              <div class="dg-item span-2"><span class="dg-label">更新时间</span><span class="dg-value td-time">{{ fmtDate(detail.updatedAt) }}</span></div>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="detailVisible = false">关闭</button>
            <button class="btn btn-primary" @click="detailVisible = false; handleEdit(detail)">编辑</button>
          </div>
        </div>
      </div>
    </transition>
  </teleport>

  <!-- 权限设置弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="permDialogVisible" class="modal-mask" @click.self="permDialogVisible = false">
        <div class="modal-box" style="max-width:520px">
          <div class="modal-hd">
            <span class="modal-title">权限设置 — 已选 {{ selectedIds.length }} 个部门岗位</span>
            <span class="modal-close" @click="permDialogVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="perm-editor">
              <div class="perm-cats">
                <div v-for="cat in permCats" :key="cat.key"
                     class="perm-cat" :class="{ active: activeCat === cat.key }"
                     @click="activeCat = cat.key">
                  <span class="cat-dot" :style="{ background: cat.color }"></span>
                  {{ cat.label }}
                  <span class="cat-badge">{{ countCatPerms(cat.key) }}</span>
                </div>
              </div>
              <div class="perm-items">
                <label v-for="p in currentCatPerms" :key="p.code" class="perm-item">
                  <input type="checkbox" class="ck" :value="p.code" v-model="permSelected" />
                  <span class="pi-label">{{ p.label }}</span>
                  <span class="pi-code">{{ p.code }}</span>
                </label>
              </div>
            </div>
            <div class="perm-selected-bar">
              已选 <b>{{ permSelected.length }}</b> 项
              <span class="lnk" style="margin-left:8px" @click="permSelected = [...allPermCodes]">全选</span>
              <span class="lnk" style="margin-left:6px" @click="permSelected = []">清空</span>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="permDialogVisible = false">取消</button>
            <button class="btn btn-primary" @click="permDialogVisible = false; ElMessage.success('权限已更新')">确定应用</button>
          </div>
        </div>
      </div>
    </transition>
  </teleport>

  <!-- 字段设置弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="showColumnSetting" class="modal-mask" @click.self="showColumnSetting = false">
        <div class="modal-box" style="max-width:360px">
          <div class="modal-hd">
            <span class="modal-title">字段设置</span>
            <span class="modal-close" @click="showColumnSetting = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <p class="col-hint">勾选要在列表中显示的字段</p>
            <div class="col-list">
              <label v-for="col in allColumns" :key="col.key" class="col-item">
                <input type="checkbox" class="ck" :value="col.key" v-model="checkedColumns" />
                <span>{{ col.label }}</span>
              </label>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="checkedColumns = allColumns.map(c => c.key)">全选</button>
            <button class="btn btn-primary" @click="applyColumns">确定</button>
          </div>
        </div>
      </div>
    </transition>
  </teleport>
</div>
</template>

<script setup>
import { ref, reactive, computed, onMounted, defineComponent, h } from 'vue'
import { ElMessage } from 'element-plus'
import { deptApi } from '@/api/dept.js'
import { useConfirm } from '@/composables/useConfirm.js'

const { confirm } = useConfirm()

// ── 树节点递归组件 ────────────────────────────────────────────────
const TreeNode = defineComponent({
  name: 'TreeNode',
  props: {
    node:        { type: Object, required: true },
    selectedId:  { type: Number, default: null },
    expandedIds: { type: Set,    required: true },
  },
  emits: ['select', 'toggle'],
  setup(props, { emit }) {
    const typeIcon = (t) => {
      if (t === 'section') return '#8B5CF6'
      if (t === 'post')    return '#10B981'
      return '#3B5BFC'
    }
    return () => {
      const { node, selectedId, expandedIds } = props
      const expanded   = expandedIds.has(node.id)
      const hasChildren = node.children && node.children.length > 0
      const isSelected  = selectedId === node.id
      return h('div', { class: 'tree-node-wrap' }, [
        h('div', {
          class: ['tree-row', { 'tree-selected': isSelected }],
          onClick: () => emit('select', node),
        }, [
          h('span', {
            class: ['tree-toggle', hasChildren ? '' : 'no-children'],
            onClick: (e) => { e.stopPropagation(); if (hasChildren) emit('toggle', node.id) }
          },
            hasChildren
              ? h('svg', { width: 12, height: 12, viewBox: '0 0 24 24', fill: 'none', stroke: 'currentColor', 'stroke-width': '2.5', 'stroke-linecap': 'round', 'stroke-linejoin': 'round', style: `transition:transform .15s;transform:rotate(${expanded ? 90 : 0}deg)` },
                  [h('polyline', { points: '9 18 15 12 9 6' })])
              : h('span', { style: 'width:12px;display:inline-block' })
          ),
          h('span', { class: 'tree-dot', style: `background:${typeIcon(node.deptType)}` }),
          h('span', { class: 'tree-label' }, node.deptName),
          h('span', { class: `tree-type-badge tt-${node.deptType}` }, deptTypeLabel(node.deptType)),
        ]),
        hasChildren && expanded
          ? h('div', { class: 'tree-children' },
              node.children.map(child =>
                h(TreeNode, {
                  key: child.id,
                  node: child,
                  selectedId: selectedId,
                  expandedIds: expandedIds,
                  onSelect: (n) => emit('select', n),
                  onToggle: (id) => emit('toggle', id),
                })
              )
            )
          : null,
      ])
    }
  }
})

// ── 枚举 ─────────────────────────────────────────────────────────
const deptTypes = [
  { value: 'dept',    label: '部门' },
  { value: 'section', label: '科室' },
  { value: 'post',    label: '岗位' },
]
function deptTypeLabel(v) { return deptTypes.find(t => t.value === v)?.label || v || '—' }

// ── 权限树（复用角色管理中的定义）────────────────────────────────
const permCats = [
  { key: 'sys',        label: '系统管理', color: '#EF4444' },
  { key: 'process',    label: '工艺管理', color: '#8B5CF6' },
  { key: 'production', label: '生产管理', color: '#10B981' },
  { key: 'quality',    label: '质量管理', color: '#F59E0B' },
  { key: 'equipment',  label: '设备管理', color: '#06B6D4' },
  { key: 'dnc',        label: 'DNC管理',  color: '#0284C7' },
]
const permTree = {
  sys:        [
    { code: 'sys:org:view',   label: '组织查看' }, { code: 'sys:user:view',  label: '用户查看' },
    { code: 'sys:role:view',  label: '角色查看' }, { code: 'sys:dept:view',  label: '部门查看' },
    { code: 'sys:dept:edit',  label: '部门编辑' }, { code: 'sys:shift:view', label: '班次查看' },
  ],
  process:    [{ code: 'process:view', label: '工艺查看' }, { code: 'process:edit', label: '工艺编辑' }],
  production: [{ code: 'production:view', label: '生产查看' }, { code: 'production:edit', label: '生产编辑' }],
  quality:    [{ code: 'quality:view', label: '质量查看' }, { code: 'quality:inspect', label: '质量检验' }],
  equipment:  [{ code: 'equipment:view', label: '设备查看' }, { code: 'equipment:edit', label: '设备编辑' }],
  dnc:        [{ code: 'dnc:list:view', label: '程序列表' }, { code: 'dnc:send', label: '程序下发' }],
}
const allPermCodes = Object.values(permTree).flat().map(p => p.code)
const activeCat    = ref('sys')
const permSelected = ref([])
const currentCatPerms = computed(() => permTree[activeCat.value] || [])
function countCatPerms(k) { return permSelected.value.filter(p => p.startsWith(k + ':')).length }
const permDialogVisible = ref(false)
function openPermDialog() { permSelected.value = []; activeCat.value = 'sys'; permDialogVisible.value = true }

// ── 字段设置 ────────────────────────────────────────────────────
const allColumns = [
  { key: 'deptCode',   label: '部门编号'   }, { key: 'deptName',  label: '部门名称'   },
  { key: 'parentName', label: '上级部门'   }, { key: 'manager',   label: '部门负责人' },
  { key: 'deptType',   label: '部门类型'   }, { key: 'postName',  label: '岗位名称'   },
  { key: 'orgName',    label: '所属组织'   }, { key: 'remark',    label: '备注'       },
]
const defaultKeys = ['deptCode','deptName','parentName','manager','deptType','postName','orgName']
const checkedColumns    = ref([...defaultKeys])
const showColumnSetting = ref(false)
const vc = reactive({})
function initCols() { allColumns.forEach(c => { vc[c.key] = defaultKeys.includes(c.key) }) }
function applyColumns() { allColumns.forEach(c => { vc[c.key] = checkedColumns.value.includes(c.key) }); showColumnSetting.value = false }
const visibleCount = computed(() => allColumns.filter(c => vc[c.key]).length)

// ── 树形数据 ─────────────────────────────────────────────────────
const treeData     = ref([])
const treeLoading  = ref(false)
const expandedIds  = ref(new Set())
const selectedNodeId   = ref(null)
const selectedNodeName = ref('')
const selectedNodePath = ref('')

async function fetchTree() {
  treeLoading.value = true
  try {
    const { data } = await deptApi.tree()
    treeData.value = data.data || []
    // 默认展开第一级
    treeData.value.forEach(n => expandedIds.value.add(n.id))
  } catch (e) { ElMessage.error(e.message) }
  finally { treeLoading.value = false }
}
function onNodeSelect(node) {
  selectedNodeId.value   = node.id
  selectedNodeName.value = node.deptName
  selectedNodePath.value = deptTypeLabel(node.deptType)
  query.parentId = node.id
  query.page = 1
  fetchList()
}
function onNodeToggle(id) {
  if (expandedIds.value.has(id)) expandedIds.value.delete(id)
  else expandedIds.value.add(id)
}
function expandAll() {
  const collect = (nodes) => nodes.forEach(n => { expandedIds.value.add(n.id); if (n.children) collect(n.children) })
  collect(treeData.value)
}

// 获取扁平选项供上级部门下拉
const parentOptions = ref([])
function flattenTree(nodes, depth = 0, prefix = '') {
  nodes.forEach(n => {
    parentOptions.value.push({ id: n.id, label: (depth > 0 ? '　'.repeat(depth) : '') + n.deptName })
    if (n.children?.length) flattenTree(n.children, depth + 1, prefix)
  })
}

// ── 列表数据 ─────────────────────────────────────────────────────
const query = reactive({ deptName: '', postName: '', parentId: null, page: 1, pageSize: 20 })
const tableData    = ref([])
const total        = ref(0)
const loading      = ref(false)
const selectedIds  = ref([])
const totalPages   = computed(() => query.pageSize > 0 ? Math.ceil(total.value / query.pageSize) : 0)
const pageNumbers  = computed(() => {
  const tp = totalPages.value, cur = query.page, max = 5
  if (tp <= max) return Array.from({ length: tp }, (_, i) => i + 1)
  let start = Math.max(1, cur - Math.floor(max / 2))
  let end = start + max - 1
  if (end > tp) { end = tp; start = end - max + 1 }
  return Array.from({ length: end - start + 1 }, (_, i) => start + i)
})
const isAllChecked = computed(() => tableData.value.length > 0 && tableData.value.every(r => selectedIds.value.includes(r.id)))
function toggleAllCheck() { isAllChecked.value ? selectedIds.value = [] : selectedIds.value = tableData.value.map(r => r.id) }
function toggleCheck(id) { const i = selectedIds.value.indexOf(id); i > -1 ? selectedIds.value.splice(i, 1) : selectedIds.value.push(id) }

async function fetchList() {
  if (!query.parentId && !query.deptName && !query.postName) { tableData.value = []; total.value = 0; return }
  loading.value = true
  try {
    const params = { page: query.page, pageSize: query.pageSize }
    if (query.deptName)  params.deptName  = query.deptName
    if (query.postName)  params.postName  = query.postName
    if (query.parentId)  params.parentId  = query.parentId
    const { data } = await deptApi.list(params)
    tableData.value = data.data?.items || []
    total.value     = data.data?.total || 0
    selectedIds.value = []
  } catch (e) { ElMessage.error(e.message) }
  finally { loading.value = false }
}
function handleSearch() { query.page = 1; query.parentId = null; selectedNodeId.value = null; selectedNodeName.value = ''; fetchList() }
function handleReset() { query.deptName = ''; query.postName = ''; query.parentId = null; selectedNodeId.value = null; selectedNodeName.value = ''; tableData.value = []; total.value = 0 }

// ── 新建/编辑 ────────────────────────────────────────────────────
const dialogVisible = ref(false)
const dialogMode    = ref('create')
const submitting    = ref(false)
const form = reactive({ id: null, deptCode: '', deptName: '', parentId: null, deptType: 'dept', manager: '', postName: '', orgName: '', remark: '' })

function resetForm() { Object.assign(form, { id:null, deptCode:'', deptName:'', parentId:selectedNodeId.value, deptType:'dept', manager:'', postName:'', orgName:'', remark:'' }) }
function handleCreate() {
  dialogMode.value = 'create'; resetForm()
  parentOptions.value = []; flattenTree(treeData.value)
  dialogVisible.value = true
}
function handleEdit(row) {
  dialogMode.value = 'edit'
  Object.assign(form, { id: row.id, deptCode: row.deptCode, deptName: row.deptName, parentId: row.parentId || null, deptType: row.deptType, manager: row.manager || '', postName: row.postName || '', orgName: row.orgName || '', remark: row.remark || '' })
  parentOptions.value = []; flattenTree(treeData.value)
  dialogVisible.value = true
}

async function handleSubmit() {
  if (!form.deptCode.trim()) return ElMessage.warning('请输入部门编号')
  if (!form.deptName.trim()) return ElMessage.warning('请输入部门名称')
  submitting.value = true
  try {
    const payload = { deptCode: form.deptCode, deptName: form.deptName, parentId: form.parentId || undefined, deptType: form.deptType, manager: form.manager || undefined, postName: form.postName || undefined, orgName: form.orgName || undefined, remark: form.remark || undefined }
    if (dialogMode.value === 'create') { await deptApi.create(payload); ElMessage.success('创建成功') }
    else { await deptApi.update(form.id, payload); ElMessage.success('更新成功') }
    dialogVisible.value = false; await fetchTree(); fetchList()
  } catch (e) { ElMessage.error(e.message) }
  finally { submitting.value = false }
}

// ── 详情 ─────────────────────────────────────────────────────────
const detailVisible = ref(false)
const detail = ref({})
function handleDetail(row) { detail.value = row; detailVisible.value = true }

// ── 删除 ─────────────────────────────────────────────────────────
async function handleBatchDelete() {
  try {
    await confirm({ title:'批量删除', message:`确定删除选中的 ${selectedIds.value.length} 个部门岗位？此操作不可撤销。`, type:'danger', confirmText:'删除' })
    await deptApi.deleteBatch(selectedIds.value)
    ElMessage.success('删除成功'); await fetchTree(); fetchList()
  } catch (e) { if (e) ElMessage.error(e.message) }
}

// ── 工具函数 ─────────────────────────────────────────────────────
function fmtDate(d) {
  if (!d) return '—'
  const dt = new Date(d), p = n => String(n).padStart(2,'0')
  return `${dt.getFullYear()}-${p(dt.getMonth()+1)}-${p(dt.getDate())} ${p(dt.getHours())}:${p(dt.getMinutes())}`
}

onMounted(() => { initCols(); fetchTree() })
</script>

<style scoped>
.page { display:flex; flex-direction:column; gap:14px; }

/* === 卡片基础 === */
.card { background:var(--card-bg); border-radius:var(--rlg); box-shadow:var(--shadow); overflow:hidden; }
.card-hd { padding:13px 16px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; flex-shrink:0; }
.card-t { font-size:14px; font-weight:700; display:flex; align-items:center; }
.card-bd { padding:14px 16px; }
.hd-actions { display:flex; align-items:center; gap:8px; flex-wrap:wrap; }
.pill-c { background:var(--primary-light); color:var(--primary); padding:3px 10px; border-radius:20px; font-size:11px; font-weight:600; }
.lnk { font-size:12px; color:var(--primary); cursor:pointer; display:flex; align-items:center; gap:3px; }
.lnk:hover { text-decoration:underline; }
.node-path-badge { margin-left:8px; font-size:11px; font-weight:500; color:var(--text-muted); background:var(--bg); padding:1px 7px; border-radius:10px; border:1px solid var(--border); }

/* === 双栏布局 === */
.dual-layout { display:flex; gap:14px; align-items:flex-start; }
.tree-panel { width:260px; flex-shrink:0; display:flex; flex-direction:column; }
.list-panel { flex:1; min-width:0; display:flex; flex-direction:column; }

/* === 树形 === */
.tree-body { padding:8px 6px; min-height:400px; overflow-y:auto; max-height:600px; }
.tree-empty { display:flex; flex-direction:column; align-items:center; gap:8px; color:var(--text-muted); font-size:12px; padding:40px 20px; }
.tree-node-wrap { user-select:none; }
.tree-row { display:flex; align-items:center; gap:6px; padding:6px 8px; border-radius:6px; cursor:pointer; transition:all .12s; }
.tree-row:hover { background:var(--bg); }
.tree-row.tree-selected { background:var(--primary-light); }
.tree-toggle { width:16px; height:16px; display:flex; align-items:center; justify-content:center; color:var(--text-muted); flex-shrink:0; cursor:pointer; border-radius:3px; }
.tree-toggle:hover { background:rgba(59,91,252,0.1); color:var(--primary); }
.tree-toggle.no-children { cursor:default; }
.tree-dot { width:7px; height:7px; border-radius:50%; flex-shrink:0; }
.tree-label { font-size:13px; color:var(--text-primary); font-weight:500; flex:1; overflow:hidden; text-overflow:ellipsis; white-space:nowrap; }
.tree-selected .tree-label { color:var(--primary); font-weight:700; }
.tree-type-badge { font-size:10px; font-weight:600; padding:1px 5px; border-radius:3px; flex-shrink:0; }
.tt-dept    { background:var(--primary-light); color:var(--primary); }
.tt-section { background:#EDE9FE; color:#7C3AED; }
.tt-post    { background:var(--success-light); color:var(--success); }
.tree-children { padding-left:20px; }

/* === 按钮 === */
.btn { display:inline-flex; align-items:center; gap:4px; padding:7px 14px; border-radius:var(--rsm); font-size:13px; font-weight:600; cursor:pointer; border:1.5px solid transparent; transition:all .15s; font-family:inherit; }
.btn-primary { background:var(--primary); color:#fff; border-color:var(--primary); }
.btn-primary:hover { opacity:.9; box-shadow:0 2px 8px rgba(59,91,252,0.3); }
.btn-ghost { background:var(--card-bg); color:var(--text-secondary); border-color:var(--border); }
.btn-ghost:hover { color:var(--primary); border-color:var(--primary); background:var(--primary-light); }
.btn-ghost:disabled { opacity:.4; cursor:not-allowed; }
.btn-sm { padding:5px 10px; font-size:12px; }

/* === 筛选 === */
.filter-row { display:flex; align-items:flex-end; gap:12px; flex-wrap:wrap; }
.filter-item { display:flex; flex-direction:column; gap:4px; min-width:160px; flex:1; max-width:220px; }
.fi-label { font-size:11px; font-weight:600; color:var(--text-muted); text-transform:uppercase; letter-spacing:.05em; }
.fi-input { height:34px; padding:0 10px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; transition:border .15s; width:100%; }
.fi-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,0.1); }

/* === 表格 === */
.tw { overflow-x:auto; }
table { width:100%; border-collapse:collapse; font-size:13px; }
th { text-align:left; padding:9px 14px; font-size:10.5px; font-weight:700; color:var(--text-muted); background:var(--bg); border-bottom:1px solid var(--border); text-transform:uppercase; letter-spacing:.05em; white-space:nowrap; }
td { padding:10px 14px; border-bottom:1px solid var(--border); color:var(--text-secondary); white-space:nowrap; max-width:180px; overflow:hidden; text-overflow:ellipsis; vertical-align:middle; }
tr:last-child td { border-bottom:none; }
tr:hover td { background:rgba(59,91,252,0.02); }
tr.row-checked td { background:var(--primary-light); }
.td-code { font-weight:600; color:var(--primary); font-family:'SF Mono','Cascadia Code',monospace; font-size:12.5px; }
.td-name { font-weight:600; color:var(--text-primary); }
.td-time { font-size:12px; color:var(--text-muted); }
.td-desc { max-width:150px; color:var(--text-muted); }
.muted { color:var(--text-muted); }
.ck { width:15px; height:15px; accent-color:var(--primary); cursor:pointer; }
.empty-td { text-align:center; padding:40px !important; }
.empty-state { display:flex; flex-direction:column; align-items:center; gap:8px; color:var(--text-muted); font-size:13px; }

/* 胶囊 */
.spill { display:inline-flex; align-items:center; gap:5px; padding:2px 9px; border-radius:20px; font-size:11.5px; font-weight:600; }
.dt-dept    { background:var(--primary-light); color:var(--primary); }
.dt-section { background:#EDE9FE; color:#7C3AED; }
.dt-post    { background:var(--success-light); color:var(--success); }

/* 操作链接 */
.td-actions { display:flex; gap:6px; flex-wrap:nowrap; align-items:center; white-space:nowrap; }
.act-link { font-size:12.5px; font-weight:500; color:var(--primary); cursor:pointer; padding:2px 6px; border-radius:4px; transition:background .15s; }
.act-link:hover { background:var(--primary-light); }

/* === 分页 === */
.pager-bar { display:flex; align-items:center; justify-content:space-between; padding:10px 16px; border-top:1px solid var(--border); }
.pager-info { font-size:12px; color:var(--text-muted); }
.pager-info b { color:var(--text-primary); font-weight:700; }
.pager-ctrl { display:flex; align-items:center; gap:4px; }
.pager-size { height:30px; padding:0 24px 0 8px; border:1.5px solid var(--border); border-radius:6px; font-size:12px; font-family:inherit; background:var(--card-bg); color:var(--text-secondary); outline:none; appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 6px center; cursor:pointer; margin-right:4px; }
.pager-btn { width:30px; height:30px; display:flex; align-items:center; justify-content:center; border-radius:6px; border:1.5px solid var(--border); background:var(--card-bg); color:var(--text-secondary); font-size:12px; font-weight:600; cursor:pointer; transition:all .15s; font-family:inherit; }
.pager-btn:hover:not(:disabled) { border-color:var(--primary); color:var(--primary); background:var(--primary-light); }
.pager-btn.active { background:var(--primary); color:#fff; border-color:var(--primary); }
.pager-btn:disabled { opacity:.35; cursor:not-allowed; }

/* === 弹窗 === */
.modal-mask { position:fixed; inset:0; background:rgba(0,0,0,0.35); z-index:2000; display:flex; align-items:center; justify-content:center; backdrop-filter:blur(2px); }
.modal-box { background:var(--card-bg); border-radius:var(--rlg); width:100%; max-width:580px; box-shadow:0 20px 60px rgba(0,0,0,0.2); overflow:hidden; max-height:90vh; display:flex; flex-direction:column; }
.modal-hd { padding:16px 20px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; flex-shrink:0; }
.modal-title { font-size:15px; font-weight:700; }
.modal-close { cursor:pointer; color:var(--text-muted); display:flex; padding:4px; border-radius:6px; transition:all .15s; }
.modal-close:hover { background:#FEE2E2; color:var(--danger); }
.modal-bd { padding:20px; overflow-y:auto; flex:1; }
.modal-ft { padding:14px 20px; border-top:1px solid var(--border); display:flex; justify-content:flex-end; gap:8px; flex-shrink:0; }

/* 表单 */
.form-grid { display:grid; grid-template-columns:1fr 1fr; gap:14px; }
.form-group { display:flex; flex-direction:column; gap:4px; }
.form-group.span-2 { grid-column:span 2; }
.fg-label { font-size:12px; font-weight:600; color:var(--text-secondary); }
.fg-label.req::after { content:' *'; color:var(--danger); }
.fg-input { height:36px; padding:0 10px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; transition:border .15s; width:100%; box-sizing:border-box; }
.fg-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,0.1); }
.fg-input:disabled { background:var(--bg); cursor:not-allowed; }
.fg-textarea { height:auto; padding:8px 10px; resize:vertical; }
.fg-select { appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 10px center; padding-right:28px; cursor:pointer; }

/* 详情 */
.detail-grid { display:grid; grid-template-columns:1fr 1fr; gap:0; }
.dg-item { padding:10px 14px; border-bottom:1px solid var(--border); display:flex; flex-direction:column; gap:3px; }
.dg-item.span-2 { grid-column:span 2; }
.dg-item:nth-last-child(-n+2) { border-bottom:none; }
.dg-label { font-size:11px; font-weight:600; color:var(--text-muted); text-transform:uppercase; letter-spacing:.04em; }
.dg-value { font-size:13px; color:var(--text-primary); }

/* 权限编辑器 */
.perm-editor { border:1.5px solid var(--border); border-radius:var(--rsm); display:flex; overflow:hidden; height:200px; }
.perm-cats { width:110px; border-right:1.5px solid var(--border); overflow-y:auto; flex-shrink:0; background:var(--bg); }
.perm-cat { padding:8px 10px; font-size:12.5px; font-weight:500; color:var(--text-secondary); cursor:pointer; display:flex; align-items:center; gap:6px; transition:all .12s; white-space:nowrap; }
.perm-cat:hover { background:var(--card-bg); color:var(--text-primary); }
.perm-cat.active { background:var(--primary-light); color:var(--primary); font-weight:700; }
.cat-dot { width:7px; height:7px; border-radius:50%; flex-shrink:0; }
.cat-badge { margin-left:auto; background:var(--primary-light); color:var(--primary); border-radius:10px; padding:0 5px; font-size:10px; font-weight:700; min-width:16px; text-align:center; }
.perm-items { flex:1; overflow-y:auto; padding:6px; display:flex; flex-direction:column; gap:2px; }
.perm-item { display:flex; align-items:center; gap:8px; padding:6px 8px; border-radius:6px; cursor:pointer; transition:background .1s; }
.perm-item:hover { background:var(--bg); }
.pi-label { font-size:12.5px; color:var(--text-primary); flex:1; }
.pi-code { font-size:10.5px; color:var(--text-muted); font-family:'SF Mono','Cascadia Code',monospace; }
.perm-selected-bar { margin-top:8px; font-size:12px; color:var(--text-secondary); display:flex; align-items:center; }
.perm-selected-bar b { color:var(--primary); }

/* 字段设置 */
.col-hint { font-size:12px; color:var(--text-muted); margin-bottom:10px; }
.col-list { display:grid; grid-template-columns:1fr 1fr; gap:6px; }
.col-item { display:flex; align-items:center; gap:6px; padding:6px 8px; border-radius:6px; cursor:pointer; font-size:13px; color:var(--text-secondary); transition:background .1s; }
.col-item:hover { background:var(--bg); }

/* 动画 */
.modal-enter-active { transition:opacity .2s ease; }
.modal-enter-active .modal-box { animation:modal-in .25s ease; }
.modal-leave-active { transition:opacity .15s ease; }
.modal-enter-from, .modal-leave-to { opacity:0; }
@keyframes modal-in { from { transform:translateY(20px) scale(0.97); opacity:0; } to { transform:translateY(0) scale(1); opacity:1; } }
</style>
