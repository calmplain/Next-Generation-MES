<template>
  <Teleport to="body">
    <Transition name="confirm-fade">
      <div v-if="state.visible" class="cm-mask" @click.self="onCancel">
        <div class="cm-box" role="dialog" :aria-label="state.title">
          <!-- 头部 -->
          <div class="cm-hd">
            <span class="cm-title">{{ state.title }}</span>
            <button class="cm-x" @click="onCancel" aria-label="关闭">
              <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
            </button>
          </div>

          <!-- 正文 -->
          <div class="cm-bd">
            <!-- 图标 -->
            <div :class="['cm-icon', 'ci-' + state.type]">
              <!-- warning -->
              <svg v-if="state.type === 'warning'" width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M10.29 3.86L1.82 18a2 2 0 001.71 3h16.94a2 2 0 001.71-3L13.71 3.86a2 2 0 00-3.42 0z"/>
                <line x1="12" y1="9" x2="12" y2="13"/><line x1="12" y1="17" x2="12.01" y2="17"/>
              </svg>
              <!-- danger -->
              <svg v-else-if="state.type === 'danger'" width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <circle cx="12" cy="12" r="10"/>
                <line x1="15" y1="9" x2="9" y2="15"/><line x1="9" y1="9" x2="15" y2="15"/>
              </svg>
              <!-- info -->
              <svg v-else width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/>
              </svg>
            </div>
            <!-- 文本 -->
            <p class="cm-msg">{{ state.message }}</p>
          </div>

          <!-- 底部按钮 -->
          <div class="cm-ft">
            <button class="cm-btn cm-cancel" @click="onCancel">{{ state.cancelText }}</button>
            <button :class="['cm-btn', 'cm-ok', 'cm-ok-' + state.type]" @click="onConfirm">{{ state.confirmText }}</button>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup>
import { useConfirmState } from '@/composables/useConfirm.js'
const state = useConfirmState()

function onConfirm() {
  state.visible = false
  state.resolve?.()
}
function onCancel() {
  state.visible = false
  state.reject?.()
}
</script>

<style scoped>
.cm-mask {
  position: fixed; inset: 0; z-index: 9000;
  display: flex; align-items: center; justify-content: center;
  background: rgba(0, 0, 0, .38);
  backdrop-filter: blur(3px);
}

.cm-box {
  background: var(--card-bg);
  border-radius: var(--rlg);
  width: 100%; max-width: 400px;
  box-shadow: 0 24px 64px rgba(0, 0, 0, .22), 0 0 0 1px var(--border);
  overflow: hidden;
}

/* 头部 */
.cm-hd {
  padding: 16px 18px 14px;
  display: flex; align-items: center; justify-content: space-between;
  border-bottom: 1px solid var(--border);
}
.cm-title { font-size: 15px; font-weight: 700; color: var(--text-primary); }
.cm-x {
  width: 28px; height: 28px; border: none; background: transparent;
  border-radius: 7px; color: var(--text-muted); cursor: pointer;
  display: flex; align-items: center; justify-content: center;
  transition: background .15s, color .15s;
}
.cm-x:hover { background: var(--bg); color: var(--danger); }

/* 正文 */
.cm-bd {
  padding: 22px 22px 18px;
  display: flex; align-items: flex-start; gap: 14px;
}
.cm-icon {
  width: 42px; height: 42px; border-radius: 12px;
  display: flex; align-items: center; justify-content: center; flex-shrink: 0;
}
.ci-warning { background: var(--warning-light); color: var(--warning); }
.ci-danger  { background: #FEE2E2;              color: var(--danger);  }
.ci-info    { background: var(--primary-light); color: var(--primary); }

.cm-msg {
  font-size: 13.5px; line-height: 1.65; color: var(--text-secondary);
  margin: 0; padding-top: 9px;
}

/* 底部 */
.cm-ft {
  padding: 14px 18px 16px;
  display: flex; justify-content: flex-end; gap: 8px;
  border-top: 1px solid var(--border);
}
.cm-btn {
  display: inline-flex; align-items: center; padding: 8px 20px;
  border-radius: var(--rsm); font-size: 13px; font-weight: 600;
  cursor: pointer; border: 1.5px solid transparent;
  transition: all .15s; font-family: inherit;
}
.cm-cancel {
  background: var(--card-bg); color: var(--text-secondary);
  border-color: var(--border);
}
.cm-cancel:hover { color: var(--primary); border-color: var(--primary); background: var(--primary-light); }

.cm-ok-warning {
  background: var(--warning); color: #fff; border-color: var(--warning);
}
.cm-ok-warning:hover { opacity: .88; box-shadow: 0 2px 8px rgba(245,158,11,.35); }

.cm-ok-danger {
  background: var(--danger); color: #fff; border-color: var(--danger);
}
.cm-ok-danger:hover { opacity: .88; box-shadow: 0 2px 8px rgba(239,68,68,.35); }

.cm-ok-info {
  background: var(--primary); color: #fff; border-color: var(--primary);
}
.cm-ok-info:hover { opacity: .88; box-shadow: 0 2px 8px rgba(59,91,252,.3); }

/* 动画 */
.confirm-fade-enter-active { transition: opacity .18s ease; }
.confirm-fade-enter-active .cm-box { animation: cm-in .22s ease; }
.confirm-fade-leave-active { transition: opacity .14s; }
.confirm-fade-enter-from,
.confirm-fade-leave-to { opacity: 0; }
@keyframes cm-in {
  from { transform: scale(.93) translateY(-8px); opacity: 0; }
  to   { transform: scale(1)   translateY(0);    opacity: 1; }
}
</style>
