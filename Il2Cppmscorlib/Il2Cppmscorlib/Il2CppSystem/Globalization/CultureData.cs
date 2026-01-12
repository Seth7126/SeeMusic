using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200068F RID: 1679
	public class CultureData : Object
	{
		// Token: 0x06005107 RID: 20743 RVA: 0x001B71E4 File Offset: 0x001B53E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureData(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureData>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr__ctor_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x06005108 RID: 20744 RVA: 0x001B7248 File Offset: 0x001B5448
		public unsafe static CultureData Invariant
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1352877, RefRangeEnd = 1352879, XrefRangeStart = 1352798, XrefRangeEnd = 1352877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_Invariant_Public_Static_get_CultureData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureData>(intPtr3) : null;
			}
		}

		// Token: 0x06005109 RID: 20745 RVA: 0x001B7290 File Offset: 0x001B5490
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1352884, RefRangeEnd = 1352886, XrefRangeStart = 1352879, XrefRangeEnd = 1352884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureData GetCultureData(string cultureName, bool useUserOverride)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(cultureName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useUserOverride;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_GetCultureData_Public_Static_CultureData_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureData>(intPtr3) : null;
		}

		// Token: 0x0600510A RID: 20746 RVA: 0x001B7304 File Offset: 0x001B5504
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1352895, RefRangeEnd = 1352900, XrefRangeStart = 1352886, XrefRangeEnd = 1352895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureData GetCultureData(string cultureName, bool useUserOverride, int datetimeIndex, int calendarId, int numberIndex, string iso2lang, int ansiCodePage, int oemCodePage, int macCodePage, int ebcdicCodePage, bool rightToLeft, string listSeparator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(cultureName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useUserOverride;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref datetimeIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calendarId;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numberIndex;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(iso2lang);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ansiCodePage;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oemCodePage;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref macCodePage;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ebcdicCodePage;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightToLeft;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(listSeparator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_GetCultureData_Public_Static_CultureData_String_Boolean_Int32_Int32_Int32_String_Int32_Int32_Int32_Int32_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureData>(intPtr3) : null;
		}

		// Token: 0x0600510B RID: 20747 RVA: 0x001B7444 File Offset: 0x001B5644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1352900, XrefRangeEnd = 1352901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fill_culture_data(int datetimeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref datetimeIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_fill_culture_data_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600510C RID: 20748 RVA: 0x001B7498 File Offset: 0x001B5698
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1352911, RefRangeEnd = 1352927, XrefRangeStart = 1352901, XrefRangeEnd = 1352911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CalendarData GetCalendar(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_GetCalendar_Public_CalendarData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CalendarData>(intPtr3) : null;
			}
		}

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x0600510D RID: 20749 RVA: 0x001B7500 File Offset: 0x001B5700
		public unsafe Il2CppStringArray LongTimes
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1290293, RefRangeEnd = 1290301, XrefRangeStart = 1290293, XrefRangeEnd = 1290301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_LongTimes_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x0600510E RID: 20750 RVA: 0x001B7558 File Offset: 0x001B5758
		public unsafe Il2CppStringArray ShortTimes
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 581617, RefRangeEnd = 581623, XrefRangeStart = 581617, XrefRangeEnd = 581623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_ShortTimes_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x0600510F RID: 20751 RVA: 0x001B75B0 File Offset: 0x001B57B0
		public unsafe string SISO639LANGNAME
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_SISO639LANGNAME_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x06005110 RID: 20752 RVA: 0x001B75FC File Offset: 0x001B57FC
		public unsafe int prop_Int32_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_IFIRSTDAYOFWEEK_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x06005111 RID: 20753 RVA: 0x001B764C File Offset: 0x001B584C
		public unsafe int IFIRSTWEEKOFYEAR
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_IFIRSTWEEKOFYEAR_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x06005112 RID: 20754 RVA: 0x001B769C File Offset: 0x001B589C
		public unsafe string SAM1159
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_SAM1159_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x06005113 RID: 20755 RVA: 0x001B76E8 File Offset: 0x001B58E8
		public unsafe string SPM2359
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_SPM2359_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x06005114 RID: 20756 RVA: 0x001B7734 File Offset: 0x001B5934
		public unsafe string TimeSeparator
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_TimeSeparator_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x06005115 RID: 20757 RVA: 0x001B7780 File Offset: 0x001B5980
		public unsafe Il2CppStructArray<int> CalendarIds
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1352939, RefRangeEnd = 1352942, XrefRangeStart = 1352927, XrefRangeEnd = 1352939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_CalendarIds_Internal_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06005116 RID: 20758 RVA: 0x001B77D8 File Offset: 0x001B59D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1352973, RefRangeEnd = 1352975, XrefRangeStart = 1352942, XrefRangeEnd = 1352973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<CalendarId> GetCalendarIds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_GetCalendarIds_Internal_Il2CppStructArray_1_CalendarId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<CalendarId>>(intPtr3) : null;
		}

		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x06005117 RID: 20759 RVA: 0x001B7830 File Offset: 0x001B5A30
		public unsafe bool IsInvariantCulture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1352975, XrefRangeEnd = 1352976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_IsInvariantCulture_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x06005118 RID: 20760 RVA: 0x001B7880 File Offset: 0x001B5A80
		public unsafe string CultureName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_CultureName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x06005119 RID: 20761 RVA: 0x001B78CC File Offset: 0x001B5ACC
		public unsafe string prop_String_0
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1352978, RefRangeEnd = 1352979, XrefRangeStart = 1352976, XrefRangeEnd = 1352978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_SCOMPAREINFO_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x0600511A RID: 20762 RVA: 0x001B7918 File Offset: 0x001B5B18
		public unsafe string prop_String_1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_STEXTINFO_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x0600511B RID: 20763 RVA: 0x001B7964 File Offset: 0x001B5B64
		public unsafe bool UseUserOverride
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_get_UseUserOverride_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600511C RID: 20764 RVA: 0x001B79B4 File Offset: 0x001B5BB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1352980, RefRangeEnd = 1352982, XrefRangeStart = 1352979, XrefRangeEnd = 1352980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray EraNames(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_EraNames_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x0600511D RID: 20765 RVA: 0x001B7A1C File Offset: 0x001B5C1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1352983, RefRangeEnd = 1352985, XrefRangeStart = 1352982, XrefRangeEnd = 1352983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray AbbrevEraNames(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_AbbrevEraNames_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x0600511E RID: 20766 RVA: 0x001B7A84 File Offset: 0x001B5C84
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1352986, RefRangeEnd = 1352989, XrefRangeStart = 1352985, XrefRangeEnd = 1352986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray AbbreviatedEnglishEraNames(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_AbbreviatedEnglishEraNames_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x0600511F RID: 20767 RVA: 0x001B7AEC File Offset: 0x001B5CEC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1352990, RefRangeEnd = 1352995, XrefRangeStart = 1352989, XrefRangeEnd = 1352990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray ShortDates(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_ShortDates_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005120 RID: 20768 RVA: 0x001B7B54 File Offset: 0x001B5D54
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1352996, RefRangeEnd = 1353001, XrefRangeStart = 1352995, XrefRangeEnd = 1352996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray LongDates(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_LongDates_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005121 RID: 20769 RVA: 0x001B7BBC File Offset: 0x001B5DBC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1353002, RefRangeEnd = 1353007, XrefRangeStart = 1353001, XrefRangeEnd = 1353002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray YearMonths(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_YearMonths_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005122 RID: 20770 RVA: 0x001B7C24 File Offset: 0x001B5E24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1353008, RefRangeEnd = 1353009, XrefRangeStart = 1353007, XrefRangeEnd = 1353008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray DayNames(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_DayNames_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005123 RID: 20771 RVA: 0x001B7C8C File Offset: 0x001B5E8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1353010, RefRangeEnd = 1353011, XrefRangeStart = 1353009, XrefRangeEnd = 1353010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray AbbreviatedDayNames(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_AbbreviatedDayNames_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005124 RID: 20772 RVA: 0x001B7CF4 File Offset: 0x001B5EF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1353012, RefRangeEnd = 1353013, XrefRangeStart = 1353011, XrefRangeEnd = 1353012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray MonthNames(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_MonthNames_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005125 RID: 20773 RVA: 0x001B7D5C File Offset: 0x001B5F5C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1353014, RefRangeEnd = 1353018, XrefRangeStart = 1353013, XrefRangeEnd = 1353014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GenitiveMonthNames(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_GenitiveMonthNames_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005126 RID: 20774 RVA: 0x001B7DC4 File Offset: 0x001B5FC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1353019, RefRangeEnd = 1353020, XrefRangeStart = 1353018, XrefRangeEnd = 1353019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray AbbreviatedMonthNames(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_AbbreviatedMonthNames_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005127 RID: 20775 RVA: 0x001B7E2C File Offset: 0x001B602C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1353021, RefRangeEnd = 1353023, XrefRangeStart = 1353020, XrefRangeEnd = 1353021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray AbbreviatedGenitiveMonthNames(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_AbbreviatedGenitiveMonthNames_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005128 RID: 20776 RVA: 0x001B7E94 File Offset: 0x001B6094
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1353024, RefRangeEnd = 1353026, XrefRangeStart = 1353023, XrefRangeEnd = 1353024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray LeapYearMonthNames(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_LeapYearMonthNames_Internal_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005129 RID: 20777 RVA: 0x001B7EFC File Offset: 0x001B60FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1353027, RefRangeEnd = 1353029, XrefRangeStart = 1353026, XrefRangeEnd = 1353027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string MonthDay(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_MonthDay_Internal_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600512A RID: 20778 RVA: 0x001B7F5C File Offset: 0x001B615C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1353033, RefRangeEnd = 1353037, XrefRangeStart = 1353029, XrefRangeEnd = 1353033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string DateSeparator(int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_DateSeparator_Internal_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600512B RID: 20779 RVA: 0x001B7FBC File Offset: 0x001B61BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1353037, XrefRangeEnd = 1353040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDateSeparator(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_GetDateSeparator_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600512C RID: 20780 RVA: 0x001B8010 File Offset: 0x001B6210
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1353056, RefRangeEnd = 1353057, XrefRangeStart = 1353040, XrefRangeEnd = 1353056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetSeparator(string format, string timeParts)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(timeParts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_GetSeparator_Private_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600512D RID: 20781 RVA: 0x001B807C File Offset: 0x001B627C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1353057, XrefRangeEnd = 1353063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOfTimePart(string format, int startIndex, string timeParts)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(timeParts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_IndexOfTimePart_Private_Static_Int32_String_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600512E RID: 20782 RVA: 0x001B8100 File Offset: 0x001B6300
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1353077, RefRangeEnd = 1353078, XrefRangeStart = 1353063, XrefRangeEnd = 1353077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string UnescapeNlsString(string str, int start, int end)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_UnescapeNlsString_Private_Static_String_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600512F RID: 20783 RVA: 0x001B817C File Offset: 0x001B637C
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray ReescapeWin32Strings(Il2CppStringArray array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_ReescapeWin32Strings_Internal_Static_Il2CppStringArray_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005130 RID: 20784 RVA: 0x001B81DC File Offset: 0x001B63DC
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ReescapeWin32String(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_ReescapeWin32String_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005131 RID: 20785 RVA: 0x001B8230 File Offset: 0x001B6430
		[CallerCount(0)]
		public unsafe static int strlen(byte* s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_strlen_Private_Static_Int32_ptr_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005132 RID: 20786 RVA: 0x001B8288 File Offset: 0x001B6488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1353078, XrefRangeEnd = 1353081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string idx2string(byte* data, int idx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_idx2string_Private_Static_String_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005133 RID: 20787 RVA: 0x001B82F0 File Offset: 0x001B64F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1353085, RefRangeEnd = 1353087, XrefRangeStart = 1353081, XrefRangeEnd = 1353085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<int> create_group_sizes_array(int gs0, int gs1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref gs0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gs1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_create_group_sizes_array_Private_Il2CppStructArray_1_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06005134 RID: 20788 RVA: 0x001B836C File Offset: 0x001B656C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1353133, RefRangeEnd = 1353134, XrefRangeStart = 1353087, XrefRangeEnd = 1353133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetNFIValues(NumberFormatInfo nfi)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nfi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_GetNFIValues_Internal_Void_NumberFormatInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005135 RID: 20789 RVA: 0x001B83C8 File Offset: 0x001B65C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1353134, XrefRangeEnd = 1353135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte* fill_number_data(int index, ref CultureData.NumberFormatEntryManaged nfe)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nfe;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureData.NativeMethodInfoPtr_fill_number_data_Private_Static_ptr_Byte_Int32_byref_NumberFormatEntryManaged_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr3) : null;
		}

		// Token: 0x06005136 RID: 20790 RVA: 0x001B8438 File Offset: 0x001B6638
		// Note: this type is marked as 'beforefieldinit'.
		static CultureData()
		{
			Il2CppClassPointerStore<CultureData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "CultureData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CultureData>.NativeClassPtr);
			CultureData.NativeFieldInfoPtr_sAM1159 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "sAM1159");
			CultureData.NativeFieldInfoPtr_sPM2359 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "sPM2359");
			CultureData.NativeFieldInfoPtr_sTimeSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "sTimeSeparator");
			CultureData.NativeFieldInfoPtr_saLongTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "saLongTimes");
			CultureData.NativeFieldInfoPtr_saShortTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "saShortTimes");
			CultureData.NativeFieldInfoPtr_iFirstDayOfWeek = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "iFirstDayOfWeek");
			CultureData.NativeFieldInfoPtr_iFirstWeekOfYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "iFirstWeekOfYear");
			CultureData.NativeFieldInfoPtr_waCalendars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "waCalendars");
			CultureData.NativeFieldInfoPtr_calendars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "calendars");
			CultureData.NativeFieldInfoPtr_sISO639Language = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "sISO639Language");
			CultureData.NativeFieldInfoPtr_sRealName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "sRealName");
			CultureData.NativeFieldInfoPtr_bUseOverrides = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "bUseOverrides");
			CultureData.NativeFieldInfoPtr_calendarId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "calendarId");
			CultureData.NativeFieldInfoPtr_numberIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "numberIndex");
			CultureData.NativeFieldInfoPtr_iDefaultAnsiCodePage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "iDefaultAnsiCodePage");
			CultureData.NativeFieldInfoPtr_iDefaultOemCodePage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "iDefaultOemCodePage");
			CultureData.NativeFieldInfoPtr_iDefaultMacCodePage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "iDefaultMacCodePage");
			CultureData.NativeFieldInfoPtr_iDefaultEbcdicCodePage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "iDefaultEbcdicCodePage");
			CultureData.NativeFieldInfoPtr_isRightToLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "isRightToLeft");
			CultureData.NativeFieldInfoPtr_sListSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "sListSeparator");
			CultureData.NativeFieldInfoPtr_s_Invariant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "s_Invariant");
			CultureData.NativeMethodInfoPtr__ctor_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674133);
			CultureData.NativeMethodInfoPtr_get_Invariant_Public_Static_get_CultureData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674134);
			CultureData.NativeMethodInfoPtr_GetCultureData_Public_Static_CultureData_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674135);
			CultureData.NativeMethodInfoPtr_GetCultureData_Public_Static_CultureData_String_Boolean_Int32_Int32_Int32_String_Int32_Int32_Int32_Int32_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674136);
			CultureData.NativeMethodInfoPtr_fill_culture_data_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674137);
			CultureData.NativeMethodInfoPtr_GetCalendar_Public_CalendarData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674138);
			CultureData.NativeMethodInfoPtr_get_LongTimes_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674139);
			CultureData.NativeMethodInfoPtr_get_ShortTimes_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674140);
			CultureData.NativeMethodInfoPtr_get_SISO639LANGNAME_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674141);
			CultureData.NativeMethodInfoPtr_get_IFIRSTDAYOFWEEK_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674142);
			CultureData.NativeMethodInfoPtr_get_IFIRSTWEEKOFYEAR_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674143);
			CultureData.NativeMethodInfoPtr_get_SAM1159_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674144);
			CultureData.NativeMethodInfoPtr_get_SPM2359_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674145);
			CultureData.NativeMethodInfoPtr_get_TimeSeparator_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674146);
			CultureData.NativeMethodInfoPtr_get_CalendarIds_Internal_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674147);
			CultureData.NativeMethodInfoPtr_GetCalendarIds_Internal_Il2CppStructArray_1_CalendarId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674148);
			CultureData.NativeMethodInfoPtr_get_IsInvariantCulture_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674149);
			CultureData.NativeMethodInfoPtr_get_CultureName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674150);
			CultureData.NativeMethodInfoPtr_get_SCOMPAREINFO_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674151);
			CultureData.NativeMethodInfoPtr_get_STEXTINFO_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674152);
			CultureData.NativeMethodInfoPtr_get_UseUserOverride_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674153);
			CultureData.NativeMethodInfoPtr_EraNames_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674154);
			CultureData.NativeMethodInfoPtr_AbbrevEraNames_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674155);
			CultureData.NativeMethodInfoPtr_AbbreviatedEnglishEraNames_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674156);
			CultureData.NativeMethodInfoPtr_ShortDates_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674157);
			CultureData.NativeMethodInfoPtr_LongDates_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674158);
			CultureData.NativeMethodInfoPtr_YearMonths_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674159);
			CultureData.NativeMethodInfoPtr_DayNames_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674160);
			CultureData.NativeMethodInfoPtr_AbbreviatedDayNames_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674161);
			CultureData.NativeMethodInfoPtr_MonthNames_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674162);
			CultureData.NativeMethodInfoPtr_GenitiveMonthNames_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674163);
			CultureData.NativeMethodInfoPtr_AbbreviatedMonthNames_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674164);
			CultureData.NativeMethodInfoPtr_AbbreviatedGenitiveMonthNames_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674165);
			CultureData.NativeMethodInfoPtr_LeapYearMonthNames_Internal_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674166);
			CultureData.NativeMethodInfoPtr_MonthDay_Internal_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674167);
			CultureData.NativeMethodInfoPtr_DateSeparator_Internal_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674168);
			CultureData.NativeMethodInfoPtr_GetDateSeparator_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674169);
			CultureData.NativeMethodInfoPtr_GetSeparator_Private_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674170);
			CultureData.NativeMethodInfoPtr_IndexOfTimePart_Private_Static_Int32_String_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674171);
			CultureData.NativeMethodInfoPtr_UnescapeNlsString_Private_Static_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674172);
			CultureData.NativeMethodInfoPtr_ReescapeWin32Strings_Internal_Static_Il2CppStringArray_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674173);
			CultureData.NativeMethodInfoPtr_ReescapeWin32String_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674174);
			CultureData.NativeMethodInfoPtr_strlen_Private_Static_Int32_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674175);
			CultureData.NativeMethodInfoPtr_idx2string_Private_Static_String_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674176);
			CultureData.NativeMethodInfoPtr_create_group_sizes_array_Private_Il2CppStructArray_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674177);
			CultureData.NativeMethodInfoPtr_GetNFIValues_Internal_Void_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674178);
			CultureData.NativeMethodInfoPtr_fill_number_data_Private_Static_ptr_Byte_Int32_byref_NumberFormatEntryManaged_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureData>.NativeClassPtr, 100674179);
		}

		// Token: 0x06005137 RID: 20791 RVA: 0x0000215C File Offset: 0x0000035C
		public CultureData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x06005138 RID: 20792 RVA: 0x001B89B8 File Offset: 0x001B6BB8
		// (set) Token: 0x06005139 RID: 20793 RVA: 0x001B89E1 File Offset: 0x001B6BE1
		public unsafe string sAM1159
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sAM1159);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sAM1159), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x0600513A RID: 20794 RVA: 0x001B8A08 File Offset: 0x001B6C08
		// (set) Token: 0x0600513B RID: 20795 RVA: 0x001B8A31 File Offset: 0x001B6C31
		public unsafe string sPM2359
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sPM2359);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sPM2359), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x0600513C RID: 20796 RVA: 0x001B8A58 File Offset: 0x001B6C58
		// (set) Token: 0x0600513D RID: 20797 RVA: 0x001B8A81 File Offset: 0x001B6C81
		public unsafe string sTimeSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sTimeSeparator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sTimeSeparator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x0600513E RID: 20798 RVA: 0x001B8AA8 File Offset: 0x001B6CA8
		// (set) Token: 0x0600513F RID: 20799 RVA: 0x001B8ADC File Offset: 0x001B6CDC
		public unsafe Il2CppStringArray saLongTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_saLongTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_saLongTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x06005140 RID: 20800 RVA: 0x001B8B04 File Offset: 0x001B6D04
		// (set) Token: 0x06005141 RID: 20801 RVA: 0x001B8B38 File Offset: 0x001B6D38
		public unsafe Il2CppStringArray saShortTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_saShortTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_saShortTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06005142 RID: 20802 RVA: 0x001B8B60 File Offset: 0x001B6D60
		// (set) Token: 0x06005143 RID: 20803 RVA: 0x001B8B88 File Offset: 0x001B6D88
		public unsafe int iFirstDayOfWeek
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iFirstDayOfWeek);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iFirstDayOfWeek)) = value;
			}
		}

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06005144 RID: 20804 RVA: 0x001B8BAC File Offset: 0x001B6DAC
		// (set) Token: 0x06005145 RID: 20805 RVA: 0x001B8BD4 File Offset: 0x001B6DD4
		public unsafe int iFirstWeekOfYear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iFirstWeekOfYear);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iFirstWeekOfYear)) = value;
			}
		}

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06005146 RID: 20806 RVA: 0x001B8BF8 File Offset: 0x001B6DF8
		// (set) Token: 0x06005147 RID: 20807 RVA: 0x001B8C2C File Offset: 0x001B6E2C
		public unsafe Il2CppStructArray<int> waCalendars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_waCalendars);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_waCalendars), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x06005148 RID: 20808 RVA: 0x001B8C54 File Offset: 0x001B6E54
		// (set) Token: 0x06005149 RID: 20809 RVA: 0x001B8C88 File Offset: 0x001B6E88
		public unsafe Il2CppReferenceArray<CalendarData> calendars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_calendars);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CalendarData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_calendars), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x0600514A RID: 20810 RVA: 0x001B8CB0 File Offset: 0x001B6EB0
		// (set) Token: 0x0600514B RID: 20811 RVA: 0x001B8CD9 File Offset: 0x001B6ED9
		public unsafe string sISO639Language
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sISO639Language);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sISO639Language), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x0600514C RID: 20812 RVA: 0x001B8D00 File Offset: 0x001B6F00
		// (set) Token: 0x0600514D RID: 20813 RVA: 0x001B8D29 File Offset: 0x001B6F29
		public unsafe string sRealName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sRealName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sRealName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x0600514E RID: 20814 RVA: 0x001B8D50 File Offset: 0x001B6F50
		// (set) Token: 0x0600514F RID: 20815 RVA: 0x001B8D78 File Offset: 0x001B6F78
		public unsafe bool bUseOverrides
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_bUseOverrides);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_bUseOverrides)) = value;
			}
		}

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x06005150 RID: 20816 RVA: 0x001B8D9C File Offset: 0x001B6F9C
		// (set) Token: 0x06005151 RID: 20817 RVA: 0x001B8DC4 File Offset: 0x001B6FC4
		public unsafe int calendarId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_calendarId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_calendarId)) = value;
			}
		}

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06005152 RID: 20818 RVA: 0x001B8DE8 File Offset: 0x001B6FE8
		// (set) Token: 0x06005153 RID: 20819 RVA: 0x001B8E10 File Offset: 0x001B7010
		public unsafe int numberIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_numberIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_numberIndex)) = value;
			}
		}

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x06005154 RID: 20820 RVA: 0x001B8E34 File Offset: 0x001B7034
		// (set) Token: 0x06005155 RID: 20821 RVA: 0x001B8E5C File Offset: 0x001B705C
		public unsafe int iDefaultAnsiCodePage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iDefaultAnsiCodePage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iDefaultAnsiCodePage)) = value;
			}
		}

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x06005156 RID: 20822 RVA: 0x001B8E80 File Offset: 0x001B7080
		// (set) Token: 0x06005157 RID: 20823 RVA: 0x001B8EA8 File Offset: 0x001B70A8
		public unsafe int iDefaultOemCodePage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iDefaultOemCodePage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iDefaultOemCodePage)) = value;
			}
		}

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x06005158 RID: 20824 RVA: 0x001B8ECC File Offset: 0x001B70CC
		// (set) Token: 0x06005159 RID: 20825 RVA: 0x001B8EF4 File Offset: 0x001B70F4
		public unsafe int iDefaultMacCodePage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iDefaultMacCodePage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iDefaultMacCodePage)) = value;
			}
		}

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x0600515A RID: 20826 RVA: 0x001B8F18 File Offset: 0x001B7118
		// (set) Token: 0x0600515B RID: 20827 RVA: 0x001B8F40 File Offset: 0x001B7140
		public unsafe int iDefaultEbcdicCodePage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iDefaultEbcdicCodePage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_iDefaultEbcdicCodePage)) = value;
			}
		}

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x0600515C RID: 20828 RVA: 0x001B8F64 File Offset: 0x001B7164
		// (set) Token: 0x0600515D RID: 20829 RVA: 0x001B8F8C File Offset: 0x001B718C
		public unsafe bool isRightToLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_isRightToLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_isRightToLeft)) = value;
			}
		}

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x0600515E RID: 20830 RVA: 0x001B8FB0 File Offset: 0x001B71B0
		// (set) Token: 0x0600515F RID: 20831 RVA: 0x001B8FD9 File Offset: 0x001B71D9
		public unsafe string sListSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sListSeparator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureData.NativeFieldInfoPtr_sListSeparator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x06005160 RID: 20832 RVA: 0x001B9000 File Offset: 0x001B7200
		// (set) Token: 0x06005161 RID: 20833 RVA: 0x001B902B File Offset: 0x001B722B
		public unsafe static CultureData s_Invariant
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CultureData.NativeFieldInfoPtr_s_Invariant, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureData>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureData.NativeFieldInfoPtr_s_Invariant, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040044A9 RID: 17577
		private static readonly IntPtr NativeFieldInfoPtr_sAM1159;

		// Token: 0x040044AA RID: 17578
		private static readonly IntPtr NativeFieldInfoPtr_sPM2359;

		// Token: 0x040044AB RID: 17579
		private static readonly IntPtr NativeFieldInfoPtr_sTimeSeparator;

		// Token: 0x040044AC RID: 17580
		private static readonly IntPtr NativeFieldInfoPtr_saLongTimes;

		// Token: 0x040044AD RID: 17581
		private static readonly IntPtr NativeFieldInfoPtr_saShortTimes;

		// Token: 0x040044AE RID: 17582
		private static readonly IntPtr NativeFieldInfoPtr_iFirstDayOfWeek;

		// Token: 0x040044AF RID: 17583
		private static readonly IntPtr NativeFieldInfoPtr_iFirstWeekOfYear;

		// Token: 0x040044B0 RID: 17584
		private static readonly IntPtr NativeFieldInfoPtr_waCalendars;

		// Token: 0x040044B1 RID: 17585
		private static readonly IntPtr NativeFieldInfoPtr_calendars;

		// Token: 0x040044B2 RID: 17586
		private static readonly IntPtr NativeFieldInfoPtr_sISO639Language;

		// Token: 0x040044B3 RID: 17587
		private static readonly IntPtr NativeFieldInfoPtr_sRealName;

		// Token: 0x040044B4 RID: 17588
		private static readonly IntPtr NativeFieldInfoPtr_bUseOverrides;

		// Token: 0x040044B5 RID: 17589
		private static readonly IntPtr NativeFieldInfoPtr_calendarId;

		// Token: 0x040044B6 RID: 17590
		private static readonly IntPtr NativeFieldInfoPtr_numberIndex;

		// Token: 0x040044B7 RID: 17591
		private static readonly IntPtr NativeFieldInfoPtr_iDefaultAnsiCodePage;

		// Token: 0x040044B8 RID: 17592
		private static readonly IntPtr NativeFieldInfoPtr_iDefaultOemCodePage;

		// Token: 0x040044B9 RID: 17593
		private static readonly IntPtr NativeFieldInfoPtr_iDefaultMacCodePage;

		// Token: 0x040044BA RID: 17594
		private static readonly IntPtr NativeFieldInfoPtr_iDefaultEbcdicCodePage;

		// Token: 0x040044BB RID: 17595
		private static readonly IntPtr NativeFieldInfoPtr_isRightToLeft;

		// Token: 0x040044BC RID: 17596
		private static readonly IntPtr NativeFieldInfoPtr_sListSeparator;

		// Token: 0x040044BD RID: 17597
		private static readonly IntPtr NativeFieldInfoPtr_s_Invariant;

		// Token: 0x040044BE RID: 17598
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_0;

		// Token: 0x040044BF RID: 17599
		private static readonly IntPtr NativeMethodInfoPtr_get_Invariant_Public_Static_get_CultureData_0;

		// Token: 0x040044C0 RID: 17600
		private static readonly IntPtr NativeMethodInfoPtr_GetCultureData_Public_Static_CultureData_String_Boolean_0;

		// Token: 0x040044C1 RID: 17601
		private static readonly IntPtr NativeMethodInfoPtr_GetCultureData_Public_Static_CultureData_String_Boolean_Int32_Int32_Int32_String_Int32_Int32_Int32_Int32_Boolean_String_0;

		// Token: 0x040044C2 RID: 17602
		private static readonly IntPtr NativeMethodInfoPtr_fill_culture_data_Private_Void_Int32_0;

		// Token: 0x040044C3 RID: 17603
		private static readonly IntPtr NativeMethodInfoPtr_GetCalendar_Public_CalendarData_Int32_0;

		// Token: 0x040044C4 RID: 17604
		private static readonly IntPtr NativeMethodInfoPtr_get_LongTimes_Internal_get_Il2CppStringArray_0;

		// Token: 0x040044C5 RID: 17605
		private static readonly IntPtr NativeMethodInfoPtr_get_ShortTimes_Internal_get_Il2CppStringArray_0;

		// Token: 0x040044C6 RID: 17606
		private static readonly IntPtr NativeMethodInfoPtr_get_SISO639LANGNAME_Internal_get_String_0;

		// Token: 0x040044C7 RID: 17607
		private static readonly IntPtr NativeMethodInfoPtr_get_IFIRSTDAYOFWEEK_Internal_get_Int32_0;

		// Token: 0x040044C8 RID: 17608
		private static readonly IntPtr NativeMethodInfoPtr_get_IFIRSTWEEKOFYEAR_Internal_get_Int32_0;

		// Token: 0x040044C9 RID: 17609
		private static readonly IntPtr NativeMethodInfoPtr_get_SAM1159_Internal_get_String_0;

		// Token: 0x040044CA RID: 17610
		private static readonly IntPtr NativeMethodInfoPtr_get_SPM2359_Internal_get_String_0;

		// Token: 0x040044CB RID: 17611
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeSeparator_Internal_get_String_0;

		// Token: 0x040044CC RID: 17612
		private static readonly IntPtr NativeMethodInfoPtr_get_CalendarIds_Internal_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x040044CD RID: 17613
		private static readonly IntPtr NativeMethodInfoPtr_GetCalendarIds_Internal_Il2CppStructArray_1_CalendarId_0;

		// Token: 0x040044CE RID: 17614
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInvariantCulture_Internal_get_Boolean_0;

		// Token: 0x040044CF RID: 17615
		private static readonly IntPtr NativeMethodInfoPtr_get_CultureName_Internal_get_String_0;

		// Token: 0x040044D0 RID: 17616
		private static readonly IntPtr NativeMethodInfoPtr_get_SCOMPAREINFO_Internal_get_String_0;

		// Token: 0x040044D1 RID: 17617
		private static readonly IntPtr NativeMethodInfoPtr_get_STEXTINFO_Internal_get_String_0;

		// Token: 0x040044D2 RID: 17618
		private static readonly IntPtr NativeMethodInfoPtr_get_UseUserOverride_Internal_get_Boolean_0;

		// Token: 0x040044D3 RID: 17619
		private static readonly IntPtr NativeMethodInfoPtr_EraNames_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044D4 RID: 17620
		private static readonly IntPtr NativeMethodInfoPtr_AbbrevEraNames_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044D5 RID: 17621
		private static readonly IntPtr NativeMethodInfoPtr_AbbreviatedEnglishEraNames_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044D6 RID: 17622
		private static readonly IntPtr NativeMethodInfoPtr_ShortDates_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044D7 RID: 17623
		private static readonly IntPtr NativeMethodInfoPtr_LongDates_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044D8 RID: 17624
		private static readonly IntPtr NativeMethodInfoPtr_YearMonths_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044D9 RID: 17625
		private static readonly IntPtr NativeMethodInfoPtr_DayNames_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044DA RID: 17626
		private static readonly IntPtr NativeMethodInfoPtr_AbbreviatedDayNames_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044DB RID: 17627
		private static readonly IntPtr NativeMethodInfoPtr_MonthNames_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044DC RID: 17628
		private static readonly IntPtr NativeMethodInfoPtr_GenitiveMonthNames_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044DD RID: 17629
		private static readonly IntPtr NativeMethodInfoPtr_AbbreviatedMonthNames_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044DE RID: 17630
		private static readonly IntPtr NativeMethodInfoPtr_AbbreviatedGenitiveMonthNames_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044DF RID: 17631
		private static readonly IntPtr NativeMethodInfoPtr_LeapYearMonthNames_Internal_Il2CppStringArray_Int32_0;

		// Token: 0x040044E0 RID: 17632
		private static readonly IntPtr NativeMethodInfoPtr_MonthDay_Internal_String_Int32_0;

		// Token: 0x040044E1 RID: 17633
		private static readonly IntPtr NativeMethodInfoPtr_DateSeparator_Internal_String_Int32_0;

		// Token: 0x040044E2 RID: 17634
		private static readonly IntPtr NativeMethodInfoPtr_GetDateSeparator_Private_Static_String_String_0;

		// Token: 0x040044E3 RID: 17635
		private static readonly IntPtr NativeMethodInfoPtr_GetSeparator_Private_Static_String_String_String_0;

		// Token: 0x040044E4 RID: 17636
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfTimePart_Private_Static_Int32_String_Int32_String_0;

		// Token: 0x040044E5 RID: 17637
		private static readonly IntPtr NativeMethodInfoPtr_UnescapeNlsString_Private_Static_String_String_Int32_Int32_0;

		// Token: 0x040044E6 RID: 17638
		private static readonly IntPtr NativeMethodInfoPtr_ReescapeWin32Strings_Internal_Static_Il2CppStringArray_Il2CppStringArray_0;

		// Token: 0x040044E7 RID: 17639
		private static readonly IntPtr NativeMethodInfoPtr_ReescapeWin32String_Internal_Static_String_String_0;

		// Token: 0x040044E8 RID: 17640
		private static readonly IntPtr NativeMethodInfoPtr_strlen_Private_Static_Int32_ptr_Byte_0;

		// Token: 0x040044E9 RID: 17641
		private static readonly IntPtr NativeMethodInfoPtr_idx2string_Private_Static_String_ptr_Byte_Int32_0;

		// Token: 0x040044EA RID: 17642
		private static readonly IntPtr NativeMethodInfoPtr_create_group_sizes_array_Private_Il2CppStructArray_1_Int32_Int32_Int32_0;

		// Token: 0x040044EB RID: 17643
		private static readonly IntPtr NativeMethodInfoPtr_GetNFIValues_Internal_Void_NumberFormatInfo_0;

		// Token: 0x040044EC RID: 17644
		private static readonly IntPtr NativeMethodInfoPtr_fill_number_data_Private_Static_ptr_Byte_Int32_byref_NumberFormatEntryManaged_0;

		// Token: 0x02000690 RID: 1680
		[StructLayout(2)]
		public struct NumberFormatEntryManaged
		{
			// Token: 0x06005162 RID: 20834 RVA: 0x001B9040 File Offset: 0x001B7240
			// Note: this type is marked as 'beforefieldinit'.
			static NumberFormatEntryManaged()
			{
				Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CultureData>.NativeClassPtr, "NumberFormatEntryManaged");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr);
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_currency_decimal_digits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "currency_decimal_digits");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_currency_decimal_separator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "currency_decimal_separator");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_currency_group_separator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "currency_group_separator");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_currency_group_sizes0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "currency_group_sizes0");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_currency_group_sizes1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "currency_group_sizes1");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_currency_negative_pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "currency_negative_pattern");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_currency_positive_pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "currency_positive_pattern");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_currency_symbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "currency_symbol");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_nan_symbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "nan_symbol");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_negative_infinity_symbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "negative_infinity_symbol");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_negative_sign = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "negative_sign");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_number_decimal_digits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "number_decimal_digits");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_number_decimal_separator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "number_decimal_separator");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_number_group_separator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "number_group_separator");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_number_group_sizes0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "number_group_sizes0");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_number_group_sizes1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "number_group_sizes1");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_number_negative_pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "number_negative_pattern");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_per_mille_symbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "per_mille_symbol");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_percent_negative_pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "percent_negative_pattern");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_percent_positive_pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "percent_positive_pattern");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_percent_symbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "percent_symbol");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_positive_infinity_symbol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "positive_infinity_symbol");
				CultureData.NumberFormatEntryManaged.NativeFieldInfoPtr_positive_sign = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, "positive_sign");
			}

			// Token: 0x06005163 RID: 20835 RVA: 0x001B9237 File Offset: 0x001B7437
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CultureData.NumberFormatEntryManaged>.NativeClassPtr, ref this));
			}

			// Token: 0x040044ED RID: 17645
			private static readonly IntPtr NativeFieldInfoPtr_currency_decimal_digits;

			// Token: 0x040044EE RID: 17646
			private static readonly IntPtr NativeFieldInfoPtr_currency_decimal_separator;

			// Token: 0x040044EF RID: 17647
			private static readonly IntPtr NativeFieldInfoPtr_currency_group_separator;

			// Token: 0x040044F0 RID: 17648
			private static readonly IntPtr NativeFieldInfoPtr_currency_group_sizes0;

			// Token: 0x040044F1 RID: 17649
			private static readonly IntPtr NativeFieldInfoPtr_currency_group_sizes1;

			// Token: 0x040044F2 RID: 17650
			private static readonly IntPtr NativeFieldInfoPtr_currency_negative_pattern;

			// Token: 0x040044F3 RID: 17651
			private static readonly IntPtr NativeFieldInfoPtr_currency_positive_pattern;

			// Token: 0x040044F4 RID: 17652
			private static readonly IntPtr NativeFieldInfoPtr_currency_symbol;

			// Token: 0x040044F5 RID: 17653
			private static readonly IntPtr NativeFieldInfoPtr_nan_symbol;

			// Token: 0x040044F6 RID: 17654
			private static readonly IntPtr NativeFieldInfoPtr_negative_infinity_symbol;

			// Token: 0x040044F7 RID: 17655
			private static readonly IntPtr NativeFieldInfoPtr_negative_sign;

			// Token: 0x040044F8 RID: 17656
			private static readonly IntPtr NativeFieldInfoPtr_number_decimal_digits;

			// Token: 0x040044F9 RID: 17657
			private static readonly IntPtr NativeFieldInfoPtr_number_decimal_separator;

			// Token: 0x040044FA RID: 17658
			private static readonly IntPtr NativeFieldInfoPtr_number_group_separator;

			// Token: 0x040044FB RID: 17659
			private static readonly IntPtr NativeFieldInfoPtr_number_group_sizes0;

			// Token: 0x040044FC RID: 17660
			private static readonly IntPtr NativeFieldInfoPtr_number_group_sizes1;

			// Token: 0x040044FD RID: 17661
			private static readonly IntPtr NativeFieldInfoPtr_number_negative_pattern;

			// Token: 0x040044FE RID: 17662
			private static readonly IntPtr NativeFieldInfoPtr_per_mille_symbol;

			// Token: 0x040044FF RID: 17663
			private static readonly IntPtr NativeFieldInfoPtr_percent_negative_pattern;

			// Token: 0x04004500 RID: 17664
			private static readonly IntPtr NativeFieldInfoPtr_percent_positive_pattern;

			// Token: 0x04004501 RID: 17665
			private static readonly IntPtr NativeFieldInfoPtr_percent_symbol;

			// Token: 0x04004502 RID: 17666
			private static readonly IntPtr NativeFieldInfoPtr_positive_infinity_symbol;

			// Token: 0x04004503 RID: 17667
			private static readonly IntPtr NativeFieldInfoPtr_positive_sign;

			// Token: 0x04004504 RID: 17668
			[FieldOffset(0)]
			public int currency_decimal_digits;

			// Token: 0x04004505 RID: 17669
			[FieldOffset(4)]
			public int currency_decimal_separator;

			// Token: 0x04004506 RID: 17670
			[FieldOffset(8)]
			public int currency_group_separator;

			// Token: 0x04004507 RID: 17671
			[FieldOffset(12)]
			public int currency_group_sizes0;

			// Token: 0x04004508 RID: 17672
			[FieldOffset(16)]
			public int currency_group_sizes1;

			// Token: 0x04004509 RID: 17673
			[FieldOffset(20)]
			public int currency_negative_pattern;

			// Token: 0x0400450A RID: 17674
			[FieldOffset(24)]
			public int currency_positive_pattern;

			// Token: 0x0400450B RID: 17675
			[FieldOffset(28)]
			public int currency_symbol;

			// Token: 0x0400450C RID: 17676
			[FieldOffset(32)]
			public int nan_symbol;

			// Token: 0x0400450D RID: 17677
			[FieldOffset(36)]
			public int negative_infinity_symbol;

			// Token: 0x0400450E RID: 17678
			[FieldOffset(40)]
			public int negative_sign;

			// Token: 0x0400450F RID: 17679
			[FieldOffset(44)]
			public int number_decimal_digits;

			// Token: 0x04004510 RID: 17680
			[FieldOffset(48)]
			public int number_decimal_separator;

			// Token: 0x04004511 RID: 17681
			[FieldOffset(52)]
			public int number_group_separator;

			// Token: 0x04004512 RID: 17682
			[FieldOffset(56)]
			public int number_group_sizes0;

			// Token: 0x04004513 RID: 17683
			[FieldOffset(60)]
			public int number_group_sizes1;

			// Token: 0x04004514 RID: 17684
			[FieldOffset(64)]
			public int number_negative_pattern;

			// Token: 0x04004515 RID: 17685
			[FieldOffset(68)]
			public int per_mille_symbol;

			// Token: 0x04004516 RID: 17686
			[FieldOffset(72)]
			public int percent_negative_pattern;

			// Token: 0x04004517 RID: 17687
			[FieldOffset(76)]
			public int percent_positive_pattern;

			// Token: 0x04004518 RID: 17688
			[FieldOffset(80)]
			public int percent_symbol;

			// Token: 0x04004519 RID: 17689
			[FieldOffset(84)]
			public int positive_infinity_symbol;

			// Token: 0x0400451A RID: 17690
			[FieldOffset(88)]
			public int positive_sign;
		}
	}
}
