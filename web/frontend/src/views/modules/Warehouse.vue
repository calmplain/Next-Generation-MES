<template>
<div class="module-page">
  <div class="module-placeholder">
    <div class="mp-icon" style="background:var(--purple-light)">
      <svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="var(--purple)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
        <path d="M22 8.35V20a2 2 0 01-2 2H4a2 2 0 01-2-2V8.35A2 2 0 013.26 6.5l8-3.2a2 2 0 011.48 0l8 3.2A2 2 0 0122 8.35z"/><line x1="6" y1="18" x2="6" y2="14"/><line x1="10" y1="18" x2="10" y2="12"/><line x1="14" y1="18" x2="14" y2="14"/><line x1="18" y1="18" x2="18" y2="16"/>
      </svg>
    </div>
    <h2>仓储管理</h2>
    <p>入库管理 · 出库管理 · 库位维护</p>
  </div>
</div>
</template>
<style scoped>
.module-page { padding: 40px; display: flex; justify-content: center; align-items: center; min-height: 400px; }
.module-placeholder { text-align: center; }
.mp-icon { width: 72px; height: 72px; border-radius: 16px; display: flex; align-items: center; justify-content: center; margin: 0 auto 16px; }
h2 { font-size: 20px; font-weight: 700; color: var(--text-primary); margin-bottom: 6px; }
p { font-size: 14px; color: var(--text-secondary); }
</style>
