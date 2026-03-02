<template>
<div class="ph-page">
  <div class="ph-card">
    <div class="ph-icon" style="background:var(--warning-light)">
      <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="var(--warning)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8z"/><polyline points="14 2 14 8 20 8"/><line x1="16" y1="13" x2="8" y2="13"/><line x1="16" y1="17" x2="8" y2="17"/><polyline points="10 9 9 9 8 9"/></svg>
    </div>
    <h2>程序变化报表</h2>
    <p>统计分析 NC 程序的变更频率、修改内容，支持导出 Excel 报表</p>
    <span class="dev-badge">开发中</span>
  </div>
</div>
</template>
<style scoped>
.ph-page { display:flex; align-items:center; justify-content:center; min-height:400px; }
.ph-card { text-align:center; }
.ph-icon { width:72px; height:72px; border-radius:20px; display:flex; align-items:center; justify-content:center; margin:0 auto 16px; }
h2 { font-size:20px; font-weight:700; color:var(--text-primary); margin-bottom:6px; }
p  { font-size:13px; color:var(--text-secondary); max-width:320px; line-height:1.6; }
.dev-badge { display:inline-block; margin-top:16px; padding:4px 14px; border-radius:20px; background:var(--warning-light); color:var(--warning); font-size:12px; font-weight:700; }
</style>
