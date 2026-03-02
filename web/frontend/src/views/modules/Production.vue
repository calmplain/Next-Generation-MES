<template>
<div class="module-page">
  <div class="module-placeholder">
    <div class="mp-icon" style="background:var(--success-light)">
      <svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="var(--success)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
        <path d="M3 21h18"/><path d="M5 21V7l7-4 7 4v14"/><path d="M9 21v-6h6v6"/><rect x="10" y="9" width="4" height="4"/>
      </svg>
    </div>
    <h2>生产管理</h2>
    <p>工单管理 · 生产排程 · 产量统计</p>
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
