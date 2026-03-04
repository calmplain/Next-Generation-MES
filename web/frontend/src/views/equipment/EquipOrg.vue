<template>
<div class="eq-org-page">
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
          <span class="fi-label">车间名称</span>
          <input v-model="query.workshopName" class="fi-input" placeholder="输入车间名称" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">产线名称</span>
          <input v-model="query.lineName" class="fi-input" placeholder="输入产线名称" @keyup.enter="handleSearch" />
        </div>
        <div class="filter-item">
          <span class="fi-label">所属组织</span>
          <select v-model="query.orgId" class="fi-input fi-select">
            <option :value="null">全部</option>
            <option v-for="o in orgOptions" :key="o.id" :value="o.id">{{ o.orgFullName }}</option>
          </select>
        </div>
        <button class="btn btn-primary" @click="handleSearch">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
          查询
        </button>
      </div>
    </div>
  </div>

  <!-- 主体双栏 -->
  <div class="main-cols">
    <!-- 左侧树 -->
    <div class="card left-panel">
      <div class="card-hd"><span class="card-t">车间产线结构</span></div>
      <div class="tree-search-wrap">
        <input v-model="treeKeyword" class="fi-input" placeholder="搜索车间/产线" />
      </div>
      <div class="tree-wrap" v-loading="treeLoading">
        <div v-if="!filteredTree.length" class="tree-empty">暂无数据</div>
        <div v-for="ws in filteredTree" :key="ws.workshopId" class="tree-node">
          <div class="tree-ws" :class="{ active: activeWorkshop === ws.workshopId }" @click="toggleWorkshop(ws)">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="tree-arrow" :class="{ open: openWorkshops.includes(ws.workshopId) }"><polyline points="9 18 15 12 9 6"/></svg>
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--warning)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px"><rect x="3" y="3" width="18" height="18" rx="2"/><line x1="3" y1="9" x2="21" y2="9"/><line x1="9" y1="21" x2="9" y2="9"/></svg>
            <span class="tree-label">{{ ws.workshopName }}</span>
            <span class="tree-count">{{ ws.lines.length }}</span>
          </div>
          <transition name="tree-slide">
            <div v-if="openWorkshops.includes(ws.workshopId)" class="tree-children">
              <div v-for="line in ws.lines" :key="line.id"
                   class="tree-line" :class="{ active: activeLine === line.id }"
                   @click="handleLineClick(ws, line)">
                <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="var(--teal)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px;flex-shrink:0"><polyline points="22 12 18 12 15 21 9 3 6 12 2 12"/></svg>
                <span>{{ line.lineName || '(无产线名)' }}</span>
              </div>
            </div>
          </transition>
        </div>
      </div>
    </div>

    <!-- 右侧表格 -->
    <div class="card right-panel">
      <div class="card-hd">
        <span class="card-t">车间产线列表</span>
        <div class="hd-actions">
          <span class="pill-c">{{ total }} 条记录</span>
          <button class="btn btn-primary btn-sm" @click="handleCreate">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="12" y1="5" x2="12" y2="19"/><line x1="5" y1="12" x2="19" y2="12"/></svg>
            新建车间产线
          </button>
          <button class="btn btn-ghost btn-sm" @click="handleExportData">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>
            导出
          </button>
          <button class="btn btn-ghost btn-sm" @click="handleImport">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="17 8 12 3 7 8"/><line x1="12" y1="3" x2="12" y2="15"/></svg>
            导入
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
              <th v-if="vc.orgName">所属组织</th>
              <th v-if="vc.workshopId">车间ID</th>
              <th v-if="vc.workshopName">车间名称</th>
              <th v-if="vc.lineId">产线ID</th>
              <th v-if="vc.lineName">产线名称</th>
              <th v-if="vc.remark">备注</th>
              <th v-if="vc.createdBy">创建人</th>
              <th v-if="vc.createdAt">创建时间</th>
              <th v-if="vc.updatedAt">更新时间</th>
              <th style="width:160px">操作</th>
            </tr>
          </thead>
          <tbody>
            <tr v-if="!tableData.length">
              <td colspan="12" class="empty-td">
                <div class="empty-state">
                  <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="3" width="18" height="18" rx="2"/><line x1="3" y1="9" x2="21" y2="9"/><line x1="9" y1="21" x2="9" y2="9"/></svg>
                  <span>暂无数据</span>
                </div>
              </td>
            </tr>
            <tr v-for="(row, idx) in tableData" :key="row.id" :class="{ 'row-checked': selectedIds.includes(row.id) }">
              <td><input type="checkbox" class="ck" :checked="selectedIds.includes(row.id)" @change="toggleCheck(row.id)" /></td>
              <td class="td-idx">{{ (query.page - 1) * query.pageSize + idx + 1 }}</td>
              <td v-if="vc.orgName">{{ row.orgName || '—' }}</td>
              <td v-if="vc.workshopId" class="td-code">{{ row.workshopId }}</td>
              <td v-if="vc.workshopName" class="td-name">{{ row.workshopName }}</td>
              <td v-if="vc.lineId" class="td-code">{{ row.lineId || '—' }}</td>
              <td v-if="vc.lineName">{{ row.lineName || '—' }}</td>
              <td v-if="vc.remark" class="td-desc">{{ row.remark || '—' }}</td>
              <td v-if="vc.createdBy">{{ row.createdBy || '—' }}</td>
              <td v-if="vc.createdAt" class="td-time">{{ fmtDate(row.createdAt) }}</td>
              <td v-if="vc.updatedAt" class="td-time">{{ fmtDate(row.updatedAt) }}</td>
              <td class="td-actions">
                <span class="act-link" @click="handleDetail(row)">查看</span>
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
  </div>

  <!-- 新建/编辑弹窗 -->
  <teleport to="body">
    <transition name="modal">
      <div v-if="dialogVisible" class="modal-mask" @click.self="dialogVisible = false">
        <div class="modal-box modal-xl">
          <div class="modal-hd">
            <span class="modal-title">{{ dialogMode === 'create' ? '新建车间产线' : '编辑车间产线' }}</span>
            <span class="modal-close" @click="dialogVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="form-grid">
              <div class="form-group span-2">
                <label class="fg-label req">所属组织</label>
                <select v-model="form.orgId" class="fg-input fg-select" @change="onFormOrgChange">
                  <option :value="null">请选择所属组织</option>
                  <option v-for="o in orgOptions" :key="o.id" :value="o.id">{{ o.orgFullName }}</option>
                </select>
              </div>
              <div class="form-group">
                <label class="fg-label req">车间ID</label>
                <input v-model="form.workshopId" class="fg-input" placeholder="如 WS-001" />
              </div>
              <div class="form-group">
                <label class="fg-label req">车间名称</label>
                <input v-model="form.workshopName" class="fg-input" placeholder="请输入车间名称" />
              </div>
              <div class="form-group">
                <label class="fg-label">产线ID</label>
                <input v-model="form.lineId" class="fg-input" placeholder="如 LINE-001" />
              </div>
              <div class="form-group">
                <label class="fg-label">产线名称</label>
                <input v-model="form.lineName" class="fg-input" placeholder="请输入产线名称" />
              </div>
              <div class="form-group span-2">
                <label class="fg-label">备注</label>
                <textarea v-model="form.remark" class="fg-input fg-textarea" rows="2" placeholder="备注信息"></textarea>
              </div>
            </div>

            <!-- 穿梭框绑定设备 -->
            <div class="shuttle-section">
              <div class="shuttle-label">
                <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px"><path d="M14.7 6.3a1 1 0 000 1.4l1.6 1.6a1 1 0 001.4 0l3.77-3.77a6 6 0 01-7.94 7.94l-6.91 6.91a2.12 2.12 0 01-3-3l6.91-6.91a6 6 0 017.94-7.94l-3.76 3.76z"/></svg>
                绑定设备
                <span class="shuttle-hint">— 从左侧选择设备移入右侧完成绑定</span>
              </div>
              <div class="shuttle-box">
                <!-- 左侧：未绑定设备 -->
                <div class="shuttle-panel">
                  <div class="shuttle-hd">
                    <span class="shuttle-title">可绑定设备</span>
                    <span class="shuttle-count">{{ leftFiltered.length }} 台</span>
                  </div>
                  <div class="shuttle-search">
                    <input v-model="leftKeyword" class="fi-input" placeholder="搜索设备编号/名称" />
                  </div>
                  <div class="shuttle-list">
                    <div v-if="!leftFiltered.length" class="shuttle-empty">无可绑定设备</div>
                    <label v-for="d in leftFiltered" :key="d.id" class="shuttle-item" :class="{ selected: leftSelected.includes(d.id) }" @click="toggleLeft(d.id)">
                      <span class="s-no">{{ d.deviceNo }}</span>
                      <span class="s-nm">{{ d.deviceName }}</span>
                      <span v-if="d.deviceType" class="s-type">{{ d.deviceType }}</span>
                    </label>
                  </div>
                  <div class="shuttle-footer">
                    <button type="button" class="btn btn-ghost btn-xs" @click="leftSelected = leftFiltered.map(d=>d.id)">全选</button>
                    <button type="button" class="btn btn-ghost btn-xs" @click="leftSelected = []">清空</button>
                  </div>
                </div>

                <!-- 中间操作按钮 -->
                <div class="shuttle-ctrl">
                  <button type="button" class="sc-btn sc-add" @click="moveToRight" :disabled="!leftSelected.length" title="添加到右侧">
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
                  </button>
                  <button type="button" class="sc-btn sc-all-add" @click="moveAllToRight" title="全部添加">
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="5 18 11 12 5 6"/><polyline points="13 18 19 12 13 6"/></svg>
                  </button>
                  <button type="button" class="sc-btn sc-remove" @click="moveToLeft" :disabled="!rightSelected.length" title="移回左侧">
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="15 18 9 12 15 6"/></svg>
                  </button>
                  <button type="button" class="sc-btn sc-all-remove" @click="moveAllToLeft" title="全部移除">
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="19 18 13 12 19 6"/><polyline points="11 18 5 12 11 6"/></svg>
                  </button>
                </div>

                <!-- 右侧：已绑定设备 -->
                <div class="shuttle-panel">
                  <div class="shuttle-hd">
                    <span class="shuttle-title">已绑定设备</span>
                    <span class="shuttle-count bound">{{ rightDevices.length }} 台</span>
                  </div>
                  <div class="shuttle-search">
                    <input v-model="rightKeyword" class="fi-input" placeholder="搜索已绑定设备" />
                  </div>
                  <div class="shuttle-list">
                    <div v-if="!rightFiltered.length" class="shuttle-empty">暂未绑定设备</div>
                    <label v-for="d in rightFiltered" :key="d.id" class="shuttle-item bound-item" :class="{ selected: rightSelected.includes(d.id) }" @click="toggleRight(d.id)">
                      <span class="s-no">{{ d.deviceNo }}</span>
                      <span class="s-nm">{{ d.deviceName }}</span>
                      <span v-if="d.deviceType" class="s-type">{{ d.deviceType }}</span>
                    </label>
                  </div>
                  <div class="shuttle-footer">
                    <button type="button" class="btn btn-ghost btn-xs" @click="rightSelected = rightFiltered.map(d=>d.id)">全选</button>
                    <button type="button" class="btn btn-ghost btn-xs" @click="rightSelected = []">清空</button>
                  </div>
                </div>
              </div>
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

    <!-- 详情弹窗 -->
    <transition name="modal">
      <div v-if="detailVisible" class="modal-mask" @click.self="detailVisible = false">
        <div class="modal-box modal-lg">
          <div class="modal-hd">
            <span class="modal-title">车间产线详情</span>
            <span class="modal-close" @click="detailVisible = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd" v-if="detailRow">
            <!-- 基础信息区 -->
            <div class="detail-section">
              <div class="detail-section-title">
                <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/></svg>
                基础信息
              </div>
              <div class="detail-grid">
                <div class="dg-item"><span class="dg-label">所属组织</span><span class="dg-value">{{ detailRow.orgName || '—' }}</span></div>
                <div class="dg-item"><span class="dg-label">车间ID</span><span class="dg-value dg-code">{{ detailRow.workshopId }}</span></div>
                <div class="dg-item"><span class="dg-label">车间名称</span><span class="dg-value dg-bold">{{ detailRow.workshopName }}</span></div>
                <div class="dg-item"><span class="dg-label">产线ID</span><span class="dg-value dg-code">{{ detailRow.lineId || '—' }}</span></div>
                <div class="dg-item"><span class="dg-label">产线名称</span><span class="dg-value dg-bold">{{ detailRow.lineName || '—' }}</span></div>
                <div class="dg-item"><span class="dg-label">创建人</span><span class="dg-value">{{ detailRow.createdBy || '—' }}</span></div>
                <div class="dg-item"><span class="dg-label">创建时间</span><span class="dg-value dg-time">{{ fmtDate(detailRow.createdAt) }}</span></div>
                <div class="dg-item"><span class="dg-label">更新时间</span><span class="dg-value dg-time">{{ fmtDate(detailRow.updatedAt) }}</span></div>
                <div class="dg-item span-2"><span class="dg-label">备注</span><span class="dg-value">{{ detailRow.remark || '—' }}</span></div>
              </div>
            </div>

            <!-- 绑定设备区 -->
            <div class="detail-section" style="margin-top:16px">
              <div class="detail-section-title">
                <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M14.7 6.3a1 1 0 000 1.4l1.6 1.6a1 1 0 001.4 0l3.77-3.77a6 6 0 01-7.94 7.94l-6.91 6.91a2.12 2.12 0 01-3-3l6.91-6.91a6 6 0 017.94-7.94l-3.76 3.76z"/></svg>
                绑定设备
                <span class="detail-badge">{{ detailRow.boundDeviceIds?.length || 0 }} 台</span>
              </div>
              <div v-if="detailRow.boundDeviceIds?.length" class="detail-device-list">
                <div v-for="did in detailRow.boundDeviceIds" :key="did" class="detail-device-card">
                  <div class="ddc-img">
                    <img v-if="deviceMap[did]?.deviceImg" :src="deviceMap[did].deviceImg" />
                    <svg v-else width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="3" width="20" height="14" rx="2"/><line x1="8" y1="21" x2="16" y2="21"/><line x1="12" y1="17" x2="12" y2="21"/></svg>
                  </div>
                  <div class="ddc-info">
                    <span class="ddc-no">{{ deviceMap[did]?.deviceNo || ('ID:' + did) }}</span>
                    <span class="ddc-name">{{ deviceMap[did]?.deviceName || '—' }}</span>
                    <span v-if="deviceMap[did]?.deviceType" class="ddc-type">{{ deviceMap[did].deviceType }}</span>
                  </div>
                  <div class="ddc-status">
                    <span class="status-dot" :class="statusClass(deviceMap[did]?.deviceStatus)">
                      <span class="sd"></span>{{ statusLabel(deviceMap[did]?.deviceStatus) }}
                    </span>
                  </div>
                </div>
              </div>
              <div v-else class="detail-device-empty">
                <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="3" width="20" height="14" rx="2"/><line x1="8" y1="21" x2="16" y2="21"/><line x1="12" y1="17" x2="12" y2="21"/></svg>
                <span>暂无绑定设备</span>
              </div>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="detailVisible = false">关闭</button>
            <button class="btn btn-primary" @click="handleEdit(detailRow); detailVisible = false">编辑</button>
          </div>
        </div>
      </div>
    </transition>

    <!-- 字段设置弹窗 -->
    <transition name="modal">
      <div v-if="showColumnSetting" class="modal-mask" @click.self="showColumnSetting = false">
        <div class="modal-box" style="max-width:380px">
          <div class="modal-hd"><span class="modal-title">字段设置</span><span class="modal-close" @click="showColumnSetting = false"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg></span></div>
          <div class="modal-bd">
            <p class="col-hint">勾选需要显示的字段</p>
            <div class="col-list">
              <label v-for="col in colDefs" :key="col.key" class="col-item">
                <input type="checkbox" class="ck" v-model="vc[col.key]" />
                {{ col.label }}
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
import { equipOrgApi, equipDeviceApi } from '@/api/equipment.js'
import { orgApi } from '@/api/organization.js'
import { useConfirm } from '@/composables/useConfirm.js'
import { useAuthStore } from '@/stores/auth.js'

