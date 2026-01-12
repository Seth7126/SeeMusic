using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000109 RID: 265
	[Serializable]
	public sealed class LensDistortion : VolumeComponent
	{
		// Token: 0x06000FE2 RID: 4066 RVA: 0x00048E00 File Offset: 0x00047000
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 734086, RefRangeEnd = 734087, XrefRangeStart = 734086, XrefRangeEnd = 734086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensDistortion.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00048E50 File Offset: 0x00047050
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTileCompatible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensDistortion.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x00048EA0 File Offset: 0x000470A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734087, XrefRangeEnd = 734111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LensDistortion()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LensDistortion>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensDistortion.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x00048EEC File Offset: 0x000470EC
		// Note: this type is marked as 'beforefieldinit'.
		static LensDistortion()
		{
			Il2CppClassPointerStore<LensDistortion>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LensDistortion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LensDistortion>.NativeClassPtr);
			LensDistortion.NativeFieldInfoPtr_intensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensDistortion>.NativeClassPtr, "intensity");
			LensDistortion.NativeFieldInfoPtr_xMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensDistortion>.NativeClassPtr, "xMultiplier");
			LensDistortion.NativeFieldInfoPtr_yMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensDistortion>.NativeClassPtr, "yMultiplier");
			LensDistortion.NativeFieldInfoPtr_center = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensDistortion>.NativeClassPtr, "center");
			LensDistortion.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensDistortion>.NativeClassPtr, "scale");
			LensDistortion.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensDistortion>.NativeClassPtr, 100664848);
			LensDistortion.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensDistortion>.NativeClassPtr, 100664849);
			LensDistortion.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensDistortion>.NativeClassPtr, 100664850);
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x00046E04 File Offset: 0x00045004
		public LensDistortion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x00048FBC File Offset: 0x000471BC
		// (set) Token: 0x06000FE8 RID: 4072 RVA: 0x00048FF0 File Offset: 0x000471F0
		public unsafe ClampedFloatParameter intensity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensDistortion.NativeFieldInfoPtr_intensity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensDistortion.NativeFieldInfoPtr_intensity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x00049018 File Offset: 0x00047218
		// (set) Token: 0x06000FEA RID: 4074 RVA: 0x0004904C File Offset: 0x0004724C
		public unsafe ClampedFloatParameter xMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensDistortion.NativeFieldInfoPtr_xMultiplier);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensDistortion.NativeFieldInfoPtr_xMultiplier), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x00049074 File Offset: 0x00047274
		// (set) Token: 0x06000FEC RID: 4076 RVA: 0x000490A8 File Offset: 0x000472A8
		public unsafe ClampedFloatParameter yMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensDistortion.NativeFieldInfoPtr_yMultiplier);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensDistortion.NativeFieldInfoPtr_yMultiplier), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x000490D0 File Offset: 0x000472D0
		// (set) Token: 0x06000FEE RID: 4078 RVA: 0x00049104 File Offset: 0x00047304
		public unsafe Vector2Parameter center
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensDistortion.NativeFieldInfoPtr_center);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector2Parameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensDistortion.NativeFieldInfoPtr_center), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0004912C File Offset: 0x0004732C
		// (set) Token: 0x06000FF0 RID: 4080 RVA: 0x00049160 File Offset: 0x00047360
		public unsafe ClampedFloatParameter scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensDistortion.NativeFieldInfoPtr_scale);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensDistortion.NativeFieldInfoPtr_scale), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B64 RID: 2916
		private static readonly IntPtr NativeFieldInfoPtr_intensity;

		// Token: 0x04000B65 RID: 2917
		private static readonly IntPtr NativeFieldInfoPtr_xMultiplier;

		// Token: 0x04000B66 RID: 2918
		private static readonly IntPtr NativeFieldInfoPtr_yMultiplier;

		// Token: 0x04000B67 RID: 2919
		private static readonly IntPtr NativeFieldInfoPtr_center;

		// Token: 0x04000B68 RID: 2920
		private static readonly IntPtr NativeFieldInfoPtr_scale;

		// Token: 0x04000B69 RID: 2921
		private static readonly IntPtr NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B6A RID: 2922
		private static readonly IntPtr NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B6B RID: 2923
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
