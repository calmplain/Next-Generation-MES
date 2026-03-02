<template>
<div class="ph-page">
  <div class="ph-card">
    <div class="ph-icon" style="background:var(--purple-light)">
      <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="var(--purple)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg>
    </div>
    <h2>程序变化追踪</h2>
    <p>记录 NC 程序每次变更的差异对比，追踪版本历史与操作人员</p>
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
