<template>
<div class="dnc-wrap">

  <!-- ══════════ 左侧面板 ══════════ -->
  <div class="left-col">

    <!-- 产品搜索 -->
    <div class="card">
      <div class="card-hd">
        <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
        <span class="hd-zh">产品搜索</span>
        <span class="hd-en">Product Search</span>
      </div>
      <div class="card-bd" style="padding:10px 12px">
        <div class="search-box">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" class="s-ico"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
          <input v-model="keyword" class="s-input" placeholder="搜索产品编号、名称..." />
        </div>
      </div>

      <!-- 产品列表 -->
      <div class="sec-hd">
        <span class="hd-zh">产品列表</span>
        <span class="hd-en">Product List</span>
      </div>
      <div class="mini-scroll" style="max-height:200px">
        <table class="mini-tbl">
          <thead>
            <tr><th>产品编号</th><th>产品名称</th><th>规格型号</th></tr>
          </thead>
          <tbody>
            <tr v-if="!filteredProducts.length">
              <td colspan="3" class="empty-cell">无匹配产品</td>
            </tr>
            <tr v-for="p in filteredProducts" :key="p.code"
                :class="{ 'row-sel': selProduct?.code === p.code }"
                @click="onSelectProduct(p)">
              <td class="td-code">{{ p.code }}</td>
              <td>{{ p.name }}</td>
              <td class="td-spec">{{ p.spec }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- 工艺路线版本 -->
    <div class="card" v-if="selProduct">
      <div class="card-hd">
        <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--teal)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg>
        <span class="hd-zh">工艺路线版本</span>
        <span class="hd-en">Process Route Version</span>
      </div>
      <div class="card-bd" style="padding:10px 12px">
        <div class="ver-scroll">
          <span v-for="r in productRoutes" :key="r.code"
                :class="['ver-chip', { active: selRoute?.code === r.code }]"
                @click="onSelectRoute(r)">
            {{ r.version }}
          </span>
          <span v-if="!productRoutes.length" class="ver-empty">暂无工艺路线</span>
        </div>
      </div>

      <!-- 工艺路线工序 -->
      <template v-if="selRoute">
        <div class="sec-hd">
          <span class="hd-zh">工艺路线</span>
          <span class="hd-en">Process Route</span>
          <span class="route-tag">{{ selRoute.name }}</span>
        </div>
        <div class="mini-scroll" style="max-height:220px">
          <table class="mini-tbl">
            <thead>
              <tr><th>工序编号</th><th>工序名称</th><th style="text-align:right">节拍</th></tr>
            </thead>
            <tbody>
              <tr v-for="op in selRoute.operations" :key="op.code">
                <td class="td-code">{{ op.code }}</td>
                <td>{{ op.name }}</td>
                <td class="td-beat">{{ op.stdTime }}s</td>
              </tr>
            </tbody>
          </table>
        </div>
      </template>
    </div>

  </div><!-- /left-col -->

  <!-- ══════════ 右侧主体 ══════════ -->
  <div class="right-col">
    <div class="card r-card">

      <!-- 表头工具栏 -->
      <div class="card-hd r-toolbar">
        <div class="r-title-wrap">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="2" width="20" height="8" rx="2"/><rect x="2" y="14" width="20" height="8" rx="2"/><line x1="6" y1="6" x2="6.01" y2="6"/><line x1="6" y1="18" x2="6.01" y2="18"/></svg>
          <span class="hd-zh">DNC 程序列表</span>
          <span class="hd-en">DNC Program List</span>
        </div>
        <div class="r-btns">
          <button class="btn btn-ghost btn-sm" :disabled="!selIds.length" @click="batchOp('audit')">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 11 12 14 22 4"/><path d="M21 12v7a2 2 0 01-2 2H5a2 2 0 01-2-2V5a2 2 0 012-2h11"/></svg>
            批量审核
          </button>
          <button class="btn btn-primary btn-sm" :disabled="!selIds.length" @click="batchOp('send')">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="22" y1="2" x2="11" y2="13"/><polygon points="22 2 15 22 11 13 2 9 22 2"/></svg>
            批量发送
          </button>
          <button class="btn btn-danger btn-sm" :disabled="!selIds.length" @click="batchOp('reject')">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><line x1="15" y1="9" x2="9" y2="15"/><line x1="9" y1="9" x2="15" y2="15"/></svg>
            批量驳回
          </button>
          <div class="btn-sep"></div>
          <button class="btn btn-ghost btn-sm" @click="handleUpload">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="17 8 12 3 7 8"/><line x1="12" y1="3" x2="12" y2="15"/></svg>
            上传程序
          </button>
        </div>
      </div>

      <!-- 表格 -->
      <div class="tbl-wrap">
        <table class="sys-tbl">
          <thead>
            <tr>
              <th style="width:36px"><input type="checkbox" class="ck" :checked="isAllChk" @change="toggleAll" /></th>
              <th style="width:44px">序号</th>
              <th style="width:88px">状态</th>
              <th style="min-width:180px">文件名称</th>
              <th style="width:78px">文件大小</th>
              <th style="width:72px">通道号</th>
              <th style="width:58px">版本</th>
              <th style="width:68px">主程序</th>
              <th style="width:76px">上传人</th>
              <th style="width:132px">上传时间</th>
              <th style="width:76px">审核人</th>
              <th style="width:132px">审核时间</th>
              <th style="min-width:100px">备注</th>
              <th style="width:88px">操作</th>
            </tr>
          </thead>
          <tbody>
            <tr v-if="!tableData.length">
              <td colspan="14" class="empty-td">
                <div class="empty-state">
                  <svg width="44" height="44" viewBox="0 0 24 24" fill="none" stroke="var(--border)" stroke-width="1.3" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/><line x1="12" y1="18" x2="12" y2="12"/><line x1="9" y1="15" x2="15" y2="15"/></svg>
                  <span>{{ selProduct ? '暂无 NC 程序文件' : '请先在左侧选择产品' }}</span>
                </div>
              </td>
            </tr>
            <tr v-for="(row, i) in tableData" :key="row.id"
                :class="{ 'row-checked': selIds.includes(row.id) }">
              <td><input type="checkbox" class="ck" :checked="selIds.includes(row.id)" @change="toggleRow(row.id)" /></td>
              <td class="td-idx">{{ i + 1 }}</td>
              <td><span :class="['st-pill', 'st-' + row.status]">{{ ST_LABEL[row.status] }}</span></td>
              <td class="td-fname">
                <div class="fname-cell">
                  <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                  <span>{{ row.fileName }}</span>
                </div>
              </td>
              <td class="td-mono">{{ row.fileSize }}</td>
              <td class="td-center"><span class="ch-tag">CH{{ row.channel }}</span></td>
              <td class="td-center"><span class="ver-pill">v{{ row.version }}</span></td>
              <td class="td-center">
                <span v-if="row.isMain" class="main-yes">主程序</span>
                <span v-else class="main-no">—</span>
              </td>
              <td>{{ row.uploadBy }}</td>
              <td class="td-time">{{ row.uploadAt }}</td>
              <td>{{ row.auditBy || '—' }}</td>
              <td class="td-time">{{ row.auditAt || '—' }}</td>
              <td class="td-remark">{{ row.remark || '—' }}</td>
              <td>
                <div class="op-btns">
                  <span class="op-btn" @click="doDownload(row)" title="下载">
                    <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>
                    下载
                  </span>
                  <span class="op-btn" @click="doPreview(row)" title="浏览">
                    <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg>
                    浏览
                  </span>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- 底部状态栏 -->
      <div class="r-footer">
        <span class="footer-info">共 <b>{{ tableData.length }}</b> 条记录</span>
        <span v-if="selIds.length" class="footer-sel">已选 {{ selIds.length }} 条</span>
        <div class="status-legend">
          <span class="leg-item"><i class="leg-dot dot-pending"></i>待审核</span>
          <span class="leg-item"><i class="leg-dot dot-approved"></i>已审核</span>
          <span class="leg-item"><i class="leg-dot dot-sent"></i>已发送</span>
          <span class="leg-item"><i class="leg-dot dot-rejected"></i>已驳回</span>
        </div>
      </div>

    </div>
  </div>

  <!-- ══════════ 程序浏览弹窗 ══════════ -->
  <Teleport to="body">
    <Transition name="modal">
      <div v-if="previewOpen" class="modal-mask" @click.self="previewOpen = false">
        <div class="preview-box">
          <div class="preview-hd">
            <div class="preview-title">
              <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
              {{ previewRow?.fileName }}
            </div>
            <div class="preview-tags">
              <span class="meta-tag">{{ previewRow?.fileSize }}</span>
              <span class="meta-tag">v{{ previewRow?.version }}</span>
              <span class="meta-tag">CH{{ previewRow?.channel }}</span>
              <span :class="['meta-tag', 'st-' + previewRow?.status]">{{ ST_LABEL[previewRow?.status] }}</span>
            </div>
            <button class="icon-close" @click="previewOpen = false">
              <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </button>
          </div>
          <div class="preview-bd">
            <pre class="code-pre">{{ previewRow?.content }}</pre>
          </div>
          <div class="preview-ft">
            <button class="btn btn-ghost" @click="previewOpen = false">关闭</button>
            <button class="btn btn-primary" @click="doDownload(previewRow)">
              <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15v4a2 2 0 01-2 2H5a2 2 0 01-2-2v-4"/><polyline points="7 10 12 15 17 10"/><line x1="12" y1="15" x2="12" y2="3"/></svg>
              下载程序
            </button>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>

