using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using NatML;
using NatML.Features;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;
using VideoKit.AI;
using VideoKit.Devices;
using VideoKit.Devices.Outputs;

namespace VideoKit
{
	// Token: 0x0200000F RID: 15
	public sealed class VideoKitCameraManager : VideoKitDeviceManager<CameraDevice>
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004340 File Offset: 0x00002540
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00004398 File Offset: 0x00002598
		public unsafe override CameraDevice device
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_get_device_Public_Virtual_get_CameraDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CameraDevice>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109397, XrefRangeEnd = 1109404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_set_device_Public_Virtual_set_Void_CameraDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000043F4 File Offset: 0x000025F4
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00004444 File Offset: 0x00002644
		public unsafe VideoKitCameraManager.Facing facing
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_get_facing_Public_get_Facing_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109404, XrefRangeEnd = 1109405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_set_facing_Public_set_Void_Facing_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00004498 File Offset: 0x00002698
		public unsafe CameraImage image
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_get_image_Public_get_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new CameraImage(intPtr);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000044E4 File Offset: 0x000026E4
		public unsafe Texture texture
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1109407, RefRangeEnd = 1109411, XrefRangeStart = 1109405, XrefRangeEnd = 1109407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_get_texture_Public_get_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000453C File Offset: 0x0000273C
		public unsafe NativeArray<byte> pixelBuffer
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109411, XrefRangeEnd = 1109416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_get_pixelBuffer_Public_get_NativeArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<byte>(intPtr);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00004588 File Offset: 0x00002788
		public unsafe MLImageFeature imageFeature
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109416, XrefRangeEnd = 1109422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_get_imageFeature_Public_get_MLImageFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLImageFeature>(intPtr3) : null;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000045E0 File Offset: 0x000027E0
		public unsafe Texture2D humanTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_get_humanTexture_Public_get_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00004638 File Offset: 0x00002838
		public unsafe override bool running
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 678427, RefRangeEnd = 678438, XrefRangeStart = 678427, XrefRangeEnd = 678438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_get_running_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004688 File Offset: 0x00002888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109422, XrefRangeEnd = 1109427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnCameraImage(Action<CameraImage> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_add_OnCameraImage_Public_add_Void_Action_1_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000046E4 File Offset: 0x000028E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109427, XrefRangeEnd = 1109432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnCameraImage(Action<CameraImage> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_remove_OnCameraImage_Public_rem_Void_Action_1_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004740 File Offset: 0x00002940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109432, XrefRangeEnd = 1109442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task StartRunning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_StartRunning_Public_Virtual_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004798 File Offset: 0x00002998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109442, XrefRangeEnd = 1109443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StopRunning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000047DC File Offset: 0x000029DC
		public unsafe ValueTuple<int, int> frameSize
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109443, XrefRangeEnd = 1109451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_get_frameSize_Private_get_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<int, int>(intPtr);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004828 File Offset: 0x00002A28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109451, XrefRangeEnd = 1109457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000486C File Offset: 0x00002A6C
		[CallerCount(0)]
		public unsafe void UpdateCameraImage(CameraImage image)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(image));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_UpdateCameraImage_Private_Void_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000048CC File Offset: 0x00002ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109457, XrefRangeEnd = 1109470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCameraTexture(TextureOutput output)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(output);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_OnCameraTexture_Private_Void_TextureOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004928 File Offset: 0x00002B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109470, XrefRangeEnd = 1109471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCameraTexture(RenderTextureOutput output)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(output);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_OnCameraTexture_Private_Void_RenderTextureOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004984 File Offset: 0x00002B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109471, XrefRangeEnd = 1109472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000049C8 File Offset: 0x00002BC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1109477, RefRangeEnd = 1109479, XrefRangeStart = 1109472, XrefRangeEnd = 1109477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<int, int> GetPreviewSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_GetPreviewSize_Internal_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<int, int>(intPtr);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004A14 File Offset: 0x00002C14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1109496, RefRangeEnd = 1109498, XrefRangeStart = 1109479, XrefRangeEnd = 1109496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraDevice GetDefaultCameraDevice(VideoKitCameraManager.Facing facing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref facing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr_GetDefaultCameraDevice_Private_CameraDevice_Facing_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CameraDevice>(intPtr3) : null;
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004A7C File Offset: 0x00002C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109498, XrefRangeEnd = 1109507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoKitCameraManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004AC8 File Offset: 0x00002CC8
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKitCameraManager()
		{
			Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit", "VideoKitCameraManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr);
			VideoKitCameraManager.NativeFieldInfoPtr_capabilities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "capabilities");
			VideoKitCameraManager.NativeFieldInfoPtr_playOnAwake = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "playOnAwake");
			VideoKitCameraManager.NativeFieldInfoPtr__facing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "_facing");
			VideoKitCameraManager.NativeFieldInfoPtr_resolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "resolution");
			VideoKitCameraManager.NativeFieldInfoPtr_frameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "frameRate");
			VideoKitCameraManager.NativeFieldInfoPtr_focusMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "focusMode");
			VideoKitCameraManager.NativeFieldInfoPtr_exposureMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "exposureMode");
			VideoKitCameraManager.NativeFieldInfoPtr_OnCameraFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "OnCameraFrame");
			VideoKitCameraManager.NativeFieldInfoPtr_OnCameraImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "OnCameraImage");
			VideoKitCameraManager.NativeFieldInfoPtr_devices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "devices");
			VideoKitCameraManager.NativeFieldInfoPtr__device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "_device");
			VideoKitCameraManager.NativeFieldInfoPtr_output = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "output");
			VideoKitCameraManager.NativeFieldInfoPtr_matteKit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "matteKit");
			VideoKitCameraManager.NativeFieldInfoPtr_matteKitConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "matteKitConfiguration");
			VideoKitCameraManager.NativeMethodInfoPtr_get_device_Public_Virtual_get_CameraDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663338);
			VideoKitCameraManager.NativeMethodInfoPtr_set_device_Public_Virtual_set_Void_CameraDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663339);
			VideoKitCameraManager.NativeMethodInfoPtr_get_facing_Public_get_Facing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663340);
			VideoKitCameraManager.NativeMethodInfoPtr_set_facing_Public_set_Void_Facing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663341);
			VideoKitCameraManager.NativeMethodInfoPtr_get_image_Public_get_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663342);
			VideoKitCameraManager.NativeMethodInfoPtr_get_texture_Public_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663343);
			VideoKitCameraManager.NativeMethodInfoPtr_get_pixelBuffer_Public_get_NativeArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663344);
			VideoKitCameraManager.NativeMethodInfoPtr_get_imageFeature_Public_get_MLImageFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663345);
			VideoKitCameraManager.NativeMethodInfoPtr_get_humanTexture_Public_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663346);
			VideoKitCameraManager.NativeMethodInfoPtr_get_running_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663347);
			VideoKitCameraManager.NativeMethodInfoPtr_add_OnCameraImage_Public_add_Void_Action_1_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663348);
			VideoKitCameraManager.NativeMethodInfoPtr_remove_OnCameraImage_Public_rem_Void_Action_1_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663349);
			VideoKitCameraManager.NativeMethodInfoPtr_StartRunning_Public_Virtual_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663350);
			VideoKitCameraManager.NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663351);
			VideoKitCameraManager.NativeMethodInfoPtr_get_frameSize_Private_get_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663352);
			VideoKitCameraManager.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663353);
			VideoKitCameraManager.NativeMethodInfoPtr_UpdateCameraImage_Private_Void_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663354);
			VideoKitCameraManager.NativeMethodInfoPtr_OnCameraTexture_Private_Void_TextureOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663355);
			VideoKitCameraManager.NativeMethodInfoPtr_OnCameraTexture_Private_Void_RenderTextureOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663356);
			VideoKitCameraManager.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663357);
			VideoKitCameraManager.NativeMethodInfoPtr_GetPreviewSize_Internal_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663358);
			VideoKitCameraManager.NativeMethodInfoPtr_GetDefaultCameraDevice_Private_CameraDevice_Facing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663359);
			VideoKitCameraManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, 100663360);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004DDC File Offset: 0x00002FDC
		public VideoKitCameraManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004DE8 File Offset: 0x00002FE8
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00004E10 File Offset: 0x00003010
		public unsafe VideoKitCameraManager.Capabilities capabilities
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_capabilities);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_capabilities)) = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00004E34 File Offset: 0x00003034
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00004E5C File Offset: 0x0000305C
		public unsafe bool playOnAwake
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_playOnAwake);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_playOnAwake)) = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004E80 File Offset: 0x00003080
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00004EA8 File Offset: 0x000030A8
		public unsafe VideoKitCameraManager.Facing _facing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr__facing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr__facing)) = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004ECC File Offset: 0x000030CC
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00004EF4 File Offset: 0x000030F4
		public unsafe VideoKitCameraManager.Resolution resolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_resolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_resolution)) = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00004F18 File Offset: 0x00003118
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00004F40 File Offset: 0x00003140
		public unsafe VideoKitCameraManager.FrameRate frameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_frameRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_frameRate)) = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00004F64 File Offset: 0x00003164
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00004F8C File Offset: 0x0000318C
		public unsafe CameraDevice.FocusMode focusMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_focusMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_focusMode)) = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00004FB0 File Offset: 0x000031B0
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00004FD8 File Offset: 0x000031D8
		public unsafe CameraDevice.ExposureMode exposureMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_exposureMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_exposureMode)) = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00004FFC File Offset: 0x000031FC
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x00005030 File Offset: 0x00003230
		public unsafe UnityEvent OnCameraFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_OnCameraFrame);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_OnCameraFrame), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00005058 File Offset: 0x00003258
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x0000508C File Offset: 0x0000328C
		public unsafe Action<CameraImage> OnCameraImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_OnCameraImage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<CameraImage>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_OnCameraImage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000050B4 File Offset: 0x000032B4
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000050E8 File Offset: 0x000032E8
		public unsafe Il2CppReferenceArray<CameraDevice> devices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_devices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CameraDevice>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_devices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00005110 File Offset: 0x00003310
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00005144 File Offset: 0x00003344
		public unsafe CameraDevice _device
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr__device);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraDevice>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr__device), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0000516C File Offset: 0x0000336C
		// (set) Token: 0x060000AB RID: 171 RVA: 0x000051A0 File Offset: 0x000033A0
		public unsafe CameraOutput output
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_output);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraOutput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_output), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000051C8 File Offset: 0x000033C8
		// (set) Token: 0x060000AD RID: 173 RVA: 0x000051FC File Offset: 0x000033FC
		public unsafe MatteKitPredictor matteKit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_matteKit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MatteKitPredictor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_matteKit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00005224 File Offset: 0x00003424
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00005258 File Offset: 0x00003458
		public unsafe MLEdgeModel.Configuration matteKitConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_matteKitConfiguration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLEdgeModel.Configuration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.NativeFieldInfoPtr_matteKitConfiguration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeFieldInfoPtr_capabilities;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeFieldInfoPtr_playOnAwake;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr__facing;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr_resolution;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_frameRate;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr_focusMode;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_exposureMode;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_OnCameraFrame;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr_OnCameraImage;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr_devices;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr__device;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr_output;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_matteKit;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_matteKitConfiguration;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_get_device_Public_Virtual_get_CameraDevice_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_set_device_Public_Virtual_set_Void_CameraDevice_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_get_facing_Public_get_Facing_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_set_facing_Public_set_Void_Facing_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_get_image_Public_get_CameraImage_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_get_texture_Public_get_Texture_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelBuffer_Public_get_NativeArray_1_Byte_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_get_imageFeature_Public_get_MLImageFeature_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_get_humanTexture_Public_get_Texture2D_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_get_running_Public_Virtual_get_Boolean_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_add_OnCameraImage_Public_add_Void_Action_1_CameraImage_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnCameraImage_Public_rem_Void_Action_1_CameraImage_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_StartRunning_Public_Virtual_Task_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_get_frameSize_Private_get_ValueTuple_2_Int32_Int32_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCameraImage_Private_Void_CameraImage_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraTexture_Private_Void_TextureOutput_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraTexture_Private_Void_RenderTextureOutput_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_GetPreviewSize_Internal_ValueTuple_2_Int32_Int32_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultCameraDevice_Private_CameraDevice_Facing_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000010 RID: 16
		[Flags]
		public enum Capabilities
		{
			// Token: 0x04000083 RID: 131
			Depth = 1,
			// Token: 0x04000084 RID: 132
			AI = 2,
			// Token: 0x04000085 RID: 133
			HumanTexture = 6,
			// Token: 0x04000086 RID: 134
			PoseDetection = 10,
			// Token: 0x04000087 RID: 135
			FaceDetection = 18
		}

		// Token: 0x02000011 RID: 17
		public enum Facing
		{
			// Token: 0x04000089 RID: 137
			PreferUser,
			// Token: 0x0400008A RID: 138
			PreferWorld,
			// Token: 0x0400008B RID: 139
			RequireUser,
			// Token: 0x0400008C RID: 140
			RequireWorld
		}

		// Token: 0x02000012 RID: 18
		public enum Resolution
		{
			// Token: 0x0400008E RID: 142
			Default,
			// Token: 0x0400008F RID: 143
			Lowest,
			// Token: 0x04000090 RID: 144
			_640x480,
			// Token: 0x04000091 RID: 145
			_1280x720,
			// Token: 0x04000092 RID: 146
			_1920x1080,
			// Token: 0x04000093 RID: 147
			_4K,
			// Token: 0x04000094 RID: 148
			Highest = 10
		}

		// Token: 0x02000013 RID: 19
		public enum FrameRate
		{
			// Token: 0x04000096 RID: 150
			Default,
			// Token: 0x04000097 RID: 151
			Lowest,
			// Token: 0x04000098 RID: 152
			_15 = 15,
			// Token: 0x04000099 RID: 153
			_30 = 30,
			// Token: 0x0400009A RID: 154
			_60 = 60,
			// Token: 0x0400009B RID: 155
			_120 = 120,
			// Token: 0x0400009C RID: 156
			_240 = 240
		}

		// Token: 0x02000014 RID: 20
		[ObfuscatedName("VideoKit.VideoKitCameraManager/<StartRunning>d__33")]
		public sealed class _StartRunning_d__33 : ValueType
		{
			// Token: 0x060000B0 RID: 176 RVA: 0x00005280 File Offset: 0x00003480
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109239, XrefRangeEnd = 1109387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager._StartRunning_d__33.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000B1 RID: 177 RVA: 0x000052C8 File Offset: 0x000034C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109387, XrefRangeEnd = 1109391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager._StartRunning_d__33.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000B2 RID: 178 RVA: 0x00005328 File Offset: 0x00003528
			// Note: this type is marked as 'beforefieldinit'.
			static _StartRunning_d__33()
			{
				Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "<StartRunning>d__33");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr);
				VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr, "<>1__state");
				VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr, "<>t__builder");
				VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr_field_Public_VideoKitCameraManager_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr, "<>4__this");
				VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr, "<>u__1");
				VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr, "<>u__2");
				VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___u__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr, "<>u__3");
				VideoKitCameraManager._StartRunning_d__33.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr, 100663361);
				VideoKitCameraManager._StartRunning_d__33.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr, 100663362);
			}

			// Token: 0x060000B3 RID: 179 RVA: 0x000033EF File Offset: 0x000015EF
			public _StartRunning_d__33(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000B4 RID: 180 RVA: 0x000053F3 File Offset: 0x000035F3
			public _StartRunning_d__33()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitCameraManager._StartRunning_d__33>.NativeClassPtr))
			{
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x060000B5 RID: 181 RVA: 0x00005408 File Offset: 0x00003608
			// (set) Token: 0x060000B6 RID: 182 RVA: 0x00005430 File Offset: 0x00003630
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x060000B7 RID: 183 RVA: 0x00005454 File Offset: 0x00003654
			// (set) Token: 0x060000B8 RID: 184 RVA: 0x00005486 File Offset: 0x00003686
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x060000B9 RID: 185 RVA: 0x000054BC File Offset: 0x000036BC
			// (set) Token: 0x060000BA RID: 186 RVA: 0x000054F0 File Offset: 0x000036F0
			public unsafe VideoKitCameraManager field_Public_VideoKitCameraManager_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr_field_Public_VideoKitCameraManager_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitCameraManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr_field_Public_VideoKitCameraManager_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x060000BB RID: 187 RVA: 0x00005518 File Offset: 0x00003718
			// (set) Token: 0x060000BC RID: 188 RVA: 0x0000554C File Offset: 0x0000374C
			public unsafe TaskAwaiter<MediaDevice.PermissionStatus> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MediaDevice.PermissionStatus>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x060000BD RID: 189 RVA: 0x00005574 File Offset: 0x00003774
			// (set) Token: 0x060000BE RID: 190 RVA: 0x000055A8 File Offset: 0x000037A8
			public unsafe TaskAwaiter<Il2CppReferenceArray<CameraDevice>> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<CameraDevice>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x060000BF RID: 191 RVA: 0x000055D0 File Offset: 0x000037D0
			// (set) Token: 0x060000C0 RID: 192 RVA: 0x00005604 File Offset: 0x00003804
			public unsafe TaskAwaiter<MatteKitPredictor> __u__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___u__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MatteKitPredictor>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._StartRunning_d__33.NativeFieldInfoPtr___u__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400009D RID: 157
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400009E RID: 158
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400009F RID: 159
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitCameraManager_0;

			// Token: 0x040000A0 RID: 160
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000A1 RID: 161
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040000A2 RID: 162
			private static readonly IntPtr NativeFieldInfoPtr___u__3;

			// Token: 0x040000A3 RID: 163
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000A4 RID: 164
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000015 RID: 21
		[ObfuscatedName("VideoKit.VideoKitCameraManager/<Awake>d__42")]
		public sealed class _Awake_d__42 : ValueType
		{
			// Token: 0x060000C1 RID: 193 RVA: 0x0000562C File Offset: 0x0000382C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109391, XrefRangeEnd = 1109397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager._Awake_d__42.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000C2 RID: 194 RVA: 0x00005674 File Offset: 0x00003874
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager._Awake_d__42.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000C3 RID: 195 RVA: 0x000056D4 File Offset: 0x000038D4
			// Note: this type is marked as 'beforefieldinit'.
			static _Awake_d__42()
			{
				Il2CppClassPointerStore<VideoKitCameraManager._Awake_d__42>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "<Awake>d__42");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitCameraManager._Awake_d__42>.NativeClassPtr);
				VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager._Awake_d__42>.NativeClassPtr, "<>1__state");
				VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager._Awake_d__42>.NativeClassPtr, "<>t__builder");
				VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr_field_Public_VideoKitCameraManager_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager._Awake_d__42>.NativeClassPtr, "<>4__this");
				VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager._Awake_d__42>.NativeClassPtr, "<>u__1");
				VideoKitCameraManager._Awake_d__42.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager._Awake_d__42>.NativeClassPtr, 100663363);
				VideoKitCameraManager._Awake_d__42.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager._Awake_d__42>.NativeClassPtr, 100663364);
			}

			// Token: 0x060000C4 RID: 196 RVA: 0x000033EF File Offset: 0x000015EF
			public _Awake_d__42(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000C5 RID: 197 RVA: 0x00005777 File Offset: 0x00003977
			public _Awake_d__42()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitCameraManager._Awake_d__42>.NativeClassPtr))
			{
			}

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000578C File Offset: 0x0000398C
			// (set) Token: 0x060000C7 RID: 199 RVA: 0x000057B4 File Offset: 0x000039B4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060000C8 RID: 200 RVA: 0x000057D8 File Offset: 0x000039D8
			// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000580A File Offset: 0x00003A0A
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060000CA RID: 202 RVA: 0x00005840 File Offset: 0x00003A40
			// (set) Token: 0x060000CB RID: 203 RVA: 0x00005874 File Offset: 0x00003A74
			public unsafe VideoKitCameraManager field_Public_VideoKitCameraManager_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr_field_Public_VideoKitCameraManager_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitCameraManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr_field_Public_VideoKitCameraManager_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060000CC RID: 204 RVA: 0x0000589C File Offset: 0x00003A9C
			// (set) Token: 0x060000CD RID: 205 RVA: 0x000058CE File Offset: 0x00003ACE
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager._Awake_d__42.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040000A5 RID: 165
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000A6 RID: 166
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000A7 RID: 167
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitCameraManager_0;

			// Token: 0x040000A8 RID: 168
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000A9 RID: 169
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000AA RID: 170
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000016 RID: 22
		[ObfuscatedName("VideoKit.VideoKitCameraManager/<>c__DisplayClass48_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedBofrUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060000CE RID: 206 RVA: 0x00005904 File Offset: 0x00003B04
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedBofrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000CF RID: 207 RVA: 0x00005950 File Offset: 0x00003B50
			[CallerCount(0)]
			public unsafe bool _GetDefaultCameraDevice_b__0(CameraDevice d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique.NativeMethodInfoPtr__GetDefaultCameraDevice_b__0_Internal_Boolean_CameraDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000D0 RID: 208 RVA: 0x000059B8 File Offset: 0x00003BB8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedBofrUnique()
			{
				Il2CppClassPointerStore<VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitCameraManager>.NativeClassPtr, "<>c__DisplayClass48_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique>.NativeClassPtr);
				VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique.NativeFieldInfoPtr_frontFacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique>.NativeClassPtr, "frontFacing");
				VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique>.NativeClassPtr, 100663365);
				VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique.NativeMethodInfoPtr__GetDefaultCameraDevice_b__0_Internal_Boolean_CameraDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique>.NativeClassPtr, 100663366);
			}

			// Token: 0x060000D1 RID: 209 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedBofrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005A20 File Offset: 0x00003C20
			// (set) Token: 0x060000D3 RID: 211 RVA: 0x00005A48 File Offset: 0x00003C48
			public unsafe bool frontFacing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique.NativeFieldInfoPtr_frontFacing);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraManager.ObjectCompilerGeneratedNPrivateSealedBofrUnique.NativeFieldInfoPtr_frontFacing)) = value;
				}
			}

			// Token: 0x040000AB RID: 171
			private static readonly IntPtr NativeFieldInfoPtr_frontFacing;

			// Token: 0x040000AC RID: 172
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000AD RID: 173
			private static readonly IntPtr NativeMethodInfoPtr__GetDefaultCameraDevice_b__0_Internal_Boolean_CameraDevice_0;
		}
	}
}
