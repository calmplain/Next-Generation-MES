import { defineStore } from 'pinia'

export const useTabsStore = defineStore('tabs', {
  state: () => ({
    tabs: [{ name: 'Dashboard', title: 'Dashboard', path: '/', closable: false, titleKey: 'dashboard' }],
    activeTab: '/'
  }),
  actions: {
    addTab(tab) {
      if (!this.tabs.find(t => t.path === tab.path)) {
        this.tabs.push({ ...tab, closable: tab.closable !== false })
      }
      this.activeTab = tab.path
    },
    removeTab(path) {
      const idx = this.tabs.findIndex(t => t.path === path)
      if (idx === -1) return this.activeTab
      if (!this.tabs[idx].closable) return this.activeTab
      this.tabs.splice(idx, 1)
      if (this.activeTab === path) {
        const next = this.tabs[Math.min(idx, this.tabs.length - 1)]
        this.activeTab = next ? next.path : '/'
      }
      return this.activeTab
    },
    setActive(path) { this.activeTab = path }
  }
})