const { confirm } = useConfirm()
const authStore = useAuthStore()
const currentUser = computed(() => authStore.userInfo?.realName || authStore.userInfo?.userName || '')

// ── 筛选 ─────────────────────────────────────────────────────
const query = reactive({ workshopName: '', lineName: '', orgId: null, page: 1, pageSize: 20 })
const handleReset = () => { query.workshopName = ''; query.lineName = ''; query.orgId = null; query.page = 1; fetchData() }
const handleSearch = () => { query.page = 1; fetchData() }

// ── 组织选项 ─────────────────────────────────────────────────
const orgOptions = ref([])
async function loadOrgs() {
  try { const { data } = await orgApi.all(); orgOptions.value = data?.data || [] } catch {}
}

// ── 设备列表（全量，用于穿梭框和详情展示）─────────────────────
const allDevices = ref([])
const deviceMap  = computed(() => Object.fromEntries(allDevices.value.map(d => [d.id, d])))

async function loadDevices() {
  try { const { data } = await equipDeviceApi.all(); allDevices.value = data?.data || [] } catch {}
}

// ── 穿梭框逻辑 ───────────────────────────────────────────────
// 已被其他产线绑定的设备ID集合（用于过滤左侧，不含当前编辑行）
const allBoundIds  = ref([])
const leftKeyword  = ref('')
const rightKeyword = ref('')
const leftSelected  = ref([])
const rightSelected = ref([])

