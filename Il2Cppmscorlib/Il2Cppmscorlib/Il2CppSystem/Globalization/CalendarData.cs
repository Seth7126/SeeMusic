using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000680 RID: 1664
	public class CalendarData : Object
	{
		// Token: 0x06004EFE RID: 20222 RVA: 0x001ABD18 File Offset: 0x001A9F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351013, XrefRangeEnd = 1351014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CalendarData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CalendarData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EFF RID: 20223 RVA: 0x001ABD64 File Offset: 0x001A9F64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1351120, RefRangeEnd = 1351121, XrefRangeStart = 1351014, XrefRangeEnd = 1351120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CalendarData(string localeName, int calendarId, bool bUseUserOverrides)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CalendarData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calendarId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bUseUserOverrides;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F00 RID: 20224 RVA: 0x001ABDEC File Offset: 0x001A9FEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1351144, RefRangeEnd = 1351145, XrefRangeStart = 1351121, XrefRangeEnd = 1351144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeEraNames(string localeName, int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calendarId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr_InitializeEraNames_Private_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F01 RID: 20225 RVA: 0x001ABE58 File Offset: 0x001AA058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351145, XrefRangeEnd = 1351165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetJapaneseEraNames()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr_GetJapaneseEraNames_Private_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004F02 RID: 20226 RVA: 0x001ABEA0 File Offset: 0x001AA0A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1351185, RefRangeEnd = 1351186, XrefRangeStart = 1351165, XrefRangeEnd = 1351185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetJapaneseEnglishEraNames()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr_GetJapaneseEnglishEraNames_Private_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004F03 RID: 20227 RVA: 0x001ABEE8 File Offset: 0x001AA0E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1351195, RefRangeEnd = 1351196, XrefRangeStart = 1351186, XrefRangeEnd = 1351195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeAbbreviatedEraNames(string localeName, int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calendarId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr_InitializeAbbreviatedEraNames_Private_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F04 RID: 20228 RVA: 0x001ABF54 File Offset: 0x001AA154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351196, XrefRangeEnd = 1351234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CalendarData GetCalendarData(int calendarId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr_GetCalendarData_Internal_Static_CalendarData_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CalendarData>(intPtr3) : null;
			}
		}

		// Token: 0x06004F05 RID: 20229 RVA: 0x001ABFB0 File Offset: 0x001AA1B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351234, XrefRangeEnd = 1351245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CalendarIdToCultureName(int calendarId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr_CalendarIdToCultureName_Private_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004F06 RID: 20230 RVA: 0x001AC000 File Offset: 0x001AA200
		[CallerCount(0)]
		public unsafe static int nativeGetTwoDigitYearMax(int calID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr_nativeGetTwoDigitYearMax_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004F07 RID: 20231 RVA: 0x001AC054 File Offset: 0x001AA254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351245, XrefRangeEnd = 1351248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool nativeGetCalendarData(CalendarData data, string localeName, int calendarId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calendarId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr_nativeGetCalendarData_Private_Static_Boolean_CalendarData_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F08 RID: 20232 RVA: 0x001AC0D8 File Offset: 0x001AA2D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351248, XrefRangeEnd = 1351249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool fill_calendar_data(string localeName, int datetimeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref datetimeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CalendarData.NativeMethodInfoPtr_fill_calendar_data_Private_Boolean_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F09 RID: 20233 RVA: 0x001AC154 File Offset: 0x001AA354
		// Note: this type is marked as 'beforefieldinit'.
		static CalendarData()
		{
			Il2CppClassPointerStore<CalendarData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "CalendarData");
			CalendarData.NativeFieldInfoPtr_MAX_CALENDARS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "MAX_CALENDARS");
			CalendarData.NativeFieldInfoPtr_sNativeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "sNativeName");
			CalendarData.NativeFieldInfoPtr_saShortDates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saShortDates");
			CalendarData.NativeFieldInfoPtr_saYearMonths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saYearMonths");
			CalendarData.NativeFieldInfoPtr_saLongDates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saLongDates");
			CalendarData.NativeFieldInfoPtr_sMonthDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "sMonthDay");
			CalendarData.NativeFieldInfoPtr_saEraNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saEraNames");
			CalendarData.NativeFieldInfoPtr_saAbbrevEraNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saAbbrevEraNames");
			CalendarData.NativeFieldInfoPtr_saAbbrevEnglishEraNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saAbbrevEnglishEraNames");
			CalendarData.NativeFieldInfoPtr_saDayNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saDayNames");
			CalendarData.NativeFieldInfoPtr_saAbbrevDayNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saAbbrevDayNames");
			CalendarData.NativeFieldInfoPtr_saSuperShortDayNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saSuperShortDayNames");
			CalendarData.NativeFieldInfoPtr_saMonthNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saMonthNames");
			CalendarData.NativeFieldInfoPtr_saAbbrevMonthNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saAbbrevMonthNames");
			CalendarData.NativeFieldInfoPtr_saMonthGenitiveNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saMonthGenitiveNames");
			CalendarData.NativeFieldInfoPtr_saAbbrevMonthGenitiveNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saAbbrevMonthGenitiveNames");
			CalendarData.NativeFieldInfoPtr_saLeapYearMonthNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "saLeapYearMonthNames");
			CalendarData.NativeFieldInfoPtr_iTwoDigitYearMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "iTwoDigitYearMax");
			CalendarData.NativeFieldInfoPtr_iCurrentEra = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "iCurrentEra");
			CalendarData.NativeFieldInfoPtr_bUseUserOverrides = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "bUseUserOverrides");
			CalendarData.NativeFieldInfoPtr_Invariant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "Invariant");
			CalendarData.NativeFieldInfoPtr_HEBREW_MONTH_NAMES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "HEBREW_MONTH_NAMES");
			CalendarData.NativeFieldInfoPtr_HEBREW_LEAP_MONTH_NAMES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, "HEBREW_LEAP_MONTH_NAMES");
			CalendarData.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673858);
			CalendarData.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673860);
			CalendarData.NativeMethodInfoPtr_InitializeEraNames_Private_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673861);
			CalendarData.NativeMethodInfoPtr_GetJapaneseEraNames_Private_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673862);
			CalendarData.NativeMethodInfoPtr_GetJapaneseEnglishEraNames_Private_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673863);
			CalendarData.NativeMethodInfoPtr_InitializeAbbreviatedEraNames_Private_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673864);
			CalendarData.NativeMethodInfoPtr_GetCalendarData_Internal_Static_CalendarData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673865);
			CalendarData.NativeMethodInfoPtr_CalendarIdToCultureName_Private_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673866);
			CalendarData.NativeMethodInfoPtr_nativeGetTwoDigitYearMax_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673867);
			CalendarData.NativeMethodInfoPtr_nativeGetCalendarData_Private_Static_Boolean_CalendarData_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673868);
			CalendarData.NativeMethodInfoPtr_fill_calendar_data_Private_Boolean_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CalendarData>.NativeClassPtr, 100673869);
		}

		// Token: 0x06004F0A RID: 20234 RVA: 0x0000215C File Offset: 0x0000035C
		public CalendarData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x06004F0B RID: 20235 RVA: 0x001AC424 File Offset: 0x001AA624
		// (set) Token: 0x06004F0C RID: 20236 RVA: 0x001AC442 File Offset: 0x001AA642
		public unsafe static int MAX_CALENDARS
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CalendarData.NativeFieldInfoPtr_MAX_CALENDARS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CalendarData.NativeFieldInfoPtr_MAX_CALENDARS, (void*)(&value));
			}
		}

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x06004F0D RID: 20237 RVA: 0x001AC454 File Offset: 0x001AA654
		// (set) Token: 0x06004F0E RID: 20238 RVA: 0x001AC47D File Offset: 0x001AA67D
		public unsafe string sNativeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_sNativeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_sNativeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x06004F0F RID: 20239 RVA: 0x001AC4A4 File Offset: 0x001AA6A4
		// (set) Token: 0x06004F10 RID: 20240 RVA: 0x001AC4D8 File Offset: 0x001AA6D8
		public unsafe Il2CppStringArray saShortDates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saShortDates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saShortDates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x06004F11 RID: 20241 RVA: 0x001AC500 File Offset: 0x001AA700
		// (set) Token: 0x06004F12 RID: 20242 RVA: 0x001AC534 File Offset: 0x001AA734
		public unsafe Il2CppStringArray saYearMonths
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saYearMonths);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saYearMonths), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x06004F13 RID: 20243 RVA: 0x001AC55C File Offset: 0x001AA75C
		// (set) Token: 0x06004F14 RID: 20244 RVA: 0x001AC590 File Offset: 0x001AA790
		public unsafe Il2CppStringArray saLongDates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saLongDates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saLongDates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x06004F15 RID: 20245 RVA: 0x001AC5B8 File Offset: 0x001AA7B8
		// (set) Token: 0x06004F16 RID: 20246 RVA: 0x001AC5E1 File Offset: 0x001AA7E1
		public unsafe string sMonthDay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_sMonthDay);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_sMonthDay), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x06004F17 RID: 20247 RVA: 0x001AC608 File Offset: 0x001AA808
		// (set) Token: 0x06004F18 RID: 20248 RVA: 0x001AC63C File Offset: 0x001AA83C
		public unsafe Il2CppStringArray saEraNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saEraNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saEraNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x06004F19 RID: 20249 RVA: 0x001AC664 File Offset: 0x001AA864
		// (set) Token: 0x06004F1A RID: 20250 RVA: 0x001AC698 File Offset: 0x001AA898
		public unsafe Il2CppStringArray saAbbrevEraNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saAbbrevEraNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saAbbrevEraNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x06004F1B RID: 20251 RVA: 0x001AC6C0 File Offset: 0x001AA8C0
		// (set) Token: 0x06004F1C RID: 20252 RVA: 0x001AC6F4 File Offset: 0x001AA8F4
		public unsafe Il2CppStringArray saAbbrevEnglishEraNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saAbbrevEnglishEraNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saAbbrevEnglishEraNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x06004F1D RID: 20253 RVA: 0x001AC71C File Offset: 0x001AA91C
		// (set) Token: 0x06004F1E RID: 20254 RVA: 0x001AC750 File Offset: 0x001AA950
		public unsafe Il2CppStringArray saDayNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saDayNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saDayNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x06004F1F RID: 20255 RVA: 0x001AC778 File Offset: 0x001AA978
		// (set) Token: 0x06004F20 RID: 20256 RVA: 0x001AC7AC File Offset: 0x001AA9AC
		public unsafe Il2CppStringArray saAbbrevDayNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saAbbrevDayNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saAbbrevDayNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x06004F21 RID: 20257 RVA: 0x001AC7D4 File Offset: 0x001AA9D4
		// (set) Token: 0x06004F22 RID: 20258 RVA: 0x001AC808 File Offset: 0x001AAA08
		public unsafe Il2CppStringArray saSuperShortDayNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saSuperShortDayNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saSuperShortDayNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x06004F23 RID: 20259 RVA: 0x001AC830 File Offset: 0x001AAA30
		// (set) Token: 0x06004F24 RID: 20260 RVA: 0x001AC864 File Offset: 0x001AAA64
		public unsafe Il2CppStringArray saMonthNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saMonthNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saMonthNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x06004F25 RID: 20261 RVA: 0x001AC88C File Offset: 0x001AAA8C
		// (set) Token: 0x06004F26 RID: 20262 RVA: 0x001AC8C0 File Offset: 0x001AAAC0
		public unsafe Il2CppStringArray saAbbrevMonthNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saAbbrevMonthNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saAbbrevMonthNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x06004F27 RID: 20263 RVA: 0x001AC8E8 File Offset: 0x001AAAE8
		// (set) Token: 0x06004F28 RID: 20264 RVA: 0x001AC91C File Offset: 0x001AAB1C
		public unsafe Il2CppStringArray saMonthGenitiveNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saMonthGenitiveNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saMonthGenitiveNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06004F29 RID: 20265 RVA: 0x001AC944 File Offset: 0x001AAB44
		// (set) Token: 0x06004F2A RID: 20266 RVA: 0x001AC978 File Offset: 0x001AAB78
		public unsafe Il2CppStringArray saAbbrevMonthGenitiveNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saAbbrevMonthGenitiveNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saAbbrevMonthGenitiveNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06004F2B RID: 20267 RVA: 0x001AC9A0 File Offset: 0x001AABA0
		// (set) Token: 0x06004F2C RID: 20268 RVA: 0x001AC9D4 File Offset: 0x001AABD4
		public unsafe Il2CppStringArray saLeapYearMonthNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saLeapYearMonthNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_saLeapYearMonthNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06004F2D RID: 20269 RVA: 0x001AC9FC File Offset: 0x001AABFC
		// (set) Token: 0x06004F2E RID: 20270 RVA: 0x001ACA24 File Offset: 0x001AAC24
		public unsafe int iTwoDigitYearMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_iTwoDigitYearMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_iTwoDigitYearMax)) = value;
			}
		}

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x06004F2F RID: 20271 RVA: 0x001ACA48 File Offset: 0x001AAC48
		// (set) Token: 0x06004F30 RID: 20272 RVA: 0x001ACA70 File Offset: 0x001AAC70
		public unsafe int iCurrentEra
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_iCurrentEra);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_iCurrentEra)) = value;
			}
		}

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x06004F31 RID: 20273 RVA: 0x001ACA94 File Offset: 0x001AAC94
		// (set) Token: 0x06004F32 RID: 20274 RVA: 0x001ACABC File Offset: 0x001AACBC
		public unsafe bool bUseUserOverrides
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_bUseUserOverrides);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CalendarData.NativeFieldInfoPtr_bUseUserOverrides)) = value;
			}
		}

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x06004F33 RID: 20275 RVA: 0x001ACAE0 File Offset: 0x001AACE0
		// (set) Token: 0x06004F34 RID: 20276 RVA: 0x001ACB0B File Offset: 0x001AAD0B
		public unsafe static CalendarData Invariant
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CalendarData.NativeFieldInfoPtr_Invariant, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CalendarData>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CalendarData.NativeFieldInfoPtr_Invariant, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x06004F35 RID: 20277 RVA: 0x001ACB20 File Offset: 0x001AAD20
		// (set) Token: 0x06004F36 RID: 20278 RVA: 0x001ACB4B File Offset: 0x001AAD4B
		public unsafe static Il2CppStringArray HEBREW_MONTH_NAMES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CalendarData.NativeFieldInfoPtr_HEBREW_MONTH_NAMES, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CalendarData.NativeFieldInfoPtr_HEBREW_MONTH_NAMES, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x06004F37 RID: 20279 RVA: 0x001ACB60 File Offset: 0x001AAD60
		// (set) Token: 0x06004F38 RID: 20280 RVA: 0x001ACB8B File Offset: 0x001AAD8B
		public unsafe static Il2CppStringArray HEBREW_LEAP_MONTH_NAMES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CalendarData.NativeFieldInfoPtr_HEBREW_LEAP_MONTH_NAMES, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CalendarData.NativeFieldInfoPtr_HEBREW_LEAP_MONTH_NAMES, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004322 RID: 17186
		private static readonly IntPtr NativeFieldInfoPtr_MAX_CALENDARS;

		// Token: 0x04004323 RID: 17187
		private static readonly IntPtr NativeFieldInfoPtr_sNativeName;

		// Token: 0x04004324 RID: 17188
		private static readonly IntPtr NativeFieldInfoPtr_saShortDates;

		// Token: 0x04004325 RID: 17189
		private static readonly IntPtr NativeFieldInfoPtr_saYearMonths;

		// Token: 0x04004326 RID: 17190
		private static readonly IntPtr NativeFieldInfoPtr_saLongDates;

		// Token: 0x04004327 RID: 17191
		private static readonly IntPtr NativeFieldInfoPtr_sMonthDay;

		// Token: 0x04004328 RID: 17192
		private static readonly IntPtr NativeFieldInfoPtr_saEraNames;

		// Token: 0x04004329 RID: 17193
		private static readonly IntPtr NativeFieldInfoPtr_saAbbrevEraNames;

		// Token: 0x0400432A RID: 17194
		private static readonly IntPtr NativeFieldInfoPtr_saAbbrevEnglishEraNames;

		// Token: 0x0400432B RID: 17195
		private static readonly IntPtr NativeFieldInfoPtr_saDayNames;

		// Token: 0x0400432C RID: 17196
		private static readonly IntPtr NativeFieldInfoPtr_saAbbrevDayNames;

		// Token: 0x0400432D RID: 17197
		private static readonly IntPtr NativeFieldInfoPtr_saSuperShortDayNames;

		// Token: 0x0400432E RID: 17198
		private static readonly IntPtr NativeFieldInfoPtr_saMonthNames;

		// Token: 0x0400432F RID: 17199
		private static readonly IntPtr NativeFieldInfoPtr_saAbbrevMonthNames;

		// Token: 0x04004330 RID: 17200
		private static readonly IntPtr NativeFieldInfoPtr_saMonthGenitiveNames;

		// Token: 0x04004331 RID: 17201
		private static readonly IntPtr NativeFieldInfoPtr_saAbbrevMonthGenitiveNames;

		// Token: 0x04004332 RID: 17202
		private static readonly IntPtr NativeFieldInfoPtr_saLeapYearMonthNames;

		// Token: 0x04004333 RID: 17203
		private static readonly IntPtr NativeFieldInfoPtr_iTwoDigitYearMax;

		// Token: 0x04004334 RID: 17204
		private static readonly IntPtr NativeFieldInfoPtr_iCurrentEra;

		// Token: 0x04004335 RID: 17205
		private static readonly IntPtr NativeFieldInfoPtr_bUseUserOverrides;

		// Token: 0x04004336 RID: 17206
		private static readonly IntPtr NativeFieldInfoPtr_Invariant;

		// Token: 0x04004337 RID: 17207
		private static readonly IntPtr NativeFieldInfoPtr_HEBREW_MONTH_NAMES;

		// Token: 0x04004338 RID: 17208
		private static readonly IntPtr NativeFieldInfoPtr_HEBREW_LEAP_MONTH_NAMES;

		// Token: 0x04004339 RID: 17209
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400433A RID: 17210
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Boolean_0;

		// Token: 0x0400433B RID: 17211
		private static readonly IntPtr NativeMethodInfoPtr_InitializeEraNames_Private_Void_String_Int32_0;

		// Token: 0x0400433C RID: 17212
		private static readonly IntPtr NativeMethodInfoPtr_GetJapaneseEraNames_Private_Static_Il2CppStringArray_0;

		// Token: 0x0400433D RID: 17213
		private static readonly IntPtr NativeMethodInfoPtr_GetJapaneseEnglishEraNames_Private_Static_Il2CppStringArray_0;

		// Token: 0x0400433E RID: 17214
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAbbreviatedEraNames_Private_Void_String_Int32_0;

		// Token: 0x0400433F RID: 17215
		private static readonly IntPtr NativeMethodInfoPtr_GetCalendarData_Internal_Static_CalendarData_Int32_0;

		// Token: 0x04004340 RID: 17216
		private static readonly IntPtr NativeMethodInfoPtr_CalendarIdToCultureName_Private_Static_String_Int32_0;

		// Token: 0x04004341 RID: 17217
		private static readonly IntPtr NativeMethodInfoPtr_nativeGetTwoDigitYearMax_Public_Static_Int32_Int32_0;

		// Token: 0x04004342 RID: 17218
		private static readonly IntPtr NativeMethodInfoPtr_nativeGetCalendarData_Private_Static_Boolean_CalendarData_String_Int32_0;

		// Token: 0x04004343 RID: 17219
		private static readonly IntPtr NativeMethodInfoPtr_fill_calendar_data_Private_Boolean_String_Int32_0;
	}
}
