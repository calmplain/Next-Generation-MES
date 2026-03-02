<template>
<div class="module-page">
  <div class="module-placeholder">
    <div class="mp-icon" style="background:var(--primary-light)">
      <svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
        <rect x="2" y="2" width="20" height="8" rx="2" ry="2"/><rect x="2" y="14" width="20" height="8" rx="2" ry="2"/><line x1="6" y1="6" x2="6.01" y2="6"/><line x1="6" y1="18" x2="6.01" y2="18"/>
      </svg>
    </div>
    <h2>系统运维</h2>
    <p>服务监控 · 缓存管理 · 系统配置</p>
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
