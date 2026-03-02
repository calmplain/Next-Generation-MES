<template>
<div class="ph-page">
  <div class="ph-card">
    <div class="ph-icon" style="background:var(--primary-light)">
      <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke="var(--primary)" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><line x1="22" y1="2" x2="11" y2="13"/><polygon points="22 2 15 22 11 13 2 9 22 2"/></svg>
    </div>
    <h2>DNC 程序下发</h2>
    <p>向指定设备/通道下发 NC 程序，支持单台下发与批量下发</p>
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
