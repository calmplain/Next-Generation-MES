<template>
<div class="module-page">
  <div class="module-placeholder">
    <div class="mp-icon" style="background:var(--primary-light)">
      <svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
        <rect x="2" y="7" width="6" height="6" rx="1"/><rect x="16" y="7" width="6" height="6" rx="1"/><rect x="9" y="2" width="6" height="6" rx="1"/><rect x="9" y="16" width="6" height="6" rx="1"/><line x1="12" y1="8" x2="12" y2="16"/><line x1="8" y1="10" x2="9" y2="10"/><line x1="15" y1="10" x2="16" y2="10"/>
      </svg>
    </div>
    <h2>部门岗位</h2>
    <p>部门管理 · 岗位设置 · 人员分配</p>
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
