<template>
<div class="dnc-wrap">

  <!-- ══════════ 左侧面板 ══════════ -->
  <div class="left-col">

    <!-- 产品搜索 -->
    <div class="card">
      <div class="card-hd">
        <span class="card-t">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px;vertical-align:-2px"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
          产品搜索
        </span>
      </div>
      <div class="card-bd">
        <div class="search-box">
          <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" class="s-ico"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
          <input v-model="keyword" class="s-input" placeholder="搜索产品编号、名称..." />
        </div>
      </div>
      <div class="sec-hd">
        <span class="card-t" style="font-size:13px">产品列表</span>
      </div>
      <div class="mini-scroll" style="max-height:190px">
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

    <!-- 工艺路线 -->
    <div class="card" v-if="selProduct">
      <div class="card-hd">
        <span class="card-t">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px;vertical-align:-2px"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg>
          工艺路线版本
        </span>
      </div>
      <div class="card-bd">
        <div class="ver-scroll">
          <span v-for="r in productRoutes" :key="r.code"
                :class="['ver-chip', { active: selRoute?.code === r.code }]"
                @click="onSelectRoute(r)">
            {{ r.version }}
          </span>
          <span v-if="!productRoutes.length" class="ver-empty">暂无工艺路线</span>
        </div>
      </div>
      <template v-if="selRoute">
        <div class="sec-hd">
          <span class="card-t" style="font-size:13px">工艺路线</span>
          <span class="route-tag">{{ selRoute.name }}</span>
        </div>
        <div class="mini-scroll" style="max-height:200px">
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

    <!-- ── 上方：下发配置 ── -->
    <div class="card r-card" style="margin-bottom:12px">
      <div class="card-hd">
        <span class="card-t">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px;vertical-align:-2px"><line x1="22" y1="2" x2="11" y2="13"/><polygon points="22 2 15 22 11 13 2 9 22 2"/></svg>
          程序下发配置
        </span>
        <div class="hd-actions">
          <span class="pill-c">已选 {{ selIds.length }} 个程序</span>
          <button class="btn btn-ghost btn-sm" @click="handleRefresh">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="1 4 1 10 7 10"/><path d="M3.51 15a9 9 0 102.13-9.36L1 10"/></svg>
            刷新
          </button>
          <button class="btn btn-ghost btn-sm" :disabled="!canSend" @click="handleSchedule">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="4" width="18" height="18" rx="2"/><line x1="16" y1="2" x2="16" y2="6"/><line x1="8" y1="2" x2="8" y2="6"/><line x1="3" y1="10" x2="21" y2="10"/><polyline points="8 14 10 16 16 12"/></svg>
            定时下发
          </button>
          <button class="btn btn-primary btn-sm" :disabled="!canSend" @click="handleSend">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="22" y1="2" x2="11" y2="13"/><polygon points="22 2 15 22 11 13 2 9 22 2"/></svg>
            立即下发
          </button>
        </div>
      </div>

      <!-- 两列：程序列表 + 设备配置 -->
      <div class="cfg-body">

        <!-- 左：选择程序 -->
        <div class="cfg-prog">
          <div class="sec-hd" style="border-top:none">
            <span class="card-t" style="font-size:13px">选择下发程序</span>
            <span class="muted" style="font-size:11.5px">仅显示已审核程序</span>
          </div>
          <div class="tw">
            <table>
              <thead>
                <tr>
                  <th style="width:38px"><input type="checkbox" class="ck" :checked="isAllChk" @change="toggleAll" /></th>
                  <th style="width:46px">序号</th>
                  <th style="min-width:160px">文件名称</th>
                  <th style="width:74px">文件大小</th>
                  <th style="width:64px">通道号</th>
                  <th style="width:58px">版本</th>
                  <th style="width:68px">主程序</th>
                  <th style="width:72px">上传人</th>
                </tr>
              </thead>
              <tbody>
                <tr v-if="!approvedPrograms.length">
                  <td colspan="8" class="empty-td">
                    <div class="empty-state">
                      <svg width="36" height="36" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                      <span>{{ selProduct ? '无可下发程序（需已审核状态）' : '请先在左侧选择产品' }}</span>
                    </div>
                  </td>
                </tr>
                <tr v-for="(row, i) in approvedPrograms" :key="row.id"
                    :class="{ 'row-checked': selIds.includes(row.id) }"
                    @click="toggleRow(row.id)">
                  <td><input type="checkbox" class="ck" :checked="selIds.includes(row.id)" @change.stop="toggleRow(row.id)" /></td>
                  <td class="td-idx">{{ i + 1 }}</td>
                  <td>
                    <div class="file-cell">
                      <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                      <span class="fname">{{ row.fileName }}</span>
                    </div>
                  </td>
                  <td class="td-mono">{{ row.fileSize }}</td>
                  <td class="td-center"><span class="tag-pill">CH{{ row.channel }}</span></td>
                  <td class="td-center"><span class="tag-pill">v{{ row.version }}</span></td>
                  <td class="td-center">
                    <span v-if="row.isMain" class="spill" style="background:var(--primary-light);color:var(--primary)">主程序</span>
                    <span v-else class="muted">—</span>
                  </td>
                  <td>{{ row.uploadBy }}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- 右：设备与参数 -->
        <div class="cfg-panel">
          <div class="sec-hd" style="border-top:none;border-left:1px solid var(--border)">
            <span class="card-t" style="font-size:13px">目标设备配置</span>
          </div>
          <div class="panel-scroll">

            <!-- 设备列表 -->
            <div class="form-item">
              <label class="fi-label">目标设备</label>
              <div class="eq-list">
                <div v-for="eq in EQUIPMENTS" :key="eq.id"
                     :class="['eq-card', { 'eq-sel': selEq?.id === eq.id, 'eq-offline': eq.status === 'offline' }]"
                     @click="eq.status !== 'offline' && (selEq = eq)">
                  <div class="eq-top">
                    <span class="eq-name">{{ eq.name }}</span>
                    <span :class="['eq-dot', eq.status === 'online' ? 'dot-online' : 'dot-offline']"></span>
                  </div>
                  <div class="eq-model">{{ eq.model }}</div>
                  <div class="eq-ch">
                    <span v-for="ch in eq.channels" :key="ch"
                          :class="['tag-pill', selEq?.id === eq.id && selChannel === ch ? 'ch-active' : '']"
                          @click.stop="selEq?.id === eq.id && (selChannel = ch)">
                      CH{{ ch }}
                    </span>
                  </div>
                </div>
              </div>
            </div>

            <!-- 发送通道 -->
            <div class="form-item">
              <label class="fi-label">发送通道</label>
              <div class="ch-row">
                <span v-for="n in (selEq?.channels || [])" :key="n"
                      :class="['ver-chip', { active: selChannel === n }]"
                      @click="selChannel = n">CH{{ n }}</span>
                <span v-if="!selEq" class="muted" style="font-size:13px">请先选择目标设备</span>
              </div>
            </div>

            <!-- 传输方式 -->
            <div class="form-item">
              <label class="fi-label">传输方式</label>
              <div class="radio-row">
                <label class="radio-opt" v-for="m in TRANSFER_MODES" :key="m.value">
                  <input type="radio" v-model="transferMode" :value="m.value" class="ck" />
                  <span style="font-size:13px;color:var(--text-secondary)">{{ m.label }}</span>
                </label>
              </div>
            </div>

            <!-- 同名处理 -->
            <div class="form-item">
              <label class="fi-label">同名程序处理</label>
              <div class="radio-row">
                <label class="radio-opt" v-for="o in OVERWRITE_OPTS" :key="o.value">
                  <input type="radio" v-model="overwrite" :value="o.value" class="ck" />
                  <span style="font-size:13px;color:var(--text-secondary)">{{ o.label }}</span>
                </label>
              </div>
            </div>

            <!-- 任务备注 -->
            <div class="form-item">
              <label class="fi-label">任务备注</label>
              <textarea v-model="sendRemark" class="fi-textarea" rows="2" placeholder="可填写本次下发的说明..." maxlength="200"></textarea>
            </div>

            <!-- 下发汇总 -->
            <div class="send-summary" v-if="selIds.length && selEq">
              <div class="sum-row"><span class="sum-lbl">程序数量</span><span class="sum-val" style="color:var(--primary);font-size:15px;font-weight:700">{{ selIds.length }} 个</span></div>
              <div class="sum-row"><span class="sum-lbl">目标设备</span><span class="sum-val">{{ selEq.name }}（{{ selEq.model }}）</span></div>
              <div class="sum-row"><span class="sum-lbl">发送通道</span><span class="sum-val">CH{{ selChannel || '未选' }}</span></div>
              <div class="sum-row"><span class="sum-lbl">传输方式</span><span class="sum-val">{{ TRANSFER_MODES.find(m=>m.value===transferMode)?.label }}</span></div>
            </div>

          </div>
        </div>

      </div><!-- /cfg-body -->
    </div>

    <!-- ── 下方：下发记录 ── -->
    <div class="card r-card">
      <div class="card-hd">
        <span class="card-t">
          <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" style="margin-right:5px;vertical-align:-2px"><polyline points="22 12 18 12 15 21 9 3 6 12 2 12"/></svg>
          下发任务记录
        </span>
        <div class="hd-actions">
          <div class="log-filter">
            <span v-for="f in LOG_FILTERS" :key="f.value"
                  :class="['ver-chip', 'ver-chip-sm', { active: logFilter === f.value }]"
                  @click="logFilter = f.value">{{ f.label }}</span>
          </div>
          <button class="btn btn-ghost btn-sm" @click="clearLogs">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14H6L5 6"/><path d="M10 11v6"/><path d="M14 11v6"/><path d="M9 6V4h6v2"/></svg>
            清空记录
          </button>
        </div>
      </div>

      <div class="tw">
        <table>
          <thead>
            <tr>
              <th style="width:50px">序号</th>
              <th style="width:100px">任务状态</th>
              <th style="min-width:160px">程序文件</th>
              <th style="width:110px">目标设备</th>
              <th style="width:66px">通道</th>
              <th style="width:72px">文件大小</th>
              <th style="width:78px">操作人</th>
              <th style="width:134px">下发时间</th>
              <th style="width:134px">完成时间</th>
              <th style="min-width:90px">备注</th>
              <th style="width:80px">操作</th>
            </tr>
          </thead>
          <tbody>
            <tr v-if="!filteredLogs.length">
              <td colspan="11" class="empty-td">
                <div class="empty-state">
                  <svg width="40" height="40" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="22 12 18 12 15 21 9 3 6 12 2 12"/></svg>
                  <span>暂无下发记录</span>
                </div>
              </td>
            </tr>
            <tr v-for="(log, i) in filteredLogs" :key="log.id">
              <td class="td-idx">{{ i + 1 }}</td>
              <td>
                <div class="status-col">
                  <span :class="['spill', 'st-log-' + log.status]">{{ LOG_STATUS_LABEL[log.status] }}</span>
                  <div v-if="log.status === 'sending'" class="prog-wrap">
                    <div class="prog-bar" :style="{ width: log.progress + '%' }"></div>
                  </div>
                </div>
              </td>
              <td>
                <div class="file-cell">
                  <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                  <span class="fname">{{ log.fileName }}</span>
                </div>
              </td>
              <td>
                <div class="file-cell">
                  <span :class="['eq-dot', 'dot-online']" style="flex-shrink:0"></span>
                  {{ log.eqName }}
                </div>
              </td>
              <td class="td-center"><span class="tag-pill">CH{{ log.channel }}</span></td>
              <td class="td-mono">{{ log.fileSize }}</td>
              <td>{{ log.operator }}</td>
              <td class="td-time">{{ log.sendAt }}</td>
              <td class="td-time">{{ log.doneAt || (log.status === 'sending' ? '传输中...' : '—') }}</td>
              <td class="td-remark">{{ log.remark || '—' }}</td>
              <td class="td-actions">
                <span v-if="log.status === 'failed'" class="act-link act-warn" @click="retryLog(log)">重试</span>
                <span v-if="log.status !== 'sending'" class="act-link act-danger" @click="deleteLog(log.id)">删除</span>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div class="pager-bar">
        <div class="pager-info">共 <b>{{ sendLogs.length }}</b> 条记录</div>
        <div class="status-legend">
          <span class="leg-item" style="color:var(--success)"><i class="leg-dot" style="background:var(--success)"></i>成功 {{ countByStatus('success') }}</span>
          <span class="leg-item" style="color:var(--primary)"><i class="leg-dot" style="background:var(--primary)"></i>传输中 {{ countByStatus('sending') }}</span>
          <span class="leg-item" style="color:var(--danger)"><i class="leg-dot" style="background:var(--danger)"></i>失败 {{ countByStatus('failed') }}</span>
        </div>
      </div>
    </div>

  </div><!-- /right-col -->

  <!-- ══════════ 定时下发弹窗 ══════════ -->
  <Teleport to="body">
    <Transition name="modal">
      <div v-if="scheduleOpen" class="modal-mask" @click.self="scheduleOpen = false">
        <div class="modal-box">
          <div class="modal-hd">
            <span class="modal-title">定时下发任务</span>
            <span class="modal-close" @click="scheduleOpen = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </span>
          </div>
          <div class="modal-bd">
            <div class="form-group">
              <label class="fg-label req">执行时间</label>
              <input type="datetime-local" v-model="scheduleTime" class="fg-input" />
            </div>
            <div class="form-group" style="margin-top:14px">
              <label class="fg-label">下发程序（{{ selIds.length }} 个）</label>
              <div class="schedule-files">
                <div v-for="id in selIds" :key="id" class="schedule-file-item">
                  <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/></svg>
                  {{ approvedPrograms.find(p=>p.id===id)?.fileName }}
                </div>
              </div>
            </div>
            <div class="form-group" style="margin-top:14px">
              <label class="fg-label">目标设备 / 通道</label>
              <span style="font-size:13px;color:var(--text-primary);font-weight:600">{{ selEq?.name }} — CH{{ selChannel }}</span>
            </div>
          </div>
          <div class="modal-ft">
            <button class="btn btn-ghost" @click="scheduleOpen = false">取消</button>
            <button class="btn btn-primary" @click="confirmSchedule">
              <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 11 12 14 22 4"/><path d="M21 12v7a2 2 0 01-2 2H5a2 2 0 01-2-2V5a2 2 0 012-2h11"/></svg>
              确认定时下发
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
    ]},
    { code:'RT-B', name:'主轴箱体加工工艺-B版', version:'V1.1', operations:[
      { code:'OP10', name:'数控粗加工', stdTime:150 },
      { code:'OP20', name:'数控精加工', stdTime:200 },
    ]},
  ],
  P002:[
    { code:'RT-P2A', name:'法兰车铣工艺', version:'V1.0', operations:[
      { code:'OP10', name:'车外圆', stdTime:60 },
      { code:'OP20', name:'铣键槽', stdTime:45 },
    ]},
  ],
}
const PROGRAMS = {
  P001:[
    { id:1, status:'approved', fileName:'OP10_LOAD_V1.0.NC',   fileSize:'1.2 MB', channel:1, version:'1.0', isMain:true,  uploadBy:'王工' },
    { id:2, status:'pending',  fileName:'OP20_ROUGH_V1.0.NC',  fileSize:'2.8 MB', channel:2, version:'1.0', isMain:false, uploadBy:'张工' },
    { id:3, status:'approved', fileName:'OP40_BORE_V1.0.NC',   fileSize:'1.6 MB', channel:3, version:'1.0', isMain:false, uploadBy:'王工' },
  ],
  P002:[
    { id:4, status:'approved', fileName:'FLANGE_TURN_V1.NC',   fileSize:'0.8 MB', channel:1, version:'1.0', isMain:true,  uploadBy:'孙工' },
    { id:5, status:'approved', fileName:'FLANGE_MILL_V1.NC',   fileSize:'1.1 MB', channel:2, version:'1.0', isMain:false, uploadBy:'孙工' },
  ],
}
const EQUIPMENTS = [
  { id:'EQ001', name:'CNC-001', model:'FANUC 0i-MF',   status:'online',  channels:[1,2,3] },
  { id:'EQ002', name:'CNC-002', model:'FANUC 31i',      status:'online',  channels:[1,2]   },
  { id:'EQ003', name:'CNC-003', model:'SIEMENS 840D',   status:'offline', channels:[1,2,3,4] },
  { id:'EQ004', name:'CNC-004', model:'MAZAK i-200',    status:'online',  channels:[1]     },
]
const TRANSFER_MODES = [
  { value:'rs232', label:'RS-232 串口' },
  { value:'ftp',   label:'FTP 网络'   },
  { value:'direct',label:'直连 DNC'   },
]
const OVERWRITE_OPTS = [
  { value:'overwrite', label:'直接覆盖'   },
  { value:'backup',    label:'备份后覆盖' },
  { value:'skip',      label:'跳过同名'   },
]
const LOG_FILTERS = [
  { value:'all',       label:'全部'   },
  { value:'sending',   label:'传输中' },
  { value:'success',   label:'已完成' },
  { value:'failed',    label:'失败'   },
  { value:'scheduled', label:'待执行' },
]
const LOG_STATUS_LABEL = { sending:'传输中', success:'已完成', failed:'失败', scheduled:'待执行' }

