/**
 * 权限管理工具
 * 统一处理 APP 端（Android/iOS）运行时权限申请
 * 以及小程序端的 scope 授权
 */

// Android 权限常量
const ANDROID_PERMISSIONS = {
	CAMERA: 'android.permission.CAMERA',
	RECORD_AUDIO: 'android.permission.RECORD_AUDIO',
	READ_EXTERNAL_STORAGE: 'android.permission.READ_EXTERNAL_STORAGE',
	WRITE_EXTERNAL_STORAGE: 'android.permission.WRITE_EXTERNAL_STORAGE',
	ACCESS_FINE_LOCATION: 'android.permission.ACCESS_FINE_LOCATION',
	ACCESS_COARSE_LOCATION: 'android.permission.ACCESS_COARSE_LOCATION',
}

// 权限类型 -> 所需 Android 权限映射
const PERMISSION_MAP = {
	camera: [ANDROID_PERMISSIONS.CAMERA],
	record: [ANDROID_PERMISSIONS.RECORD_AUDIO],
	album: [ANDROID_PERMISSIONS.READ_EXTERNAL_STORAGE],
	storage: [ANDROID_PERMISSIONS.READ_EXTERNAL_STORAGE, ANDROID_PERMISSIONS.WRITE_EXTERNAL_STORAGE],
	location: [ANDROID_PERMISSIONS.ACCESS_FINE_LOCATION, ANDROID_PERMISSIONS.ACCESS_COARSE_LOCATION],
}

// 权限类型 -> 中文描述
const PERMISSION_LABELS = {
	camera: '相机',
	record: '麦克风',
	album: '相册',
	storage: '存储',
	location: '定位',
}

// 权限类型 -> 小程序 scope
const WX_SCOPE_MAP = {
	camera: 'scope.camera',
	record: 'scope.record',
	album: 'scope.writePhotosAlbum',
	location: 'scope.userLocation',
}

/**
 * 检查并请求权限（主入口）
 * @param {string} type - 权限类型: 'camera' | 'record' | 'album' | 'storage' | 'location'
 * @returns {Promise<boolean>} 是否获得权限
 */
export function requestPermission(type) {
	return new Promise((resolve) => {
		// #ifdef APP-PLUS
		requestAppPermission(type).then(resolve)
		// #endif

		// #ifdef MP-WEIXIN
		requestWxPermission(type).then(resolve)
		// #endif

		// #ifdef H5
		// H5 端部分权限由浏览器自动弹窗
		resolve(true)
		// #endif
	})
}

/**
 * 批量检查并请求多个权限
 * @param {string[]} types - 权限类型数组
 * @returns {Promise<boolean>} 是否全部获得
 */
export function requestPermissions(types) {
	return new Promise(async (resolve) => {
		for (let i = 0; i < types.length; i++) {
			const ok = await requestPermission(types[i])
			if (!ok) {
				resolve(false)
				return
			}
		}
		resolve(true)
	})
}

/**
 * APP 端请求权限（Android）
 */
function requestAppPermission(type) {
	return new Promise((resolve) => {
		try {
			if (typeof plus === 'undefined') {
				resolve(true)
				return
			}

			// Android 平台
			if (plus.os.name === 'Android') {
				const permissions = PERMISSION_MAP[type] || []
				if (permissions.length === 0) {
					resolve(true)
					return
				}

				// 先检查是否已有权限
				const allGranted = permissions.every(p => {
					try {
						const main = plus.android.runtimeMainActivity()
						const ActivityCompat = plus.android.importClass('androidx.core.app.ActivityCompat')
						const PackageManager = plus.android.importClass('android.content.pm.PackageManager')
						const result = ActivityCompat.checkSelfPermission(main, p)
						return result === PackageManager.PERMISSION_GRANTED
					} catch(e) {
						return false
					}
				})

				if (allGranted) {
					resolve(true)
					return
				}

				// 请求权限
				plus.android.requestPermissions(
					permissions,
					(result) => {
						// result.granted: 已授权的权限列表
						// result.deniedPresent: 拒绝的权限列表
						// result.deniedAlways: 永久拒绝的权限列表
						if (result.deniedAlways && result.deniedAlways.length > 0) {
							// 永久拒绝 -> 引导用户去设置
							showPermissionDialog(type)
							resolve(false)
						} else if (result.deniedPresent && result.deniedPresent.length > 0) {
							// 本次拒绝
							uni.showToast({
								title: '需要' + (PERMISSION_LABELS[type] || '') + '权限才能使用此功能',
								icon: 'none',
								duration: 2000,
							})
							resolve(false)
						} else {
							// 授权成功
							resolve(true)
						}
					},
					(err) => {
						console.warn('requestPermissions error:', err)
						resolve(false)
					}
				)
				return
			}

			// iOS 平台：系统会自动弹窗请求权限
			if (plus.os.name === 'iOS') {
				// iOS 的权限在首次使用时自动弹窗
				// 如果被拒绝过，需要引导去设置
				const iosType = getIOSPermissionType(type)
				if (iosType !== null) {
					const status = checkIOSPermission(iosType)
					if (status === 'authorized' || status === 'notDetermined') {
						resolve(true)
					} else {
						showPermissionDialog(type)
						resolve(false)
					}
				} else {
					resolve(true)
				}
				return
			}

			resolve(true)
		} catch(e) {
			console.warn('requestAppPermission error:', e)
			// 出错时默认放行，让系统自己处理
			resolve(true)
		}
	})
}

