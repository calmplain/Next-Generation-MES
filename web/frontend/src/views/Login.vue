<template>
  <div class="login-page">
    <!-- 右上角装饰光圈 -->
    <div class="login-bg-decoration"></div>
    <!-- 左下角装饰光圈 -->
    <div class="login-bg-decoration2"></div>

    <!-- 登录页内嵌 Toast 提示 -->
    <transition name="toast-fade">
      <div v-if="toast.show" class="login-toast" :class="`toast-${toast.type}`">
        <svg v-if="toast.type==='success'" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><path d="M22 11.08V12a10 10 0 11-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/></svg>
        <svg v-else-if="toast.type==='error'" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><line x1="15" y1="9" x2="9" y2="15"/><line x1="9" y1="9" x2="15" y2="15"/></svg>
        <svg v-else width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/></svg>
        <span>{{ toast.msg }}</span>
      </div>
    </transition>

    <!-- 登录卡片 -->
    <div class="login-box">
      <!-- 头部 Logo -->
      <div class="login-header">
        <div class="login-logo-wrap">
          <svg width="36" height="36" viewBox="0 0 100 100" xmlns="http://www.w3.org/2000/svg">
            <defs>
              <linearGradient id="logoGrad" x1="0%" y1="0%" x2="100%" y2="100%">
                <stop offset="0%" style="stop-color:#4facfe"/>
                <stop offset="100%" style="stop-color:#1677ff"/>
              </linearGradient>
            </defs>
            <rect width="100" height="100" rx="22" fill="url(#logoGrad)"/>
            <text x="50" y="68" font-family="Arial,sans-serif" font-size="54"
                  font-weight="bold" text-anchor="middle" fill="#ffffff">N</text>
          </svg>
        </div>
        <h1 class="login-title">
          <span v-for="(ch, i) in titleChars" :key="i"
                class="title-char"
                :style="{ animationDelay: `${i * 0.07}s` }">{{ ch }}</span>
        </h1>
        <p class="login-subtitle">江川科技有限公司</p>
      </div>

      <!-- Tab 切换 -->
      <div class="login-tabs">
        <button
          class="login-tab"
          :class="{ active: activeTab === 'normal' }"
          @click="switchTab('normal')">
          普通登录
        </button>
        <button
          class="login-tab"
          :class="{ active: activeTab === 'quick' }"
          @click="switchTab('quick')">
          快捷登录
        </button>
        <div class="tab-slider" :style="{ transform: activeTab === 'normal' ? 'translateX(0)' : 'translateX(100%)' }"></div>
      </div>

      <!-- 普通登录 -->
      <transition name="slide-fade" mode="out-in">
        <div v-if="activeTab === 'normal'" key="normal" class="form-wrap">
          <!-- 用户名 -->
          <div class="field-group">
            <div class="field-input-wrap">
              <svg class="field-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 21v-2a4 4 0 00-4-4H8a4 4 0 00-4 4v2"/><circle cx="12" cy="7" r="4"/></svg>
              <input v-model="normalForm.userName" class="field-input" placeholder="请输入用户名" @keyup.enter="onNormalSubmit" />
            </div>
          </div>
          <!-- 密码 -->
          <div class="field-group">
            <div class="field-input-wrap">
              <svg class="field-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="11" width="18" height="11" rx="2"/><path d="M7 11V7a5 5 0 0110 0v4"/></svg>
              <input v-model="normalForm.password" :type="showPwd ? 'text' : 'password'" class="field-input" placeholder="请输入密码" @keyup.enter="onNormalSubmit" />
              <span class="eye-toggle" @click="showPwd = !showPwd">
                <svg v-if="!showPwd" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg>
                <svg v-else viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M17.94 17.94A10.07 10.07 0 0112 20c-7 0-11-8-11-8a18.45 18.45 0 015.06-5.94"/><path d="M9.9 4.24A9.12 9.12 0 0112 4c7 0 11 8 11 8a18.5 18.5 0 01-2.16 3.19"/><line x1="1" y1="1" x2="23" y2="23"/></svg>
              </span>
            </div>
          </div>
          <!-- 验证码 -->
          <div class="field-group">
            <div class="field-input-wrap captcha-wrap">
              <svg class="field-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="3" width="18" height="18" rx="2"/><path d="M9 9l1.5 1.5L13 8m-4 4l1.5 1.5L13 12"/></svg>
              <input v-model="normalForm.captcha" class="field-input" placeholder="请输入验证码" maxlength="4" @keyup.enter="onNormalSubmit" />
              <div class="captcha-box" @click="refreshCaptcha" title="点击刷新">
                <canvas ref="captchaCanvas" width="88" height="34"></canvas>
              </div>
            </div>
          </div>
          <!-- 记住密码 & 忘记密码 -->
          <div class="login-options">
            <label class="remember-label">
              <input type="checkbox" v-model="normalForm.remember" class="remember-ck" />
              <span>记住密码</span>
            </label>
            <span class="forget-link" @click="showForgetTip = !showForgetTip">忘记密码？</span>
          </div>
          <!-- 忘记密码提示 -->
          <transition name="tip-fade">
            <div v-if="showForgetTip" class="forget-tip">
              <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/></svg>
              请联系相关部门负责人进行密码修改
            </div>
          </transition>
          <!-- 登录按钮 -->
          <button class="login-btn" :class="{ loading: normalLoading }" :disabled="normalLoading" @click="onNormalSubmit">
            <span v-if="!normalLoading">登&nbsp;&nbsp;录</span>
            <span v-else class="btn-loading-wrap">
              <svg class="spin" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><path d="M21 12a9 9 0 11-6.219-8.56"/></svg>
              登录中...
            </span>
          </button>
        </div>

        <!-- 快捷登录 -->
        <div v-else key="quick" class="form-wrap">
          <div class="field-group">
            <div class="field-input-wrap">
              <svg class="field-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 16.92v3a2 2 0 01-2.18 2 19.79 19.79 0 01-8.63-3.07A19.5 19.5 0 013.07 8.81 19.79 19.79 0 01.01 2.2 2 2 0 012 0h3a2 2 0 012 1.72c.127.96.361 1.903.7 2.81a2 2 0 01-.45 2.11L6.09 7.91a16 16 0 006 6l1.27-1.27a2 2 0 012.11-.45c.907.339 1.85.573 2.81.7A2 2 0 0122 14v2.92z"/></svg>
              <input v-model="quickForm.phone" class="field-input" placeholder="请输入手机号码" maxlength="11" @keyup.enter="onQuickSubmit" />
            </div>
          </div>
          <div class="field-group">
            <div class="field-input-wrap sms-wrap">
              <svg class="field-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M21 15a2 2 0 01-2 2H7l-4 4V5a2 2 0 012-2h14a2 2 0 012 2z"/></svg>
              <input v-model="quickForm.smsCode" class="field-input" placeholder="请输入短信验证码" maxlength="6" @keyup.enter="onQuickSubmit" />
              <button class="sms-btn" :disabled="smsCountdown > 0" @click="sendSms">
                {{ smsCountdown > 0 ? `${smsCountdown}s 后重发` : '获取验证码' }}
              </button>
            </div>
          </div>
          <button class="login-btn" :class="{ loading: quickLoading }" :disabled="quickLoading" @click="onQuickSubmit" style="margin-top:20px">
            <span v-if="!quickLoading">快&nbsp;捷&nbsp;登&nbsp;录</span>
            <span v-else class="btn-loading-wrap">
              <svg class="spin" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><path d="M21 12a9 9 0 11-6.219-8.56"/></svg>
              登录中...
            </span>
          </button>
        </div>
      </transition>

      <div class="login-footer">版权所有 © 2026 江川科技有限公司</div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, onBeforeUnmount, computed } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '@/api/http'
