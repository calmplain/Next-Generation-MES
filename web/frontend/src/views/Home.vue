<template>
  <!-- STAT CARDS -->
  <div class="stat-grid">
    <div v-for="(s, i) in statCards" :key="i" class="stat-card">
      <div class="si-box" :style="{ background: s.bgColor }">
        <svg width="22" height="22" viewBox="0 0 24 24" fill="none"
             :stroke="s.iconColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"
             v-html="s.svgPath"/>
      </div>
      <div>
        <div class="stat-val" :style="{ color: s.iconColor }">{{ s.value }}</div>
        <div class="stat-lbl">{{ s.label }}</div>
        <div class="stat-trend" :class="s.trendClass" :style="s.trendStyle || {}">
          <svg width="11" height="11" viewBox="0 0 24 24" fill="none"
               stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"
               v-html="s.trendSvg"/>
          {{ s.trendText }}
        </div>
      </div>
    </div>
  </div>

  <!-- MAIN GRID -->
  <div class="mg">
    <!-- LEFT COLUMN -->
    <div class="col">
      <!-- 消息中心 -->
      <div class="card">
        <div class="card-hd">
          <span class="card-t">消息中心</span>
          <div style="display:flex;align-items:center;gap:10px">
            <div class="ftabs">
              <div v-for="(tab, ti) in filterTabs" :key="ti"
                   class="ftab" :class="{ active: activeFilterTab === ti }"
                   @click="activeFilterTab = ti">
                {{ tab.label }} <b>{{ tab.count }}</b>
              </div>
            </div>
            <span class="lnk">更多
              <svg width="11" height="11" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
            </span>
          </div>
        </div>
        <div class="msg-list">
          <div v-for="(msg, mi) in messages" :key="mi" class="msg-item">
            <div class="mi-box" :style="{ background: msg.bgColor }">
              <svg width="17" height="17" viewBox="0 0 24 24" fill="none"
                   :stroke="msg.iconColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"
                   v-html="msg.svgPath"/>
            </div>
            <div v-if="msg.unread" class="unread"></div>
            <div class="msg-c">
              <div class="msg-t">{{ msg.title }}</div>
              <div class="msg-d">{{ msg.desc }}</div>
              <div class="msg-meta">
                <span v-if="msg.source" class="msg-src">{{ msg.source }}</span>
                <span class="msg-tm">{{ msg.time }}</span>
              </div>
            </div>
            <span class="tbadge" :class="msg.badgeClass">{{ msg.badgeText }}</span>
          </div>
        </div>
      </div>

      <!-- 产线产量进度 -->
      <div class="card">
        <div class="card-hd">
          <span class="card-t">产线产量进度</span>
          <span class="lnk">详情 <svg width="11" height="11" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg></span>
        </div>
        <div class="card-bd">
          <div class="prg-list">
            <div v-for="(p, pi) in progressLines" :key="pi">
              <div class="prg-hd">
                <span class="prg-lbl">{{ p.name }}
                  <svg v-if="p.warning" width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="var(--danger)" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M10.29 3.86L1.82 18a2 2 0 001.71 3h16.94a2 2 0 001.71-3L13.71 3.86a2 2 0 00-3.42 0z"/><line x1="12" y1="9" x2="12" y2="13"/><line x1="12" y1="17" x2="12.01" y2="17"/>
                  </svg>
                </span>
                <span class="prg-val" :style="p.warning ? { color: 'var(--danger)' } : {}">{{ p.current }} / {{ p.total }} 件</span>
              </div>
              <div class="prg-bar">
                <div class="prg-fill" :style="{ width: animatedWidths[pi], background: p.color }"></div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- RIGHT COLUMN -->
    <div class="col">
      <!-- 功能中心 -->
      <div class="card">
        <div class="card-hd">
          <span class="card-t">功能中心</span>
          <span class="pill-c">5 个模块</span>
        </div>
        <div class="card-bd">
          <div class="mod-grid">
            <div v-for="(m, mi) in modules" :key="mi" class="mod-card" @click="onModuleClick($event)">
              <div class="mod-ibox" :style="{ background: m.bgColor }">
                <svg width="19" height="19" viewBox="0 0 24 24" fill="none"
                     :stroke="m.iconColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"
                     v-html="m.svgPath"/>
                <div v-if="m.badge" class="mod-badge">{{ m.badge }}</div>
              </div>
              <div>
                <div class="mod-name">{{ m.name }}</div>
                <div class="mod-sub">{{ m.sub }}</div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 设备状态 -->
      <div class="card">
        <div class="card-hd">
          <span class="card-t">设备状态</span>
          <span class="lnk">全部 <svg width="11" height="11" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg></span>
        </div>
        <div class="tw">
          <table>
            <thead>
              <tr>
                <th>设备编号</th><th>设备名称</th><th>状态</th><th>OEE</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="(eq, ei) in equipments" :key="ei">
                <td style="font-weight:600">{{ eq.code }}</td>
                <td style="color:var(--text-secondary)">{{ eq.name }}</td>
                <td><span class="spill" :class="eq.statusClass"><span class="sd"></span>{{ eq.statusText }}</span></td>
                <td :style="{ fontWeight: 700, color: eq.oeeColor || 'inherit' }">{{ eq.oee }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, nextTick } from 'vue'