// form.deviceIds 是右侧（已绑定）
// 左侧 = 全部设备 - 已被其他产线绑定 - 当前右侧
const leftDevices = computed(() =>
  allDevices.value.filter(d => !form.deviceIds.includes(d.id) && !allBoundIds.value.includes(d.id))
)
const rightDevices = computed(() =>
  allDevices.value.filter(d => form.deviceIds.includes(d.id))
)
const leftFiltered = computed(() => {
  const kw = leftKeyword.value.trim().toLowerCase()
  if (!kw) return leftDevices.value
  return leftDevices.value.filter(d => d.deviceNo.toLowerCase().includes(kw) || d.deviceName.toLowerCase().includes(kw))
})
const rightFiltered = computed(() => {
  const kw = rightKeyword.value.trim().toLowerCase()
  if (!kw) return rightDevices.value
  return rightDevices.value.filter(d => d.deviceNo.toLowerCase().includes(kw) || d.deviceName.toLowerCase().includes(kw))
})

function toggleLeft(id)  { leftSelected.value.includes(id) ? leftSelected.value = leftSelected.value.filter(i=>i!==id) : leftSelected.value.push(id) }
function toggleRight(id) { rightSelected.value.includes(id) ? rightSelected.value = rightSelected.value.filter(i=>i!==id) : rightSelected.value.push(id) }

