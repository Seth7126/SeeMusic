using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using VideoKit.Recorders.Clocks;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x02000071 RID: 113
	public sealed class CameraDeviceInput : Object
	{
		// Token: 0x06000557 RID: 1367 RVA: 0x0001A4C8 File Offset: 0x000186C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112738, XrefRangeEnd = 1112743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraDeviceInput(MediaRecorder recorder, IClock clock, VideoKitCameraManager cameraManager)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraManager);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_VideoKitCameraManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001A55C File Offset: 0x0001875C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112743, XrefRangeEnd = 1112748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraDeviceInput(MediaRecorder recorder, VideoKitCameraManager cameraManager)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraManager);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_VideoKitCameraManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001A5D8 File Offset: 0x000187D8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1112760, RefRangeEnd = 1112764, XrefRangeStart = 1112748, XrefRangeEnd = 1112760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraDeviceInput(TextureInput input, IClock clock, VideoKitCameraManager cameraManager)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraManager);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_VideoKitCameraManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0001A66C File Offset: 0x0001886C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112764, XrefRangeEnd = 1112765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraDeviceInput(TextureInput input, VideoKitCameraManager cameraManager)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraManager);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_VideoKitCameraManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0001A6E8 File Offset: 0x000188E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112765, XrefRangeEnd = 1112773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDeviceInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0001A72C File Offset: 0x0001892C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112773, XrefRangeEnd = 1112777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCameraFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDeviceInput.NativeMethodInfoPtr_OnCameraFrame_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001A770 File Offset: 0x00018970
		// Note: this type is marked as 'beforefieldinit'.
		static CameraDeviceInput()
		{
			Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "CameraDeviceInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr);
			CameraDeviceInput.NativeFieldInfoPtr_frameSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, "frameSkip");
			CameraDeviceInput.NativeFieldInfoPtr_input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, "input");
			CameraDeviceInput.NativeFieldInfoPtr_clock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, "clock");
			CameraDeviceInput.NativeFieldInfoPtr_cameraManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, "cameraManager");
			CameraDeviceInput.NativeFieldInfoPtr_frameIdx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, "frameIdx");
			CameraDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_VideoKitCameraManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, 100663828);
			CameraDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_VideoKitCameraManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, 100663829);
			CameraDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_VideoKitCameraManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, 100663830);
			CameraDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_TextureInput_VideoKitCameraManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, 100663831);
			CameraDeviceInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, 100663832);
			CameraDeviceInput.NativeMethodInfoPtr_OnCameraFrame_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDeviceInput>.NativeClassPtr, 100663833);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x000030C0 File Offset: 0x000012C0
		public CameraDeviceInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0001A87C File Offset: 0x00018A7C
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x0001A8A4 File Offset: 0x00018AA4
		public unsafe int frameSkip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDeviceInput.NativeFieldInfoPtr_frameSkip);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDeviceInput.NativeFieldInfoPtr_frameSkip)) = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0001A8C8 File Offset: 0x00018AC8
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x0001A8FC File Offset: 0x00018AFC
		public unsafe TextureInput input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDeviceInput.NativeFieldInfoPtr_input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureInput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDeviceInput.NativeFieldInfoPtr_input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0001A924 File Offset: 0x00018B24
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0001A958 File Offset: 0x00018B58
		public unsafe IClock clock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDeviceInput.NativeFieldInfoPtr_clock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IClock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDeviceInput.NativeFieldInfoPtr_clock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0001A980 File Offset: 0x00018B80
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0001A9B4 File Offset: 0x00018BB4
		public unsafe VideoKitCameraManager cameraManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDeviceInput.NativeFieldInfoPtr_cameraManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitCameraManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDeviceInput.NativeFieldInfoPtr_cameraManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0001A9DC File Offset: 0x00018BDC
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x0001AA04 File Offset: 0x00018C04
		public unsafe int frameIdx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDeviceInput.NativeFieldInfoPtr_frameIdx);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDeviceInput.NativeFieldInfoPtr_frameIdx)) = value;
			}
		}

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeFieldInfoPtr_frameSkip;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeFieldInfoPtr_input;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeFieldInfoPtr_clock;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeFieldInfoPtr_cameraManager;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeFieldInfoPtr_frameIdx;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_VideoKitCameraManager_0;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_VideoKitCameraManager_0;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureInput_IClock_VideoKitCameraManager_0;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureInput_VideoKitCameraManager_0;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraFrame_Private_Void_0;
	}
}