const activeFilterTab = ref(0)

const statCards = [
  { value: '2,847', label: '今日产量（件）', bgColor: 'var(--primary-light)', iconColor: 'var(--primary)', svgPath: '<line x1="16.5" y1="9.4" x2="7.5" y2="4.21"/><path d="M21 16V8a2 2 0 00-1-1.73l-7-4a2 2 0 00-2 0l-7 4A2 2 0 002 8v8a2 2 0 001 1.73l7 4a2 2 0 002 0l7-4A2 2 0 0021 16z"/><polyline points="3.27 6.96 12 12.01 20.73 6.96"/><line x1="12" y1="22.08" x2="12" y2="12"/>', trendClass: 't-up', trendSvg: '<polyline points="23 6 13.5 15.5 8.5 10.5 1 18"/><polyline points="17 6 23 6 23 12"/>', trendText: '12.4% 较昨日' },
  { value: '98.6%', label: '产品合格率', bgColor: 'var(--success-light)', iconColor: 'var(--success)', svgPath: '<path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/><polyline points="9 12 11 14 15 10"/>', trendClass: 't-up', trendSvg: '<polyline points="23 6 13.5 15.5 8.5 10.5 1 18"/><polyline points="17 6 23 6 23 12"/>', trendText: '0.3% 较昨日' },
  { value: '86.2%', label: '设备综合效率 OEE', bgColor: 'var(--warning-light)', iconColor: 'var(--warning)', svgPath: '<polygon points="13 2 3 14 12 14 11 22 21 10 12 10 13 2"/>', trendClass: 't-down', trendSvg: '<polyline points="23 18 13.5 8.5 8.5 13.5 1 6"/><polyline points="17 18 23 18 23 12"/>', trendText: '1.8% 较昨日' },
  { value: '13', label: '待处理报警', bgColor: '#FEE2E2', iconColor: 'var(--danger)', svgPath: '<polygon points="7.86 2 16.14 2 22 7.86 22 16.14 16.14 22 7.86 22 2 16.14 2 7.86 7.86 2"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/>', trendClass: '', trendStyle: { color: 'var(--text-muted)' }, trendSvg: '<circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/>', trendText: '3 条紧急' },
]

const filterTabs = [
  { label: '全部', count: 13 }, { label: '报警', count: 2 },
  { label: '生产', count: 2 }, { label: '设备', count: 2 }
]