function moveToRight() {
  leftSelected.value.forEach(id => { if (!form.deviceIds.includes(id)) form.deviceIds.push(id) })
  leftSelected.value = []
}
function moveAllToRight() {
  leftDevices.value.forEach(d => { if (!form.deviceIds.includes(d.id)) form.deviceIds.push(d.id) })
  leftSelected.value = []
}
function moveToLeft() {
  form.deviceIds = form.deviceIds.filter(id => !rightSelected.value.includes(id))
  rightSelected.value = []
}
function moveAllToLeft() {
  form.deviceIds = []
  rightSelected.value = []
}

// 加载所有产线绑定信息（用于排除已被其他产线绑定的设备）
async function loadAllBound(excludeId) {
  try {
    const { data } = await equipOrgApi.list({ page: 1, pageSize: 9999 })
    const allRows = data?.data?.items || []
    const bound = new Set()
    allRows.forEach(row => {
      if (row.id !== excludeId) {
        (row.boundDeviceIds || []).forEach(id => bound.add(id))
      }
    })
    allBoundIds.value = [...bound]
  } catch {}
}

// ── 树 ───────────────────────────────────────────────────────
const treeData        = ref([])
const treeLoading     = ref(false)
const treeKeyword     = ref('')
const openWorkshops   = ref([])
const activeWorkshop  = ref('')
const activeLine      = ref(null)