</div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { useConfirm } from '@/composables/useConfirm.js'

const { confirm } = useConfirm()

// ─────────────── Mock 数据 ───────────────
const PRODUCTS = [
  { code:'P001', name:'整机箱体盖板', spec:'HMF-3500' },
  { code:'P002', name:'电主轴法兰',   spec:'MR-3500'  },
  { code:'P003', name:'伺服驱动器',   spec:'GR-1700'  },
  { code:'P004', name:'编码器',       spec:'BH-800'   },
  { code:'P005', name:'滚珠丝杠',     spec:'TL-630'   },
]

const ROUTES = {
  P001:[
    { code:'RT-A', name:'主轴箱体加工工艺-A版', version:'V1.0', operations:[
      { code:'OP10', name:'上料工序', stdTime:75  },
      { code:'OP20', name:'粗铣工序', stdTime:120 },
      { code:'OP30', name:'精铣工序', stdTime:95  },
      { code:'OP40', name:'镗孔',     stdTime:45  },
      { code:'OP50', name:'下料工序', stdTime:50  },
    ]},
    { code:'RT-B', name:'主轴箱体加工工艺-B版', version:'V1.1', operations:[
      { code:'OP10', name:'数控粗加工', stdTime:150 },
      { code:'OP20', name:'数控精加工', stdTime:200 },
      { code:'OP30', name:'终检',       stdTime:30  },
    ]},
    { code:'RT-C', name:'V1.2工艺',  version:'V1.2', operations:[{ code:'OP10', name:'工序一', stdTime:60 }]},
    { code:'RT-D', name:'V2.0工艺',  version:'V2.0', operations:[{ code:'OP10', name:'工序一', stdTime:80 }]},
    { code:'RT-E', name:'V2.1工艺',  version:'V2.1', operations:[{ code:'OP10', name:'工序一', stdTime:70 }]},
    { code:'RT-F', name:'V2.2工艺',  version:'V2.2', operations:[{ code:'OP10', name:'工序一', stdTime:65 }]},
    { code:'RT-G', name:'V3.0工艺',  version:'V3.0', operations:[{ code:'OP10', name:'工序一', stdTime:55 }]},
    { code:'RT-H', name:'V3.1工艺',  version:'V3.1', operations:[{ code:'OP10', name:'工序一', stdTime:50 }]},
  ],
  P002:[
    { code:'RT-P2A', name:'法兰车铣工艺', version:'V1.0', operations:[
      { code:'OP10', name:'车外圆', stdTime:60 },
      { code:'OP20', name:'铣键槽', stdTime:45 },
      { code:'OP30', name:'磨外圆', stdTime:90 },
    ]},
  ],
  P003:[
    { code:'RT-P3A', name:'驱动器装配工艺', version:'V2.1', operations:[
      { code:'OP10', name:'PCB贴装',   stdTime:180 },
      { code:'OP20', name:'波峰焊',    stdTime:120 },
      { code:'OP30', name:'整机测试',  stdTime:240 },
    ]},
  ],
}

