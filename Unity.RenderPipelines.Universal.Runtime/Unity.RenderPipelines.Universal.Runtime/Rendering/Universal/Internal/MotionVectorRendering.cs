using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001B5 RID: 437
	public sealed class MotionVectorRendering : Object
	{
		// Token: 0x06001C6F RID: 7279 RVA: 0x0007B694 File Offset: 0x00079894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744168, XrefRangeEnd = 744177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MotionVectorRendering()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRendering.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x0007B6E0 File Offset: 0x000798E0
		public unsafe static MotionVectorRendering instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744177, XrefRangeEnd = 744192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRendering.NativeMethodInfoPtr_get_instance_Public_Static_get_MotionVectorRendering_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MotionVectorRendering>(intPtr3) : null;
			}
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x0007B728 File Offset: 0x00079928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744192, XrefRangeEnd = 744196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRendering.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x0007B76C File Offset: 0x0007996C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744196, XrefRangeEnd = 744209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PreviousFrameData GetMotionDataForCamera(Camera camera, CameraData camData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(camData));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRendering.NativeMethodInfoPtr_GetMotionDataForCamera_Public_PreviousFrameData_Camera_CameraData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PreviousFrameData>(intPtr3) : null;
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x0007B7F8 File Offset: 0x000799F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744209, XrefRangeEnd = 744211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CalculateTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRendering.NativeMethodInfoPtr_CalculateTime_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x0007B83C File Offset: 0x00079A3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 744232, RefRangeEnd = 744233, XrefRangeStart = 744211, XrefRangeEnd = 744232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateMotionData(Camera camera, CameraData cameraData, PreviousFrameData motionData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(motionData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MotionVectorRendering.NativeMethodInfoPtr_UpdateMotionData_Private_Void_Camera_CameraData_PreviousFrameData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x0007B8CC File Offset: 0x00079ACC
		// Note: this type is marked as 'beforefieldinit'.
		static MotionVectorRendering()
		{
			Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "MotionVectorRendering");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr);
			MotionVectorRendering.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, "s_Instance");
			MotionVectorRendering.NativeFieldInfoPtr_m_CameraFrameData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, "m_CameraFrameData");
			MotionVectorRendering.NativeFieldInfoPtr_m_FrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, "m_FrameCount");
			MotionVectorRendering.NativeFieldInfoPtr_m_LastTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, "m_LastTime");
			MotionVectorRendering.NativeFieldInfoPtr_m_Time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, "m_Time");
			MotionVectorRendering.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, 100665752);
			MotionVectorRendering.NativeMethodInfoPtr_get_instance_Public_Static_get_MotionVectorRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, 100665753);
			MotionVectorRendering.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, 100665754);
			MotionVectorRendering.NativeMethodInfoPtr_GetMotionDataForCamera_Public_PreviousFrameData_Camera_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, 100665755);
			MotionVectorRendering.NativeMethodInfoPtr_CalculateTime_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, 100665756);
			MotionVectorRendering.NativeMethodInfoPtr_UpdateMotionData_Private_Void_Camera_CameraData_PreviousFrameData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MotionVectorRendering>.NativeClassPtr, 100665757);
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public MotionVectorRendering(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06001C77 RID: 7287 RVA: 0x0007B9D8 File Offset: 0x00079BD8
		// (set) Token: 0x06001C78 RID: 7288 RVA: 0x0007BA03 File Offset: 0x00079C03
		public unsafe static MotionVectorRendering s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MotionVectorRendering.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MotionVectorRendering>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MotionVectorRendering.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06001C79 RID: 7289 RVA: 0x0007BA18 File Offset: 0x00079C18
		// (set) Token: 0x06001C7A RID: 7290 RVA: 0x0007BA4C File Offset: 0x00079C4C
		public unsafe Dictionary<Camera, PreviousFrameData> m_CameraFrameData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRendering.NativeFieldInfoPtr_m_CameraFrameData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Camera, PreviousFrameData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRendering.NativeFieldInfoPtr_m_CameraFrameData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06001C7B RID: 7291 RVA: 0x0007BA74 File Offset: 0x00079C74
		// (set) Token: 0x06001C7C RID: 7292 RVA: 0x0007BA9C File Offset: 0x00079C9C
		public unsafe uint m_FrameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRendering.NativeFieldInfoPtr_m_FrameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRendering.NativeFieldInfoPtr_m_FrameCount)) = value;
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x0007BAC0 File Offset: 0x00079CC0
		// (set) Token: 0x06001C7E RID: 7294 RVA: 0x0007BAE8 File Offset: 0x00079CE8
		public unsafe float m_LastTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRendering.NativeFieldInfoPtr_m_LastTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRendering.NativeFieldInfoPtr_m_LastTime)) = value;
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x0007BB0C File Offset: 0x00079D0C
		// (set) Token: 0x06001C80 RID: 7296 RVA: 0x0007BB34 File Offset: 0x00079D34
		public unsafe float m_Time
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRendering.NativeFieldInfoPtr_m_Time);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MotionVectorRendering.NativeFieldInfoPtr_m_Time)) = value;
			}
		}

		// Token: 0x04001415 RID: 5141
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x04001416 RID: 5142
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraFrameData;

		// Token: 0x04001417 RID: 5143
		private static readonly IntPtr NativeFieldInfoPtr_m_FrameCount;

		// Token: 0x04001418 RID: 5144
		private static readonly IntPtr NativeFieldInfoPtr_m_LastTime;

		// Token: 0x04001419 RID: 5145
		private static readonly IntPtr NativeFieldInfoPtr_m_Time;

		// Token: 0x0400141A RID: 5146
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400141B RID: 5147
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_MotionVectorRendering_0;

		// Token: 0x0400141C RID: 5148
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x0400141D RID: 5149
		private static readonly IntPtr NativeMethodInfoPtr_GetMotionDataForCamera_Public_PreviousFrameData_Camera_CameraData_0;

		// Token: 0x0400141E RID: 5150
		private static readonly IntPtr NativeMethodInfoPtr_CalculateTime_Private_Void_0;

		// Token: 0x0400141F RID: 5151
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMotionData_Private_Void_Camera_CameraData_PreviousFrameData_0;
	}
}