const filteredTree = computed(() => {
  const kw = treeKeyword.value.trim().toLowerCase()
  if (!kw) return treeData.value
  return treeData.value
    .map(ws => ({ ...ws, lines: ws.lines.filter(l => ws.workshopName.toLowerCase().includes(kw) || (l.lineName||'').toLowerCase().includes(kw)) }))
    .filter(ws => ws.workshopName.toLowerCase().includes(kw) || ws.lines.length)
})

async function loadTree() {
  treeLoading.value = true
  try {
    const { data } = await equipOrgApi.tree(query.orgId)
    treeData.value = data?.data || []
    if (!openWorkshops.value.length && treeData.value.length)
      openWorkshops.value = [treeData.value[0].workshopId]
  } catch {} finally { treeLoading.value = false }
}

function toggleWorkshop(ws) {
  activeWorkshop.value = ws.workshopId
  const idx = openWorkshops.value.indexOf(ws.workshopId)
  if (idx >= 0) openWorkshops.value.splice(idx, 1)
  else openWorkshops.value.push(ws.workshopId)
}
function handleLineClick(ws, line) {
  activeLine.value = line.id; query.workshopName = ws.workshopName; query.page = 1; fetchData()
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
    const { data } = await equipOrgApi.list({ ...query })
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
  { key: 'orgName', label: '所属组织' }, { key: 'workshopId', label: '车间ID' },
  { key: 'workshopName', label: '车间名称' }, { key: 'lineId', label: '产线ID' },
  { key: 'lineName', label: '产线名称' }, { key: 'remark', label: '备注' },
  { key: 'createdBy', label: '创建人' }, { key: 'createdAt', label: '创建时间' }, { key: 'updatedAt', label: '更新时间' },
]
const vc = reactive(Object.fromEntries(colDefs.map(c => [c.key, true])))
const showColumnSetting = ref(false)

// ── 弹窗 ─────────────────────────────────────────────────────
const dialogVisible = ref(false)
const dialogMode    = ref('create')
const submitting    = ref(false)
const form = reactive({ id: null, orgId: null, orgName: '', workshopId: '', workshopName: '', lineId: '', lineName: '', remark: '', deviceIds: [] })

function resetForm() {
  Object.assign(form, { id: null, orgId: null, orgName: '', workshopId: '', workshopName: '', lineId: '', lineName: '', remark: '', deviceIds: [] })
  leftKeyword.value = ''; rightKeyword.value = ''; leftSelected.value = []; rightSelected.value = []
}

async function handleCreate() {
  resetForm(); dialogMode.value = 'create'
  await loadAllBound(null)
  dialogVisible.value = true
}

async function handleEdit(row) {
  resetForm(); dialogMode.value = 'edit'
  Object.assign(form, {
    id: row.id, orgId: row.orgId, orgName: row.orgName,
    workshopId: row.workshopId, workshopName: row.workshopName,
    lineId: row.lineId || '', lineName: row.lineName || '',
    remark: row.remark || '', deviceIds: [...(row.boundDeviceIds || [])]
  })
  await loadAllBound(row.id)
  dialogVisible.value = true
}

function onFormOrgChange() {
  const o = orgOptions.value.find(x => x.id === form.orgId)
  form.orgName = o?.orgFullName || ''
}

