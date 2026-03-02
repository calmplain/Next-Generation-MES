import { reactive } from 'vue'

const state = reactive({
  visible: false,
  title: '',
  message: '',
  type: 'warning',        // warning | danger | info
  confirmText: '确定',
  cancelText: '取消',
  resolve: null,
  reject: null,
})

export function useConfirmState() {
  return state
}

export function useConfirm() {
  function confirm({ title = '操作确认', message = '确定执行此操作？', type = 'warning', confirmText = '确定', cancelText = '取消' } = {}) {
    return new Promise((resolve, reject) => {
      state.title       = title
      state.message     = message
      state.type        = type
      state.confirmText = confirmText
      state.cancelText  = cancelText
      state.resolve     = resolve
      state.reject      = reject
      state.visible     = true
    })
  }
  return { confirm }
}
