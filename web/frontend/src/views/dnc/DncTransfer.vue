<template>
<div class="transfer-wrap">

  <!-- ══════════ 左侧：回传记录 ══════════ -->
  <div class="left-col">

    <!-- 筛选区 -->
    <div class="card">
      <div class="card-hd">
        <span class="card-t">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px;vertical-align:-2px"><polyline points="17 1 21 5 17 9"/><path d="M3 11V9a4 4 0 014-4h14"/><polyline points="7 23 3 19 7 15"/><path d="M21 13v2a4 4 0 01-4 4H3"/></svg>
          DNC 程序回传记录
        </span>
      </div>
      <div class="card-bd">
        <div class="filter-row">
          <div class="filter-item">
            <span class="fi-label">文件名称</span>
            <input v-model="query.fileName" class="fi-input" placeholder="请输入文件名称..." @keyup.enter="handleSearch" />
          </div>
          <div class="filter-item">
            <span class="fi-label">通道号</span>
            <select v-model="query.channel" class="fi-input fi-select">
              <option value="">全部</option>
              <option v-for="ch in CHANNELS" :key="ch" :value="ch">{{ ch }}</option>
            </select>
          </div>
          <div class="filter-item">
            <span class="fi-label">开始日期</span>
            <input type="date" v-model="query.startDate" class="fi-input" />
          </div>
          <div class="filter-item">
            <span class="fi-label">结束日期</span>
            <input type="date" v-model="query.endDate" class="fi-input" />
          </div>
          <button class="btn btn-primary" @click="handleSearch">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
            查询
          </button>
          <button class="btn btn-ghost" @click="handleReset">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="1 4 1 10 7 10"/><path d="M3.51 15a9 9 0 102.13-9.36L1 10"/></svg>
            重置
          </button>
        </div>
      </div>
    </div>

    <!-- 操作按钮 + 表格 -->
    <div class="card r-card">
      <div class="card-hd">
        <span class="card-t">回传文件列表</span>
        <div class="hd-actions">
          <span class="pill-c">{{ filteredList.length }} 条记录</span>
          <button class="btn btn-primary btn-sm" @click="handleUpload">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="17 8 12 3 7 8"/><line x1="12" y1="3" x2="12" y2="15"/></svg>
            程序上传
          </button>
          <button class="btn btn-danger btn-sm" :disabled="!selLeftIds.length" @click="handleBatchDelete">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14H6L5 6"/><path d="M10 11v6"/><path d="M14 11v6"/><path d="M9 6V4h6v2"/></svg>
            批量删除
          </button>
          <button class="btn btn-ghost btn-sm" :disabled="!selLeftIds.length" @click="handleBatchDownload">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>
            批量下载
          </button>
          <button class="btn btn-ghost btn-sm" :disabled="!selLeftIds.length" @click="handleBatchSend">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="22" y1="2" x2="11" y2="13"/><polygon points="22 2 15 22 11 13 2 9 22 2"/></svg>
            批量发送
          </button>
        </div>
      </div>

      <div class="tw">
        <table>
          <thead>
            <tr>
              <th style="width:40px"><input type="checkbox" class="ck" :checked="isLeftAllChk" @change="toggleLeftAll" /></th>
              <th style="width:50px">序号</th>
              <th style="min-width:160px">文件名称</th>
              <th style="width:72px">通道号</th>
              <th style="width:88px">文件来源</th>
              <th style="width:72px">操作者</th>
              <th style="width:148px">操作时间</th>
              <th style="width:50px">浏览</th>
              <th style="width:50px">下载</th>
            </tr>
          </thead>
          <tbody>
            <tr v-if="!pagedList.length">
              <td colspan="9" class="empty-td">
                <div class="empty-state">
                  <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                  <span>暂无回传记录</span>
                </div>
              </td>
            </tr>
            <tr v-for="(row, i) in pagedList" :key="row.id"
                :class="{ 'row-checked': selLeftIds.includes(row.id), 'row-transferring': row.status === 'transferring' }">
              <td><input type="checkbox" class="ck" :checked="selLeftIds.includes(row.id)" :disabled="row.status === 'transferring'" @change="toggleLeft(row.id)" /></td>
              <td class="td-idx">{{ (leftPage - 1) * leftPageSize + i + 1 }}</td>
              <td>
                <div class="file-cell">
                  <!-- 传输中：旋转图标 -->
                  <svg v-if="row.status === 'transferring'" class="spin-icon" width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M21 12a9 9 0 11-6.219-8.56"/></svg>
                  <!-- 成功：对勾图标 -->
                  <svg v-else-if="row.status === 'done'" width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--success)" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="20 6 9 17 4 12"/></svg>
                  <!-- 默认：文件图标 -->
                  <svg v-else width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                  <div class="fname-wrap">
                    <span class="fname">{{ row.fileName }}</span>
                    <!-- 进度条区域：传输中或刚完成时显示 -->
                    <div v-if="row.status === 'transferring' || row.status === 'done'" class="prog-area">
                      <div class="prog-track">
                        <div class="prog-fill"
                             :class="row.status === 'done' ? 'prog-done' : 'prog-active'"
                             :style="{ width: row.progress + '%' }">
                        </div>
                      </div>
                      <span class="prog-pct" :class="row.status === 'done' ? 'pct-done' : 'pct-active'">
                        {{ row.status === 'done' ? '完成' : row.progress + '%' }}
                      </span>
                    </div>
                  </div>
                </div>
              </td>
              <td class="td-center">
                <span class="tag-pill ch">{{ row.channel }}</span>
              </td>
              <td>
                <span v-if="row.status === 'transferring'" class="spill src-transferring">回传中...</span>
                <span v-else :class="['spill', row.source === '设备回传' ? 'src-device' : row.source === '设备自动备份' ? 'src-auto' : 'src-manual']">
                  {{ row.source }}
                </span>
              </td>
              <td>{{ row.operator }}</td>
              <td class="td-time">{{ row.operateAt }}</td>
              <td class="td-center">
                <span class="icon-btn" :class="{ 'icon-disabled': row.status === 'transferring' }" @click="row.status !== 'transferring' && doPreview(row)" title="浏览">
                  <svg width="15" height="15" viewBox="0 0 24 24" fill="none" :stroke="row.status === 'transferring' ? 'var(--border)' : 'var(--primary)'" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg>
                </span>
              </td>
              <td class="td-center">
                <span class="icon-btn" :class="{ 'icon-disabled': row.status === 'transferring' }" @click="row.status !== 'transferring' && doDownload(row)" title="下载">
                  <svg width="15" height="15" viewBox="0 0 24 24" fill="none" :stroke="row.status === 'transferring' ? 'var(--border)' : 'var(--success)'" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>
                </span>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- 分页 -->
      <div class="pager-bar">
        <div class="pager-info">共 <b>{{ filteredList.length }}</b> 条<span v-if="selLeftIds.length" class="pill-c" style="margin-left:8px">已选 {{ selLeftIds.length }}</span></div>
        <div class="pager-ctrl">
          <select v-model.number="leftPageSize" class="pager-size" @change="leftPage = 1">
            <option :value="10">10条/页</option><option :value="20">20条/页</option><option :value="50">50条/页</option>
          </select>
          <button class="pager-btn" :disabled="leftPage <= 1" @click="leftPage--">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="15 18 9 12 15 6"/></svg>
          </button>
          <button v-for="p in leftPageNums" :key="p" class="pager-btn" :class="{ active: p === leftPage }" @click="leftPage = p">{{ p }}</button>
          <button class="pager-btn" :disabled="leftPage >= leftTotalPages" @click="leftPage++">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
          </button>
        </div>
      </div>
    </div>
  </div><!-- /left-col -->

  <!-- ══════════ 右侧：设备程序目录 ══════════ -->
  <div class="right-col">

    <!-- 设备选择 -->
    <div class="card">
      <div class="card-hd">
        <span class="card-t">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px;vertical-align:-2px"><rect x="2" y="3" width="20" height="14" rx="2"/><line x1="8" y1="21" x2="16" y2="21"/><line x1="12" y1="17" x2="12" y2="21"/></svg>
          设备程序目录
        </span>
      </div>
      <div class="card-bd">
        <div class="filter-row">
          <div class="filter-item">
            <span class="fi-label">区域</span>
            <select v-model="dev.area" class="fi-input fi-select" @change="dev.equipment = ''">
              <option v-for="a in AREAS" :key="a" :value="a">{{ a }}</option>
            </select>
          </div>
          <div class="filter-item">
            <span class="fi-label">设备</span>
            <select v-model="dev.equipment" class="fi-input fi-select">
              <option value="">请选择设备</option>
              <option v-for="e in areaEquipments" :key="e.id" :value="e.id">{{ e.label }}</option>
            </select>
          </div>
          <div class="filter-item">
            <span class="fi-label">通道号</span>
            <select v-model="dev.channel" class="fi-input fi-select">
              <option v-for="ch in DEV_CHANNELS" :key="ch" :value="ch">{{ ch }}</option>
            </select>
          </div>
          <div class="filter-item">
            <span class="fi-label">设备目录</span>
            <select v-model="dev.dir" class="fi-input fi-select">
              <option v-for="d in DEV_DIRS" :key="d.value" :value="d.value">{{ d.label }}</option>
            </select>
          </div>
        </div>
        <button class="btn btn-primary btn-block" @click="handleQueryDir">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
          查询设备目录
        </button>
      </div>
    </div>

    <!-- 目录文件列表 -->
    <div class="card r-card">
      <div class="card-hd">
        <span class="card-t">
          目录文件列表
          <span class="pill-c" style="margin-left:8px">{{ dirFiles.length }}</span>
        </span>
        <div class="hd-actions">
          <button class="btn btn-ghost btn-sm" :disabled="!selRightIds.length" @click="handleBatchBackup">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="17 1 21 5 17 9"/><path d="M3 11V9a4 4 0 014-4h14"/><polyline points="7 23 3 19 7 15"/><path d="M21 13v2a4 4 0 01-4 4H3"/></svg>
            批量回传
          </button>
        </div>
      </div>

      <div class="tw">
        <table>
          <thead>
            <tr>
              <th style="width:40px"><input type="checkbox" class="ck" :checked="isRightAllChk" @change="toggleRightAll" /></th>
              <th style="width:50px">序号</th>
              <th>文件名</th>
              <th style="width:100px">操作</th>
            </tr>
          </thead>
          <tbody>
            <tr v-if="!dirFiles.length">
              <td colspan="4" class="empty-td">
                <div class="empty-state">
                  <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="3" width="20" height="14" rx="2"/><line x1="8" y1="21" x2="16" y2="21"/><line x1="12" y1="17" x2="12" y2="21"/></svg>
                  <span>{{ dirQueried ? '设备目录为空' : '请先查询设备目录' }}</span>
                </div>
              </td>
            </tr>
            <tr v-for="(file, i) in dirFiles" :key="file.id"
                :class="{ 'row-checked': selRightIds.includes(file.id) }">
              <td><input type="checkbox" class="ck" :checked="selRightIds.includes(file.id)" @change="toggleRight(file.id)" /></td>
              <td class="td-idx">{{ i + 1 }}</td>
              <td>
                <div class="file-cell">
                  <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                  <span class="fname">{{ file.name }}</span>
                </div>
              </td>
              <td>
                <div class="op-row">
                  <button class="btn-backup" @click="doBackup(file)">
                    <svg width="11" height="11" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="17 1 21 5 17 9"/><path d="M3 11V9a4 4 0 014-4h14"/></svg>
                    回传
                  </button>
                  <span class="icon-btn" @click="doDirPreview(file)" title="浏览">
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg>
                  </span>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div class="pager-bar" v-if="dirFiles.length">
        <div class="pager-info">共 <b>{{ dirFiles.length }}</b> 个文件<span v-if="selRightIds.length" class="pill-c" style="margin-left:8px">已选 {{ selRightIds.length }}</span></div>
      </div>
    </div>

  </div><!-- /right-col -->

  <!-- ══════════ 程序浏览弹窗 ══════════ -->
  <Teleport to="body">
    <Transition name="modal">
      <div v-if="previewOpen" class="modal-mask" @click.self="previewOpen = false">
        <div class="modal-box preview-box">
          <div class="modal-hd">
            <span class="modal-title">
              <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:6px;vertical-align:-2px"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
              {{ previewFile?.fileName || previewFile?.name }}
            </span>
            <span class="modal-close" @click="previewOpen = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="preview-bd">
            <pre class="code-pre">{{ previewFile?.content || DEMO_CODE }}</pre>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="previewOpen = false">关闭</button>
            <button class="btn btn-primary" @click="doDownload(previewFile)">
              <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>
              下载
            </button>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>

