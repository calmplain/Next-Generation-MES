<template>
  <!-- ══ 侧边栏 ══════════════════════════════════════════════════ -->
  <aside :class="['sidebar', { collapsed }]">
    <!-- Logo -->
    <div class="sb-logo">
      <div class="sb-logo-icon">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="#fff" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
          <polygon points="12 2 2 7 12 12 22 7 12 2"/><polyline points="2 17 12 22 22 17"/><polyline points="2 12 12 17 22 12"/>
        </svg>
      </div>
      <Transition name="fade-text">
        <div v-if="!collapsed" class="sb-logo-text">
          <div class="sb-logo-name">{{ t('appName') }}</div>
          <div class="sb-logo-sub">{{ t('appSub') }}</div>
        </div>
      </Transition>
    </div>

    <!-- 导航菜单 -->
    <div class="nav-scroll">
      <!-- 主菜单 -->
      <div class="nav-sec">
        <div v-if="!collapsed" class="nav-lbl">{{ t('mainMenu') }}</div>
        <NavItem v-for="item in mainMenuItems" :key="item.key" :item="item" :depth="0" :collapsed="collapsed" />
      </div>
      <!-- 系统 -->
      <div class="nav-sec">
        <div v-if="!collapsed" class="nav-lbl">{{ t('system') }}</div>
        <NavItem v-for="item in sysMenuItems" :key="item.key" :item="item" :depth="0" :collapsed="collapsed" />
      </div>
    </div>

    <!-- 底部用户+折叠按钮 -->
    <div class="sb-footer">
      <div class="avatar">{{ userInitial }}</div>
      <Transition name="fade-text">
        <div v-if="!collapsed" class="sb-footer-info">
          <div class="user-name">{{ authStore.userInfo?.realName || 'admin' }}</div>
          <div class="user-role">{{ t('superAdmin') }}</div>
        </div>
      </Transition>
      <div class="sb-collapse-btn" @click="collapsed = !collapsed"
           :title="collapsed ? t('expandNav') : t('collapseNav')">
        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor"
             stroke-width="2" stroke-linecap="round" stroke-linejoin="round"
             :class="{ flipped: collapsed }">
          <rect x="3" y="3" width="18" height="18" rx="2"/>
          <line x1="9" y1="3" x2="9" y2="21"/>
          <polyline points="16 8 13 12 16 16"/>
        </svg>
      </div>
    </div>
  </aside>

  <!-- ══ 主体 ═══════════════════════════════════════════════════ -->
  <main class="main">
    <!-- 顶部栏 -->
    <div class="topbar">
      <div>
        <div class="tb-title">{{ currentTitle }}</div>
        <div class="tb-bc">
          <span>{{ t('appName') }}</span>
          <svg width="10" height="10" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
          <span style="color:var(--text-primary)">{{ currentTitle }}</span>
        </div>
      </div>
      <div class="tb-right">
        <!-- 搜索 -->
        <button class="tb-btn" :title="t('search')">
          <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
        </button>
        <!-- AI 助手 -->
        <button :class="['tb-btn tb-btn-ai', { active: showAI }]" :title="t('aiAssistant')" @click="showAI = !showAI">
          <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M12 8V4H8"/><rect x="2" y="14" width="8" height="8" rx="2"/>
            <path d="M18 8a4 4 0 00-4-4 4 4 0 00-4 4"/><rect x="14" y="14" width="8" height="8" rx="2"/>
          </svg>
        </button>
        <!-- 暗色/亮色切换 -->
        <button class="tb-btn" :title="isDark ? t('themeLight') : t('themeDark')" @click="toggleTheme">
          <svg v-if="isDark" width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
            <circle cx="12" cy="12" r="5"/><line x1="12" y1="1" x2="12" y2="3"/><line x1="12" y1="21" x2="12" y2="23"/><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"/><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"/><line x1="1" y1="12" x2="3" y2="12"/><line x1="21" y1="12" x2="23" y2="12"/><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"/><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"/>
          </svg>
          <svg v-else width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M21 12.79A9 9 0 1111.21 3 7 7 0 0021 12.79z"/>
          </svg>
        </button>
        <!-- 语言切换 -->
        <div class="tb-lang-wrap" ref="langWrapRef">
          <button class="tb-btn tb-btn-lang" :title="t('lang')" @click="showLang = !showLang">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><line x1="2" y1="12" x2="22" y2="12"/><path d="M12 2a15.3 15.3 0 014 10 15.3 15.3 0 01-4 10 15.3 15.3 0 01-4-10 15.3 15.3 0 014-10z"/></svg>
            <span class="lang-tag">{{ currentLangLabel }}</span>
          </button>
          <Transition name="dropdown">
            <div v-if="showLang" class="lang-dropdown" @click.stop>
              <button v-for="opt in LANG_OPTIONS" :key="opt.value"
                      :class="['lang-opt', { active: locale === opt.value }]"
                      @click="setLocale(opt.value); showLang = false">
                {{ opt.label }}
              </button>
            </div>
          </Transition>
        </div>
        <div class="tb-sep"></div>
        <!-- 消息通知 -->
        <button class="tb-btn" :title="t('notify')">
          <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 8A6 6 0 006 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 01-3.46 0"/></svg>
          <span class="tb-dot"></span>
        </button>
        <!-- 用户头像 -->
        <div class="avatar" style="width:32px;height:32px;font-size:12px;cursor:pointer">{{ userInitial }}</div>
      </div>
    </div>

    <!-- 标签栏 -->
    <div class="tab-bar">
      <div class="tab-scroll">
        <div v-for="tab in tabsStore.tabs" :key="tab.path"
             :class="['tab-item', { active: tabsStore.activeTab === tab.path }]"
             @click="goTab(tab.path)"
             @contextmenu.prevent="openCtxMenu($event, tab)">
          <svg v-if="!tab.closable" class="tab-pin" width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M3 9.5L12 3l9 6.5V20a1 1 0 01-1 1H4a1 1 0 01-1-1V9.5z"/><polyline points="9 21 9 13 15 13 15 21"/>
          </svg>
          <span class="tab-label">{{ tab.title }}</span>
          <span v-if="tab.closable" class="tab-close" @click.stop="closeTab(tab.path)">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
          </span>
        </div>
      </div>
    </div>

    <!-- Tab 右键菜单 -->
    <Teleport to="body">
      <div v-if="ctxMenu.visible"
           class="ctx-mask"
           @click="closeCtxMenu"
           @contextmenu.prevent="closeCtxMenu">
        <ul class="ctx-menu" :style="{ left: ctxMenu.x + 'px', top: ctxMenu.y + 'px' }"
            @click.stop>
          <li class="ctx-item" @click="ctxClose('current')" :class="{ disabled: !ctxMenu.tab?.closable }">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            关闭当前
          </li>
          <li class="ctx-item" @click="ctxClose('right')">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="9 18 15 12 9 6"/></svg>
            关闭右侧
          </li>
          <li class="ctx-item" @click="ctxClose('other')">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/></svg>
            关闭其他
          </li>
          <li class="ctx-sep"></li>
          <li class="ctx-item ctx-danger" @click="ctxClose('all')">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><polyline points="3 6 5 6 21 6"/><path d="M19 6l-1 14a2 2 0 01-2 2H8a2 2 0 01-2-2L5 6"/></svg>
            关闭所有
          </li>
        </ul>
      </div>
    </Teleport>

    <!-- 内容区域 -->
    <div class="content">
      <router-view />
    </div>
  </main>

  <!-- ══ AI 助手浮层 ══════════════════════════════════════════════ -->
  <Teleport to="body">
    <Transition name="ai-panel">
      <div v-if="showAI" class="ai-overlay" @click.self="showAI = false">
        <div class="ai-panel">
          <div class="ai-hd">
            <div class="ai-hd-title">
              <span class="ai-hd-icon">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M12 8V4H8"/><rect x="2" y="14" width="8" height="8" rx="2"/>
                  <path d="M18 8a4 4 0 00-4-4 4 4 0 00-4 4"/><rect x="14" y="14" width="8" height="8" rx="2"/>
                </svg>
              </span>
              AI 智能助手
            </div>
            <button class="ai-close" @click="showAI = false">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </button>
          </div>
          <div class="ai-bd">
            <div v-if="aiMessages.length === 0" class="ai-welcome">
              <div class="ai-welcome-t">你好，我是 MES AI 助手</div>
              <div class="ai-welcome-d">我可以帮助您查询生产数据、分析设备状态、生成质量报告等。</div>
              <div class="ai-quick">
                <span class="ai-quick-l">快速提问</span>
                <div class="ai-quick-list">
                  <button v-for="q in aiQuickQuestions" :key="q" class="ai-quick-btn" @click="sendAI(q)">{{ q }}</button>
                </div>
              </div>
            </div>
            <div v-else class="ai-messages" ref="aiScrollRef">
              <div v-for="(msg, i) in aiMessages" :key="i" :class="['ai-msg', msg.role]">
                <div v-if="msg.role === 'assistant'" class="ai-msg-avatar">
                  <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 8V4H8"/><rect x="2" y="14" width="8" height="8" rx="2"/><path d="M18 8a4 4 0 00-4-4 4 4 0 00-4 4"/><rect x="14" y="14" width="8" height="8" rx="2"/></svg>
                </div>
                <div class="ai-msg-bubble"><div class="ai-msg-text">{{ msg.text }}</div></div>
                <div v-if="msg.role === 'user'" class="ai-msg-avatar user">{{ userInitial }}</div>
              </div>
              <div v-if="aiTyping" class="ai-msg assistant">
                <div class="ai-msg-avatar"><svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 8V4H8"/><rect x="2" y="14" width="8" height="8" rx="2"/><path d="M18 8a4 4 0 00-4-4 4 4 0 00-4 4"/><rect x="14" y="14" width="8" height="8" rx="2"/></svg></div>
                <div class="ai-msg-bubble"><div class="ai-typing"><span/><span/><span/></div></div>
              </div>
            </div>
          </div>
          <div class="ai-ft">
            <input class="ai-input" v-model="aiInput" placeholder="输入您的问题..." @keydown.enter="sendAI()" />
            <button class="ai-send" :disabled="!aiInput.trim() || aiTyping" @click="sendAI()">
              <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="22" y1="2" x2="11" y2="13"/><polygon points="22 2 15 22 11 13 2 9 22 2"/></svg>
              发送
            </button>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup>