import { useAuthStore } from '@/stores/auth.js'

const router = useRouter()
const authStore = useAuthStore()

// ── 登录页内嵌提示（替换 ElMessage.warning，风格与登录卡片一致） ──
const toast = reactive({ show: false, msg: '', type: 'info' })
let toastTimer = null
function showToast(msg, type = 'info') {
  toast.msg = msg; toast.type = type; toast.show = true
  clearTimeout(toastTimer)
  toastTimer = setTimeout(() => { toast.show = false }, 2800)
}
// ── 标题逐字动画 ─────────────────────────────────────────────────
const TITLE = 'Next-Generation-MES'
const titleChars = computed(() => TITLE.split(''))

// ── Tab ──────────────────────────────────────────────────────────
const activeTab = ref('normal')
function switchTab(t) { activeTab.value = t; showForgetTip.value = false }

// ── 普通登录 ─────────────────────────────────────────────────────
const normalForm    = reactive({ userName: '', password: '', captcha: '', remember: false })
const showPwd       = ref(false)
const showForgetTip = ref(false)
const normalLoading = ref(false)
const captchaCanvas = ref(null)
const captchaText   = ref('')

function genCaptcha() {
  const chars = 'ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789'
  let text = ''
  for (let i = 0; i < 4; i++) text += chars[Math.floor(Math.random() * chars.length)]
  captchaText.value = text
  drawCaptcha(text)
}
function refreshCaptcha() { genCaptcha() }
function drawCaptcha(text) {
  const cv = captchaCanvas.value
  if (!cv) return
  const ctx = cv.getContext('2d')
  const W = cv.width, H = cv.height
  ctx.clearRect(0, 0, W, H)
  // 背景渐变
  const bg = ctx.createLinearGradient(0, 0, W, H)
  bg.addColorStop(0, '#e8f4ff'); bg.addColorStop(1, '#f0f7ff')
  ctx.fillStyle = bg; ctx.fillRect(0, 0, W, H)
  // 干扰线
  for (let i = 0; i < 4; i++) {
    ctx.beginPath()
    ctx.moveTo(Math.random() * W, Math.random() * H)
    ctx.lineTo(Math.random() * W, Math.random() * H)
    ctx.strokeStyle = `rgba(100,150,220,${0.2 + Math.random() * 0.3})`
    ctx.lineWidth = 1; ctx.stroke()
  }
  // 干扰点
  for (let i = 0; i < 30; i++) {
    ctx.beginPath()
    ctx.arc(Math.random() * W, Math.random() * H, 1, 0, 2 * Math.PI)
    ctx.fillStyle = `rgba(100,150,220,${0.3 + Math.random() * 0.3})`
    ctx.fill()
  }
  // 文字
  const colors = ['#1677ff','#0958d9','#389e0d','#cf1322','#7c3aed']
  for (let i = 0; i < text.length; i++) {
    ctx.save()
    ctx.font = `bold ${18 + Math.random() * 4}px Arial`
    ctx.fillStyle = colors[Math.floor(Math.random() * colors.length)]
    ctx.translate(14 + i * 18, H / 2 + 6)
    ctx.rotate((Math.random() - 0.5) * 0.5)
    ctx.fillText(text[i], 0, 0)
    ctx.restore()
  }
}