const messages = [
  { title: '产量进度滞后', desc: 'B车间2号产线当前产量180件，落后计划进度15%，预计延误1.5小时', bgColor: 'var(--success-light)', iconColor: 'var(--success)', svgPath: '<path d="M3 21h18"/><path d="M5 21V7l7-4 7 4v14"/><path d="M9 21v-6h6v6"/><rect x="10" y="9" width="4" height="4"/>', unread: true, source: null, time: '2-14 11:00', badgeClass: 'b-wrn', badgeText: '警告' },
  { title: '换型准备通知', desc: 'A车间2号产线14:00将进行产品换型，请提前准备工装夹具', bgColor: 'var(--primary-light)', iconColor: 'var(--primary)', svgPath: '<circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/>', unread: false, source: null, time: '2-14 10:30', badgeClass: 'b-inf', badgeText: '提示' },
  { title: '刀具寿命即将到期', desc: 'CNC-001 T03刀位 精车刀 寿命已用95%（950/1000次），请及时更换', bgColor: 'var(--warning-light)', iconColor: 'var(--warning)', svgPath: '<path d="M14.7 6.3a1 1 0 000 1.4l1.6 1.6a1 1 0 001.4 0l3.77-3.77a6 6 0 01-7.94 7.94l-6.91 6.91a2.12 2.12 0 01-3-3l6.91-6.91a6 6 0 017.94-7.94l-3.76 3.76z"/>', unread: true, source: 'CNC-001 数控车床', time: '2-14 10:30', badgeClass: 'b-urg', badgeText: '紧急' },
  { title: 'SPC 控制图越界报警', desc: '精密齿轮外径尺寸连续3点超出UCL上控制限，Cpk降至0.89', bgColor: 'var(--purple-light)', iconColor: 'var(--purple)', svgPath: '<polyline points="22 12 18 12 15 21 9 3 6 12 2 12"/>', unread: true, source: 'CNC-001 数控车床', time: '2-14 10:20', badgeClass: 'b-urg', badgeText: '紧急' },
  { title: '安灯呼叫：缺料停线', desc: 'A车间1号产线工位A03发起红灯呼叫，原因：物料短缺导致停线', bgColor: '#FEE2E2', iconColor: 'var(--danger)', svgPath: '<circle cx="12" cy="12" r="4"/><line x1="12" y1="2" x2="12" y2="4"/><line x1="12" y1="20" x2="12" y2="22"/><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"/><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"/><line x1="2" y1="12" x2="4" y2="12"/><line x1="20" y1="12" x2="22" y2="12"/><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"/><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"/>', unread: true, source: null, time: '2-14 10:05', badgeClass: 'b-urg', badgeText: '紧急' },
]

const progressLines = [
  { name: 'A车间 1号产线', current: 720, total: 800, color: 'var(--success)', warning: false },
  { name: 'A车间 2号产线', current: 580, total: 800, color: 'var(--warning)', warning: false },
  { name: 'B车间 1号产线', current: 640, total: 800, color: 'var(--primary)', warning: false },
  { name: 'B车间 2号产线', current: 180, total: 800, color: 'var(--danger)',  warning: true  },
]
const animatedWidths = reactive(['0%', '0%', '0%', '0%'])
onMounted(() => nextTick(() => setTimeout(() => {
  progressLines.forEach((p, i) => { animatedWidths[i] = ((p.current / p.total) * 100).toFixed(1) + '%' })
}, 100)))

const modules = [
  { name: '质量管理', sub: '检测·SPC·不良品',    bgColor: 'var(--success-light)', iconColor: 'var(--success)', badge: 1, svgPath: '<path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/><polyline points="9 12 11 14 15 10"/>' },
  { name: '刀具管理', sub: '上刀·下刀·换刀·寿命', bgColor: 'var(--warning-light)', iconColor: 'var(--warning)', badge: 5, svgPath: '<path d="M14.7 6.3a1 1 0 000 1.4l1.6 1.6a1 1 0 001.4 0l3.77-3.77a6 6 0 01-7.94 7.94l-6.91 6.91a2.12 2.12 0 01-3-3l6.91-6.91a6 6 0 017.94-7.94l-3.76 3.76z"/>' },
  { name: '报警管理', sub: '实时·历史·统计',    bgColor: '#FEE2E2',              iconColor: 'var(--danger)',  badge: 3, svgPath: '<path d="M18 8A6 6 0 006 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 01-3.46 0"/>' },
  { name: '安灯管理', sub: '呼叫·响应·统计',    bgColor: 'var(--purple-light)',  iconColor: 'var(--purple)',  badge: null, svgPath: '<circle cx="12" cy="12" r="4"/><line x1="12" y1="2" x2="12" y2="4"/><line x1="12" y1="20" x2="12" y2="22"/><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"/><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"/><line x1="2" y1="12" x2="4" y2="12"/><line x1="20" y1="12" x2="22" y2="12"/><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"/><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"/>' },
  { name: '设备管理', sub: '状态·报修·维保',    bgColor: 'var(--teal-light)',   iconColor: 'var(--teal)',    badge: null, svgPath: '<rect x="2" y="3" width="20" height="14" rx="2"/><line x1="8" y1="21" x2="16" y2="21"/><line x1="12" y1="17" x2="12" y2="21"/>' },
]