</div>
</template>

<script setup>
import { ref, reactive, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { useConfirm } from '@/composables/useConfirm.js'

const { confirm } = useConfirm()

// ─────────────── 常量 ───────────────
const CHANNELS     = ['CH01','CH02','CH03','CH04']
const DEV_CHANNELS = ['CH01','CH02','CH03','CH04']
const DEV_DIRS     = [
  { value:'/MAIN',   label:'/MAIN - 主程序目录'  },
  { value:'/SUB',    label:'/SUB  - 子程序目录'  },
  { value:'/BACKUP', label:'/BACKUP - 备份目录'  },
  { value:'/TEST',   label:'/TEST - 测试目录'    },
]
const AREAS = ['加工一区','加工二区','装配区','检测区']
const EQUIPMENTS = {
  '加工一区': [
    { id:'EQ01', label:'加工中心-01 (MC1210)' },
    { id:'EQ02', label:'加工中心-02 (MC1310)' },
    { id:'EQ03', label:'数控车床-01 (TC500)'  },
  ],
  '加工二区': [
    { id:'EQ04', label:'加工中心-03 (MC850)'  },
    { id:'EQ05', label:'五轴加工中心 (5AX-01)' },
  ],
  '装配区': [
    { id:'EQ06', label:'装配工作站-01'         },
  ],
  '检测区': [
    { id:'EQ07', label:'三坐标测量机-01'        },
  ],
}

const DEMO_CODE = `%
O1010 (OP10_MAIN - 机床回传程序)
(DATE: 2025-01-18  TIME: 10:21:33)
(MACHINE: CNC-002  CHANNEL: CH01)
G17 G40 G80 G90
G91 G28 Z0.
T01 M06 (END MILL D20)
S800 M03
G54 G00 X0. Y0.
Z50.
G01 Z5. F1000
G01 Z-2. F100
X150. F200
Y80.
X0.
Y0.
G00 Z100.
M05
M30
%`

// ─────────────── Mock 回传记录 ───────────────
const BACK_LIST = [
  { id:1,  fileName:'OP10_MAIN.NC',       channel:'CH01', source:'设备回传',   operator:'王工',  operateAt:'2025-01-18 10:21:33', content: DEMO_CODE },
  { id:2,  fileName:'OP20_SUB01.NC',      channel:'CH01', source:'人工上传',   operator:'李工',  operateAt:'2025-01-15 08:09:41', content: '' },
  { id:3,  fileName:'OP30_MAIN_BACK.NC',  channel:'CH02', source:'设备自动备份', operator:'赵工', operateAt:'2025-01-13 14:32:55', content: '' },
  { id:4,  fileName:'OP40_TEST.NC',       channel:'CH02', source:'设备回传',   operator:'王工',  operateAt:'2025-01-02 17:08:25', content: '' },
  { id:5,  fileName:'OLD_OP20.NC',        channel:'CH01', source:'人工上传',   operator:'李工',  operateAt:'2024-12-20 11:15:21', content: '' },
  { id:6,  fileName:'OP50_FINISH.NC',     channel:'CH03', source:'设备回传',   operator:'周工',  operateAt:'2025-01-19 16:45:12', content: '' },
  { id:7,  fileName:'TEST_PROGRAM.NC',    channel:'CH02', source:'人工上传',   operator:'赵工',  operateAt:'2025-01-17 09:30:25', content: '' },
  { id:8,  fileName:'BACKUP_OP10.NC',     channel:'CH01', source:'设备自动备份', operator:'王工', operateAt:'2025-01-16 14:20:18', content: '' },
  { id:9,  fileName:'OP60_DRILL.NC',      channel:'CH03', source:'设备回传',   operator:'孙工',  operateAt:'2025-01-14 09:10:05', content: '' },
  { id:10, fileName:'OP70_TAP.NC',        channel:'CH04', source:'人工上传',   operator:'李工',  operateAt:'2025-01-12 16:55:00', content: '' },
  { id:11, fileName:'TOOL_COMP_V2.NC',    channel:'CH01', source:'设备自动备份', operator:'周工', operateAt:'2025-01-10 08:30:00', content: '' },
  { id:12, fileName:'FIXTURE_REF.NC',     channel:'CH02', source:'设备回传',   operator:'张工',  operateAt:'2025-01-09 11:22:44', content: '' },
]

// ─────────────── Mock 目录文件 ───────────────
const MOCK_DIR_FILES = [
  { id:1, name:'OP10_MAIN.NC'       },
  { id:2, name:'OP10_TEST01.NC'     },
  { id:3, name:'OP20_SUB.NC'        },
  { id:4, name:'BACK_20250118.NC'   },
  { id:5, name:'OP30_FINISH.NC'     },
  { id:6, name:'TEST_PROGRAM_V2.NC' },
]

// ─────────────── 状态：左侧 ───────────────
const query = reactive({ fileName:'', channel:'', startDate:'', endDate:'' })
const leftPage     = ref(1)
const leftPageSize = ref(10)
const selLeftIds   = ref([])
const allList      = ref([...BACK_LIST])

const filteredList = computed(() => {
  return allList.value.filter(r => {
    if (query.fileName && !r.fileName.toLowerCase().includes(query.fileName.toLowerCase())) return false
    if (query.channel  && r.channel !== query.channel) return false
    return true
  })
})
const leftTotalPages = computed(() => Math.ceil(filteredList.value.length / leftPageSize.value) || 1)
const leftPageNums   = computed(() => {
  const tp = leftTotalPages.value, cur = leftPage.value, max = 5
  if (tp <= max) return Array.from({ length: tp }, (_, i) => i + 1)
  let start = Math.max(1, cur - 2), end = Math.min(tp, start + max - 1)
  if (end - start < max - 1) start = Math.max(1, end - max + 1)
  return Array.from({ length: end - start + 1 }, (_, i) => start + i)
})
const pagedList    = computed(() => {
  const s = (leftPage.value - 1) * leftPageSize.value
  return filteredList.value.slice(s, s + leftPageSize.value)
})
const isLeftAllChk = computed(() => pagedList.value.length > 0 && pagedList.value.every(r => selLeftIds.value.includes(r.id)))

function handleSearch() { leftPage.value = 1; selLeftIds.value = [] }
function handleReset()  { query.fileName = ''; query.channel = ''; query.startDate = ''; query.endDate = ''; handleSearch() }
function toggleLeft(id) { const i = selLeftIds.value.indexOf(id); i > -1 ? selLeftIds.value.splice(i,1) : selLeftIds.value.push(id) }
function toggleLeftAll()  { isLeftAllChk.value ? selLeftIds.value = [] : selLeftIds.value = pagedList.value.map(r => r.id) }

async function handleBatchDelete() {
  try {
    await confirm({ title:'批量删除', message:`确定删除选中的 ${selLeftIds.value.length} 条回传记录？`, type:'danger', confirmText:'删除' })
    allList.value = allList.value.filter(r => !selLeftIds.value.includes(r.id))
    selLeftIds.value = []
    ElMessage.success('删除成功')
  } catch { /* 取消 */ }
}
function handleBatchDownload() { ElMessage.success(`已将 ${selLeftIds.value.length} 个文件加入下载队列（演示）`) }
async function handleBatchSend() {
  try {
    await confirm({ title:'批量发送', message:`确定将选中的 ${selLeftIds.value.length} 个文件发送至设备？`, type:'warning', confirmText:'发送' })
    ElMessage.success(`已发送 ${selLeftIds.value.length} 个文件（演示）`)
    selLeftIds.value = []
  } catch { /* 取消 */ }
}
function handleUpload() { ElMessage.info('程序上传：连接后端后可选择 .nc/.prg 文件上传') }

// ─────────────── 状态：右侧 ───────────────
const dev = reactive({ area:'加工一区', equipment:'EQ02', channel:'CH01', dir:'/MAIN' })
const dirFiles     = ref([...MOCK_DIR_FILES])
const dirQueried   = ref(true)
const selRightIds  = ref([])
const isRightAllChk = computed(() => dirFiles.value.length > 0 && dirFiles.value.every(f => selRightIds.value.includes(f.id)))

const areaEquipments = computed(() => EQUIPMENTS[dev.area] || [])

function handleQueryDir() {
  if (!dev.equipment) { ElMessage.warning('请选择目标设备'); return }
  dirQueried.value  = true
  selRightIds.value = []
  dirFiles.value    = [...MOCK_DIR_FILES].map((f, i) => ({ ...f, id: i + 1 }))
  ElMessage.success('设备目录查询成功（演示）')
}
function toggleRight(id)  { const i = selRightIds.value.indexOf(id); i > -1 ? selRightIds.value.splice(i,1) : selRightIds.value.push(id) }
function toggleRightAll() { isRightAllChk.value ? selRightIds.value = [] : selRightIds.value = dirFiles.value.map(f => f.id) }

// 进度模拟核心函数
function simulateBackup(record) {
  let p = 0
  const timer = setInterval(() => {
    // 每次随机步进 6~18%，接近100时放慢
    const step = p < 80 ? Math.floor(Math.random() * 12) + 6 : Math.floor(Math.random() * 4) + 1
    p = Math.min(p + step, 100)
    const idx = allList.value.findIndex(r => r.id === record.id)
    if (idx === -1) { clearInterval(timer); return }
    if (p >= 100) {
      clearInterval(timer)
      allList.value[idx] = { ...allList.value[idx], progress: 100, status: 'done' }
      // 2秒后把 status 重置为 '' 让进度条淡出，保持数据干净
      setTimeout(() => {
        const i2 = allList.value.findIndex(r => r.id === record.id)
        if (i2 > -1) allList.value[i2] = { ...allList.value[i2], status: '' }
      }, 2000)
      ElMessage.success(`「${record.fileName}」回传完成`)
    } else {
      allList.value[idx] = { ...allList.value[idx], progress: p }
    }
  }, 400)
}

async function handleBatchBackup() {
  try {
    await confirm({ title:'批量回传', message:`确定将选中的 ${selRightIds.value.length} 个设备文件回传至服务器？`, type:'warning', confirmText:'回传' })
    const selected = dirFiles.value.filter(f => selRightIds.value.includes(f.id))
    selected.forEach((file, idx) => {
      const now = new Date().toLocaleString('zh-CN',{hour12:false}).replace(/\//g,'-')
      const record = { id: Date.now() + idx, fileName: file.name, channel: dev.channel, source:'设备回传', operator:'admin',
        operateAt: now, content: DEMO_CODE, status: 'transferring', progress: 0 }
      allList.value.unshift(record)
      // 错开启动，避免进度条同步闪烁
      setTimeout(() => simulateBackup(record), idx * 300)
    })
    selRightIds.value = []
    ElMessage.info(`已加入回传队列，共 ${selected.length} 个文件`)
  } catch { /* 取消 */ }
}

async function doBackup(file) {
  try {
    await confirm({ title:'确认回传', message:`确定将「${file.name}」从设备回传至服务器？`, type:'warning', confirmText:'回传' })
    const now = new Date().toLocaleString('zh-CN',{hour12:false}).replace(/\//g,'-')
    const record = { id: Date.now(), fileName: file.name, channel: dev.channel, source:'设备回传', operator:'admin',
      operateAt: now, content: DEMO_CODE, status: 'transferring', progress: 0 }
    allList.value.unshift(record)
    simulateBackup(record)
    ElMessage.info(`「${file.name}」开始回传...`)
  } catch { /* 取消 */ }
}

// ─────────────── 预览 ───────────────
const previewOpen = ref(false)
const previewFile = ref(null)

function doPreview(row)    { previewFile.value = row; previewOpen.value = true }
function doDirPreview(f)   { previewFile.value = { ...f, fileName: f.name, content: DEMO_CODE }; previewOpen.value = true }
function doDownload(row) {
  if (!row) return
  const content = row.content || DEMO_CODE
  const name    = row.fileName || row.name
  const a = document.createElement('a')
  a.href = URL.createObjectURL(new Blob([content], { type:'text/plain' }))
  a.download = name; a.click()
  ElMessage.success(`已下载：${name}`)
}
</script>

<style scoped>
/* ── 总布局 ── */
.transfer-wrap { display:flex; gap:14px; align-items:flex-start; }
.left-col  { flex:1; min-width:0; display:flex; flex-direction:column; gap:12px; }
.right-col { width:400px; flex-shrink:0; display:flex; flex-direction:column; gap:12px; }

/* ── 卡片 ── */
.card { background:var(--card-bg); border-radius:var(--rlg); box-shadow:var(--shadow); overflow:hidden; }
.r-card { display:flex; flex-direction:column; }
.card-hd { padding:13px 16px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; }
.card-t { font-size:14px; font-weight:700; display:flex; align-items:center; }
.card-bd { padding:14px 16px; display:flex; flex-direction:column; gap:12px; }
.hd-actions { display:flex; align-items:center; gap:8px; }
.pill-c { background:var(--primary-light); color:var(--primary); padding:3px 10px; border-radius:20px; font-size:11px; font-weight:600; white-space:nowrap; }

/* ── 筛选 ── */
.filter-row { display:flex; align-items:flex-end; gap:10px; flex-wrap:wrap; }
.filter-item { display:flex; flex-direction:column; gap:4px; min-width:130px; flex:1; }
.fi-label { font-size:11px; font-weight:600; color:var(--text-muted); text-transform:uppercase; letter-spacing:.05em; }
.fi-input { height:34px; padding:0 10px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; transition:border .15s; width:100%; box-sizing:border-box; }
.fi-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,.1); }
.fi-select { appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 10px center; padding-right:28px; cursor:pointer; }

/* 全宽按钮 */
.btn-block { width:100%; justify-content:center; padding:9px 14px; font-size:13.5px; }

/* ── 按钮 ── */
.btn { display:inline-flex; align-items:center; gap:4px; padding:7px 14px; border-radius:var(--rsm); font-size:13px; font-weight:600; cursor:pointer; border:1.5px solid transparent; transition:all .15s; font-family:inherit; }
.btn-primary { background:var(--primary); color:#fff; border-color:var(--primary); }
.btn-primary:hover:not(:disabled) { opacity:.9; box-shadow:0 2px 8px rgba(59,91,252,.3); }
.btn-ghost   { background:var(--card-bg); color:var(--text-secondary); border-color:var(--border); }
.btn-ghost:hover:not(:disabled) { color:var(--primary); border-color:var(--primary); background:var(--primary-light); }
.btn-danger  { background:#FEE2E2; color:var(--danger); border-color:#FECACA; }
.btn-danger:hover:not(:disabled) { background:var(--danger); color:#fff; border-color:var(--danger); }
.btn:disabled { opacity:.4; cursor:not-allowed; }
.btn-sm { padding:5px 10px; font-size:12px; }

/* 回传按钮 */
.btn-backup { display:inline-flex; align-items:center; gap:3px; padding:3px 10px; border-radius:14px; font-size:11.5px; font-weight:600; cursor:pointer; background:var(--success); color:#fff; border:none; transition:opacity .15s; }
.btn-backup:hover { opacity:.85; }

/* ── 表格 ── */
.tw { overflow-x:auto; }
table { width:100%; border-collapse:collapse; font-size:13px; }
th { text-align:left; padding:9px 14px; font-size:10.5px; font-weight:700; color:var(--text-muted); background:var(--bg); border-bottom:1px solid var(--border); text-transform:uppercase; letter-spacing:.05em; white-space:nowrap; position:sticky; top:0; z-index:1; }
td { padding:10px 14px; border-bottom:1px solid var(--border); color:var(--text-secondary); white-space:nowrap; overflow:hidden; text-overflow:ellipsis; vertical-align:middle; }
tr:last-child td { border-bottom:none; }
tr:hover td { background:rgba(59,91,252,.02); }
tr.row-checked td { background:var(--primary-light); }
tr.row-transferring td { background:rgba(59,91,252,.04); }
.ck { width:15px; height:15px; accent-color:var(--primary); cursor:pointer; }
.td-idx { color:var(--text-muted); text-align:center; font-size:12px; }
.td-center { text-align:center; }
.td-time { font-size:12px; color:var(--text-muted); }

/* 文件名 */
.file-cell { display:flex; align-items:flex-start; gap:6px; min-width:0; }
.fname-wrap { display:flex; flex-direction:column; gap:4px; min-width:0; flex:1; }
.fname { font-weight:600; color:var(--text-primary); overflow:hidden; text-overflow:ellipsis; white-space:nowrap; }

/* 进度条 */
.prog-area { display:flex; align-items:center; gap:7px; }
.prog-track { flex:1; height:5px; background:var(--border); border-radius:3px; overflow:hidden; min-width:60px; }
.prog-fill { height:100%; border-radius:3px; transition:width .35s ease; }
.prog-active { background:var(--primary); }
.prog-done   { background:var(--success); }
.prog-pct { font-size:10.5px; font-weight:700; white-space:nowrap; flex-shrink:0; }
.pct-active { color:var(--primary); }
.pct-done   { color:var(--success); }

/* 旋转加载图标 */
.spin-icon { animation:spin .8s linear infinite; flex-shrink:0; margin-top:1px; }
@keyframes spin { to { transform:rotate(360deg); } }

/* 通道标签 */
.tag-pill { display:inline-block; padding:1px 7px; border-radius:4px; font-size:11px; font-weight:500; background:var(--bg); color:var(--text-secondary); border:1px solid var(--border); font-family:'SF Mono','Cascadia Code',monospace; }
.tag-pill.ch { color:var(--primary); background:var(--primary-light); border-color:rgba(59,91,252,.2); font-weight:700; }

/* 来源标签 */
.spill { display:inline-flex; align-items:center; padding:2px 9px; border-radius:20px; font-size:11.5px; font-weight:600; white-space:nowrap; }
.src-device      { background:var(--primary-light); color:var(--primary); }
.src-auto        { background:var(--success-light);  color:var(--success); }
.src-manual      { background:var(--warning-light);  color:var(--warning); }
.src-transferring{ background:rgba(59,91,252,.08);   color:var(--primary); animation:pulse 1.2s ease-in-out infinite; }
@keyframes pulse { 0%,100%{opacity:1} 50%{opacity:.55} }

/* 图标按钮 */
.icon-btn { width:28px; height:28px; display:inline-flex; align-items:center; justify-content:center; border-radius:6px; cursor:pointer; transition:background .15s; }
.icon-btn:hover:not(.icon-disabled) { background:var(--primary-light); }
.icon-disabled { cursor:not-allowed; opacity:.4; }

/* 操作列 */
.op-row { display:flex; align-items:center; gap:6px; }

/* ── 分页 ── */
.pager-bar  { display:flex; align-items:center; justify-content:space-between; padding:10px 16px; border-top:1px solid var(--border); }
.pager-info { font-size:12px; color:var(--text-muted); }
.pager-info b { color:var(--text-primary); font-weight:700; }
.pager-ctrl { display:flex; align-items:center; gap:4px; }
.pager-size { height:30px; padding:0 24px 0 8px; border:1.5px solid var(--border); border-radius:6px; font-size:12px; font-family:inherit; background:var(--card-bg); color:var(--text-secondary); outline:none; appearance:none; background-image:url("data:image/svg+xml,%3Csvg width='10' height='6' viewBox='0 0 10 6' fill='none' xmlns='http://www.w3.org/2000/svg'%3E%3Cpath d='M1 1l4 4 4-4' stroke='%239CA3AF' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E"); background-repeat:no-repeat; background-position:right 6px center; cursor:pointer; margin-right:4px; }
.pager-btn  { width:30px; height:30px; display:flex; align-items:center; justify-content:center; border-radius:6px; border:1.5px solid var(--border); background:var(--card-bg); color:var(--text-secondary); font-size:12px; font-weight:600; cursor:pointer; transition:all .15s; font-family:inherit; }
.pager-btn:hover:not(:disabled) { border-color:var(--primary); color:var(--primary); background:var(--primary-light); }
.pager-btn.active { background:var(--primary); color:#fff; border-color:var(--primary); }
.pager-btn:disabled { opacity:.35; cursor:not-allowed; }

/* ── 空状态 ── */
.empty-td { text-align:center; padding:48px !important; }
.empty-state { display:flex; flex-direction:column; align-items:center; gap:8px; color:var(--text-muted); font-size:13px; }

/* ── 弹窗 ── */
.modal-mask { position:fixed; inset:0; background:rgba(0,0,0,.35); z-index:2000; display:flex; align-items:center; justify-content:center; backdrop-filter:blur(2px); }
.modal-box  { background:var(--card-bg); border-radius:var(--rlg); width:100%; max-width:760px; box-shadow:0 20px 60px rgba(0,0,0,.2); overflow:hidden; }
.preview-box { height:80vh; display:flex; flex-direction:column; }
.modal-hd   { padding:14px 20px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; }
.modal-title { font-size:14px; font-weight:700; display:flex; align-items:center; flex:1; min-width:0; overflow:hidden; text-overflow:ellipsis; white-space:nowrap; }
.modal-close { cursor:pointer; color:var(--text-muted); display:flex; padding:4px; border-radius:6px; transition:all .15s; flex-shrink:0; }
.modal-close:hover { background:#FEE2E2; color:var(--danger); }
.modal-ft { padding:12px 20px; border-top:1px solid var(--border); display:flex; justify-content:flex-end; gap:8px; }
.preview-bd { flex:1; overflow:auto; background:#0d1117; }
.code-pre   { margin:0; padding:20px 24px; font-family:'SF Mono','Cascadia Code','Fira Code',monospace; font-size:13px; line-height:1.75; color:#e6edf3; white-space:pre; }

.modal-enter-active { transition:opacity .2s ease; }
.modal-enter-active .modal-box { animation:modal-in .25s ease; }
.modal-leave-active { transition:opacity .15s; }
.modal-enter-from,.modal-leave-to { opacity:0; }
@keyframes modal-in { from{transform:translateY(20px) scale(.97);opacity:0} to{transform:none;opacity:1} }
</style>