/**
 * iOS 权限类型映射
 */
function getIOSPermissionType(type) {
	const map = {
		camera: 'camera',
		record: 'record',
		album: 'photoLibrary',
		location: 'location',
	}
	return map[type] || null
}

/**
 * 检查 iOS 权限状态
 */
function checkIOSPermission(iosType) {
	try {
		if (iosType === 'camera') {
			const AVCaptureDevice = plus.ios.importClass('AVCaptureDevice')
			const status = AVCaptureDevice.authorizationStatusForMediaType('vide')
			// 0: NotDetermined, 1: Restricted, 2: Denied, 3: Authorized
			if (status === 3) return 'authorized'
			if (status === 0) return 'notDetermined'
			return 'denied'
		}
		if (iosType === 'record') {
			const AVAudioSession = plus.ios.importClass('AVAudioSession')
			const session = AVAudioSession.sharedInstance()
			const permission = session.recordPermission()
			// 0x756E6474: undetermined, 0x64656E79: denied, 0x67726E74: granted
			if (permission === 0x67726E74) return 'authorized'
			if (permission === 0x756E6474) return 'notDetermined'
			return 'denied'
		}
		if (iosType === 'photoLibrary') {
			const PHPhotoLibrary = plus.ios.importClass('PHPhotoLibrary')
			const status = PHPhotoLibrary.authorizationStatus()
			if (status === 3) return 'authorized'
			if (status === 0) return 'notDetermined'
			return 'denied'
		}
	} catch(e) {
		return 'notDetermined'
	}
	return 'notDetermined'
}

/**
 * 微信小程序端请求权限
 */
function requestWxPermission(type) {
	return new Promise((resolve) => {
		const scope = WX_SCOPE_MAP[type]
		if (!scope) {
			resolve(true)
			return
		}

		uni.getSetting({
			success: (res) => {
				if (res.authSetting[scope]) {
					// 已授权
					resolve(true)
				} else if (res.authSetting[scope] === false) {
					// 已拒绝 -> 引导用户去设置
					showPermissionDialog(type)
					resolve(false)
				} else {
					// 未决定 -> 请求授权
					uni.authorize({
						scope: scope,
						success: () => resolve(true),
						fail: () => {
							uni.showToast({
								title: '需要' + (PERMISSION_LABELS[type] || '') + '权限',
								icon: 'none',
							})
							resolve(false)
						},
					})
				}
			},
			fail: () => resolve(true),
		})
	})
}

/**
 * 弹窗引导用户去系统设置开启权限
 */
function showPermissionDialog(type) {
	const label = PERMISSION_LABELS[type] || '相关'
	uni.showModal({
		title: '权限申请',
		content: '需要您授权' + label + '权限才能正常使用此功能。请前往系统设置开启权限。',
		confirmText: '去设置',
		cancelText: '取消',
		success: (res) => {
			if (res.confirm) {
				// #ifdef APP-PLUS
				try {
					if (plus.os.name === 'Android') {
						const main = plus.android.runtimeMainActivity()
						const Intent = plus.android.importClass('android.content.Intent')
						const Settings = plus.android.importClass('android.provider.Settings')
						const Uri = plus.android.importClass('android.net.Uri')
						const intent = new Intent(Settings.ACTION_APPLICATION_DETAILS_SETTINGS)
						intent.setData(Uri.parse('package:' + plus.runtime.appid))
						main.startActivity(intent)
					} else if (plus.os.name === 'iOS') {
						const UIApplication = plus.ios.importClass('UIApplication')
						const app = UIApplication.sharedApplication()
						const NSURL = plus.ios.importClass('NSURL')
						const url = NSURL.URLWithString('app-settings:')
						app.openURL(url)
					}
				} catch(e) {
					// 打开设置失败，使用 uni-app 的方式
					uni.openSetting && uni.openSetting()
				}
				// #endif
				// #ifdef MP-WEIXIN
				uni.openSetting()
				// #endif
			}
		},
	})
}

/**
 * 快捷方法：请求相机权限
 */
export function requestCamera() {
	return requestPermission('camera')
}

/**
 * 快捷方法：请求录音权限
 */
export function requestRecord() {
	return requestPermission('record')
}

/**
 * 快捷方法：请求相册权限
 */
export function requestAlbum() {
	return requestPermission('album')
}

/**
 * 快捷方法：请求相机+相册权限（拍照/选图常用）
 */
export function requestCameraAndAlbum() {
	return requestPermissions(['camera', 'album'])
}

/**
 * 快捷方法：请求录音+相机权限（语音+拍照）
 */
export function requestRecordAndCamera() {
	return requestPermissions(['record', 'camera'])
}

export default {
	requestPermission,
	requestPermissions,
	requestCamera,
	requestRecord,
	requestAlbum,
	requestCameraAndAlbum,
	requestRecordAndCamera,
}