const equipments = [
  { code: 'CNC-001', name: '数控车床 #1', statusClass: 's-run', statusText: '运行中', oee: '91.2%', oeeColor: null },
  { code: 'CNC-002', name: '数控车床 #2', statusClass: 's-wrn', statusText: '报警',   oee: '74.5%', oeeColor: 'var(--warning)' },
  { code: 'MC-001',  name: '加工中心 #1', statusClass: 's-run', statusText: '运行中', oee: '88.7%', oeeColor: null },
  { code: 'GR-001',  name: '磨床 #1',     statusClass: 's-stp', statusText: '已停机', oee: '0%',    oeeColor: 'var(--danger)' },
  { code: 'MC-002',  name: '加工中心 #2', statusClass: 's-run', statusText: '运行中', oee: '82.3%', oeeColor: null },
]

function onModuleClick(e) {
  const c = e.currentTarget; c.style.transform = 'scale(0.96)'
  setTimeout(() => { c.style.transform = '' }, 130)
}
</script>

<style scoped>
.stat-grid { display: grid; grid-template-columns: repeat(4,1fr); gap: 14px; margin-bottom: 18px; }
.stat-card { background: #fff; border-radius: var(--rlg); padding: 18px; box-shadow: var(--shadow); display: flex; align-items: flex-start; gap: 13px; transition: transform .18s, box-shadow .18s; cursor: default; }
.stat-card:hover { transform: translateY(-2px); box-shadow: var(--shadow-md); }
.si-box { width: 44px; height: 44px; border-radius: 10px; display: flex; align-items: center; justify-content: center; flex-shrink: 0; }
.stat-val { font-size: 25px; font-weight: 700; line-height: 1.1; }
.stat-lbl { font-size: 12px; color: var(--text-secondary); margin-top: 3px; }
.stat-trend { font-size: 11px; margin-top: 5px; display: flex; align-items: center; gap: 3px; }
.t-up { color: var(--success); } .t-down { color: var(--danger); }
.mg { display: grid; grid-template-columns: 2fr 1fr; gap: 14px; }
.col { display: flex; flex-direction: column; gap: 14px; }
.card { background: #fff; border-radius: var(--rlg); box-shadow: var(--shadow); overflow: hidden; }
.card-hd { padding: 13px 16px; border-bottom: 1px solid var(--border); display: flex; align-items: center; justify-content: space-between; }
.card-t { font-size: 14px; font-weight: 700; }
.card-bd { padding: 14px 16px; }
.pill-c { background: var(--primary-light); color: var(--primary); padding: 3px 10px; border-radius: 20px; font-size: 11px; font-weight: 600; }
.lnk { font-size: 12px; color: var(--primary); cursor: pointer; display: flex; align-items: center; gap: 3px; }
.lnk:hover { text-decoration: underline; }
.ftabs { display: flex; gap: 5px; }
.ftab { padding: 4px 11px; border-radius: 20px; font-size: 12px; font-weight: 500; cursor: pointer; border: 1px solid var(--border); background: #fff; color: var(--text-secondary); transition: all .15s; display: flex; align-items: center; gap: 4px; }
.ftab.active { background: var(--primary); color: #fff; border-color: var(--primary); }
.msg-list { display: flex; flex-direction: column; }
.msg-item { display: flex; align-items: flex-start; gap: 11px; padding: 12px 16px; border-bottom: 1px solid var(--border); cursor: pointer; transition: background .1s; position: relative; }
.msg-item:last-child { border-bottom: none; }
.msg-item:hover { background: var(--bg); }
.mi-box { width: 36px; height: 36px; border-radius: var(--rsm); display: flex; align-items: center; justify-content: center; flex-shrink: 0; }
.unread { width: 7px; height: 7px; border-radius: 50%; background: var(--danger); border: 1.5px solid #fff; position: absolute; top: 12px; left: 43px; }
.msg-c { flex: 1; min-width: 0; }
.msg-t { font-size: 13px; font-weight: 600; margin-bottom: 3px; }
.msg-d { font-size: 12px; color: var(--text-secondary); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.msg-meta { display: flex; align-items: center; gap: 7px; margin-top: 4px; }
.msg-src { font-size: 11px; color: var(--primary); background: var(--primary-light); padding: 2px 7px; border-radius: 4px; font-weight: 500; }
.msg-tm { font-size: 11px; color: var(--text-muted); }
.tbadge { padding: 2px 9px; border-radius: 20px; font-size: 11px; font-weight: 700; flex-shrink: 0; align-self: flex-start; margin-top: 2px; }
.b-urg { background: #FEE2E2; color: var(--danger); }
.b-wrn { background: #FEF3C7; color: #D97706; }
.b-inf { background: var(--primary-light); color: var(--primary); }
.prg-list { display: flex; flex-direction: column; gap: 14px; }
.prg-hd { display: flex; justify-content: space-between; margin-bottom: 6px; }
.prg-lbl { font-size: 13px; font-weight: 500; display: flex; align-items: center; gap: 5px; }
.prg-val { font-size: 13px; color: var(--text-secondary); }
.prg-bar { height: 7px; background: var(--bg); border-radius: 4px; overflow: hidden; }
.prg-fill { height: 100%; border-radius: 4px; transition: width 1s ease; }
.mod-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 9px; }
.mod-card { background: var(--bg); border-radius: var(--r); padding: 11px 13px; cursor: pointer; transition: all .15s; display: flex; align-items: center; gap: 11px; border: 1.5px solid transparent; }
.mod-card:hover { background: #fff; border-color: var(--primary); box-shadow: var(--shadow); }
.mod-ibox { width: 38px; height: 38px; border-radius: var(--rsm); display: flex; align-items: center; justify-content: center; flex-shrink: 0; position: relative; }
.mod-badge { position: absolute; top: -4px; right: -4px; background: var(--danger); color: #fff; font-size: 9px; font-weight: 700; width: 15px; height: 15px; border-radius: 50%; display: flex; align-items: center; justify-content: center; border: 1.5px solid #fff; }
.mod-name { font-size: 12.5px; font-weight: 600; }
.mod-sub { font-size: 10.5px; color: var(--text-muted); margin-top: 2px; }
.tw { overflow-x: auto; }
table { width: 100%; border-collapse: collapse; font-size: 13px; }
th { text-align: left; padding: 9px 14px; font-size: 10.5px; font-weight: 700; color: var(--text-muted); background: var(--bg); border-bottom: 1px solid var(--border); text-transform: uppercase; letter-spacing: .05em; white-space: nowrap; }
td { padding: 11px 14px; border-bottom: 1px solid var(--border); }
tr:last-child td { border-bottom: none; }
tr:hover td { background: #FAFBFF; }
.spill { display: inline-flex; align-items: center; gap: 5px; padding: 3px 10px; border-radius: 20px; font-size: 12px; font-weight: 600; }
.sd { width: 6px; height: 6px; border-radius: 50%; }
.s-run { background: var(--success-light); color: var(--success); } .s-run .sd { background: var(--success); }
.s-wrn { background: var(--warning-light); color: var(--warning); } .s-wrn .sd { background: var(--warning); }
.s-stp { background: #FEE2E2; color: var(--danger); } .s-stp .sd { background: var(--danger); }
</style>