const MOCK_LOGS = [
  { id:101, status:'success',   fileName:'OP10_LOAD_V1.0.NC',   eqName:'CNC-001', channel:1, fileSize:'1.2 MB', operator:'admin', sendAt:'2025-01-18 08:10:22', doneAt:'2025-01-18 08:10:45', remark:'班前准备', progress:100 },
  { id:102, status:'success',   fileName:'FLANGE_TURN_V1.NC',   eqName:'CNC-002', channel:1, fileSize:'0.8 MB', operator:'admin', sendAt:'2025-01-18 09:30:00', doneAt:'2025-01-18 09:30:18', remark:'',         progress:100 },
  { id:103, status:'failed',    fileName:'OP40_BORE_V1.0.NC',   eqName:'CNC-004', channel:1, fileSize:'1.6 MB', operator:'王工',  sendAt:'2025-01-18 10:05:11', doneAt:null,                  remark:'设备超时',  progress:0   },
  { id:104, status:'sending',   fileName:'PCB_SMT_V2.1.NC',     eqName:'CNC-001', channel:1, fileSize:'0.5 MB', operator:'李工',  sendAt:'2025-01-18 14:22:00', doneAt:null,                  remark:'',         progress:62  },
  { id:105, status:'scheduled', fileName:'OP10_LOAD_V1.0.NC',   eqName:'CNC-002', channel:2, fileSize:'1.2 MB', operator:'admin', sendAt:'2025-01-19 08:00:00', doneAt:null,                  remark:'定时任务',  progress:0   },
]

