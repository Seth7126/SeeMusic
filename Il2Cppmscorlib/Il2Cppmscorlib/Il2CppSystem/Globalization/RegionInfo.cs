using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200069D RID: 1693
	[Serializable]
	public class RegionInfo : Object
	{
		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x0600528A RID: 21130 RVA: 0x001BDF70 File Offset: 0x001BC170
		public unsafe static RegionInfo CurrentRegion
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1355757, RefRangeEnd = 1355761, XrefRangeStart = 1355745, XrefRangeEnd = 1355757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegionInfo.NativeMethodInfoPtr_get_CurrentRegion_Public_Static_get_RegionInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegionInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600528B RID: 21131 RVA: 0x001BDFB8 File Offset: 0x001BC1B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355761, XrefRangeEnd = 1355768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegionInfo(int culture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref culture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegionInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600528C RID: 21132 RVA: 0x001BE018 File Offset: 0x001BC218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355768, XrefRangeEnd = 1355777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegionInfo(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegionInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600528D RID: 21133 RVA: 0x001BE07C File Offset: 0x001BC27C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355816, RefRangeEnd = 1355817, XrefRangeStart = 1355777, XrefRangeEnd = 1355816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegionInfo(CultureInfo ci)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ci);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegionInfo.NativeMethodInfoPtr__ctor_Private_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600528E RID: 21134 RVA: 0x001BE0E0 File Offset: 0x001BC2E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355817, XrefRangeEnd = 1355819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetByTerritory(CultureInfo ci)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ci);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegionInfo.NativeMethodInfoPtr_GetByTerritory_Private_Boolean_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600528F RID: 21135 RVA: 0x001BE148 File Offset: 0x001BC348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355819, XrefRangeEnd = 1355820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool construct_internal_region_from_name(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegionInfo.NativeMethodInfoPtr_construct_internal_region_from_name_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x06005290 RID: 21136 RVA: 0x001BE1B0 File Offset: 0x001BC3B0
		public unsafe virtual string CurrencyEnglishName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_CurrencyEnglishName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x06005291 RID: 21137 RVA: 0x001BE208 File Offset: 0x001BC408
		public unsafe virtual string CurrencySymbol
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_CurrencySymbol_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x06005292 RID: 21138 RVA: 0x001BE260 File Offset: 0x001BC460
		public unsafe virtual string DisplayName
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x06005293 RID: 21139 RVA: 0x001BE2B8 File Offset: 0x001BC4B8
		public unsafe virtual string EnglishName
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_EnglishName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x06005294 RID: 21140 RVA: 0x001BE310 File Offset: 0x001BC510
		public unsafe virtual int GeoId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_GeoId_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x06005295 RID: 21141 RVA: 0x001BE36C File Offset: 0x001BC56C
		public unsafe virtual bool IsMetric
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355820, XrefRangeEnd = 1355826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_IsMetric_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x06005296 RID: 21142 RVA: 0x001BE3C8 File Offset: 0x001BC5C8
		public unsafe virtual string ISOCurrencySymbol
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_ISOCurrencySymbol_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x06005297 RID: 21143 RVA: 0x001BE420 File Offset: 0x001BC620
		public unsafe virtual string NativeName
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_NativeName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x06005298 RID: 21144 RVA: 0x001BE478 File Offset: 0x001BC678
		public unsafe virtual string CurrencyNativeName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_CurrencyNativeName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x06005299 RID: 21145 RVA: 0x001BE4D0 File Offset: 0x001BC6D0
		public unsafe virtual string Name
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x0600529A RID: 21146 RVA: 0x001BE528 File Offset: 0x001BC728
		public unsafe virtual string ThreeLetterISORegionName
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_ThreeLetterISORegionName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x0600529B RID: 21147 RVA: 0x001BE580 File Offset: 0x001BC780
		public unsafe virtual string ThreeLetterWindowsRegionName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_ThreeLetterWindowsRegionName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x0600529C RID: 21148 RVA: 0x001BE5D8 File Offset: 0x001BC7D8
		public unsafe virtual string TwoLetterISORegionName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_get_TwoLetterISORegionName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600529D RID: 21149 RVA: 0x001BE630 File Offset: 0x001BC830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355826, XrefRangeEnd = 1355829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600529E RID: 21150 RVA: 0x001BE6A4 File Offset: 0x001BC8A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355829, XrefRangeEnd = 1355830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600529F RID: 21151 RVA: 0x001BE700 File Offset: 0x001BC900
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 856441, RefRangeEnd = 856468, XrefRangeStart = 856441, XrefRangeEnd = 856468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegionInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060052A0 RID: 21152 RVA: 0x001BE758 File Offset: 0x001BC958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355830, XrefRangeEnd = 1355834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearCachedData()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegionInfo.NativeMethodInfoPtr_ClearCachedData_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060052A1 RID: 21153 RVA: 0x001BE78C File Offset: 0x001BC98C
		// Note: this type is marked as 'beforefieldinit'.
		static RegionInfo()
		{
			Il2CppClassPointerStore<RegionInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "RegionInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr);
			RegionInfo.NativeFieldInfoPtr_currentRegion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "currentRegion");
			RegionInfo.NativeFieldInfoPtr_regionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "regionId");
			RegionInfo.NativeFieldInfoPtr_iso2Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "iso2Name");
			RegionInfo.NativeFieldInfoPtr_iso3Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "iso3Name");
			RegionInfo.NativeFieldInfoPtr_win3Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "win3Name");
			RegionInfo.NativeFieldInfoPtr_englishName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "englishName");
			RegionInfo.NativeFieldInfoPtr_nativeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "nativeName");
			RegionInfo.NativeFieldInfoPtr_currencySymbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "currencySymbol");
			RegionInfo.NativeFieldInfoPtr_isoCurrencySymbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "isoCurrencySymbol");
			RegionInfo.NativeFieldInfoPtr_currencyEnglishName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "currencyEnglishName");
			RegionInfo.NativeFieldInfoPtr_currencyNativeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, "currencyNativeName");
			RegionInfo.NativeMethodInfoPtr_get_CurrentRegion_Public_Static_get_RegionInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674280);
			RegionInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674281);
			RegionInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674282);
			RegionInfo.NativeMethodInfoPtr__ctor_Private_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674283);
			RegionInfo.NativeMethodInfoPtr_GetByTerritory_Private_Boolean_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674284);
			RegionInfo.NativeMethodInfoPtr_construct_internal_region_from_name_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674285);
			RegionInfo.NativeMethodInfoPtr_get_CurrencyEnglishName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674286);
			RegionInfo.NativeMethodInfoPtr_get_CurrencySymbol_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674287);
			RegionInfo.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674288);
			RegionInfo.NativeMethodInfoPtr_get_EnglishName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674289);
			RegionInfo.NativeMethodInfoPtr_get_GeoId_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674290);
			RegionInfo.NativeMethodInfoPtr_get_IsMetric_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674291);
			RegionInfo.NativeMethodInfoPtr_get_ISOCurrencySymbol_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674292);
			RegionInfo.NativeMethodInfoPtr_get_NativeName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674293);
			RegionInfo.NativeMethodInfoPtr_get_CurrencyNativeName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674294);
			RegionInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674295);
			RegionInfo.NativeMethodInfoPtr_get_ThreeLetterISORegionName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674296);
			RegionInfo.NativeMethodInfoPtr_get_ThreeLetterWindowsRegionName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674297);
			RegionInfo.NativeMethodInfoPtr_get_TwoLetterISORegionName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674298);
			RegionInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674299);
			RegionInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674300);
			RegionInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674301);
			RegionInfo.NativeMethodInfoPtr_ClearCachedData_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegionInfo>.NativeClassPtr, 100674302);
		}

		// Token: 0x060052A2 RID: 21154 RVA: 0x0000215C File Offset: 0x0000035C
		public RegionInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x060052A3 RID: 21155 RVA: 0x001BEA64 File Offset: 0x001BCC64
		// (set) Token: 0x060052A4 RID: 21156 RVA: 0x001BEA8F File Offset: 0x001BCC8F
		public unsafe static RegionInfo currentRegion
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegionInfo.NativeFieldInfoPtr_currentRegion, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegionInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegionInfo.NativeFieldInfoPtr_currentRegion, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x060052A5 RID: 21157 RVA: 0x001BEAA4 File Offset: 0x001BCCA4
		// (set) Token: 0x060052A6 RID: 21158 RVA: 0x001BEACC File Offset: 0x001BCCCC
		public unsafe int regionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_regionId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_regionId)) = value;
			}
		}

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x060052A7 RID: 21159 RVA: 0x001BEAF0 File Offset: 0x001BCCF0
		// (set) Token: 0x060052A8 RID: 21160 RVA: 0x001BEB19 File Offset: 0x001BCD19
		public unsafe string iso2Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_iso2Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_iso2Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x060052A9 RID: 21161 RVA: 0x001BEB40 File Offset: 0x001BCD40
		// (set) Token: 0x060052AA RID: 21162 RVA: 0x001BEB69 File Offset: 0x001BCD69
		public unsafe string iso3Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_iso3Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_iso3Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x060052AB RID: 21163 RVA: 0x001BEB90 File Offset: 0x001BCD90
		// (set) Token: 0x060052AC RID: 21164 RVA: 0x001BEBB9 File Offset: 0x001BCDB9
		public unsafe string win3Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_win3Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_win3Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x060052AD RID: 21165 RVA: 0x001BEBE0 File Offset: 0x001BCDE0
		// (set) Token: 0x060052AE RID: 21166 RVA: 0x001BEC09 File Offset: 0x001BCE09
		public unsafe string englishName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_englishName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_englishName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x060052AF RID: 21167 RVA: 0x001BEC30 File Offset: 0x001BCE30
		// (set) Token: 0x060052B0 RID: 21168 RVA: 0x001BEC59 File Offset: 0x001BCE59
		public unsafe string nativeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_nativeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_nativeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x060052B1 RID: 21169 RVA: 0x001BEC80 File Offset: 0x001BCE80
		// (set) Token: 0x060052B2 RID: 21170 RVA: 0x001BECA9 File Offset: 0x001BCEA9
		public unsafe string currencySymbol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_currencySymbol);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_currencySymbol), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x060052B3 RID: 21171 RVA: 0x001BECD0 File Offset: 0x001BCED0
		// (set) Token: 0x060052B4 RID: 21172 RVA: 0x001BECF9 File Offset: 0x001BCEF9
		public unsafe string isoCurrencySymbol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_isoCurrencySymbol);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_isoCurrencySymbol), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x060052B5 RID: 21173 RVA: 0x001BED20 File Offset: 0x001BCF20
		// (set) Token: 0x060052B6 RID: 21174 RVA: 0x001BED49 File Offset: 0x001BCF49
		public unsafe string currencyEnglishName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_currencyEnglishName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_currencyEnglishName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x060052B7 RID: 21175 RVA: 0x001BED70 File Offset: 0x001BCF70
		// (set) Token: 0x060052B8 RID: 21176 RVA: 0x001BED99 File Offset: 0x001BCF99
		public unsafe string currencyNativeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_currencyNativeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegionInfo.NativeFieldInfoPtr_currencyNativeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040045DB RID: 17883
		private static readonly IntPtr NativeFieldInfoPtr_currentRegion;

		// Token: 0x040045DC RID: 17884
		private static readonly IntPtr NativeFieldInfoPtr_regionId;

		// Token: 0x040045DD RID: 17885
		private static readonly IntPtr NativeFieldInfoPtr_iso2Name;

		// Token: 0x040045DE RID: 17886
		private static readonly IntPtr NativeFieldInfoPtr_iso3Name;

		// Token: 0x040045DF RID: 17887
		private static readonly IntPtr NativeFieldInfoPtr_win3Name;

		// Token: 0x040045E0 RID: 17888
		private static readonly IntPtr NativeFieldInfoPtr_englishName;

		// Token: 0x040045E1 RID: 17889
		private static readonly IntPtr NativeFieldInfoPtr_nativeName;

		// Token: 0x040045E2 RID: 17890
		private static readonly IntPtr NativeFieldInfoPtr_currencySymbol;

		// Token: 0x040045E3 RID: 17891
		private static readonly IntPtr NativeFieldInfoPtr_isoCurrencySymbol;

		// Token: 0x040045E4 RID: 17892
		private static readonly IntPtr NativeFieldInfoPtr_currencyEnglishName;

		// Token: 0x040045E5 RID: 17893
		private static readonly IntPtr NativeFieldInfoPtr_currencyNativeName;

		// Token: 0x040045E6 RID: 17894
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentRegion_Public_Static_get_RegionInfo_0;

		// Token: 0x040045E7 RID: 17895
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040045E8 RID: 17896
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040045E9 RID: 17897
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_CultureInfo_0;

		// Token: 0x040045EA RID: 17898
		private static readonly IntPtr NativeMethodInfoPtr_GetByTerritory_Private_Boolean_CultureInfo_0;

		// Token: 0x040045EB RID: 17899
		private static readonly IntPtr NativeMethodInfoPtr_construct_internal_region_from_name_Private_Boolean_String_0;

		// Token: 0x040045EC RID: 17900
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrencyEnglishName_Public_Virtual_New_get_String_0;

		// Token: 0x040045ED RID: 17901
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrencySymbol_Public_Virtual_New_get_String_0;

		// Token: 0x040045EE RID: 17902
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Virtual_New_get_String_0;

		// Token: 0x040045EF RID: 17903
		private static readonly IntPtr NativeMethodInfoPtr_get_EnglishName_Public_Virtual_New_get_String_0;

		// Token: 0x040045F0 RID: 17904
		private static readonly IntPtr NativeMethodInfoPtr_get_GeoId_Public_Virtual_New_get_Int32_0;

		// Token: 0x040045F1 RID: 17905
		private static readonly IntPtr NativeMethodInfoPtr_get_IsMetric_Public_Virtual_New_get_Boolean_0;

		// Token: 0x040045F2 RID: 17906
		private static readonly IntPtr NativeMethodInfoPtr_get_ISOCurrencySymbol_Public_Virtual_New_get_String_0;

		// Token: 0x040045F3 RID: 17907
		private static readonly IntPtr NativeMethodInfoPtr_get_NativeName_Public_Virtual_New_get_String_0;

		// Token: 0x040045F4 RID: 17908
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrencyNativeName_Public_Virtual_New_get_String_0;

		// Token: 0x040045F5 RID: 17909
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0;

		// Token: 0x040045F6 RID: 17910
		private static readonly IntPtr NativeMethodInfoPtr_get_ThreeLetterISORegionName_Public_Virtual_New_get_String_0;

		// Token: 0x040045F7 RID: 17911
		private static readonly IntPtr NativeMethodInfoPtr_get_ThreeLetterWindowsRegionName_Public_Virtual_New_get_String_0;

		// Token: 0x040045F8 RID: 17912
		private static readonly IntPtr NativeMethodInfoPtr_get_TwoLetterISORegionName_Public_Virtual_New_get_String_0;

		// Token: 0x040045F9 RID: 17913
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040045FA RID: 17914
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040045FB RID: 17915
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040045FC RID: 17916
		private static readonly IntPtr NativeMethodInfoPtr_ClearCachedData_Internal_Static_Void_0;
	}
}
