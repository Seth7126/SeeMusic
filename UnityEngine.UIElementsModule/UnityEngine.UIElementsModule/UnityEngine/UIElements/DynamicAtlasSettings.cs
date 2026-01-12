using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000241 RID: 577
	[Serializable]
	public class DynamicAtlasSettings : Object
	{
		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001CC0 RID: 7360 RVA: 0x00087DC8 File Offset: 0x00085FC8
		// (set) Token: 0x06001CC1 RID: 7361 RVA: 0x00087E18 File Offset: 0x00086018
		public unsafe int minAtlasSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_get_minAtlasSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_set_minAtlasSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001CC2 RID: 7362 RVA: 0x00087E6C File Offset: 0x0008606C
		// (set) Token: 0x06001CC3 RID: 7363 RVA: 0x00087EBC File Offset: 0x000860BC
		public unsafe int maxAtlasSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_get_maxAtlasSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_set_maxAtlasSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06001CC4 RID: 7364 RVA: 0x00087F10 File Offset: 0x00086110
		// (set) Token: 0x06001CC5 RID: 7365 RVA: 0x00087F60 File Offset: 0x00086160
		public unsafe int maxSubTextureSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_get_maxSubTextureSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_set_maxSubTextureSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001CC6 RID: 7366 RVA: 0x00087FB4 File Offset: 0x000861B4
		// (set) Token: 0x06001CC7 RID: 7367 RVA: 0x00088004 File Offset: 0x00086204
		public unsafe DynamicAtlasFilters activeFilters
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_get_activeFilters_Public_get_DynamicAtlasFilters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_set_activeFilters_Public_set_Void_DynamicAtlasFilters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x00088058 File Offset: 0x00086258
		public unsafe static DynamicAtlasFilters defaultFilters
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652282, XrefRangeEnd = 652283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_get_defaultFilters_Public_Static_get_DynamicAtlasFilters_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x0008809C File Offset: 0x0008629C
		// (set) Token: 0x06001CCA RID: 7370 RVA: 0x000880F4 File Offset: 0x000862F4
		public unsafe DynamicAtlasCustomFilter customFilter
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_get_customFilter_Public_get_DynamicAtlasCustomFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicAtlasCustomFilter>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_set_customFilter_Public_set_Void_DynamicAtlasCustomFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x00088150 File Offset: 0x00086350
		public unsafe static DynamicAtlasSettings defaults
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652283, XrefRangeEnd = 652289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr_get_defaults_Public_Static_get_DynamicAtlasSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicAtlasSettings>(intPtr3) : null;
			}
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x00088198 File Offset: 0x00086398
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicAtlasSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicAtlasSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x000881E4 File Offset: 0x000863E4
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicAtlasSettings()
		{
			Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DynamicAtlasSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr);
			DynamicAtlasSettings.NativeFieldInfoPtr_m_MinAtlasSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, "m_MinAtlasSize");
			DynamicAtlasSettings.NativeFieldInfoPtr_m_MaxAtlasSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, "m_MaxAtlasSize");
			DynamicAtlasSettings.NativeFieldInfoPtr_m_MaxSubTextureSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, "m_MaxSubTextureSize");
			DynamicAtlasSettings.NativeFieldInfoPtr_m_ActiveFilters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, "m_ActiveFilters");
			DynamicAtlasSettings.NativeFieldInfoPtr_m_CustomFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, "m_CustomFilter");
			DynamicAtlasSettings.NativeMethodInfoPtr_get_minAtlasSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666651);
			DynamicAtlasSettings.NativeMethodInfoPtr_set_minAtlasSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666652);
			DynamicAtlasSettings.NativeMethodInfoPtr_get_maxAtlasSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666653);
			DynamicAtlasSettings.NativeMethodInfoPtr_set_maxAtlasSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666654);
			DynamicAtlasSettings.NativeMethodInfoPtr_get_maxSubTextureSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666655);
			DynamicAtlasSettings.NativeMethodInfoPtr_set_maxSubTextureSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666656);
			DynamicAtlasSettings.NativeMethodInfoPtr_get_activeFilters_Public_get_DynamicAtlasFilters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666657);
			DynamicAtlasSettings.NativeMethodInfoPtr_set_activeFilters_Public_set_Void_DynamicAtlasFilters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666658);
			DynamicAtlasSettings.NativeMethodInfoPtr_get_defaultFilters_Public_Static_get_DynamicAtlasFilters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666659);
			DynamicAtlasSettings.NativeMethodInfoPtr_get_customFilter_Public_get_DynamicAtlasCustomFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666660);
			DynamicAtlasSettings.NativeMethodInfoPtr_set_customFilter_Public_set_Void_DynamicAtlasCustomFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666661);
			DynamicAtlasSettings.NativeMethodInfoPtr_get_defaults_Public_Static_get_DynamicAtlasSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666662);
			DynamicAtlasSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicAtlasSettings>.NativeClassPtr, 100666663);
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000022B4 File Offset: 0x000004B4
		public DynamicAtlasSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001CCF RID: 7375 RVA: 0x0008837C File Offset: 0x0008657C
		// (set) Token: 0x06001CD0 RID: 7376 RVA: 0x000883A4 File Offset: 0x000865A4
		public unsafe int m_MinAtlasSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasSettings.NativeFieldInfoPtr_m_MinAtlasSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasSettings.NativeFieldInfoPtr_m_MinAtlasSize)) = value;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001CD1 RID: 7377 RVA: 0x000883C8 File Offset: 0x000865C8
		// (set) Token: 0x06001CD2 RID: 7378 RVA: 0x000883F0 File Offset: 0x000865F0
		public unsafe int m_MaxAtlasSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasSettings.NativeFieldInfoPtr_m_MaxAtlasSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasSettings.NativeFieldInfoPtr_m_MaxAtlasSize)) = value;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x00088414 File Offset: 0x00086614
		// (set) Token: 0x06001CD4 RID: 7380 RVA: 0x0008843C File Offset: 0x0008663C
		public unsafe int m_MaxSubTextureSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasSettings.NativeFieldInfoPtr_m_MaxSubTextureSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasSettings.NativeFieldInfoPtr_m_MaxSubTextureSize)) = value;
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x00088460 File Offset: 0x00086660
		// (set) Token: 0x06001CD6 RID: 7382 RVA: 0x00088488 File Offset: 0x00086688
		public unsafe DynamicAtlasFiltersInternal m_ActiveFilters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasSettings.NativeFieldInfoPtr_m_ActiveFilters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasSettings.NativeFieldInfoPtr_m_ActiveFilters)) = value;
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x000884AC File Offset: 0x000866AC
		// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x000884E0 File Offset: 0x000866E0
		public unsafe DynamicAtlasCustomFilter m_CustomFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasSettings.NativeFieldInfoPtr_m_CustomFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicAtlasCustomFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicAtlasSettings.NativeFieldInfoPtr_m_CustomFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040013B7 RID: 5047
		private static readonly IntPtr NativeFieldInfoPtr_m_MinAtlasSize;

		// Token: 0x040013B8 RID: 5048
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxAtlasSize;

		// Token: 0x040013B9 RID: 5049
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxSubTextureSize;

		// Token: 0x040013BA RID: 5050
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveFilters;

		// Token: 0x040013BB RID: 5051
		private static readonly IntPtr NativeFieldInfoPtr_m_CustomFilter;

		// Token: 0x040013BC RID: 5052
		private static readonly IntPtr NativeMethodInfoPtr_get_minAtlasSize_Public_get_Int32_0;

		// Token: 0x040013BD RID: 5053
		private static readonly IntPtr NativeMethodInfoPtr_set_minAtlasSize_Public_set_Void_Int32_0;

		// Token: 0x040013BE RID: 5054
		private static readonly IntPtr NativeMethodInfoPtr_get_maxAtlasSize_Public_get_Int32_0;

		// Token: 0x040013BF RID: 5055
		private static readonly IntPtr NativeMethodInfoPtr_set_maxAtlasSize_Public_set_Void_Int32_0;

		// Token: 0x040013C0 RID: 5056
		private static readonly IntPtr NativeMethodInfoPtr_get_maxSubTextureSize_Public_get_Int32_0;

		// Token: 0x040013C1 RID: 5057
		private static readonly IntPtr NativeMethodInfoPtr_set_maxSubTextureSize_Public_set_Void_Int32_0;

		// Token: 0x040013C2 RID: 5058
		private static readonly IntPtr NativeMethodInfoPtr_get_activeFilters_Public_get_DynamicAtlasFilters_0;

		// Token: 0x040013C3 RID: 5059
		private static readonly IntPtr NativeMethodInfoPtr_set_activeFilters_Public_set_Void_DynamicAtlasFilters_0;

		// Token: 0x040013C4 RID: 5060
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultFilters_Public_Static_get_DynamicAtlasFilters_0;

		// Token: 0x040013C5 RID: 5061
		private static readonly IntPtr NativeMethodInfoPtr_get_customFilter_Public_get_DynamicAtlasCustomFilter_0;

		// Token: 0x040013C6 RID: 5062
		private static readonly IntPtr NativeMethodInfoPtr_set_customFilter_Public_set_Void_DynamicAtlasCustomFilter_0;

		// Token: 0x040013C7 RID: 5063
		private static readonly IntPtr NativeMethodInfoPtr_get_defaults_Public_Static_get_DynamicAtlasSettings_0;

		// Token: 0x040013C8 RID: 5064
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