async function onNormalSubmit() {
  if (!normalForm.userName.trim()) return showToast('请输入用户名')
  if (!normalForm.password.trim()) return showToast('请输入密码')
  if (!normalForm.captcha.trim()) return showToast('请输入验证码')
  if (normalForm.captcha.toLowerCase() !== captchaText.value.toLowerCase()) {
    showToast('验证码错误，请重新输入', 'error'); genCaptcha(); normalForm.captcha = ''; return
  }
  if (normalForm.remember) {
    localStorage.setItem('savedUser', normalForm.userName)
    localStorage.setItem('savedPwd', normalForm.password)
  } else {
    localStorage.removeItem('savedUser'); localStorage.removeItem('savedPwd')
  }
  normalLoading.value = true
  try {
    const { data } = await login({ userName: normalForm.userName, password: normalForm.password, clientType: 'web' })
    // 统一响应结构：{ code, message, data: { token, userId, userName, realName, role } }
    const respCode = data?.code
    const respMsg  = data?.message || '登录失败'
    if (respCode !== 0) {
      showToast(respMsg, 'error')
      genCaptcha(); normalForm.captcha = ''
      return
    }
    // 兼容单层 {code,data:{token,...}} 和双层包装
    const inner = data?.data
    const res = inner?.token ? inner : inner?.data
    if (res?.token) {
      authStore.setLogin(res.token, { userId: res.userId, userName: res.userName, realName: res.realName, role: res.role })
      showToast('登录成功，正在跳转...', 'success')
      setTimeout(() => router.replace('/'), 800)
    } else {
      showToast('登录失败，无效的响应数据', 'error')
      genCaptcha(); normalForm.captcha = ''
    }
  } catch (e) { showToast(e.message || '登录失败，请稍后重试', 'error'); genCaptcha(); normalForm.captcha = '' }
  finally { normalLoading.value = false }
}