const keyword      = ref('')
const selProduct   = ref(null)
const selRoute     = ref(null)
const selIds       = ref([])
const selEq        = ref(null)
const selChannel   = ref(null)
const transferMode = ref('ftp')
const overwrite    = ref('backup')
const sendRemark   = ref('')
const scheduleOpen = ref(false)
const scheduleTime = ref('')
const logFilter    = ref('all')
const sendLogs     = ref([...MOCK_LOGS])
let   nextLogId    = 200

const filteredProducts  = computed(() => {
  const kw = keyword.value.trim().toLowerCase()
  return kw ? PRODUCTS.filter(p => p.code.toLowerCase().includes(kw) || p.name.includes(kw)) : PRODUCTS
})
const productRoutes    = computed(() => selProduct.value ? (ROUTES[selProduct.value.code] || []) : [])
const approvedPrograms = computed(() => {
  const all = selProduct.value ? (PROGRAMS[selProduct.value.code] || []) : []
  return all.filter(p => p.status === 'approved')
})
const isAllChk     = computed(() => approvedPrograms.value.length > 0 && approvedPrograms.value.every(r => selIds.value.includes(r.id)))
const canSend      = computed(() => selIds.value.length > 0 && selEq.value && selChannel.value)
const filteredLogs = computed(() => logFilter.value === 'all' ? sendLogs.value : sendLogs.value.filter(l => l.status === logFilter.value))