import { ref, reactive, computed, nextTick, onMounted, onBeforeUnmount, provide } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth.js'
import { useTabsStore } from '@/stores/tabs.js'
import { useLocale, LANG_OPTIONS } from '@/locales/index.js'
import { logout } from '@/api/http.js'
import NavItem from './NavItem.vue'

const route     = useRoute()
const router    = useRouter()
const authStore = useAuthStore()
const tabsStore = useTabsStore()
const { locale, t, setLocale } = useLocale()

// ── 侧边栏折叠 ────────────────────────────────────────────────────
const collapsed = ref(false)

// ── 菜单展开状态（provide 给 NavItem） ───────────────────────────
const expandedMenus = reactive({})
provide('navExpandedMenus', expandedMenus)
provide('navSidebarCollapsed', collapsed)

// ── 暗色模式 ─────────────────────────────────────────────────────
const isDark = ref(document.documentElement.getAttribute('data-theme') === 'dark')
function toggleTheme() {
  isDark.value = !isDark.value
  document.documentElement.setAttribute('data-theme', isDark.value ? 'dark' : '')
}

// ── 语言下拉 ─────────────────────────────────────────────────────
const showLang   = ref(false)
const langWrapRef = ref(null)
const currentLangLabel = computed(() => {
  const opt = LANG_OPTIONS.find(o => o.value === locale.value)
  return opt ? opt.label.slice(0, 2) : 'CN'
})
function handleClickOutside(e) {
  if (langWrapRef.value && !langWrapRef.value.contains(e.target)) showLang.value = false
}
onMounted(() => document.addEventListener('click', handleClickOutside))
onBeforeUnmount(() => document.removeEventListener('click', handleClickOutside))

