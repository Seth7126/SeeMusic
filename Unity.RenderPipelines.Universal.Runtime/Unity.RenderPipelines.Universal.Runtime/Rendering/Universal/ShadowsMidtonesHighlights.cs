using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000111 RID: 273
	[Serializable]
	public sealed class ShadowsMidtonesHighlights : VolumeComponent
	{
		// Token: 0x06001018 RID: 4120 RVA: 0x00049AE8 File Offset: 0x00047CE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734202, XrefRangeEnd = 734209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowsMidtonesHighlights.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x00049B38 File Offset: 0x00047D38
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTileCompatible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowsMidtonesHighlights.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x00049B88 File Offset: 0x00047D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734209, XrefRangeEnd = 734241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShadowsMidtonesHighlights()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowsMidtonesHighlights.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x00049BD4 File Offset: 0x00047DD4
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowsMidtonesHighlights()
		{
			Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShadowsMidtonesHighlights");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr);
			ShadowsMidtonesHighlights.NativeFieldInfoPtr_shadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr, "shadows");
			ShadowsMidtonesHighlights.NativeFieldInfoPtr_midtones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr, "midtones");
			ShadowsMidtonesHighlights.NativeFieldInfoPtr_highlights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr, "highlights");
			ShadowsMidtonesHighlights.NativeFieldInfoPtr_shadowsStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr, "shadowsStart");
			ShadowsMidtonesHighlights.NativeFieldInfoPtr_shadowsEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr, "shadowsEnd");
			ShadowsMidtonesHighlights.NativeFieldInfoPtr_highlightsStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr, "highlightsStart");
			ShadowsMidtonesHighlights.NativeFieldInfoPtr_highlightsEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr, "highlightsEnd");
			ShadowsMidtonesHighlights.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr, 100664862);
			ShadowsMidtonesHighlights.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr, 100664863);
			ShadowsMidtonesHighlights.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowsMidtonesHighlights>.NativeClassPtr, 100664864);
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00046E04 File Offset: 0x00045004
		public ShadowsMidtonesHighlights(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x00049CCC File Offset: 0x00047ECC
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x00049D00 File Offset: 0x00047F00
		public unsafe Vector4Parameter shadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_shadows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector4Parameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_shadows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x00049D28 File Offset: 0x00047F28
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x00049D5C File Offset: 0x00047F5C
		public unsafe Vector4Parameter midtones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_midtones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector4Parameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_midtones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x00049D84 File Offset: 0x00047F84
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x00049DB8 File Offset: 0x00047FB8
		public unsafe Vector4Parameter highlights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_highlights);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector4Parameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_highlights), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x00049DE0 File Offset: 0x00047FE0
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x00049E14 File Offset: 0x00048014
		public unsafe MinFloatParameter shadowsStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_shadowsStart);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MinFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_shadowsStart), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x00049E3C File Offset: 0x0004803C
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x00049E70 File Offset: 0x00048070
		public unsafe MinFloatParameter shadowsEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_shadowsEnd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MinFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_shadowsEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x00049E98 File Offset: 0x00048098
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x00049ECC File Offset: 0x000480CC
		public unsafe MinFloatParameter highlightsStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_highlightsStart);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MinFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_highlightsStart), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x00049EF4 File Offset: 0x000480F4
		// (set) Token: 0x0600102A RID: 4138 RVA: 0x00049F28 File Offset: 0x00048128
		public unsafe MinFloatParameter highlightsEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_highlightsEnd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MinFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowsMidtonesHighlights.NativeFieldInfoPtr_highlightsEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B87 RID: 2951
		private static readonly IntPtr NativeFieldInfoPtr_shadows;

		// Token: 0x04000B88 RID: 2952
		private static readonly IntPtr NativeFieldInfoPtr_midtones;

		// Token: 0x04000B89 RID: 2953
		private static readonly IntPtr NativeFieldInfoPtr_highlights;

		// Token: 0x04000B8A RID: 2954
		private static readonly IntPtr NativeFieldInfoPtr_shadowsStart;

		// Token: 0x04000B8B RID: 2955
		private static readonly IntPtr NativeFieldInfoPtr_shadowsEnd;

		// Token: 0x04000B8C RID: 2956
		private static readonly IntPtr NativeFieldInfoPtr_highlightsStart;

		// Token: 0x04000B8D RID: 2957
		private static readonly IntPtr NativeFieldInfoPtr_highlightsEnd;

		// Token: 0x04000B8E RID: 2958
		private static readonly IntPtr NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B8F RID: 2959
		private static readonly IntPtr NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B90 RID: 2960
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
