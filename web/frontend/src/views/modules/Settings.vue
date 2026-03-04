<template>
<div class="settings-page">
  <!-- 页头 -->
  <div class="card page-hd">
    <div class="hd-left">
      <div class="hd-icon">
        <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="#fff" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
          <circle cx="12" cy="12" r="3"/>
          <path d="M19.4 15a1.65 1.65 0 00.33 1.82l.06.06a2 2 0 010 2.83 2 2 0 01-2.83 0l-.06-.06a1.65 1.65 0 00-1.82-.33 1.65 1.65 0 00-1 1.51V21a2 2 0 01-4 0v-.09A1.65 1.65 0 009 19.4a1.65 1.65 0 00-1.82.33l-.06.06a2 2 0 01-2.83-2.83l.06-.06A1.65 1.65 0 004.68 15a1.65 1.65 0 00-1.51-1H3a2 2 0 010-4h.09A1.65 1.65 0 004.6 9a1.65 1.65 0 00-.33-1.82l-.06-.06a2 2 0 012.83-2.83l.06.06A1.65 1.65 0 009 4.68a1.65 1.65 0 001-1.51V3a2 2 0 014 0v.09a1.65 1.65 0 001 1.51 1.65 1.65 0 001.82-.33l.06-.06a2 2 0 012.83 2.83l-.06.06A1.65 1.65 0 0019.4 9a1.65 1.65 0 001.51 1H21a2 2 0 010 4h-.09a1.65 1.65 0 00-1.51 1z"/>
        </svg>
      </div>
      <div>
        <div class="hd-title">系统设置</div>
        <div class="hd-sub">管理系统参数、用户账号与运行环境</div>
      </div>
    </div>
  </div>

  <!-- 账号信息 -->
  <div class="card">
    <div class="card-hd"><span class="card-t">当前账号</span></div>
    <div class="card-bd account-info">
      <div class="avatar-lg">{{ userInitial }}</div>
      <div class="account-detail">
        <div class="account-name">{{ userInfo?.realName || userInfo?.userName || 'admin' }}</div>
        <div class="account-role">{{ roleLabel }}</div>
      </div>
      <button class="btn btn-logout" @click="handleLogout">
        <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
          <path d="M9 21H5a2 2 0 01-2-2V5a2 2 0 012-2h4"/>
          <polyline points="16 17 21 12 16 7"/>
          <line x1="21" y1="12" x2="9" y2="12"/>
        </svg>
        退出登录
      </button>
    </div>
  </div>

  <!-- 系统信息 -->
  <div class="card">
    <div class="card-hd"><span class="card-t">系统信息</span></div>
    <div class="card-bd">
      <div class="info-grid">
        <div class="info-item"><span class="info-label">系统名称</span><span class="info-value">MES 制造执行系统</span></div>
        <div class="info-item"><span class="info-label">版本号</span><span class="info-value badge-ver">v2.0.0</span></div>
        <div class="info-item"><span class="info-label">数据库</span><span class="info-value">PostgreSQL 16（多库架构）</span></div>
        <div class="info-item"><span class="info-label">前端框架</span><span class="info-value">Vue 3 + Element Plus</span></div>
        <div class="info-item"><span class="info-label">后端框架</span><span class="info-value">ASP.NET Core 8</span></div>
        <div class="info-item"><span class="info-label">创建日期</span><span class="info-value">2025-01-01</span></div>
        <div class="info-item span-2"><span class="info-label">版权信息</span><span class="info-value">© 2025 江川智联科技股份有限公司 MES系统 保留所有权利</span></div>
      </div>
    </div>
  </div>

  <!-- 功能入口 -->
  <div class="quick-cards">
    <div class="qc-item" @click="$router.push('/system/user')">
      <div class="qc-icon" style="background:var(--primary-light)">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="7" r="4"/><path d="M20 21v-2a8 8 0 00-16 0v2"/></svg>
      </div>
      <div class="qc-text"><div class="qc-title">用户管理</div><div class="qc-sub">账号权限配置</div></div>
      <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
    </div>
    <div class="qc-item" @click="$router.push('/system/role')">
      <div class="qc-icon" style="background:var(--success-light)">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="var(--success)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/></svg>
      </div>
      <div class="qc-text"><div class="qc-title">角色管理</div><div class="qc-sub">权限分组配置</div></div>
      <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
    </div>
    <div class="qc-item" @click="$router.push('/system/org')">
      <div class="qc-icon" style="background:var(--warning-light)">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="var(--warning)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="2" y="7" width="20" height="14" rx="2"/><path d="M16 7V5a2 2 0 00-2-2h-4a2 2 0 00-2 2v2"/><line x1="12" y1="12" x2="12" y2="16"/><line x1="10" y1="14" x2="14" y2="14"/></svg>
      </div>
      <div class="qc-text"><div class="qc-title">组织管理</div><div class="qc-sub">组织架构配置</div></div>
      <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
    </div>
    <div class="qc-item" @click="$router.push('/system/dept')">
      <div class="qc-icon" style="background:var(--purple-light)">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="var(--purple)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17 21v-2a4 4 0 00-4-4H5a4 4 0 00-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M23 21v-2a4 4 0 00-3-3.87"/><path d="M16 3.13a4 4 0 010 7.75"/></svg>
      </div>
      <div class="qc-text"><div class="qc-title">部门岗位</div><div class="qc-sub">部门结构管理</div></div>
      <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="var(--text-muted)" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
    </div>
  </div>