// ── 用户信息 ─────────────────────────────────────────────────────
const userInitial = computed(() => {
  const name = authStore.userInfo?.realName || authStore.userInfo?.userName || 'A'
  return name.charAt(0).toUpperCase()
})

// ── 图标库 ───────────────────────────────────────────────────────
const IC = {
  settings: '<circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.65 1.65 0 00.33 1.82l.06.06a2 2 0 010 2.83 2 2 0 01-2.83 0l-.06-.06a1.65 1.65 0 00-1.82-.33 1.65 1.65 0 00-1 1.51V21a2 2 0 01-4 0v-.09A1.65 1.65 0 009 19.4a1.65 1.65 0 00-1.82.33l-.06.06a2 2 0 01-2.83-2.83l.06-.06A1.65 1.65 0 004.68 15a1.65 1.65 0 00-1.51-1H3a2 2 0 010-4h.09A1.65 1.65 0 004.6 9a1.65 1.65 0 00-.33-1.82l-.06-.06a2 2 0 012.83-2.83l.06.06A1.65 1.65 0 009 4.68a1.65 1.65 0 001-1.51V3a2 2 0 014 0v.09a1.65 1.65 0 001 1.51 1.65 1.65 0 001.82-.33l.06-.06a2 2 0 012.83 2.83l-.06.06A1.65 1.65 0 0019.4 9a1.65 1.65 0 001.51 1H21a2 2 0 010 4h-.09a1.65 1.65 0 00-1.51 1z"/>',
  dashboard: '<rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/>',
  log:       '<path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/><line x1="16" y1="13" x2="8" y2="13"/><line x1="16" y1="17" x2="8" y2="17"/>',
  server:    '<rect x="2" y="2" width="20" height="8" rx="2"/><rect x="2" y="14" width="20" height="8" rx="2"/><line x1="6" y1="6" x2="6.01" y2="6"/><line x1="6" y1="18" x2="6.01" y2="18"/>',
  process:   '<circle cx="18" cy="18" r="3"/><circle cx="6" cy="6" r="3"/><path d="M13 6h3a2 2 0 012 2v7"/><path d="M6 9v12"/>',
  material:  '<line x1="16.5" y1="9.4" x2="7.5" y2="4.21"/><path d="M21 16V8a2 2 0 00-1-1.73l-7-4a2 2 0 00-2 0l-7 4A2 2 0 002 8v8a2 2 0 001 1.73l7 4a2 2 0 002 0l7-4A2 2 0 0021 16z"/><polyline points="3.27 6.96 12 12.01 20.73 6.96"/><line x1="12" y1="22.08" x2="12" y2="12"/>',
  production:'<path d="M3 21h18"/><path d="M5 21V7l7-4 7 4v14"/><path d="M9 21v-6h6v6"/><rect x="10" y="9" width="4" height="4"/>',
  shield:    '<path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/><polyline points="9 12 11 14 15 10"/>',
  monitor:   '<rect x="2" y="3" width="20" height="14" rx="2"/><line x1="8" y1="21" x2="16" y2="21"/><line x1="12" y1="17" x2="12" y2="21"/>',
  dnc:       '<rect x="2" y="2" width="20" height="8" rx="2"/><rect x="2" y="14" width="20" height="8" rx="2"/><line x1="6" y1="6" x2="6.01" y2="6"/><line x1="6" y1="18" x2="6.01" y2="18"/><line x1="10" y1="6" x2="14" y2="6"/>',
  warehouse: '<path d="M22 8.35V20a2 2 0 01-2 2H4a2 2 0 01-2-2V8.35A2 2 0 013.26 6.5l8-3.2a2 2 0 011.48 0l8 3.2A2 2 0 0122 8.35z"/><line x1="6" y1="18" x2="6" y2="14"/><line x1="10" y1="18" x2="10" y2="12"/><line x1="14" y1="18" x2="14" y2="14"/><line x1="18" y1="18" x2="18" y2="16"/>',
  andon:     '<circle cx="12" cy="12" r="4"/><line x1="12" y1="2" x2="12" y2="4"/><line x1="12" y1="20" x2="12" y2="22"/><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"/><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"/><line x1="2" y1="12" x2="4" y2="12"/><line x1="20" y1="12" x2="22" y2="12"/><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"/><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"/>',
  wrench:    '<path d="M14.7 6.3a1 1 0 000 1.4l1.6 1.6a1 1 0 001.4 0l3.77-3.77a6 6 0 01-7.94 7.94l-6.91 6.91a2.12 2.12 0 01-3-3l6.91-6.91a6 6 0 017.94-7.94l-3.76 3.76z"/>',
  bell:      '<path d="M18 8A6 6 0 006 8c0 7-3 9-3 9h18s-3-2-3-9"/><path d="M13.73 21a2 2 0 01-3.46 0"/>',
}

