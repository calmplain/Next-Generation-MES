<template>
  <div class="nav-node">
    <div :class="['nav-row', { active: isActive, 'is-root': depth === 0, 'is-collapsed': isCollapsed && depth === 0 }]"
         @click="handleClick"
         :title="isCollapsed ? item.label : ''">
      <!-- 根级图标 -->
      <div v-if="depth === 0 && item.svgPath"
           class="ni-box"
           :style="isActive ? {} : { background: item.bgColor || '' }">
        <svg width="15" height="15" viewBox="0 0 24 24" fill="none"
             :stroke="isActive ? '#fff' : (item.iconColor || 'var(--text-muted)')"
             stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"
             v-html="item.svgPath" />
      </div>
      <!-- 文字、badge、箭头 -->
      <template v-if="!isCollapsed">
        <span class="nav-text">{{ item.label }}</span>
        <span v-if="item.badge" class="nav-badge">{{ item.badge }}</span>
        <svg v-if="hasChildren"
             :class="['nav-arrow', { rotated: isExpanded }]"
             width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor"
             stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
          <polyline points="9 18 15 12 9 6"/>
        </svg>
      </template>
    </div>
    <!-- 子菜单（仅在非折叠模式下展开） -->
    <Transition name="nav-expand">
      <div v-if="hasChildren && isExpanded && !isCollapsed" class="nav-children">
        <NavItem v-for="child in item.children" :key="child.key || child.path || child.label"
                 :item="child" :depth="depth + 1" :collapsed="collapsed" />
      </div>
    </Transition>
  </div>
</template>

<script setup>
import { computed, inject } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useTabsStore } from '@/stores/tabs.js'

const props = defineProps({
  item:     { type: Object, required: true },
  depth:    { type: Number,  default: 0    },
  collapsed:{ type: Boolean, default: false}
})

const route  = useRoute()
const router = useRouter()
const tabsStore = useTabsStore()

const expandedMenus = inject('navExpandedMenus')
const collapsedRef  = inject('navSidebarCollapsed')
const isCollapsed   = computed(() => collapsedRef?.value ?? false)

const hasChildren = computed(() => !!props.item.children?.length)
const isExpanded  = computed(() => hasChildren.value && !!expandedMenus[props.item.key])

function isPathActive(item) {
  if (item.children) return item.children.some(c => isPathActive(c))
  return route.path === item.path
}
const isActive = computed(() => {
  if (hasChildren.value) return isPathActive(props.item)
  return route.path === props.item.path
})

function handleClick() {
  if (hasChildren.value) {
    if (isCollapsed.value) {
      // 侧边栏折叠时点击有子菜单的项：先展开侧边栏
      collapsedRef.value = false
      expandedMenus[props.item.key] = true
    } else {
      expandedMenus[props.item.key] = !expandedMenus[props.item.key]
    }
  } else if (props.item.path) {
    tabsStore.addTab({
      name: props.item.label,
      title: props.item.label,
      path: props.item.path,
      closable: props.item.path !== '/',
      titleKey: props.item.titleKey
    })
    router.push(props.item.path)
  }
}
</script>

<style scoped>
.nav-node { position:relative; }
.nav-row {
  display:flex; align-items:center; gap:8px; padding:8px 10px; border-radius:8px;
  cursor:pointer; color:var(--text-secondary); transition:all .15s; margin-bottom:2px;
  user-select:none; position:relative;
}
.nav-row:hover { background:var(--bg); color:var(--primary); }
.nav-row.active { background:var(--primary-light); color:var(--primary); font-weight:600; }
.nav-row.is-collapsed { justify-content:center; padding:8px 0; }
.nav-row.is-collapsed .ni-box { margin:0; }

/* 根级图标盒子 */
.ni-box {
  width:30px; height:30px; border-radius:8px; display:flex; align-items:center; justify-content:center;
  flex-shrink:0; transition:background .15s;
}
.nav-row.active .ni-box { background:var(--primary) !important; }

/* 文字 */
.nav-text { flex:1; font-size:13px; line-height:1.2; min-width:0; overflow:hidden; text-overflow:ellipsis; white-space:nowrap; }

/* 徽章 */
.nav-badge {
  font-size:10px; font-weight:700; min-width:18px; height:18px; padding:0 5px; border-radius:9px;
  background:#EF4444; color:#fff; display:flex; align-items:center; justify-content:center;
}
/* 箭头 */
.nav-arrow { flex-shrink:0; transition:transform .2s; color:var(--text-muted); }
.nav-arrow.rotated { transform:rotate(90deg); }

/* 子菜单 */
.nav-children { padding-left:10px; margin-top:2px; }
.nav-children .nav-row {
  padding:7px 10px 7px 22px;
  border-radius:6px;
  position:relative;
  font-size:12.5px;
}
.nav-children .nav-row::before {
  content:'';
  position:absolute;
  left:10px;
  top:50%;
  transform:translateY(-50%);
  width:5px; height:5px;
  border-radius:50%;
  background:var(--border);
  transition:background .15s, transform .15s;
}
.nav-children .nav-row:hover::before { background:var(--primary); transform:translateY(-50%) scale(1.2); }
.nav-children .nav-row.active::before { background:var(--primary); transform:translateY(-50%) scale(1.3); }
.nav-children .nav-text { font-size:12.5px; }

/* 展开/收起动画 */
.nav-expand-enter-active, .nav-expand-leave-active {
  transition:max-height .2s ease, opacity .15s;
  overflow:hidden;
  max-height:400px;
}
.nav-expand-enter-from, .nav-expand-leave-to { max-height:0; opacity:0; }
</style>