const PROGRAMS = {
  P001:[
    { id:1, status:'approved', fileName:'OP10 LOAD V1.0.NC',   fileSize:'1.2 MB', channel:1, version:'1.0', isMain:true,  uploadBy:'王工', uploadAt:'2025-01-18 14:22:13', auditBy:'李主任', auditAt:'2025-01-18 15:30:22', remark:'上料工序主程序',
      content:'%\nO1010 (OP10 LOAD V1.0)\n(MACHINE: CNC-001 CH1)\nG17 G40 G80 G90\nG91 G28 Z0.\nT01 M06 (END MILL D20)\nS800 M03\nG54 G00 X0. Y0.\nZ50.\nG01 Z5. F1000\nG01 Z-2. F100\nX150. F200\nY80.\nX0.\nY0.\nG00 Z100.\nM30\n%' },
    { id:2, status:'pending',  fileName:'OP20 ROUGH V1.0.NC',  fileSize:'2.8 MB', channel:2, version:'1.0', isMain:false, uploadBy:'张工', uploadAt:'2025-01-18 16:05:44', auditBy:null,     auditAt:null,                remark:'粗铣工序',
      content:'%\nO2010 (OP20 ROUGH V1.0)\nG17 G40 G80 G90\nT02 M06 (FACE MILL D80)\nS600 M03\nG54 G00 X-10. Y-10.\nZ10.\nG01 Z-1. F80\nX310.\nY110.\nX-10.\nY-10.\nG00 Z100.\nM30\n%' },
    { id:3, status:'rejected', fileName:'OP30 FINISH V0.9.NC', fileSize:'3.4 MB', channel:2, version:'0.9', isMain:false, uploadBy:'赵工', uploadAt:'2025-01-17 09:11:00', auditBy:'李主任', auditAt:'2025-01-17 11:30:00', remark:'版本有误，需修改后重传',
      content:'%\nO3009 (OP30 FINISH V0.9 - REJECTED)\n(待修改)\nG17 G40 G80\nM30\n%' },
    { id:4, status:'sent',     fileName:'OP40 BORE V1.0.NC',   fileSize:'1.6 MB', channel:3, version:'1.0', isMain:false, uploadBy:'王工', uploadAt:'2025-01-16 08:30:00', auditBy:'李主任', auditAt:'2025-01-16 10:00:00', remark:'镗孔程序已发送设备',
      content:'%\nO4010 (OP40 BORE V1.0)\nG17 G40 G80 G90\nT03 M06 (BORING BAR)\nS400 M03\nG54 G00 X50. Y40.\nZ10.\nG86 Z-30. R5. F30\nG80\nG00 Z100.\nM30\n%' },
  ],
  P002:[
    { id:5, status:'approved', fileName:'FLANGE_TURN_V1.NC', fileSize:'0.8 MB', channel:1, version:'1.0', isMain:true, uploadBy:'孙工', uploadAt:'2025-01-15 10:00:00', auditBy:'王主任', auditAt:'2025-01-15 14:00:00', remark:'法兰车削主程序',
      content:'%\nO5010 (FLANGE TURNING)\nG17 G40 G80\nT01 M06\nS1200 M03\nG54 G00 X0. Z5.\nG01 Z-50. F0.2\nX80.\nG00 Z100.\nM30\n%' },
  ],
}