// ── 快捷登录 ─────────────────────────────────────────────────────
const quickForm    = reactive({ phone: '', smsCode: '' })
const quickLoading = ref(false)
const smsCountdown = ref(0)
let smsTimer = null

function sendSms() {
  if (!/^1[3-9]\d{9}$/.test(quickForm.phone)) return showToast('请输入正确的手机号码')
  showToast('验证码已发送（演示模式：123456）', 'success')
  smsCountdown.value = 60
  smsTimer = setInterval(() => { if (--smsCountdown.value <= 0) clearInterval(smsTimer) }, 1000)
}
async function onQuickSubmit() {
  if (!/^1[3-9]\d{9}$/.test(quickForm.phone)) return showToast('请输入正确的手机号码')
  if (!quickForm.smsCode.trim()) return showToast('请输入短信验证码')
  quickLoading.value = true
  try {
    await new Promise(r => setTimeout(r, 800))
    showToast('快捷登录需短信接口支持，演示环境暂不可用', 'info')
  } finally { quickLoading.value = false }
}

// ── Canvas 粒子动效 ───────────────────────────────────────────────
onMounted(() => {
  genCaptcha()
  // 恢复记住的账号密码
  const su = localStorage.getItem('savedUser'), sp = localStorage.getItem('savedPwd')
  if (su && sp) { normalForm.userName = su; normalForm.password = sp; normalForm.remember = true }
})
onBeforeUnmount(() => {
  clearInterval(smsTimer)
})
</script>