// ── 菜单配置（与原编译版一致） ────────────────────────────────────
const RAW_MAIN = [
  { key:'system',     titleKey:'systemManage', bgColor:'var(--primary-light)', iconColor:'var(--primary)', svgPath:IC.settings,
    children:[
      { key:'org',   titleKey:'orgManage',  path:'/system/org'  },
      { key:'user',  titleKey:'userManage', path:'/system/user' },
      { key:'role',  titleKey:'roleManage', path:'/system/role' },
      { key:'dept',  titleKey:'deptPost',   path:'/system/dept' },
      { key:'shift', titleKey:'shiftInfo',  path:'/system/shift'},
    ]},
  { key:'process',    titleKey:'processManage',    path:'/process',    bgColor:'var(--teal-light)',   iconColor:'var(--teal)',   svgPath:IC.process   },
  { key:'material',   titleKey:'materialManage',   path:'/material',   bgColor:'var(--primary-light)',iconColor:'var(--primary)',svgPath:IC.material  },
  { key:'production', titleKey:'productionManage', path:'/production', bgColor:'var(--success-light)',iconColor:'var(--success)',svgPath:IC.production},
  { key:'quality',    titleKey:'qualityManage',    path:'/quality',    bgColor:'var(--warning-light)',iconColor:'var(--warning)',svgPath:IC.shield    },
  { key:'equipment',  titleKey:'equipmentManage',  bgColor:'var(--teal-light)',   iconColor:'var(--teal)',   svgPath:IC.monitor,
    children:[
      { key:'equip-org',      titleKey:'equipOrgManage', path:'/equipment/org'      },
      { key:'equip-list',     titleKey:'equipList',      path:'/equipment/list'     },
      { key:'equip-asset',    titleKey:'equipAsset',     path:'/equipment/asset'    },
      { key:'equip-spare',    titleKey:'equipSpare',     path:'/equipment/spare'    },
      { key:'equip-history',  titleKey:'equipHistory',   path:'/equipment/history'  },
      { key:'equip-repair',   titleKey:'equipRepair',    path:'/equipment/repair'   },
      { key:'equip-maintain', titleKey:'equipMaintain',  path:'/equipment/maintain' },
      { key:'equip-inspect',  titleKey:'equipInspect',   path:'/equipment/inspect'  },
    ]
  },
  { key:'dnc',        titleKey:'dncManage',        bgColor:'#E0F2FE',  iconColor:'#0284C7',           svgPath:IC.dnc,
    children:[
      { key:'dnc-list',     titleKey:'dncList',     path:'/dnc/list'     },
      { key:'dnc-send',     titleKey:'dncSend',     path:'/dnc/send'     },
      { key:'dnc-transfer', titleKey:'dncTransfer', path:'/dnc/transfer' },
      { key:'dnc-track',    titleKey:'dncTrack',    path:'/dnc/track'    },
      { key:'dnc-report',   titleKey:'dncReport',   path:'/dnc/report'   },
    ]
  },
  { key:'warehouse',  titleKey:'warehouseManage',  path:'/warehouse',  bgColor:'var(--purple-light)', iconColor:'var(--purple)',  svgPath:IC.warehouse },
  { key:'andon',      titleKey:'andonManage',      path:'/andon',      bgColor:'var(--purple-light)', iconColor:'var(--purple)',  svgPath:IC.andon     },
  { key:'tool',       titleKey:'toolManage',       path:'/tool',       bgColor:'var(--warning-light)',iconColor:'var(--warning)', svgPath:IC.wrench, badge:'5'},
  { key:'alarm',      titleKey:'alarmManage',      path:'/alarm',      bgColor:'#FEE2E2',             iconColor:'var(--danger)',  svgPath:IC.bell,   badge:'3'},
]
const RAW_SYS = [
  { key:'dashboard', titleKey:'dashboard',     path:'/',         svgPath:IC.dashboard },
  { key:'syslog',    titleKey:'sysLog',        path:'/sys/log',  svgPath:IC.log       },
  { key:'sysops',    titleKey:'sysOps',        path:'/sys/ops',  svgPath:IC.server    },
  { key:'settings',  titleKey:'systemSettings',path:'/settings', svgPath:IC.settings  },
]
function buildMenu(raw) {
  return raw.map(item => ({
    ...item,
    label: t.value(item.titleKey),
    children: item.children?.map(c => ({ ...c, label: t.value(c.titleKey) }))
  }))
}
const mainMenuItems = computed(() => buildMenu(RAW_MAIN))
const sysMenuItems  = computed(() => buildMenu(RAW_SYS))

