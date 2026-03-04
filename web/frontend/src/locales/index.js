import { ref, computed } from 'vue'

const messages = {
  'zh-CN': {
    appName:'MES 系统', appSub:'制造执行平台', mainMenu:'主菜单', system:'系统',
    search:'搜索', aiAssistant:'AI 智能助手', themeLight:'切换亮色模式', themeDark:'切换暗色模式',
    notify:'消息通知', expandNav:'展开导航', collapseNav:'收起导航', superAdmin:'超级管理员',
    lang:'语言', systemManage:'系统管理', orgManage:'组织管理', userManage:'用户管理',
    roleManage:'角色管理', deptPost:'部门岗位', shiftInfo:'班次信息',
    processManage:'工艺管理', materialManage:'物料管理', productionManage:'生产管理',
    qualityManage:'质量管理', equipmentManage:'设备管理', warehouseManage:'仓储管理',
    andonManage:'安灯管理', toolManage:'刀具管理', alarmManage:'报警管理',
    equipOrgManage:'设备组织', equipList:'设备列表', equipAsset:'设备资产',
    equipSpare:'备品备件', equipHistory:'设备履历', equipRepair:'设备维修',
    equipMaintain:'设备保养', equipInspect:'设备点检',
    equipmentList:'设备档案', dncManage:'DNC管理', dncList:'DNC程序列表',
    dncSend:'DNC程序下发', dncTransfer:'程序传输与回', dncTrack:'程序变化追踪', dncReport:'程序变化报表',
    dashboard:'Dashboard', sysLog:'系统日志', sysOps:'系统运维', systemSettings:'系统设置',
    home:'首页', login:'登录'
  },
  'zh-TW': {
    appName:'MES 系統', appSub:'製造執行平台', mainMenu:'主選單', system:'系統',
    search:'搜尋', aiAssistant:'AI 智能助手', themeLight:'切換亮色模式', themeDark:'切換暗色模式',
    notify:'訊息通知', expandNav:'展開導航', collapseNav:'收起導航', superAdmin:'超級管理員',
    lang:'語言', systemManage:'系統管理', orgManage:'組織管理', userManage:'用戶管理',
    roleManage:'角色管理', deptPost:'部門崗位', shiftInfo:'班次資訊',
    processManage:'工藝管理', materialManage:'物料管理', productionManage:'生產管理',
    qualityManage:'品質管理', equipmentManage:'設備管理', warehouseManage:'倉儲管理',
    andonManage:'安燈管理', toolManage:'刀具管理', alarmManage:'報警管理',
    equipOrgManage:'設備組織', equipList:'設備列表', equipAsset:'設備資產',
    equipSpare:'備品備件', equipHistory:'設備履歷', equipRepair:'設備維修',
    equipMaintain:'設備保養', equipInspect:'設備點檢',
    equipmentList:'設備檔案', dncManage:'DNC管理', dncList:'DNC程式列表',
    dncSend:'DNC程式下發', dncTransfer:'程式傳輸與回', dncTrack:'程式變化追蹤', dncReport:'程式變化報表',
    dashboard:'Dashboard', sysLog:'系統日誌', sysOps:'系統運維', systemSettings:'系統設定',
    home:'首頁', login:'登入'
  },
  'en': {
    appName:'MES System', appSub:'Manufacturing Execution Platform', mainMenu:'Main Menu', system:'System',
    search:'Search', aiAssistant:'AI Assistant', themeLight:'Light mode', themeDark:'Dark mode',
    notify:'Notifications', expandNav:'Expand sidebar', collapseNav:'Collapse sidebar', superAdmin:'Super Admin',
    lang:'Language', systemManage:'System', orgManage:'Organization', userManage:'Users',
    roleManage:'Roles', deptPost:'Dept & Post', shiftInfo:'Shifts',
    processManage:'Process', materialManage:'Material', productionManage:'Production',
    qualityManage:'Quality', equipmentManage:'Equipment', warehouseManage:'Warehouse',
    andonManage:'Andon', toolManage:'Tools', alarmManage:'Alarms',
    equipOrgManage:'Equip Org', equipList:'Equip List', equipAsset:'Equip Assets',
    equipSpare:'Spare Parts', equipHistory:'Equip History', equipRepair:'Equip Repair',
    equipMaintain:'Maintenance', equipInspect:'Inspection',
    equipmentList:'Equipment List', dncManage:'DNC', dncList:'DNC Program List',
    dncSend:'DNC Send', dncTransfer:'Program Transfer', dncTrack:'Change Tracking', dncReport:'Change Report',
    dashboard:'Dashboard', sysLog:'System Log', sysOps:'Operations', systemSettings:'Settings',
    home:'Home', login:'Login'
  },
  'ja': {
    appName:'MES システム', appSub:'製造実行プラットフォーム', mainMenu:'メインメニュー', system:'システム',
    search:'検索', aiAssistant:'AI アシスタント', themeLight:'ライトモード', themeDark:'ダークモード',
    notify:'通知', expandNav:'サイドバーを展開', collapseNav:'サイドバーを折りたたむ', superAdmin:'スーパー管理者',
    lang:'言語', systemManage:'システム管理', orgManage:'組織管理', userManage:'ユーザー管理',
    roleManage:'ロール管理', deptPost:'部門・役職', shiftInfo:'シフト情報',
    processManage:'プロセス管理', materialManage:'物料管理', productionManage:'生産管理',
    qualityManage:'品質管理', equipmentManage:'設備管理', warehouseManage:'倉庫管理',
    andonManage:'アンドン管理', toolManage:'ツール管理', alarmManage:'アラーム管理',
    equipOrgManage:'設備組織', equipList:'設備一覧', equipAsset:'設備資産',
    equipSpare:'スペアパーツ', equipHistory:'設備履歴', equipRepair:'設備修理',
    equipMaintain:'設備保全', equipInspect:'設備点検',
    equipmentList:'設備一覧', dncManage:'DNC管理', dncList:'DNCプログラム一覧',
    dncSend:'DNC送信', dncTransfer:'プログラム転送', dncTrack:'変更追跡', dncReport:'変更レポート',
    dashboard:'ダッシュボード', sysLog:'システムログ', sysOps:'システム運用', systemSettings:'システム設定',
    home:'ホーム', login:'ログイン'
  }
}

const STORAGE_KEY = 'mes_locale'
const locale = ref(localStorage.getItem(STORAGE_KEY) || 'zh-CN')

export function useLocale() {
  const t = computed(() => key => (messages[locale.value] || messages['zh-CN'])[key] ?? key)
  function setLocale(lang) {
    if (messages[lang]) { locale.value = lang; localStorage.setItem(STORAGE_KEY, lang) }
  }
  return { locale, t, setLocale }
}

export const LANG_OPTIONS = [
  { value: 'zh-CN', label: '简体中文' },
  { value: 'zh-TW', label: '繁體中文' },
  { value: 'en',    label: 'English'  },
  { value: 'ja',    label: '日本語'   }
]
