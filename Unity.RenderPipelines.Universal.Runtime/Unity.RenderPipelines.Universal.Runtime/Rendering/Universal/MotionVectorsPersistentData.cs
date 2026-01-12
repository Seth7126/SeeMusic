using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000FC RID: 252
	public sealed class MotionVectorsPersistentData : Object
	{
		// Token: 0x06000F3F RID: 3903 RVA: 0x000466B8 File Offset: 0x000448B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 733723, RefRangeEnd = 733725, XrefRangeStart = 733702, XrefRangeEnd = 733723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MotionVectorsPersistentData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorsPersistentData.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x00046704 File Offset: 0x00044904
		public unsafe int lastFrameIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorsPersistentData.NativeMethodInfoPtr_get_lastFrameIndex_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x00046754 File Offset: 0x00044954
		public unsafe Matrix4x4 viewProjection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorsPersistentData.NativeMethodInfoPtr_get_viewProjection_Internal_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x000467A4 File Offset: 0x000449A4
		public unsafe Matrix4x4 previousViewProjection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorsPersistentData.NativeMethodInfoPtr_get_previousViewProjection_Internal_get_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000F43 RID: 3907 RVA: 0x000467F4 File Offset: 0x000449F4
		public unsafe Il2CppStructArray<Matrix4x4> viewProjectionStereo
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorsPersistentData.NativeMethodInfoPtr_get_viewProjectionStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr3) : null;
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x0004684C File Offset: 0x00044A4C
		public unsafe Il2CppStructArray<Matrix4x4> previousViewProjectionStereo
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorsPersistentData.NativeMethodInfoPtr_get_previousViewProjectionStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr3) : null;
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x000468A4 File Offset: 0x00044AA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733726, RefRangeEnd = 733727, XrefRangeStart = 733725, XrefRangeEnd = 733726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetXRMultiPassId(ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorsPersistentData.NativeMethodInfoPtr_GetXRMultiPassId_Internal_Int32_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0004690C File Offset: 0x00044B0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733750, RefRangeEnd = 733751, XrefRangeStart = 733727, XrefRangeEnd = 733750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(ref CameraData cameraData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorsPersistentData.NativeMethodInfoPtr_Update_Public_Void_byref_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00046968 File Offset: 0x00044B68
		// Note: this type is marked as 'beforefieldinit'.
		static MotionVectorsPersistentData()
		{
			Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "MotionVectorsPersistentData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr);
			MotionVectorsPersistentData.NativeFieldInfoPtr_m_ViewProjection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, "m_ViewProjection");
			MotionVectorsPersistentData.NativeFieldInfoPtr_m_PreviousViewProjection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, "m_PreviousViewProjection");
			MotionVectorsPersistentData.NativeFieldInfoPtr_m_LastFrameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, "m_LastFrameIndex");
			MotionVectorsPersistentData.NativeFieldInfoPtr_m_PrevAspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, "m_PrevAspectRatio");
			MotionVectorsPersistentData.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, 100664813);
			MotionVectorsPersistentData.NativeMethodInfoPtr_get_lastFrameIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, 100664814);
			MotionVectorsPersistentData.NativeMethodInfoPtr_get_viewProjection_Internal_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, 100664815);
			MotionVectorsPersistentData.NativeMethodInfoPtr_get_previousViewProjection_Internal_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, 100664816);
			MotionVectorsPersistentData.NativeMethodInfoPtr_get_viewProjectionStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, 100664817);
			MotionVectorsPersistentData.NativeMethodInfoPtr_get_previousViewProjectionStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, 100664818);
			MotionVectorsPersistentData.NativeMethodInfoPtr_GetXRMultiPassId_Internal_Int32_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, 100664819);
			MotionVectorsPersistentData.NativeMethodInfoPtr_Update_Public_Void_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorsPersistentData>.NativeClassPtr, 100664820);
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public MotionVectorsPersistentData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x00046A88 File Offset: 0x00044C88
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x00046ABC File Offset: 0x00044CBC
		public unsafe Il2CppStructArray<Matrix4x4> m_ViewProjection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorsPersistentData.NativeFieldInfoPtr_m_ViewProjection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorsPersistentData.NativeFieldInfoPtr_m_ViewProjection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x00046AE4 File Offset: 0x00044CE4
		// (set) Token: 0x06000F4C RID: 3916 RVA: 0x00046B18 File Offset: 0x00044D18
		public unsafe Il2CppStructArray<Matrix4x4> m_PreviousViewProjection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorsPersistentData.NativeFieldInfoPtr_m_PreviousViewProjection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorsPersistentData.NativeFieldInfoPtr_m_PreviousViewProjection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x00046B40 File Offset: 0x00044D40
		// (set) Token: 0x06000F4E RID: 3918 RVA: 0x00046B74 File Offset: 0x00044D74
		public unsafe Il2CppStructArray<int> m_LastFrameIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorsPersistentData.NativeFieldInfoPtr_m_LastFrameIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorsPersistentData.NativeFieldInfoPtr_m_LastFrameIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x00046B9C File Offset: 0x00044D9C
		// (set) Token: 0x06000F50 RID: 3920 RVA: 0x00046BD0 File Offset: 0x00044DD0
		public unsafe Il2CppStructArray<float> m_PrevAspectRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorsPersistentData.NativeFieldInfoPtr_m_PrevAspectRatio);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorsPersistentData.NativeFieldInfoPtr_m_PrevAspectRatio), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AFC RID: 2812
		private static readonly IntPtr NativeFieldInfoPtr_m_ViewProjection;

		// Token: 0x04000AFD RID: 2813
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousViewProjection;

		// Token: 0x04000AFE RID: 2814
		private static readonly IntPtr NativeFieldInfoPtr_m_LastFrameIndex;

		// Token: 0x04000AFF RID: 2815
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevAspectRatio;

		// Token: 0x04000B00 RID: 2816
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeMethodInfoPtr_get_lastFrameIndex_Internal_get_Int32_0;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeMethodInfoPtr_get_viewProjection_Internal_get_Matrix4x4_0;

		// Token: 0x04000B03 RID: 2819
		private static readonly IntPtr NativeMethodInfoPtr_get_previousViewProjection_Internal_get_Matrix4x4_0;

		// Token: 0x04000B04 RID: 2820
		private static readonly IntPtr NativeMethodInfoPtr_get_viewProjectionStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0;

		// Token: 0x04000B05 RID: 2821
		private static readonly IntPtr NativeMethodInfoPtr_get_previousViewProjectionStereo_Internal_get_Il2CppStructArray_1_Matrix4x4_0;

		// Token: 0x04000B06 RID: 2822
		private static readonly IntPtr NativeMethodInfoPtr_GetXRMultiPassId_Internal_Int32_byref_CameraData_0;

		// Token: 0x04000B07 RID: 2823
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_byref_CameraData_0;
	}
}