</div>
</template>

<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth.js'
import { useConfirm } from '@/composables/useConfirm.js'

const { confirm } = useConfirm()
const router    = useRouter()
const authStore = useAuthStore()
const userInfo  = computed(() => authStore.userInfo)
const userInitial = computed(() => {
  const n = userInfo.value?.realName || userInfo.value?.userName || 'A'
  return n.charAt(0).toUpperCase()
})
const roleMap = { admin: '系统管理员', manager: '生产主管', operator: '操作员', viewer: '只读用户' }
const roleLabel = computed(() => roleMap[userInfo.value?.role] || userInfo.value?.role || '—')

async function handleLogout() {
  try {
    await confirm({ title:'退出登录', message:'确定要退出当前账号并返回登录页吗？', type:'warning', confirmText:'退出登录' })
    authStore.logout()   // 清除 Pinia token + sessionStorage
    router.push('/login')
  } catch { /* 取消 */ }
}
</script>

<style scoped>
.settings-page { display:flex; flex-direction:column; gap:14px; }
.card { background:var(--card-bg); border-radius:var(--rlg); box-shadow:var(--shadow); overflow:hidden; }
.card-hd { padding:13px 16px; border-bottom:1px solid var(--border); }
.card-t { font-size:14px; font-weight:700; }
.card-bd { padding:18px 20px; }

/* 页头 */
.page-hd .card-bd { padding:20px; }
.hd-left { display:flex; align-items:center; gap:14px; }
.hd-icon { width:48px; height:48px; border-radius:12px; background:var(--primary); display:flex; align-items:center; justify-content:center; flex-shrink:0; }
.hd-title { font-size:18px; font-weight:700; color:var(--text-primary); }
.hd-sub { font-size:13px; color:var(--text-secondary); margin-top:2px; }

/* 账号区 */
.account-info { display:flex; align-items:center; gap:16px; }
.avatar-lg { width:52px; height:52px; border-radius:50%; background:var(--primary); color:#fff; display:flex; align-items:center; justify-content:center; font-size:20px; font-weight:700; flex-shrink:0; }
.account-detail { flex:1; }
.account-name { font-size:16px; font-weight:700; color:var(--text-primary); }
.account-role { font-size:13px; color:var(--text-secondary); margin-top:2px; }
.btn-logout {
  display:inline-flex; align-items:center; gap:6px; padding:9px 18px;
  border-radius:var(--rsm); border:1.5px solid var(--danger); background:transparent;
  color:var(--danger); font-size:13px; font-weight:600; cursor:pointer;
  transition:all .15s; font-family:inherit;
}
.btn-logout:hover { background:#FEE2E2; }

/* 系统信息 */
.info-grid { display:grid; grid-template-columns:1fr 1fr; gap:0; }
.info-item { padding:10px 0; border-bottom:1px solid var(--border); display:flex; align-items:center; gap:16px; }
.info-item:nth-last-child(-n+2) { border-bottom:none; }
.info-item.span-2 { grid-column:span 2; }
.info-label { font-size:12px; font-weight:600; color:var(--text-muted); width:90px; flex-shrink:0; }
.info-value { font-size:13px; color:var(--text-primary); }
.badge-ver { background:var(--primary-light); color:var(--primary); padding:2px 8px; border-radius:6px; font-weight:700; font-size:12px; }

/* 快捷入口 */
.quick-cards { display:grid; grid-template-columns:repeat(2,1fr); gap:12px; }
.qc-item { background:var(--card-bg); border-radius:var(--rlg); box-shadow:var(--shadow); padding:16px 18px; display:flex; align-items:center; gap:14px; cursor:pointer; transition:box-shadow .15s, transform .15s; }
.qc-item:hover { box-shadow:var(--shadow-md); transform:translateY(-1px); }
.qc-icon { width:42px; height:42px; border-radius:10px; display:flex; align-items:center; justify-content:center; flex-shrink:0; }
.qc-text { flex:1; }
.qc-title { font-size:14px; font-weight:600; color:var(--text-primary); }
.qc-sub { font-size:12px; color:var(--text-secondary); margin-top:2px; }
</style>
