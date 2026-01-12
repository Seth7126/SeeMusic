using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000159 RID: 345
	public static class CameraExtensions : Object
	{
		// Token: 0x06001309 RID: 4873 RVA: 0x00055CEC File Offset: 0x00053EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736517, XrefRangeEnd = 736524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UniversalAdditionalCameraData GetUniversalAdditionalCameraData(this Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraExtensions.NativeMethodInfoPtr_GetUniversalAdditionalCameraData_Public_Static_UniversalAdditionalCameraData_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UniversalAdditionalCameraData>(intPtr3) : null;
			}
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x00055D4C File Offset: 0x00053F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736524, XrefRangeEnd = 736532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VolumeFrameworkUpdateMode GetVolumeFrameworkUpdateMode(this Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraExtensions.NativeMethodInfoPtr_GetVolumeFrameworkUpdateMode_Public_Static_VolumeFrameworkUpdateMode_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x00055DA4 File Offset: 0x00053FA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736532, XrefRangeEnd = 736543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetVolumeFrameworkUpdateMode(this Camera camera, VolumeFrameworkUpdateMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraExtensions.NativeMethodInfoPtr_SetVolumeFrameworkUpdateMode_Public_Static_Void_Camera_VolumeFrameworkUpdateMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x00055E04 File Offset: 0x00054004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736543, XrefRangeEnd = 736552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateVolumeStack(this Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraExtensions.NativeMethodInfoPtr_UpdateVolumeStack_Public_Static_Void_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00055E50 File Offset: 0x00054050
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 736564, RefRangeEnd = 736567, XrefRangeStart = 736552, XrefRangeEnd = 736564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateVolumeStack(this Camera camera, UniversalAdditionalCameraData cameraData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraExtensions.NativeMethodInfoPtr_UpdateVolumeStack_Public_Static_Void_Camera_UniversalAdditionalCameraData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x00055EB4 File Offset: 0x000540B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736567, XrefRangeEnd = 736580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DestroyVolumeStack(this Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraExtensions.NativeMethodInfoPtr_DestroyVolumeStack_Public_Static_Void_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x00055F00 File Offset: 0x00054100
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736585, RefRangeEnd = 736586, XrefRangeStart = 736580, XrefRangeEnd = 736585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DestroyVolumeStack(this Camera camera, UniversalAdditionalCameraData cameraData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraExtensions.NativeMethodInfoPtr_DestroyVolumeStack_Public_Static_Void_Camera_UniversalAdditionalCameraData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x00055F64 File Offset: 0x00054164
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736609, RefRangeEnd = 736611, XrefRangeStart = 736586, XrefRangeEnd = 736609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetVolumeLayerMaskAndTrigger(this Camera camera, UniversalAdditionalCameraData cameraData, out LayerMask layerMask, out Transform trigger)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &layerMask;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CameraExtensions.NativeMethodInfoPtr_GetVolumeLayerMaskAndTrigger_Internal_Static_Void_Camera_UniversalAdditionalCameraData_byref_LayerMask_byref_Transform_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			trigger = ((intPtr4 == 0) ? null : new Transform(intPtr4));
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x0005600C File Offset: 0x0005420C
		// Note: this type is marked as 'beforefieldinit'.
		static CameraExtensions()
		{
			Il2CppClassPointerStore<CameraExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "CameraExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraExtensions>.NativeClassPtr);
			CameraExtensions.NativeMethodInfoPtr_GetUniversalAdditionalCameraData_Public_Static_UniversalAdditionalCameraData_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraExtensions>.NativeClassPtr, 100665080);
			CameraExtensions.NativeMethodInfoPtr_GetVolumeFrameworkUpdateMode_Public_Static_VolumeFrameworkUpdateMode_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraExtensions>.NativeClassPtr, 100665081);
			CameraExtensions.NativeMethodInfoPtr_SetVolumeFrameworkUpdateMode_Public_Static_Void_Camera_VolumeFrameworkUpdateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraExtensions>.NativeClassPtr, 100665082);
			CameraExtensions.NativeMethodInfoPtr_UpdateVolumeStack_Public_Static_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraExtensions>.NativeClassPtr, 100665083);
			CameraExtensions.NativeMethodInfoPtr_UpdateVolumeStack_Public_Static_Void_Camera_UniversalAdditionalCameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraExtensions>.NativeClassPtr, 100665084);
			CameraExtensions.NativeMethodInfoPtr_DestroyVolumeStack_Public_Static_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraExtensions>.NativeClassPtr, 100665085);
			CameraExtensions.NativeMethodInfoPtr_DestroyVolumeStack_Public_Static_Void_Camera_UniversalAdditionalCameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraExtensions>.NativeClassPtr, 100665086);
			CameraExtensions.NativeMethodInfoPtr_GetVolumeLayerMaskAndTrigger_Internal_Static_Void_Camera_UniversalAdditionalCameraData_byref_LayerMask_byref_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraExtensions>.NativeClassPtr, 100665087);
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public CameraExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DBD RID: 3517
		private static readonly IntPtr NativeMethodInfoPtr_GetUniversalAdditionalCameraData_Public_Static_UniversalAdditionalCameraData_Camera_0;

		// Token: 0x04000DBE RID: 3518
		private static readonly IntPtr NativeMethodInfoPtr_GetVolumeFrameworkUpdateMode_Public_Static_VolumeFrameworkUpdateMode_Camera_0;

		// Token: 0x04000DBF RID: 3519
		private static readonly IntPtr NativeMethodInfoPtr_SetVolumeFrameworkUpdateMode_Public_Static_Void_Camera_VolumeFrameworkUpdateMode_0;

		// Token: 0x04000DC0 RID: 3520
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVolumeStack_Public_Static_Void_Camera_0;

		// Token: 0x04000DC1 RID: 3521
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVolumeStack_Public_Static_Void_Camera_UniversalAdditionalCameraData_0;

		// Token: 0x04000DC2 RID: 3522
		private static readonly IntPtr NativeMethodInfoPtr_DestroyVolumeStack_Public_Static_Void_Camera_0;

		// Token: 0x04000DC3 RID: 3523
		private static readonly IntPtr NativeMethodInfoPtr_DestroyVolumeStack_Public_Static_Void_Camera_UniversalAdditionalCameraData_0;

		// Token: 0x04000DC4 RID: 3524
		private static readonly IntPtr NativeMethodInfoPtr_GetVolumeLayerMaskAndTrigger_Internal_Static_Void_Camera_UniversalAdditionalCameraData_byref_LayerMask_byref_Transform_0;
	}
}