async function handleSubmit() {
  if (!form.workshopId.trim()) return ElMessage.warning('请输入车间ID')
  if (!form.workshopName.trim()) return ElMessage.warning('请输入车间名称')
  submitting.value = true
  try {
    const payload = {
      orgId: form.orgId, orgName: form.orgName,
      workshopId: form.workshopId, workshopName: form.workshopName,
      lineId: form.lineId || null, lineName: form.lineName || null,
      remark: form.remark || null, sortOrder: 0,
      deviceIds: form.deviceIds,
      createdBy: currentUser.value
    }
    if (dialogMode.value === 'create') await equipOrgApi.create(payload)
    else await equipOrgApi.update(form.id, payload)
    ElMessage.success(dialogMode.value === 'create' ? '创建成功' : '更新成功')
    dialogVisible.value = false; fetchData(); loadTree()
  } catch (e) { ElMessage.error(e.message) }
  finally { submitting.value = false }
}

// ── 详情 ─────────────────────────────────────────────────────
const detailVisible = ref(false)
const detailRow     = ref(null)
function handleDetail(row) { detailRow.value = row; detailVisible.value = true }

// ── 删除 ─────────────────────────────────────────────────────
async function handleBatchDelete() {
  try {
    await confirm({ title: '批量删除', message: `确定删除选中的 ${selectedIds.value.length} 条记录？`, type: 'danger', confirmText: '删除' })
    await equipOrgApi.deleteBatch(selectedIds.value)
    ElMessage.success('删除成功'); selectedIds.value = []; fetchData(); loadTree()
  } catch (e) { if (e) ElMessage.error(e.message) }
}

// ── 导出导入 ─────────────────────────────────────────────────
function handleExportData() {
  if (!tableData.value.length) return ElMessage.warning('当前无数据可导出')
  const rows = tableData.value.map(r => ({ '所属组织': r.orgName||'', '车间ID': r.workshopId, '车间名称': r.workshopName, '产线ID': r.lineId||'', '产线名称': r.lineName||'', '备注': r.remark||'' }))
  const ws = XLSX.utils.json_to_sheet(rows); ws['!cols'] = Object.keys(rows[0]).map(() => ({ wch: 20 }))
  const wb = XLSX.utils.book_new(); XLSX.utils.book_append_sheet(wb, ws, '设备组织')
  XLSX.writeFile(wb, `设备组织_${fmtFileName()}.xlsx`); ElMessage.success('导出成功')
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
    try { await equipOrgApi.create({ orgId: null, orgName: row['所属组织']||null, workshopId: row['车间ID']||'', workshopName: row['车间名称']||'', lineId: row['产线ID']||null, lineName: row['产线名称']||null, remark: row['备注']||null, sortOrder: 0, createdBy: currentUser.value }); ok++ }
    catch { fail++ }
  }
  ElMessage.success(`导入完成：成功 ${ok} 条${fail ? `，跳过 ${fail} 条` : ''}`); fetchData(); loadTree()
}

// ── 状态工具 ─────────────────────────────────────────────────
function statusClass(s) { if (s==='running') return 's-run'; if (s==='alarm') return 's-alarm'; return 's-off' }
function statusLabel(s) { if (s==='running') return '运行中'; if (s==='alarm') return '报警'; return '离线' }
function fmtDate(v) {
  if (!v) return '—'
  const d = new Date(v), p = n => String(n).padStart(2,'0')
  return `${d.getFullYear()}-${p(d.getMonth()+1)}-${p(d.getDate())} ${p(d.getHours())}:${p(d.getMinutes())}`
}
function fmtFileName() {
  const d = new Date(), p = n => String(n).padStart(2,'0')
  return `${d.getFullYear()}${p(d.getMonth()+1)}${p(d.getDate())}_${p(d.getHours())}${p(d.getMinutes())}`
}

onMounted(() => { loadOrgs(); loadDevices(); loadTree(); fetchData() })
</script>