// ── 当前页面标题 ──────────────────────────────────────────────────
const currentTitle = computed(() => {
  const allItems = [...RAW_MAIN, ...RAW_SYS]
  function find(items) {
    for (const item of items) {
      if (item.path === route.path) return t.value(item.titleKey)
      if (item.children) { const r = find(item.children); if (r) return r }
    }
  }
  return find(allItems) || t.value('appName')
})

// ── 标签栏 ────────────────────────────────────────────────────────
function goTab(path) { tabsStore.setActive(path); router.push(path) }
function closeTab(path) {
  const next = tabsStore.removeTab(path)
  if (next !== path) router.push(next)
}

// ── Tab 右键菜单 ──────────────────────────────────────────────────
const ctxMenu = reactive({ visible: false, x: 0, y: 0, tab: null })

function openCtxMenu(e, tab) {
  const vw = window.innerWidth, menuW = 150
  ctxMenu.x = e.clientX + menuW > vw ? vw - menuW - 8 : e.clientX
  ctxMenu.y = e.clientY
  ctxMenu.tab = tab
  ctxMenu.visible = true
}
function closeCtxMenu() { ctxMenu.visible = false }

function ctxClose(type) {
  const tab = ctxMenu.tab
  closeCtxMenu()
  if (!tab) return
  if (type === 'current') {
    if (!tab.closable) return
    closeTab(tab.path)
  } else if (type === 'right') {
    const idx = tabsStore.tabs.findIndex(t => t.path === tab.path)
    tabsStore.tabs.slice(idx + 1).filter(t => t.closable).map(t => t.path)
      .forEach(p => tabsStore.removeTab(p))
    router.push(tabsStore.activeTab)
  } else if (type === 'other') {
    tabsStore.tabs.filter(t => t.closable && t.path !== tab.path).map(t => t.path)
      .forEach(p => tabsStore.removeTab(p))
    goTab(tab.path)
  } else if (type === 'all') {
    tabsStore.tabs.filter(t => t.closable).map(t => t.path)
      .forEach(p => tabsStore.removeTab(p))
    router.push(tabsStore.activeTab)
  }
}

