using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200029D RID: 669
	[Serializable]
	public class StyleRule : Object
	{
		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06002458 RID: 9304 RVA: 0x000ABFFC File Offset: 0x000AA1FC
		// (set) Token: 0x06002462 RID: 9314 RVA: 0x000AC225 File Offset: 0x000AA425
		public unsafe Il2CppReferenceArray<StyleProperty> properties
		{
			[CallerCount(169)]
			[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRule.NativeMethodInfoPtr_get_properties_Public_get_Il2CppReferenceArray_1_StyleProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleProperty>>(intPtr3) : null;
			}
			set
			{
				this.m_Properties = value;
			}
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x000AC054 File Offset: 0x000AA254
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleRule()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleRule>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleRule.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x000AC0A0 File Offset: 0x000AA2A0
		// Note: this type is marked as 'beforefieldinit'.
		static StyleRule()
		{
			Il2CppClassPointerStore<StyleRule>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleRule");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleRule>.NativeClassPtr);
			StyleRule.NativeFieldInfoPtr_m_Properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleRule>.NativeClassPtr, "m_Properties");
			StyleRule.NativeFieldInfoPtr_line = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleRule>.NativeClassPtr, "line");
			StyleRule.NativeFieldInfoPtr_customPropertiesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleRule>.NativeClassPtr, "customPropertiesCount");
			StyleRule.NativeMethodInfoPtr_get_properties_Public_get_Il2CppReferenceArray_1_StyleProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRule>.NativeClassPtr, 100667589);
			StyleRule.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleRule>.NativeClassPtr, 100667590);
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleRule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x0600245C RID: 9308 RVA: 0x000AC134 File Offset: 0x000AA334
		// (set) Token: 0x0600245D RID: 9309 RVA: 0x000AC168 File Offset: 0x000AA368
		public unsafe Il2CppReferenceArray<StyleProperty> m_Properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleRule.NativeFieldInfoPtr_m_Properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleProperty>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleRule.NativeFieldInfoPtr_m_Properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x0600245E RID: 9310 RVA: 0x000AC190 File Offset: 0x000AA390
		// (set) Token: 0x0600245F RID: 9311 RVA: 0x000AC1B8 File Offset: 0x000AA3B8
		public unsafe int line
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleRule.NativeFieldInfoPtr_line);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleRule.NativeFieldInfoPtr_line)) = value;
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06002460 RID: 9312 RVA: 0x000AC1DC File Offset: 0x000AA3DC
		// (set) Token: 0x06002461 RID: 9313 RVA: 0x000AC204 File Offset: 0x000AA404
		public unsafe int customPropertiesCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleRule.NativeFieldInfoPtr_customPropertiesCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleRule.NativeFieldInfoPtr_customPropertiesCount)) = value;
			}
		}

		// Token: 0x04001987 RID: 6535
		private static readonly IntPtr NativeFieldInfoPtr_m_Properties;

		// Token: 0x04001988 RID: 6536
		private static readonly IntPtr NativeFieldInfoPtr_line;

		// Token: 0x04001989 RID: 6537
		private static readonly IntPtr NativeFieldInfoPtr_customPropertiesCount;

		// Token: 0x0400198A RID: 6538
		private static readonly IntPtr NativeMethodInfoPtr_get_properties_Public_get_Il2CppReferenceArray_1_StyleProperty_0;

		// Token: 0x0400198B RID: 6539
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
