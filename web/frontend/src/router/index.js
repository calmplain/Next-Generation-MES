import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth.js'

const DEV_BYPASS = import.meta.env.VITE_DEV_BYPASS === 'true'

const routes = [
  {
    path: '/login',
    name: 'Login',
    component: () => import('@/views/Login.vue'),
    meta: { public: true }
  },
  {
    // 所有主系统页面共用 MainLayout（侧边栏 + 顶栏 + router-view）
    path: '/',
    component: () => import('@/layout/MainLayout.vue'),
    children: [
      { path: '',          name: 'Home',       component: () => import('@/views/Home.vue') },
      // 业务模块
      { path: 'quality',    component: () => import('@/views/modules/Quality.vue') },
      { path: 'tool',       component: () => import('@/views/modules/Tool.vue') },
      { path: 'alarm',      component: () => import('@/views/modules/Alarm.vue') },
      { path: 'andon',      component: () => import('@/views/modules/Andon.vue') },
      { path: 'equipment/org',      component: () => import('@/views/equipment/EquipOrg.vue')      },
      { path: 'equipment/list',     component: () => import('@/views/equipment/EquipList.vue')     },
      { path: 'equipment/asset',    component: () => import('@/views/equipment/EquipAsset.vue')    },
      { path: 'equipment/spare',    component: () => import('@/views/equipment/EquipSpare.vue')    },
      { path: 'equipment/history',  component: () => import('@/views/equipment/EquipHistory.vue')  },
      { path: 'equipment/repair',   component: () => import('@/views/equipment/EquipRepair.vue')   },
      { path: 'equipment/maintain', component: () => import('@/views/equipment/EquipMaintain.vue') },
      { path: 'equipment/inspect',  component: () => import('@/views/equipment/EquipInspect.vue')  },
      { path: 'material',   component: () => import('@/views/modules/Material.vue') },
      { path: 'production', component: () => import('@/views/modules/Production.vue') },
      { path: 'warehouse',  component: () => import('@/views/modules/Warehouse.vue') },
      { path: 'process',    component: () => import('@/views/modules/Process.vue') },
      { path: 'report',     component: () => import('@/views/modules/Report.vue') },
      // 系统管理子页
      { path: 'system/org',   component: () => import('@/views/system/OrgManage.vue') },
      { path: 'system/role',  component: () => import('@/views/system/RoleManage.vue') },
      { path: 'system/dept',  component: () => import('@/views/system/DeptPost.vue') },
      { path: 'system/shift', component: () => import('@/views/system/ShiftInfo.vue') },
      { path: 'system/user',  component: () => import('@/views/system/UserManage.vue') },
      // 系统底栏菜单
      { path: 'sys/log',   component: () => import('@/views/system/SysLog.vue') },
      { path: 'sys/ops',   component: () => import('@/views/system/SysOps.vue') },
      { path: 'settings',  component: () => import('@/views/modules/Settings.vue') },
      // DNC 管理
      { path: 'dnc/list',     component: () => import('@/views/dnc/DncList.vue')     },
      { path: 'dnc/send',     component: () => import('@/views/dnc/DncSend.vue')     },
      { path: 'dnc/transfer', component: () => import('@/views/dnc/DncTransfer.vue') },
      { path: 'dnc/track',    component: () => import('@/views/dnc/DncTrack.vue')    },
      { path: 'dnc/report',   component: () => import('@/views/dnc/DncReport.vue')   },
    ]
  },
  { path: '/:pathMatch(.*)*', redirect: '/' }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to) => {
  const auth = useAuthStore()
  // DEV_BYPASS 模式下同样需要响应主动退出登录
  if (DEV_BYPASS) {
    if (to.path === '/login' && auth.isLoggedIn) return { path: '/' }
    if (to.path !== '/login' && !auth.isLoggedIn) return { path: '/login' }
    return
  }
  if (!to.meta?.public && !auth.isLoggedIn) return { path: '/login' }
  if (to.path === '/login' && auth.isLoggedIn) return { path: '/' }
})

export default router