const ST_LABEL = { pending:'待审核', approved:'已审核', rejected:'已驳回', sent:'已发送' }

// ─────────────── 状态 ───────────────
const keyword    = ref('')
const selProduct = ref(null)
const selRoute   = ref(null)
const selIds     = ref([])
const previewOpen = ref(false)
const previewRow  = ref(null)

const filteredProducts = computed(() => {
  const kw = keyword.value.trim().toLowerCase()
  return kw ? PRODUCTS.filter(p => p.code.toLowerCase().includes(kw) || p.name.includes(kw) || p.spec.toLowerCase().includes(kw)) : PRODUCTS
})
const productRoutes = computed(() => selProduct.value ? (ROUTES[selProduct.value.code] || []) : [])
const tableData = computed(() => selProduct.value ? (PROGRAMS[selProduct.value.code] || []) : [])
const isAllChk = computed(() => tableData.value.length > 0 && tableData.value.every(r => selIds.value.includes(r.id)))

function onSelectProduct(p) { selProduct.value = p; selRoute.value = null; selIds.value = [] }
function onSelectRoute(r)   { selRoute.value = selRoute.value?.code === r.code ? null : r }
function toggleAll()         { isAllChk.value ? selIds.value = [] : selIds.value = tableData.value.map(r => r.id) }
function toggleRow(id)       { const i = selIds.value.indexOf(id); i > -1 ? selIds.value.splice(i,1) : selIds.value.push(id) }