function onSelectProduct(p) { selProduct.value = p; selRoute.value = null; selIds.value = [] }
function onSelectRoute(r)   { selRoute.value = selRoute.value?.code === r.code ? null : r }
function toggleAll()  { isAllChk.value ? selIds.value = [] : selIds.value = approvedPrograms.value.map(r => r.id) }
function toggleRow(id){ const i = selIds.value.indexOf(id); i > -1 ? selIds.value.splice(i,1) : selIds.value.push(id) }
function handleRefresh() { ElMessage.success('程序列表已刷新（演示）') }

async function handleSend() {
  const programs = approvedPrograms.value.filter(p => selIds.value.includes(p.id))
  try {
    await confirm({
      title: '确认下发',
      message: `确定将 ${programs.length} 个程序下发至「${selEq.value.name}」CH${selChannel.value}？`,
      type: 'warning', confirmText: '立即下发',
    })
    programs.forEach(prog => {
      const now = new Date().toLocaleString('zh-CN', { hour12:false }).replace(/\//g, '-')
      const log = { id:nextLogId++, status:'sending', fileName:prog.fileName, eqName:selEq.value.name, channel:selChannel.value, fileSize:prog.fileSize, operator:'admin', sendAt:now, doneAt:null, remark:sendRemark.value, progress:0 }
      sendLogs.value.unshift(log)
      simulateTransfer(log)
    })
    selIds.value = []; sendRemark.value = ''
    ElMessage.success(`已加入下发队列，共 ${programs.length} 个程序`)
  } catch { /* 取消 */ }
}

function simulateTransfer(log) {
  let p = 0
  const timer = setInterval(() => {
    p += Math.floor(Math.random() * 20) + 8
    if (p >= 100) {
      clearInterval(timer)
      const idx = sendLogs.value.findIndex(l => l.id === log.id)
      if (idx > -1) {
        const ok  = Math.random() > 0.15
        const now = new Date().toLocaleString('zh-CN', { hour12:false }).replace(/\//g, '-')
        sendLogs.value[idx] = { ...sendLogs.value[idx], status: ok ? 'success' : 'failed', progress:100, doneAt: ok ? now : null }
        ElMessage[ok ? 'success' : 'error'](`${log.fileName} ${ok ? '下发成功' : '下发失败，请重试'}`)
      }
    } else {
      const idx = sendLogs.value.findIndex(l => l.id === log.id)
      if (idx > -1) sendLogs.value[idx] = { ...sendLogs.value[idx], progress: p }
    }
  }, 600)
}

function handleSchedule() { scheduleOpen.value = true; scheduleTime.value = '' }
function confirmSchedule() {
  if (!scheduleTime.value) { ElMessage.warning('请选择执行时间'); return }
  const dt = new Date(scheduleTime.value).toLocaleString('zh-CN', { hour12:false }).replace(/\//g, '-')
  approvedPrograms.value.filter(p => selIds.value.includes(p.id)).forEach(prog => {
    sendLogs.value.unshift({ id:nextLogId++, status:'scheduled', fileName:prog.fileName, eqName:selEq.value.name, channel:selChannel.value, fileSize:prog.fileSize, operator:'admin', sendAt:dt, doneAt:null, remark:'定时任务', progress:0 })
  })
  scheduleOpen.value = false
  ElMessage.success(`定时任务已创建，将于 ${dt} 执行`)
}

function retryLog(log) {
  const idx = sendLogs.value.findIndex(l => l.id === log.id)
  if (idx > -1) {
    const now = new Date().toLocaleString('zh-CN', { hour12:false }).replace(/\//g, '-')
    sendLogs.value[idx] = { ...log, status:'sending', progress:0, sendAt:now, doneAt:null }
    simulateTransfer(sendLogs.value[idx])
    ElMessage.info(`正在重试：${log.fileName}`)
  }
}

async function deleteLog(id) {
  try {
    await confirm({ title:'删除记录', message:'确定删除该条下发记录？', type:'danger', confirmText:'删除' })
    sendLogs.value = sendLogs.value.filter(l => l.id !== id)
  } catch { /* 取消 */ }
}

async function clearLogs() {
  try {
    await confirm({ title:'清空记录', message:'确定清空所有下发记录？此操作不可撤销。', type:'danger', confirmText:'全部清空' })
    sendLogs.value = sendLogs.value.filter(l => l.status === 'sending')
    ElMessage.success('已清空（传输中的任务已保留）')
  } catch { /* 取消 */ }
}

function countByStatus(s) { return sendLogs.value.filter(l => l.status === s).length }
</script>

<style scoped>
/* ── 总布局 ── */
.dnc-wrap { display:flex; gap:14px; align-items:flex-start; }

/* ── 左侧 ── */
.left-col { width:300px; flex-shrink:0; display:flex; flex-direction:column; gap:12px; }

/* ── 卡片 ── */
.card { background:var(--card-bg); border-radius:var(--rlg); box-shadow:var(--shadow); overflow:hidden; }
.card-hd { padding:13px 16px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; }
.card-t { font-size:14px; font-weight:700; display:flex; align-items:center; }
.card-bd { padding:12px 14px; }
.hd-actions { display:flex; align-items:center; gap:8px; }
.pill-c { background:var(--primary-light); color:var(--primary); padding:3px 10px; border-radius:20px; font-size:11px; font-weight:600; }
.sec-hd { padding:9px 14px; border-bottom:1px solid var(--border); border-top:1px solid var(--border); background:var(--bg); display:flex; align-items:center; justify-content:space-between; }
.muted { color:var(--text-muted); }

/* 搜索框 */
.search-box { position:relative; }
.s-ico { position:absolute; left:9px; top:50%; transform:translateY(-50%); color:var(--text-muted); pointer-events:none; }
.s-input { width:100%; height:34px; padding:0 10px 0 30px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; box-sizing:border-box; transition:border .15s; }
.s-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,.1); }

/* 迷你表格 */
.mini-scroll { overflow-y:auto; scrollbar-width:thin; }
.mini-tbl { width:100%; border-collapse:collapse; font-size:13px; }
.mini-tbl th { padding:7px 10px; font-size:10.5px; font-weight:700; color:var(--text-muted); background:var(--bg); border-bottom:1px solid var(--border); text-transform:uppercase; letter-spacing:.04em; white-space:nowrap; position:sticky; top:0; }
.mini-tbl td { padding:8px 10px; border-bottom:1px solid var(--border); color:var(--text-secondary); overflow:hidden; text-overflow:ellipsis; white-space:nowrap; max-width:100px; }
.mini-tbl tr:last-child td { border-bottom:none; }
.mini-tbl tr:hover td { background:rgba(59,91,252,.02); cursor:pointer; }
.mini-tbl tr.row-sel td { background:var(--primary-light); color:var(--primary); font-weight:600; }
.td-code { color:var(--primary); font-family:'SF Mono','Cascadia Code',monospace; font-size:12px; font-weight:600; }
.td-spec { color:var(--text-muted); font-size:12px; }
.td-beat { text-align:right; font-family:'SF Mono','Cascadia Code',monospace; color:var(--primary); font-weight:600; font-size:12px; padding-right:12px !important; }
.empty-cell { text-align:center; padding:20px !important; color:var(--text-muted); font-size:13px; }

/* 版本 chip */
.ver-scroll { display:flex; gap:6px; flex-wrap:wrap; }
.ver-chip { padding:4px 13px; border-radius:14px; font-size:12px; font-weight:600; border:1.5px solid var(--border); background:var(--bg); color:var(--text-secondary); cursor:pointer; transition:all .15s; white-space:nowrap; }
.ver-chip:hover { border-color:var(--primary); color:var(--primary); background:var(--primary-light); }
.ver-chip.active { background:var(--primary); color:#fff; border-color:var(--primary); }
.ver-chip-sm { padding:3px 10px; font-size:11.5px; }
.ver-empty { font-size:13px; color:var(--text-muted); }
.route-tag { background:var(--primary-light); color:var(--primary); padding:2px 9px; border-radius:4px; font-size:11px; font-weight:700; white-space:nowrap; }

/* ── 右侧 ── */
.right-col { flex:1; min-width:0; }
.r-card { display:flex; flex-direction:column; }

/* 按钮 */
.btn { display:inline-flex; align-items:center; gap:4px; padding:7px 14px; border-radius:var(--rsm); font-size:13px; font-weight:600; cursor:pointer; border:1.5px solid transparent; transition:all .15s; font-family:inherit; }
.btn-primary { background:var(--primary); color:#fff; border-color:var(--primary); }
.btn-primary:hover:not(:disabled) { opacity:.9; box-shadow:0 2px 8px rgba(59,91,252,.3); }
.btn-ghost { background:var(--card-bg); color:var(--text-secondary); border-color:var(--border); }
.btn-ghost:hover:not(:disabled) { color:var(--primary); border-color:var(--primary); background:var(--primary-light); }
.btn:disabled { opacity:.4; cursor:not-allowed; }
.btn-sm { padding:5px 10px; font-size:12px; }

/* 配置区两栏 */
.cfg-body { display:flex; min-height:240px; }
.cfg-prog { flex:1; min-width:0; display:flex; flex-direction:column; }
.cfg-panel { width:310px; flex-shrink:0; border-left:1px solid var(--border); display:flex; flex-direction:column; }
.panel-scroll { flex:1; overflow-y:auto; scrollbar-width:thin; }

/* 表单 */
.form-item { padding:10px 14px; border-bottom:1px solid var(--border); }
.fi-label { display:block; font-size:10.5px; font-weight:700; color:var(--text-muted); text-transform:uppercase; letter-spacing:.04em; margin-bottom:7px; }
.fi-textarea { width:100%; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; padding:7px 10px; color:var(--text-primary); background:var(--card-bg); resize:none; outline:none; box-sizing:border-box; transition:border .15s; }
.fi-textarea:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,.1); }

/* 设备卡片 */
.eq-list { display:flex; flex-direction:column; gap:6px; }
.eq-card { padding:8px 10px; border-radius:var(--rsm); border:1.5px solid var(--border); background:var(--bg); cursor:pointer; transition:all .15s; }
.eq-card:hover:not(.eq-offline) { border-color:var(--primary); background:var(--primary-light); }
.eq-card.eq-sel { border-color:var(--primary); background:var(--primary-light); }
.eq-card.eq-offline { opacity:.4; cursor:not-allowed; }
.eq-top { display:flex; align-items:center; justify-content:space-between; margin-bottom:3px; }
.eq-name { font-size:13px; font-weight:700; color:var(--text-primary); }
.eq-model { font-size:11.5px; color:var(--text-muted); margin-bottom:5px; }
.eq-ch { display:flex; gap:4px; flex-wrap:wrap; }
.eq-dot { width:7px; height:7px; border-radius:50%; display:inline-block; }
.dot-online  { background:var(--success); }
.dot-offline { background:var(--text-muted); }
.ch-active { background:var(--primary) !important; color:#fff !important; border-color:var(--primary) !important; }

/* 通道 / 传输方式 */
.ch-row { display:flex; gap:6px; flex-wrap:wrap; }
.radio-row { display:flex; gap:14px; flex-wrap:wrap; align-items:center; }
.radio-opt { display:flex; align-items:center; gap:5px; cursor:pointer; }

/* 下发汇总 */
.send-summary { margin:10px 14px 12px; padding:10px 12px; border-radius:var(--rsm); background:var(--primary-light); border:1px solid rgba(59,91,252,.15); }
.sum-row { display:flex; align-items:center; padding:3px 0; }
.sum-lbl { font-size:11.5px; color:var(--text-muted); width:72px; flex-shrink:0; }
.sum-val { font-size:13px; color:var(--text-primary); font-weight:600; }

/* 主表格 */
.tw { overflow-x:auto; }
table { width:100%; border-collapse:collapse; font-size:13px; }
th { text-align:left; padding:9px 14px; font-size:10.5px; font-weight:700; color:var(--text-muted); background:var(--bg); border-bottom:1px solid var(--border); text-transform:uppercase; letter-spacing:.05em; white-space:nowrap; position:sticky; top:0; z-index:1; }
td { padding:10px 14px; border-bottom:1px solid var(--border); color:var(--text-secondary); white-space:nowrap; overflow:hidden; text-overflow:ellipsis; vertical-align:middle; }
tr:last-child td { border-bottom:none; }
tr:hover td { background:rgba(59,91,252,.02); }
tr.row-checked td { background:var(--primary-light); }
.ck { width:15px; height:15px; accent-color:var(--primary); cursor:pointer; }
.td-idx { color:var(--text-muted); text-align:center; font-size:12px; }
.td-center { text-align:center; }
.td-mono { font-family:'SF Mono','Cascadia Code',monospace; font-size:12.5px; }
.td-time { font-size:12px; color:var(--text-muted); }
.td-remark { max-width:100px; color:var(--text-muted); font-size:12px; }

.file-cell { display:flex; align-items:center; gap:6px; }
.fname { font-weight:600; color:var(--text-primary); overflow:hidden; text-overflow:ellipsis; }

/* 状态 */
.spill { display:inline-flex; align-items:center; padding:2px 9px; border-radius:20px; font-size:11.5px; font-weight:600; white-space:nowrap; }
.st-log-success   { background:var(--success-light); color:var(--success); }
.st-log-sending   { background:var(--primary-light); color:var(--primary); }
.st-log-failed    { background:#FEE2E2;              color:var(--danger);  }
.st-log-scheduled { background:var(--warning-light); color:var(--warning); }

.tag-pill { display:inline-block; padding:1px 7px; border-radius:4px; font-size:11px; font-weight:500; background:var(--bg); color:var(--text-secondary); border:1px solid var(--border); font-family:'SF Mono','Cascadia Code',monospace; }

/* 进度条 */
.status-col { display:flex; flex-direction:column; gap:4px; }
.prog-wrap { width:80px; height:4px; background:var(--border); border-radius:2px; overflow:hidden; }
.prog-bar { height:100%; background:var(--primary); border-radius:2px; transition:width .5s ease; }

/* 操作 */
.td-actions { display:flex; gap:6px; flex-wrap:nowrap; align-items:center; white-space:nowrap; }
.act-link { font-size:12.5px; font-weight:500; color:var(--primary); cursor:pointer; padding:2px 6px; border-radius:4px; transition:background .15s; white-space:nowrap; }
.act-link:hover { background:var(--primary-light); }
.act-warn { color:var(--warning); }
.act-warn:hover { background:var(--warning-light); }
.act-danger { color:var(--danger); }
.act-danger:hover { background:#FEE2E2; }

/* 筛选 */
.log-filter { display:flex; gap:4px; }

/* 底部 */
.pager-bar { display:flex; align-items:center; justify-content:space-between; padding:10px 16px; border-top:1px solid var(--border); }
.pager-info { font-size:12px; color:var(--text-muted); }
.pager-info b { color:var(--text-primary); font-weight:700; }
.status-legend { display:flex; gap:14px; }
.leg-item { display:flex; align-items:center; gap:5px; font-size:11.5px; font-weight:600; }
.leg-dot { width:7px; height:7px; border-radius:50%; display:inline-block; }

/* 空状态 */
.empty-td { text-align:center; padding:48px !important; }
.empty-state { display:flex; flex-direction:column; align-items:center; gap:8px; color:var(--text-muted); font-size:13px; }

/* 弹窗 */
.modal-mask { position:fixed; inset:0; background:rgba(0,0,0,.35); z-index:2000; display:flex; align-items:center; justify-content:center; backdrop-filter:blur(2px); }
.modal-box { background:var(--card-bg); border-radius:var(--rlg); width:100%; max-width:480px; box-shadow:0 20px 60px rgba(0,0,0,.2); overflow:hidden; }
.modal-hd { padding:16px 20px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; }
.modal-title { font-size:15px; font-weight:700; }
.modal-close { cursor:pointer; color:var(--text-muted); display:flex; padding:4px; border-radius:6px; transition:all .15s; }
.modal-close:hover { background:#FEE2E2; color:var(--danger); }
.modal-bd { padding:20px; }
.modal-ft { padding:12px 20px; border-top:1px solid var(--border); display:flex; justify-content:flex-end; gap:8px; }
.form-group { display:flex; flex-direction:column; gap:4px; }
.fg-label { font-size:12px; font-weight:600; color:var(--text-secondary); }
.fg-label.req::after { content:' *'; color:var(--danger); }
.fg-input { height:36px; padding:0 10px; border:1.5px solid var(--border); border-radius:var(--rsm); font-size:13px; font-family:inherit; background:var(--card-bg); color:var(--text-primary); outline:none; transition:border .15s; width:100%; box-sizing:border-box; }
.fg-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,.1); }
.schedule-files { display:flex; flex-direction:column; gap:5px; margin-top:4px; }
.schedule-file-item { display:flex; align-items:center; gap:6px; font-size:13px; color:var(--text-secondary); padding:5px 8px; border-radius:var(--rsm); background:var(--bg); }

.modal-enter-active { transition:opacity .2s ease; }
.modal-enter-active .modal-box { animation:modal-in .25s ease; }
.modal-leave-active { transition:opacity .15s; }
.modal-enter-from,.modal-leave-to { opacity:0; }
@keyframes modal-in { from{transform:translateY(20px) scale(.97);opacity:0} to{transform:none;opacity:1} }
</style>
