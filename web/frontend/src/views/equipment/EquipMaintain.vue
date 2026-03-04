<template>
<div class="module-page">
  <div class="module-placeholder">
    <div class="mp-icon" style="background:var(--success-light)">
      <svg width="32" height="32" viewBox="0 0 24 24" fill="none" stroke="var(--success)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
        <path d="M9 11l3 3L22 4"/><path d="M21 12v7a2 2 0 01-2 2H5a2 2 0 01-2-2V5a2 2 0 012-2h11"/>
      </svg>
    </div>
    <h2>设备保养</h2>
    <p>保养计划 · 保养记录</p>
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
