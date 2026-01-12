using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000100 RID: 256
	[Serializable]
	public sealed class ColorAdjustments : VolumeComponent
	{
		// Token: 0x06000F86 RID: 3974 RVA: 0x0004785C File Offset: 0x00045A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733846, XrefRangeEnd = 733854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorAdjustments.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x000478AC File Offset: 0x00045AAC
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTileCompatible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorAdjustments.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x000478FC File Offset: 0x00045AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733854, XrefRangeEnd = 733879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorAdjustments()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorAdjustments.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00047948 File Offset: 0x00045B48
		// Note: this type is marked as 'beforefieldinit'.
		static ColorAdjustments()
		{
			Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ColorAdjustments");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr);
			ColorAdjustments.NativeFieldInfoPtr_postExposure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr, "postExposure");
			ColorAdjustments.NativeFieldInfoPtr_contrast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr, "contrast");
			ColorAdjustments.NativeFieldInfoPtr_colorFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr, "colorFilter");
			ColorAdjustments.NativeFieldInfoPtr_hueShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr, "hueShift");
			ColorAdjustments.NativeFieldInfoPtr_saturation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr, "saturation");
			ColorAdjustments.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr, 100664830);
			ColorAdjustments.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr, 100664831);
			ColorAdjustments.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorAdjustments>.NativeClassPtr, 100664832);
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00046E04 File Offset: 0x00045004
		public ColorAdjustments(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x00047A18 File Offset: 0x00045C18
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x00047A4C File Offset: 0x00045C4C
		public unsafe FloatParameter postExposure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorAdjustments.NativeFieldInfoPtr_postExposure);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorAdjustments.NativeFieldInfoPtr_postExposure), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x00047A74 File Offset: 0x00045C74
		// (set) Token: 0x06000F8E RID: 3982 RVA: 0x00047AA8 File Offset: 0x00045CA8
		public unsafe ClampedFloatParameter contrast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorAdjustments.NativeFieldInfoPtr_contrast);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorAdjustments.NativeFieldInfoPtr_contrast), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x00047AD0 File Offset: 0x00045CD0
		// (set) Token: 0x06000F90 RID: 3984 RVA: 0x00047B04 File Offset: 0x00045D04
		public unsafe ColorParameter colorFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorAdjustments.NativeFieldInfoPtr_colorFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorAdjustments.NativeFieldInfoPtr_colorFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x00047B2C File Offset: 0x00045D2C
		// (set) Token: 0x06000F92 RID: 3986 RVA: 0x00047B60 File Offset: 0x00045D60
		public unsafe ClampedFloatParameter hueShift
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorAdjustments.NativeFieldInfoPtr_hueShift);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorAdjustments.NativeFieldInfoPtr_hueShift), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x00047B88 File Offset: 0x00045D88
		// (set) Token: 0x06000F94 RID: 3988 RVA: 0x00047BBC File Offset: 0x00045DBC
		public unsafe ClampedFloatParameter saturation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorAdjustments.NativeFieldInfoPtr_saturation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorAdjustments.NativeFieldInfoPtr_saturation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B24 RID: 2852
		private static readonly IntPtr NativeFieldInfoPtr_postExposure;

		// Token: 0x04000B25 RID: 2853
		private static readonly IntPtr NativeFieldInfoPtr_contrast;

		// Token: 0x04000B26 RID: 2854
		private static readonly IntPtr NativeFieldInfoPtr_colorFilter;

		// Token: 0x04000B27 RID: 2855
		private static readonly IntPtr NativeFieldInfoPtr_hueShift;

		// Token: 0x04000B28 RID: 2856
		private static readonly IntPtr NativeFieldInfoPtr_saturation;

		// Token: 0x04000B29 RID: 2857
		private static readonly IntPtr NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B2A RID: 2858
		private static readonly IntPtr NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B2B RID: 2859
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