async function batchOp(type) {
  const n = selIds.value.length
  const lb = { audit:'审核', send:'发送', reject:'驳回' }[type]
  try {
    await confirm({ title:'批量操作', message:`确定对选中的 ${n} 个程序执行「${lb}」操作？`, type:'warning', confirmText:'确定' })
    ElMessage.success(`已${lb} ${n} 个程序（演示）`)
    selIds.value = []
  } catch { /* 取消 */ }
}

function handleUpload() { ElMessage.info('上传程序：连接后端后可选择 .nc/.prg 文件上传') }

function doDownload(row) {
  if (!row) return
  const a = document.createElement('a')
  a.href = URL.createObjectURL(new Blob([row.content], { type:'text/plain' }))
  a.download = row.fileName; a.click()
  ElMessage.success(`已下载：${row.fileName}`)
}
function doPreview(row) { previewRow.value = row; previewOpen.value = true }
</script>

<style scoped>
/* ── 总布局 ── */
.dnc-wrap { display:flex; gap:14px; align-items:flex-start; }

/* ── 左侧 ── */
.left-col { width:300px; flex-shrink:0; display:flex; flex-direction:column; gap:10px; }

/* ── 卡片通用 ── */
.card { background:var(--card-bg); border-radius:var(--rlg); box-shadow:var(--shadow); overflow:hidden; }
.card-hd { display:flex; align-items:center; gap:6px; padding:10px 14px; border-bottom:1px solid var(--border); background:var(--bg); }
.hd-zh { font-size:13px; font-weight:700; color:var(--text-primary); }
.hd-en { font-size:10.5px; color:var(--text-muted); font-weight:500; }
.sec-hd { display:flex; align-items:center; gap:6px; padding:8px 14px; border-top:1px solid var(--border); border-bottom:1px solid var(--border); background:var(--bg); }

/* 搜索框 */
.search-box { position:relative; }
.s-ico { position:absolute; left:9px; top:50%; transform:translateY(-50%); color:var(--text-muted); pointer-events:none; }
.s-input { width:100%; height:32px; padding:0 10px 0 30px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:12.5px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; box-sizing:border-box; transition:border .15s; }
.s-input:focus { border-color:var(--primary); }

/* 迷你滚动表格 */
.mini-scroll { overflow-y:auto; overflow-x:auto; scrollbar-width:thin; }
.mini-tbl { width:100%; border-collapse:collapse; font-size:12px; }
.mini-tbl th { padding:6px 10px; font-size:10px; font-weight:700; color:var(--text-muted); background:var(--bg); border-bottom:1px solid var(--border); text-transform:uppercase; letter-spacing:.04em; white-space:nowrap; position:sticky; top:0; }
.mini-tbl td { padding:7px 10px; border-bottom:1px solid var(--border); color:var(--text-secondary); overflow:hidden; text-overflow:ellipsis; white-space:nowrap; max-width:100px; }
.mini-tbl tr:last-child td { border-bottom:none; }
.mini-tbl tr:hover td { background:rgba(59,91,252,.03); cursor:pointer; }
.mini-tbl tr.row-sel td { background:var(--primary-light); color:var(--primary); font-weight:600; }
.td-code { color:var(--primary); font-family:'SF Mono','Cascadia Code',monospace; font-size:11px; font-weight:600; }
.td-spec { color:var(--text-muted); font-size:11px; }
.td-beat { text-align:right; font-family:'SF Mono','Cascadia Code',monospace; color:var(--primary); font-weight:600; font-size:11.5px; padding-right:12px !important; }
.empty-cell { text-align:center; padding:20px !important; color:var(--text-muted); }

