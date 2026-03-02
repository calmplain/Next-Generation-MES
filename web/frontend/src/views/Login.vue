<template>
  <div class="login-page">
    <!-- 右上角装饰光圈 -->
    <div class="login-bg-decoration"></div>
    <!-- 左下角装饰光圈 -->
    <div class="login-bg-decoration2"></div>

    <div class="login-box">
      <div class="login-header">
        <div class="login-logo-wrap">
          <svg width="32" height="32" viewBox="0 0 100 100" xmlns="http://www.w3.org/2000/svg">
            <rect width="100" height="100" rx="20" fill="#1677ff"/>
            <text x="50" y="68" font-family="Arial,sans-serif" font-size="56"
                  font-weight="bold" text-anchor="middle" fill="#ffffff">M</text>
          </svg>
        </div>
        <h1 class="login-title">Humes MES</h1>
        <p class="login-subtitle">华美斯制造执行系统</p>
      </div>

      <el-form ref="formRef" :model="form" :rules="rules" label-position="top" @keyup.enter="onSubmit">
        <el-form-item prop="userName">
          <el-input
            v-model="form.userName"
            placeholder="请输入用户名"
            size="large"
            clearable
          >
            <template #prefix>
              <svg width="15" height="15" viewBox="0 0 24 24" fill="none"
                   stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M20 21v-2a4 4 0 00-4-4H8a4 4 0 00-4 4v2"/>
                <circle cx="12" cy="7" r="4"/>
              </svg>
            </template>
          </el-input>
        </el-form-item>

        <el-form-item prop="password">
          <el-input
            v-model="form.password"
            type="password"
            placeholder="请输入密码"
            size="large"
            show-password
          >
            <template #prefix>
              <svg width="15" height="15" viewBox="0 0 24 24" fill="none"
                   stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <rect x="3" y="11" width="18" height="11" rx="2" ry="2"/>
                <path d="M7 11V7a5 5 0 0110 0v4"/>
              </svg>
            </template>
          </el-input>
        </el-form-item>

        <el-form-item>
          <el-button
            type="primary"
            size="large"
            :loading="loading"
            class="login-btn"
            @click="onSubmit"
          >
            {{ loading ? '登录中...' : '登 录' }}
          </el-button>
        </el-form-item>
      </el-form>

      <div class="login-footer">
        版权所有 © 2026 华美斯智能制造集团有限公司
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { login } from '@/api/http'

const router  = useRouter()
const formRef = ref(null)
const loading = ref(false)
const form    = reactive({ userName: '', password: '' })

const rules = {
  userName: [{ required: true, message: '请输入用户名', trigger: 'blur' }],
  password: [{ required: true, message: '请输入密码',   trigger: 'blur' }]
}

async function onSubmit() {
  const valid = await formRef.value?.validate().catch(() => false)
  if (!valid) return

  loading.value = true
  try {
    const { data } = await login({
      userName:   form.userName,
      password:   form.password,
      clientType: 'web'
    })
    const res = data?.data
    if (res?.token) {
      sessionStorage.setItem('token', res.token)
      sessionStorage.setItem('user', JSON.stringify({
        userId:   res.userId,
        userName: res.userName,
        realName: res.realName,
        role:     res.role
      }))
      ElMessage.success('登录成功')
      router.replace('/')
    }
  } catch (e) {
    ElMessage.error(e.message || '登录失败')
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
/* ── 整体背景 ─────────────────────────────────────────────── */
.login-page {
  /* 撑满 #app 的 flex 容器 */
  flex: 1;
  width: 100%;
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #001529 0%, #003a8c 55%, #1677ff 100%);
  position: relative;
  overflow: hidden;
}

/* 装饰光圈 */
.login-bg-decoration {
  position: absolute;
  width: 600px;
  height: 600px;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.04);
  top: -220px;
  right: -180px;
  pointer-events: none;
}
.login-bg-decoration2 {
  position: absolute;
  width: 400px;
  height: 400px;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.03);
  bottom: -150px;
  left: -100px;
  pointer-events: none;
}

/* ── 登录卡片 ─────────────────────────────────────────────── */
.login-box {
  width: 400px;
  background: rgba(255, 255, 255, 0.98);
  border-radius: 12px;
  padding: 44px 40px 36px;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.35);
  position: relative;
  z-index: 1;
}

/* ── 头部 Logo ────────────────────────────────────────────── */
.login-header {
  text-align: center;
  margin-bottom: 36px;
}
.login-logo-wrap {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 64px;
  height: 64px;
  background: #e8f0ff;
  border-radius: 16px;
  margin-bottom: 14px;
}
.login-title {
  font-size: 22px;
  font-weight: 700;
  color: #001529;
  margin: 0 0 6px;
  letter-spacing: 0.5px;
}
.login-subtitle {
  font-size: 13px;
  color: #8c8c8c;
  margin: 0;
}

/* ── 登录按钮 ─────────────────────────────────────────────── */
.login-btn {
  width: 100%;
  height: 44px;
  font-size: 15px;
  letter-spacing: 3px;
  border-radius: 8px;
  margin-top: 4px;
}

/* ── 底部版权 ─────────────────────────────────────────────── */
.login-footer {
  text-align: center;
  margin-top: 24px;
  font-size: 12px;
  color: #bfbfbf;
}
</style>
