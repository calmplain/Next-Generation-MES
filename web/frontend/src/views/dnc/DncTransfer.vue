<template>
<div class="ph-page">
  <div class="ph-card">
    <div class="ph-icon" style="background:var(--teal-light)">
      <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="var(--teal)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polyline points="17 1 21 5 17 9"/><path d="M3 11V9a4 4 0 014-4h14"/><polyline points="7 23 3 19 7 15"/><path d="M21 13v2a4 4 0 01-4 4H3"/></svg>
    </div>
    <h2>程序传输与回</h2>
    <p>实时监控 DNC 程序传输状态，支持设备程序回传至服务器</p>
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