<style scoped>
/* ── 整体 ─────────────────────────────────────────────────────── */
.login-page {
  flex: 1; width: 100%; min-height: 100vh;
  display: flex; align-items: center; justify-content: center;
  background: linear-gradient(135deg, #001529 0%, #003a8c 55%, #1677ff 100%);
  position: relative; overflow: hidden;
}
/* 装饰光圈 */
.login-bg-decoration {
  position: absolute; width: 600px; height: 600px; border-radius: 50%;
  background: rgba(255,255,255,0.04); top: -220px; right: -180px; pointer-events: none;
}
.login-bg-decoration2 {
  position: absolute; width: 400px; height: 400px; border-radius: 50%;
  background: rgba(255,255,255,0.03); bottom: -150px; left: -100px; pointer-events: none;
}

/* ── 登录卡片 ─────────────────────────────────────────────────── */
.login-box {
  width: 400px;
  background: rgba(255,255,255,0.97);
  border-radius: 16px;
  padding: 40px 38px 32px;
  box-shadow: 0 24px 80px rgba(0,0,0,0.45), 0 0 0 1px rgba(255,255,255,0.08);
  position: relative; z-index: 1;
  animation: boxIn .5s cubic-bezier(.22,1,.36,1) both;
}
@keyframes boxIn { from { opacity:0; transform:translateY(28px) scale(0.96); } to { opacity:1; transform:translateY(0) scale(1); } }

/* ── 头部 ─────────────────────────────────────────────────────── */
.login-header { text-align: center; margin-bottom: 28px; }
.login-logo-wrap {
  display: inline-flex; align-items: center; justify-content: center;
  width: 68px; height: 68px; background: linear-gradient(135deg, #e8f4ff, #dceeff);
  border-radius: 18px; margin-bottom: 14px;
  box-shadow: 0 4px 16px rgba(22,119,255,0.2);
  animation: logoFloat 4s ease-in-out infinite;
}
@keyframes logoFloat { 0%,100%{transform:translateY(0)} 50%{transform:translateY(-5px)} }

.login-title {
  font-size: 20px; font-weight: 800; color: #001529;
  margin: 0 0 6px; letter-spacing: 1px; display: flex; justify-content: center; flex-wrap: wrap;
}
.title-char {
  display: inline-block;
  animation: charIn .5s cubic-bezier(.22,1,.36,1) both;
}
@keyframes charIn { from { opacity:0; transform:translateY(-12px); } to { opacity:1; transform:translateY(0); } }

.login-subtitle { font-size: 12.5px; color: #8c8c8c; margin: 0; letter-spacing: 0.5px; }

/* ── Tab ─────────────────────────────────────────────────────── */
.login-tabs {
  display: flex; position: relative;
  background: #f0f5ff; border-radius: 8px; padding: 3px;
  margin-bottom: 22px; gap: 0;
}
.login-tab {
  flex: 1; padding: 8px 0; font-size: 13.5px; font-weight: 600;
  color: #8c8c8c; background: transparent; border: none; cursor: pointer;
  border-radius: 6px; position: relative; z-index: 1; transition: color .2s;
  font-family: inherit;
}
.login-tab.active { color: #1677ff; }
.tab-slider {
  position: absolute; top: 3px; left: 3px; bottom: 3px;
  width: calc(50% - 3px);
  background: #fff; border-radius: 6px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
  transition: transform .25s cubic-bezier(.22,1,.36,1);
  z-index: 0;
}

/* ── 表单过渡 ─────────────────────────────────────────────────── */
.slide-fade-enter-active { transition: all .25s ease; }
.slide-fade-leave-active { transition: all .2s ease; }
.slide-fade-enter-from { opacity: 0; transform: translateX(16px); }
.slide-fade-leave-to   { opacity: 0; transform: translateX(-16px); }

/* ── 字段 ─────────────────────────────────────────────────────── */
.form-wrap { display: flex; flex-direction: column; gap: 14px; }
.field-group {}
.field-input-wrap {
  display: flex; align-items: center;
  border: 1.5px solid #e4e8f0; border-radius: 8px;
  background: #f7faff; padding: 0 12px; height: 44px;
  transition: border-color .15s, box-shadow .15s;
}
.field-input-wrap:focus-within {
  border-color: #1677ff; background: #fff;
  box-shadow: 0 0 0 3px rgba(22,119,255,0.12);
}
.field-icon { width: 16px; height: 16px; flex-shrink: 0; color: #aab0c0; margin-right: 8px; }
.field-input {
  flex: 1; border: none; background: transparent; outline: none;
  font-size: 13.5px; color: #1d2739; font-family: inherit;
}
.field-input::placeholder { color: #bdc3d0; }
.eye-toggle {
  width: 18px; height: 18px; cursor: pointer; color: #aab0c0; flex-shrink: 0;
  display: flex; align-items: center; transition: color .15s;
}
.eye-toggle:hover { color: #1677ff; }
.eye-toggle svg { width: 100%; height: 100%; }

/* 验证码 */
.captcha-wrap { padding-right: 0; }
.captcha-box {
  flex-shrink: 0; height: 36px; border-left: 1px solid #e4e8f0;
  border-radius: 0 6px 6px 0; overflow: hidden; cursor: pointer;
  display: flex; align-items: center;
}
.captcha-box canvas { display: block; }

/* 短信 */
.sms-wrap { padding-right: 0; }
.sms-btn {
  flex-shrink: 0; height: 36px; padding: 0 12px;
  border: none; border-left: 1px solid #e4e8f0;
  background: transparent; color: #1677ff; font-size: 12.5px;
  font-weight: 600; cursor: pointer; white-space: nowrap; font-family: inherit;
  transition: background .15s; border-radius: 0 6px 6px 0;
}
.sms-btn:hover:not(:disabled) { background: #f0f5ff; }
.sms-btn:disabled { color: #aab0c0; cursor: not-allowed; }

/* 记住密码 & 忘记 */
.login-options { display: flex; align-items: center; justify-content: space-between; }
.remember-label { display: flex; align-items: center; gap: 6px; font-size: 12.5px; color: #595959; cursor: pointer; }
.remember-ck { accent-color: #1677ff; width: 14px; height: 14px; cursor: pointer; }
.forget-link { font-size: 12.5px; color: #1677ff; cursor: pointer; transition: opacity .15s; }
.forget-link:hover { opacity: .75; }

/* 忘记密码提示 */
.forget-tip {
  display: flex; align-items: center; gap: 7px;
  background: #fff7e6; border: 1px solid #ffd591;
  border-radius: 7px; padding: 9px 12px;
  font-size: 12.5px; color: #d46b08; font-weight: 500;
}
.forget-tip svg { width: 15px; height: 15px; flex-shrink: 0; }
.tip-fade-enter-active { transition: all .25s ease; }
.tip-fade-leave-active { transition: all .2s ease; }
.tip-fade-enter-from, .tip-fade-leave-to { opacity: 0; transform: translateY(-6px); }

/* ── 登录按钮 ─────────────────────────────────────────────────── */
.login-btn {
  width: 100%; height: 44px; border: none; border-radius: 8px;
  background: linear-gradient(90deg, #1677ff 0%, #4facfe 100%);
  color: #fff; font-size: 15px; font-weight: 700; letter-spacing: 3px;
  cursor: pointer; transition: all .2s; font-family: inherit;
  box-shadow: 0 4px 16px rgba(22,119,255,0.35);
}
.login-btn:hover:not(:disabled) { opacity: .9; box-shadow: 0 6px 20px rgba(22,119,255,0.45); transform: translateY(-1px); }
.login-btn:active:not(:disabled) { transform: translateY(0); }
.login-btn.loading, .login-btn:disabled { opacity: .7; cursor: not-allowed; transform: none; }
.btn-loading-wrap { display: flex; align-items: center; justify-content: center; gap: 8px; }
.spin { width: 16px; height: 16px; animation: spin .8s linear infinite; }
@keyframes spin { to { transform: rotate(360deg); } }

/* ── 底部 ─────────────────────────────────────────────────────── */
.login-footer { text-align: center; margin-top: 24px; font-size: 11.5px; color: #bfbfbf; }

/* ── 登录页 Toast 提示 ──────────────────────────────────────────── */
.login-toast {
  position: fixed; top: 28px; left: 50%; transform: translateX(-50%);
  display: inline-flex; align-items: center; gap: 8px;
  padding: 11px 22px; border-radius: 50px;
  font-size: 14px; font-weight: 600;
  backdrop-filter: blur(16px); -webkit-backdrop-filter: blur(16px);
  box-shadow: 0 8px 32px rgba(0,0,0,0.18);
  z-index: 9999; white-space: nowrap; pointer-events: none;
  letter-spacing: .3px;
}
.toast-info {
  background: rgba(22,119,255,0.88);
  color: #fff; border: 1px solid rgba(255,255,255,0.2);
}
.toast-success {
  background: rgba(16,185,129,0.90);
  color: #fff; border: 1px solid rgba(255,255,255,0.2);
}
.toast-error {
  background: rgba(239,68,68,0.90);
  color: #fff; border: 1px solid rgba(255,255,255,0.2);
}
.toast-fade-enter-active { animation: toastIn .28s cubic-bezier(.22,1,.36,1); }
.toast-fade-leave-active { animation: toastOut .22s ease forwards; }
@keyframes toastIn  { from { opacity:0; transform:translateX(-50%) translateY(-14px) scale(.94); } to { opacity:1; transform:translateX(-50%) translateY(0) scale(1); } }
@keyframes toastOut { from { opacity:1; transform:translateX(-50%) translateY(0) scale(1); } to { opacity:0; transform:translateX(-50%) translateY(-8px) scale(.96); } }
</style>