/* 版本选择 */
.ver-scroll { display:flex; gap:6px; overflow-x:auto; scrollbar-width:none; padding-bottom:2px; flex-wrap:nowrap; }
.ver-scroll::-webkit-scrollbar { display:none; }
.ver-chip { flex-shrink:0; padding:4px 12px; border-radius:14px; font-size:12px; font-weight:600; border:1.5px solid var(--border); background:var(--bg); color:var(--text-secondary); cursor:pointer; transition:all .15s; white-space:nowrap; }
.ver-chip:hover { border-color:var(--primary); color:var(--primary); background:var(--primary-light); }
.ver-chip.active { background:var(--primary); color:#fff; border-color:var(--primary); }
.ver-empty { font-size:12px; color:var(--text-muted); padding:4px 0; }
.route-tag { margin-left:auto; background:var(--teal-light); color:var(--teal); padding:2px 8px; border-radius:4px; font-size:10.5px; font-weight:700; white-space:nowrap; }

/* ── 右侧 ── */
.right-col { flex:1; min-width:0; }
.r-card { display:flex; flex-direction:column; }
.r-toolbar { display:flex; align-items:center; justify-content:space-between; flex-wrap:wrap; gap:10px; padding:12px 16px; }
.r-title-wrap { display:flex; align-items:center; gap:7px; }
.r-btns { display:flex; align-items:center; gap:7px; flex-wrap:wrap; }
.btn-sep { width:1px; height:20px; background:var(--border); margin:0 2px; }

/* 按钮 */
.btn { display:inline-flex; align-items:center; gap:5px; padding:7px 13px; border-radius:var(--rsm); font-size:12.5px; font-weight:600; cursor:pointer; border:1.5px solid transparent; transition:all .15s; font-family:inherit; }
.btn-primary { background:var(--primary); color:#fff; border-color:var(--primary); }
.btn-primary:hover:not(:disabled) { opacity:.88; box-shadow:0 2px 8px rgba(59,91,252,.3); }
.btn-ghost  { background:var(--card-bg); color:var(--text-secondary); border-color:var(--border); }
.btn-ghost:hover:not(:disabled) { color:var(--primary); border-color:var(--primary); background:var(--primary-light); }
.btn-danger { background:#FEE2E2; color:var(--danger); border-color:#FECACA; }
.btn-danger:hover:not(:disabled) { background:var(--danger); color:#fff; border-color:var(--danger); }
.btn:disabled { opacity:.38; cursor:not-allowed; }
.btn-sm { padding:5px 10px; font-size:12px; }

/* 主表格 */
.tbl-wrap { flex:1; overflow:auto; }
.sys-tbl { width:100%; border-collapse:collapse; font-size:12.5px; }
.sys-tbl th { text-align:left; padding:8px 12px; font-size:10px; font-weight:700; color:var(--text-muted); background:var(--bg); border-bottom:1px solid var(--border); text-transform:uppercase; letter-spacing:.05em; white-space:nowrap; position:sticky; top:0; z-index:1; }
.sys-tbl td { padding:9px 12px; border-bottom:1px solid var(--border); color:var(--text-secondary); white-space:nowrap; overflow:hidden; text-overflow:ellipsis; }
.sys-tbl tr:last-child td { border-bottom:none; }
.sys-tbl tr:hover td { background:rgba(59,91,252,.018); }
.sys-tbl tr.row-checked td { background:var(--primary-light); }
.ck { width:14px; height:14px; accent-color:var(--primary); cursor:pointer; }
.td-idx { color:var(--text-muted); text-align:center; font-size:12px; }
.td-center { text-align:center; }
.td-mono { font-family:'SF Mono','Cascadia Code',monospace; font-size:11.5px; }
.td-time { font-size:11.5px; color:var(--text-muted); }
.td-remark { max-width:120px; color:var(--text-muted); font-size:11.5px; }
.td-fname { max-width:220px; }
.fname-cell { display:flex; align-items:center; gap:5px; }
.fname-cell span { overflow:hidden; text-overflow:ellipsis; font-weight:500; color:var(--text-primary); }

/* 状态胶囊 */
.st-pill { display:inline-flex; align-items:center; padding:2px 9px; border-radius:12px; font-size:11px; font-weight:600; }
.st-pending  { background:var(--warning-light); color:var(--warning); }
.st-approved { background:var(--success-light);  color:var(--success); }
.st-rejected { background:#FEE2E2;               color:var(--danger);  }
.st-sent     { background:var(--primary-light);  color:var(--primary); }

/* 其他徽章 */
.ch-tag   { background:var(--bg); border:1px solid var(--border); padding:1px 7px; border-radius:4px; font-size:11px; color:var(--text-secondary); font-family:'SF Mono','Cascadia Code',monospace; }
.ver-pill { background:var(--bg); border:1px solid var(--border); padding:1px 7px; border-radius:4px; font-size:11px; color:var(--text-secondary); }
.main-yes { background:var(--primary-light); color:var(--primary); padding:2px 8px; border-radius:10px; font-size:11px; font-weight:700; }
.main-no  { color:var(--text-muted); font-size:12px; }

/* 操作按钮 */
.op-btns { display:flex; gap:6px; }
.op-btn { display:inline-flex; align-items:center; gap:3px; font-size:11.5px; font-weight:500; color:var(--primary); cursor:pointer; padding:2px 6px; border-radius:4px; transition:background .15s; white-space:nowrap; }
.op-btn:hover { background:var(--primary-light); }

/* 底部状态栏 */
.r-footer { display:flex; align-items:center; gap:12px; padding:9px 16px; border-top:1px solid var(--border); background:var(--bg); }
.footer-info { font-size:12px; color:var(--text-muted); }
.footer-info b { color:var(--text-primary); font-weight:700; }
.footer-sel { background:var(--primary-light); color:var(--primary); padding:2px 9px; border-radius:12px; font-size:11px; font-weight:700; }
.status-legend { margin-left:auto; display:flex; gap:12px; }
.leg-item { display:flex; align-items:center; gap:5px; font-size:11px; color:var(--text-muted); }
.leg-dot { width:7px; height:7px; border-radius:50%; display:inline-block; }
.dot-pending  { background:var(--warning); }
.dot-approved { background:var(--success); }
.dot-sent     { background:var(--primary); }
.dot-rejected { background:var(--danger);  }

/* 空状态 */
.empty-td { text-align:center; padding:60px !important; }
.empty-state { display:flex; flex-direction:column; align-items:center; gap:10px; color:var(--text-muted); font-size:13px; }

/* ── 浏览弹窗 ── */
.modal-mask { position:fixed; inset:0; background:rgba(0,0,0,.38); z-index:2000; display:flex; align-items:center; justify-content:center; backdrop-filter:blur(2px); }
.preview-box { background:var(--card-bg); border-radius:var(--rlg); width:90%; max-width:780px; height:82vh; display:flex; flex-direction:column; box-shadow:0 24px 64px rgba(0,0,0,.22); overflow:hidden; }
.preview-hd { padding:14px 18px; border-bottom:1px solid var(--border); display:flex; align-items:center; gap:10px; flex-shrink:0; }
.preview-title { display:flex; align-items:center; gap:7px; font-size:14px; font-weight:700; color:var(--text-primary); flex:1; min-width:0; overflow:hidden; text-overflow:ellipsis; white-space:nowrap; }
.preview-tags { display:flex; gap:5px; flex-shrink:0; }
.meta-tag { background:var(--bg); border:1px solid var(--border); padding:2px 7px; border-radius:4px; font-size:11px; color:var(--text-secondary); }
.icon-close { width:30px; height:30px; border:none; background:transparent; border-radius:7px; color:var(--text-muted); cursor:pointer; display:flex; align-items:center; justify-content:center; transition:all .15s; flex-shrink:0; }
.icon-close:hover { background:#FEE2E2; color:var(--danger); }
.preview-bd { flex:1; overflow:auto; background:#0d1117; }
.code-pre { margin:0; padding:20px 24px; font-family:'SF Mono','Cascadia Code','Fira Code',monospace; font-size:13px; line-height:1.75; color:#e6edf3; white-space:pre; }
.preview-ft { padding:11px 18px; border-top:1px solid var(--border); display:flex; justify-content:flex-end; gap:8px; flex-shrink:0; }

/* 弹窗动画 */
.modal-enter-active { transition:opacity .2s ease; }
.modal-enter-active .preview-box { animation:mo-in .22s ease; }
.modal-leave-active { transition:opacity .15s; }
.modal-enter-from,.modal-leave-to { opacity:0; }
@keyframes mo-in { from{transform:translateY(14px) scale(.97);opacity:0} to{transform:none;opacity:1} }
</style>