// ── AI 助手 ───────────────────────────────────────────────────────
const showAI    = ref(false)
const aiInput   = ref('')
const aiTyping  = ref(false)
const aiMessages = ref([])
const aiScrollRef = ref(null)
const aiQuickQuestions = ['今日生产计划概览', '当前产线异常有哪些？', '如何查看质量报表', '设备保养提醒']

function scrollAI() { nextTick(() => { if (aiScrollRef.value) aiScrollRef.value.scrollTop = aiScrollRef.value.scrollHeight }) }

function sendAI(text) {
  const msg = (text || aiInput.value).trim()
  if (!msg || aiTyping.value) return
  aiInput.value = ''
  aiMessages.value.push({ role: 'user', text: msg })
  aiTyping.value = true
  scrollAI()
  setTimeout(() => {
    aiMessages.value.push({ role: 'assistant', text: `该功能为演示模式。接入 AI 大模型接口后，将在此处返回智能回复。您的问题：${msg}` })
    aiTyping.value = false
    scrollAI()
  }, 800)
}
</script>

<script>
import { reactive } from 'vue'
export default { name: 'MainLayout' }
</script>

<style scoped>
/* ─── SIDEBAR ─── */
.sidebar { width:224px; background:var(--sidebar-bg); display:flex; flex-direction:column; flex-shrink:0; box-shadow:2px 0 16px rgba(0,0,0,.06); z-index:10; transition:width .25s ease; overflow:hidden; }
.sidebar.collapsed { width:64px; }
.sb-logo { padding:18px 14px 14px; display:flex; align-items:center; gap:10px; border-bottom:1px solid var(--border); overflow:hidden; white-space:nowrap; }
.collapsed .sb-logo { justify-content:center; padding:18px 0 14px; }
.sb-logo-icon { width:36px; height:36px; background:var(--primary); border-radius:10px; display:flex; align-items:center; justify-content:center; flex-shrink:0; }
.sb-logo-name { font-size:14px; font-weight:700; line-height:1.2; }
.sb-logo-sub  { font-size:11px; color:var(--text-muted); }
.nav-scroll { flex:1; overflow-y:auto; overflow-x:hidden; scrollbar-width:thin; }
.nav-sec { padding:8px 8px 0; }
.collapsed .nav-sec { padding:8px 6px 0; }
.nav-lbl { font-size:10px; color:var(--text-muted); font-weight:700; letter-spacing:.08em; text-transform:uppercase; padding:0 8px 6px; }
.sb-footer { padding:12px 14px; border-top:1px solid var(--border); display:flex; align-items:center; gap:10px; overflow:hidden; white-space:nowrap; flex-shrink:0; }
.collapsed .sb-footer { justify-content:center; padding:12px 0; gap:0; }
.avatar { width:34px; height:34px; border-radius:50%; background:var(--primary); display:flex; align-items:center; justify-content:center; color:#fff; font-weight:700; font-size:13px; flex-shrink:0; }
.sb-footer-info { flex:1; min-width:0; overflow:hidden; }
.user-name { font-size:13px; font-weight:600; overflow:hidden; text-overflow:ellipsis; }
.user-role { font-size:11px; color:var(--text-muted); }
.sb-collapse-btn { cursor:pointer; color:var(--text-muted); display:flex; align-items:center; justify-content:center; width:28px; height:28px; border-radius:6px; transition:all .15s; margin-left:auto; flex-shrink:0; }
.collapsed .sb-collapse-btn { margin-left:0; }
.sb-collapse-btn:hover { background:var(--bg); color:var(--primary); }
.sb-collapse-btn svg { transition:transform .25s ease; }
.sb-collapse-btn .flipped { transform:rotate(180deg); }

/* ─── MAIN ─── */
.main { flex:1; display:flex; flex-direction:column; overflow:hidden; }
/* ─── TOPBAR ─── */
.topbar { background:var(--topbar-bg); padding:0 22px; height:54px; display:flex; align-items:center; gap:14px; flex-shrink:0; }
.tb-title { font-size:16px; font-weight:700; }
.tb-bc { font-size:12px; color:var(--text-muted); display:flex; align-items:center; gap:4px; margin-top:1px; }
.tb-right { margin-left:auto; display:flex; align-items:center; gap:8px; }
.tb-btn { width:34px; height:34px; border-radius:var(--rsm); background:var(--bg); border:none; cursor:pointer; display:flex; align-items:center; justify-content:center; color:var(--text-secondary); position:relative; transition:background .15s; }
.tb-btn:hover { background:var(--primary-light); color:var(--primary); }
.tb-btn-ai.active { background:var(--primary); color:#fff; }
.tb-btn-ai.active:hover { background:var(--primary); opacity:.9; }
.tb-btn-lang { width:auto; padding:0 10px; gap:3px; }
.lang-tag { font-size:11px; font-weight:700; letter-spacing:.02em; }
.tb-lang-wrap { position:relative; }
.lang-dropdown { position:absolute; top:100%; right:0; margin-top:4px; min-width:120px; background:var(--card-bg); border-radius:var(--rsm); box-shadow:0 8px 24px rgba(0,0,0,.12); border:1px solid var(--border); padding:6px; z-index:100; }
.lang-opt { display:block; width:100%; padding:8px 12px; border:none; border-radius:6px; background:transparent; color:var(--text-secondary); font-size:13px; text-align:left; cursor:pointer; transition:background .15s, color .15s; font-family:inherit; }
.lang-opt:hover { background:var(--bg); color:var(--primary); }
.lang-opt.active { background:var(--primary-light); color:var(--primary); font-weight:600; }
.tb-sep { display:none; }
.tb-dot { position:absolute; top:6px; right:6px; width:7px; height:7px; border-radius:50%; background:var(--danger); border:2px solid var(--topbar-bg); }

/* ─── TAB BAR ─── */
.tab-bar { background:var(--topbar-bg); padding:8px 16px 10px; flex-shrink:0; display:flex; align-items:center; border-bottom:1px solid var(--border); }
.tab-scroll { display:flex; gap:10px; overflow-x:auto; scrollbar-width:none; }
.tab-scroll::-webkit-scrollbar { display:none; }
.tab-item { display:flex; align-items:center; gap:5px; padding:5px 12px; border-radius:6px; font-size:12.5px; font-weight:500; color:var(--text-muted); cursor:pointer; white-space:nowrap; transition:all .15s; }
.tab-item:hover { color:var(--text-primary); background:var(--bg); }
.tab-item.active { background:var(--primary-light); color:var(--primary); font-weight:600; }
.tab-pin { flex-shrink:0; opacity:.5; }
.tab-item.active .tab-pin { opacity:1; color:var(--primary); }
.tab-label { max-width:120px; overflow:hidden; text-overflow:ellipsis; }
.tab-close { display:flex; align-items:center; justify-content:center; width:16px; height:16px; border-radius:4px; color:var(--text-muted); transition:all .15s; flex-shrink:0; opacity:0; }
.tab-item:hover .tab-close, .tab-item.active .tab-close { opacity:1; }
.tab-close:hover { background:rgba(239,68,68,.1); color:var(--danger); }

/* ─── CONTENT ─── */
.content { flex:1; overflow-y:auto; padding:20px 22px; background:var(--bg); }

/* ─── AI OVERLAY ─── */
.ai-overlay { position:fixed; inset:0; background:rgba(0,0,0,.4); z-index:2500; display:flex; align-items:center; justify-content:center; padding:24px; backdrop-filter:blur(3px); }
.ai-panel { width:100%; max-width:800px; min-width:420px; max-height:92vh; min-height:560px; background:var(--card-bg); border-radius:var(--rlg); box-shadow:0 24px 64px rgba(0,0,0,.2); display:flex; flex-direction:column; overflow:hidden; }
.ai-hd { padding:14px 18px; border-bottom:1px solid var(--border); display:flex; align-items:center; justify-content:space-between; }
.ai-hd-title { display:flex; align-items:center; gap:10px; font-size:15px; font-weight:700; }
.ai-hd-icon { width:36px; height:36px; border-radius:10px; background:linear-gradient(135deg,var(--primary),#6366F1); display:flex; align-items:center; justify-content:center; color:#fff; }
.ai-close { width:32px; height:32px; border:none; background:transparent; border-radius:8px; color:var(--text-muted); cursor:pointer; display:flex; align-items:center; justify-content:center; transition:background .15s,color .15s; }
.ai-close:hover { background:var(--bg); color:var(--danger); }
.ai-bd { flex:1; display:flex; flex-direction:column; min-height:0; }
.ai-welcome { flex:1; padding:20px; display:flex; flex-direction:column; }
.ai-welcome-t { font-size:15px; font-weight:700; margin-bottom:6px; }
.ai-welcome-d { font-size:13px; color:var(--text-secondary); line-height:1.5; margin-bottom:18px; }
.ai-quick-l { font-size:12px; font-weight:600; color:var(--text-muted); display:block; margin-bottom:8px; }
.ai-quick-list { display:flex; flex-wrap:wrap; gap:8px; }
.ai-quick-btn { padding:8px 14px; border-radius:20px; border:1.5px solid var(--border); background:var(--bg); color:var(--text-secondary); font-size:12px; cursor:pointer; transition:border-color .15s,color .15s,background .15s; }
.ai-quick-btn:hover { border-color:var(--primary); color:var(--primary); background:var(--primary-light); }
.ai-messages { flex:1; min-height:0; overflow-y:auto; padding:16px; display:flex; flex-direction:column; gap:14px; }
.ai-msg { display:flex; align-items:flex-start; gap:10px; }
.ai-msg.user { flex-direction:row-reverse; }
.ai-msg-avatar { width:32px; height:32px; border-radius:8px; background:var(--primary-light); color:var(--primary); display:flex; align-items:center; justify-content:center; flex-shrink:0; }
.ai-msg-avatar.user { background:var(--primary); color:#fff; font-size:13px; font-weight:700; }
.ai-msg-bubble { max-width:80%; padding:10px 14px; border-radius:12px; background:var(--bg); border:1px solid var(--border); }
.ai-msg.user .ai-msg-bubble { background:var(--primary-light); border-color:var(--primary); }
.ai-msg-text { font-size:13px; line-height:1.5; color:var(--text-primary); white-space:pre-wrap; word-break:break-word; }
.ai-typing { display:flex; gap:4px; align-items:center; }
.ai-typing span { width:6px; height:6px; border-radius:50%; background:var(--text-muted); animation:blink 1s ease-in-out infinite; }
.ai-typing span:nth-child(2) { animation-delay:.15s; }
.ai-typing span:nth-child(3) { animation-delay:.3s; }
@keyframes blink { 0%,100%{opacity:.4} 50%{opacity:1} }
.ai-ft { flex-shrink:0; padding:12px 16px; border-top:1px solid var(--border); display:flex; gap:10px; align-items:center; background:var(--card-bg); }
.ai-input { flex:1; height:42px; padding:0 14px; border:1.5px solid var(--border); border-radius:21px; font-size:13px; font-family:inherit; background:var(--bg); color:var(--text-primary); outline:none; transition:border-color .15s; }
.ai-input:focus { border-color:var(--primary); box-shadow:0 0 0 3px rgba(59,91,252,.1); }
.ai-send { height:42px; padding:0 18px; border-radius:21px; border:none; background:var(--primary); color:#fff; font-size:13px; font-weight:600; cursor:pointer; display:flex; align-items:center; gap:6px; transition:opacity .15s; }
.ai-send:hover:not(:disabled) { opacity:.9; }
.ai-send:disabled { opacity:.5; cursor:not-allowed; }

/* ─── Tab 右键菜单 ─── */
.ctx-mask { position:fixed; inset:0; z-index:3000; }
.ctx-menu {
  position:fixed; min-width:148px; background:var(--card-bg); border:1px solid var(--border);
  border-radius:10px; box-shadow:0 8px 28px rgba(0,0,0,.14); padding:5px; list-style:none;
  margin:0; z-index:3001;
}
.ctx-item {
  display:flex; align-items:center; gap:8px; padding:8px 12px; border-radius:6px;
  font-size:13px; color:var(--text-secondary); cursor:pointer; transition:background .12s, color .12s;
  user-select:none;
}
.ctx-item:hover { background:var(--primary-light); color:var(--primary); }
.ctx-item.disabled { opacity:.35; pointer-events:none; }
.ctx-item.ctx-danger { color:var(--danger); }
.ctx-item.ctx-danger:hover { background:#FEE2E2; color:var(--danger); }
.ctx-sep { height:1px; background:var(--border); margin:4px 0; }

/* ─── Transitions ─── */
.fade-text-enter-active,.fade-text-leave-active { transition:opacity .2s; }
.fade-text-enter-from,.fade-text-leave-to { opacity:0; }
.dropdown-enter-active,.dropdown-leave-active { transition:opacity .15s, transform .1s; }
.dropdown-enter-from,.dropdown-leave-to { opacity:0; transform:translateY(-4px); }
.ai-panel-enter-active { transition:opacity .2s ease; }
.ai-panel-enter-active .ai-panel { animation:panelIn .25s ease; }
.ai-panel-leave-active { transition:opacity .15s ease; }
.ai-panel-enter-from,.ai-panel-leave-to { opacity:0; }
@keyframes panelIn { from{transform:scale(.96);opacity:0} to{transform:scale(1);opacity:1} }
</style>