<style scoped>
.eq-org-page { display: flex; flex-direction: column; gap: 14px; }
.main-cols { display: flex; gap: 14px; align-items: flex-start; }
.left-panel { width: 240px; flex-shrink: 0; }
.right-panel { flex: 1; min-width: 0; }
.tree-search-wrap { padding: 10px 12px 0; }
.tree-wrap { padding: 8px 0; max-height: 520px; overflow-y: auto; }
.tree-empty { text-align: center; padding: 24px; font-size: 12px; color: var(--text-muted); }
.tree-ws { display: flex; align-items: center; padding: 7px 12px; cursor: pointer; font-size: 13px; font-weight: 600; color: var(--text-primary); transition: background .12s; gap: 2px; }
.tree-ws:hover, .tree-ws.active { background: var(--primary-light); color: var(--primary); }
.tree-arrow { transition: transform .2s; flex-shrink: 0; margin-right: 2px; color: var(--text-muted); }
.tree-arrow.open { transform: rotate(90deg); }
.tree-label { flex: 1; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.tree-count { font-size: 11px; background: var(--bg); color: var(--text-muted); padding: 1px 6px; border-radius: 10px; margin-left: 4px; }
.tree-children { padding-left: 8px; }
.tree-line { display: flex; align-items: center; padding: 6px 12px; cursor: pointer; font-size: 12.5px; color: var(--text-secondary); transition: background .12s; }
.tree-line:hover, .tree-line.active { background: var(--primary-light); color: var(--primary); }
.tree-slide-enter-active { animation: slide-down .18s ease; }
.tree-slide-leave-active { animation: slide-down .15s ease reverse; }
@keyframes slide-down { from { opacity:0; max-height:0 } to { opacity:1; max-height:300px } }

/* 穿梭框 */
.shuttle-section { margin-top: 16px; }
.shuttle-label { display: flex; align-items: center; font-size: 12px; font-weight: 600; color: var(--text-secondary); margin-bottom: 10px; }
.shuttle-hint { font-size: 11px; font-weight: 400; color: var(--text-muted); margin-left: 6px; }
.shuttle-box { display: flex; gap: 0; border: 1.5px solid var(--border); border-radius: var(--rsm); overflow: hidden; }
.shuttle-panel { flex: 1; display: flex; flex-direction: column; min-width: 0; }
.shuttle-panel:first-child { border-right: 1px solid var(--border); }
.shuttle-panel:last-child { border-left: 1px solid var(--border); }
.shuttle-hd { display: flex; align-items: center; justify-content: space-between; padding: 8px 12px; background: var(--bg); border-bottom: 1px solid var(--border); }
.shuttle-title { font-size: 12px; font-weight: 700; color: var(--text-primary); }
.shuttle-count { font-size: 11px; background: var(--primary-light); color: var(--primary); padding: 1px 7px; border-radius: 10px; font-weight: 600; }
.shuttle-count.bound { background: var(--success-light); color: var(--success); }
.shuttle-search { padding: 8px; border-bottom: 1px solid var(--border); }
.shuttle-list { flex: 1; overflow-y: auto; max-height: 220px; padding: 4px 0; }
.shuttle-item { display: flex; align-items: center; gap: 8px; padding: 7px 12px; cursor: pointer; font-size: 12.5px; transition: background .1s; user-select: none; }
.shuttle-item:hover { background: var(--bg); }
.shuttle-item.selected { background: var(--primary-light); }
.bound-item.selected { background: rgba(16,185,129,0.08); }
.s-no { font-weight: 600; color: var(--primary); font-family: monospace; font-size: 12px; min-width: 75px; }
.s-nm { flex: 1; color: var(--text-primary); overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.s-type { font-size: 11px; background: var(--bg); color: var(--text-muted); padding: 1px 6px; border-radius: 4px; border: 1px solid var(--border); flex-shrink: 0; }
.shuttle-empty { text-align: center; padding: 20px; font-size: 12px; color: var(--text-muted); }
.shuttle-footer { display: flex; gap: 6px; padding: 6px 10px; border-top: 1px solid var(--border); background: var(--bg); }
.shuttle-ctrl { display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 6px; padding: 0 6px; background: var(--bg); border-left: 1px solid var(--border); border-right: 1px solid var(--border); }
.sc-btn { width: 28px; height: 28px; display: flex; align-items: center; justify-content: center; border-radius: 6px; border: 1.5px solid var(--border); background: var(--card-bg); color: var(--text-secondary); cursor: pointer; transition: all .15s; }
.sc-btn:hover:not(:disabled) { border-color: var(--primary); color: var(--primary); background: var(--primary-light); }
.sc-btn:disabled { opacity: .35; cursor: not-allowed; }
.sc-remove:hover:not(:disabled) { border-color: var(--danger); color: var(--danger); background: #FEE2E2; }
.sc-all-remove:hover:not(:disabled) { border-color: var(--danger); color: var(--danger); background: #FEE2E2; }

/* 详情 */
.detail-section { background: var(--bg); border-radius: var(--rsm); border: 1px solid var(--border); overflow: hidden; }
.detail-section-title { display: flex; align-items: center; padding: 10px 14px; font-size: 12px; font-weight: 700; color: var(--text-secondary); background: var(--card-bg); border-bottom: 1px solid var(--border); }
.detail-badge { display: inline-flex; align-items: center; font-size: 11px; font-weight: 600; background: var(--primary-light); color: var(--primary); padding: 1px 8px; border-radius: 10px; margin-left: 8px; }
.detail-grid { display: grid; grid-template-columns: 1fr 1fr; }
.dg-item { padding: 10px 14px; border-bottom: 1px solid var(--border); display: flex; flex-direction: column; gap: 3px; }
.dg-item.span-2 { grid-column: span 2; }
.dg-item:nth-last-child(-n+2) { border-bottom: none; }
.dg-label { font-size: 10.5px; font-weight: 600; color: var(--text-muted); text-transform: uppercase; letter-spacing: .04em; }
.dg-value { font-size: 13px; color: var(--text-primary); }
.dg-code { font-family: 'SF Mono', monospace; font-size: 12.5px; font-weight: 600; color: var(--primary); }
.dg-bold { font-weight: 700; }
.dg-time { font-size: 12px; color: var(--text-muted); }
.detail-device-list { display: flex; flex-direction: column; gap: 0; }
.detail-device-card { display: flex; align-items: center; gap: 12px; padding: 10px 14px; border-bottom: 1px solid var(--border); transition: background .1s; }
.detail-device-card:last-child { border-bottom: none; }
.detail-device-card:hover { background: rgba(59,91,252,0.02); }
.ddc-img { width: 36px; height: 36px; border-radius: 6px; border: 1px solid var(--border); background: var(--bg); display: flex; align-items: center; justify-content: center; overflow: hidden; flex-shrink: 0; }
.ddc-img img { width: 100%; height: 100%; object-fit: cover; }
.ddc-info { flex: 1; display: flex; flex-direction: column; gap: 2px; min-width: 0; }
.ddc-no { font-size: 12px; font-weight: 700; color: var(--primary); font-family: monospace; }
.ddc-name { font-size: 13px; color: var(--text-primary); font-weight: 500; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.ddc-type { font-size: 11px; color: var(--text-muted); }
.ddc-status { flex-shrink: 0; }
.detail-device-empty { display: flex; flex-direction: column; align-items: center; gap: 8px; padding: 24px; color: var(--text-muted); font-size: 12px; }
.status-dot { display: inline-flex; align-items: center; gap: 4px; font-size: 11.5px; font-weight: 600; padding: 2px 8px; border-radius: 20px; white-space: nowrap; }
.s-run   { background: var(--success-light); color: var(--success); }
.s-run   .sd { background: var(--success); width: 6px; height: 6px; border-radius: 50%; }
.s-alarm { background: #FEE2E2; color: var(--danger); }
.s-alarm .sd { background: var(--danger); width: 6px; height: 6px; border-radius: 50%; }
.s-off   { background: var(--bg); color: var(--text-muted); }
.s-off   .sd { background: var(--text-muted); width: 6px; height: 6px; border-radius: 50%; }

/* 公共 */
.card { background: var(--card-bg); border-radius: var(--rlg); box-shadow: var(--shadow); overflow: hidden; }
.card-hd { padding: 13px 16px; border-bottom: 1px solid var(--border); display: flex; align-items: center; justify-content: space-between; }
.card-t { font-size: 14px; font-weight: 700; display: flex; align-items: center; }
.card-bd { padding: 14px 16px; }
.hd-actions { display: flex; align-items: center; gap: 8px; }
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
th { text-align: left; padding: 9px 14px; font-size: 10.5px; font-weight: 700; color: var(--text-muted); background: var(--bg); border-bottom: 1px solid var(--border); text-transform: uppercase; letter-spacing: .05em; white-space: nowrap; }
td { padding: 10px 14px; border-bottom: 1px solid var(--border); color: var(--text-secondary); white-space: nowrap; max-width: 200px; overflow: hidden; text-overflow: ellipsis; vertical-align: middle; }
tr:last-child td { border-bottom: none; }
tr:hover td { background: rgba(59,91,252,0.02); }
tr.row-checked td { background: var(--primary-light); }
.td-idx { color: var(--text-muted); font-size: 12px; text-align: center; }
.td-code { font-weight: 600; color: var(--primary); font-family: 'SF Mono', monospace; font-size: 12.5px; }
.td-name { font-weight: 600; color: var(--text-primary); }
.td-time { font-size: 12px; color: var(--text-muted); }
.td-desc { max-width: 160px; }
.ck { width: 15px; height: 15px; accent-color: var(--primary); cursor: pointer; }
.empty-td { text-align: center; padding: 40px !important; }
.empty-state { display: flex; flex-direction: column; align-items: center; gap: 8px; color: var(--text-muted); font-size: 13px; }
.td-actions { display: flex; gap: 6px; flex-wrap: nowrap; align-items: center; white-space: nowrap; }
.act-link { font-size: 12.5px; font-weight: 500; color: var(--primary); cursor: pointer; padding: 2px 6px; border-radius: 4px; transition: background .15s; }
.act-link:hover { background: var(--primary-light); }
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
.modal-lg { max-width: 680px; }
.modal-xl { max-width: 900px; }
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
.col-hint { font-size: 12px; color: var(--text-muted); margin-bottom: 10px; }
.col-list { display: grid; grid-template-columns: 1fr 1fr; gap: 6px; }
.col-item { display: flex; align-items: center; gap: 6px; padding: 6px 8px; border-radius: 6px; cursor: pointer; font-size: 13px; color: var(--text-secondary); }
.modal-enter-active { transition: opacity .2s ease; }
.modal-enter-active .modal-box { animation: modal-in .25s ease; }
.modal-leave-active { transition: opacity .15s ease; }
.modal-leave-active .modal-box { animation: modal-in .15s ease reverse; }
@keyframes modal-in { from { transform: translateY(-20px) scale(.97); opacity: 0 } to { transform: none; opacity: 1 } }
</style>
