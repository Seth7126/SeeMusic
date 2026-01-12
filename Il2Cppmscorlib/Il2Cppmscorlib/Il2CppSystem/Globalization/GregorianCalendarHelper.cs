using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000683 RID: 1667
	[Serializable]
	public class GregorianCalendarHelper : Object
	{
		// Token: 0x1700138B RID: 5003
		// (get) Token: 0x06004F6F RID: 20335 RVA: 0x001ADF9C File Offset: 0x001AC19C
		public unsafe int MaxYear
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_get_MaxYear_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004F70 RID: 20336 RVA: 0x001ADFEC File Offset: 0x001AC1EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351390, RefRangeEnd = 1351393, XrefRangeStart = 1351387, XrefRangeEnd = 1351390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GregorianCalendarHelper(Calendar cal, Il2CppReferenceArray<EraInfo> eraInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cal);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eraInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr__ctor_Internal_Void_Calendar_Il2CppReferenceArray_1_EraInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F71 RID: 20337 RVA: 0x001AE068 File Offset: 0x001AC268
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1351397, RefRangeEnd = 1351408, XrefRangeStart = 1351393, XrefRangeEnd = 1351397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetYearOffset(int year, int era, bool throwOnError)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref era;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwOnError;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetYearOffset_Private_Int32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F72 RID: 20338 RVA: 0x001AE0F0 File Offset: 0x001AC2F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351408, XrefRangeEnd = 1351409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetGregorianYear(int year, int era)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref era;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetGregorianYear_Internal_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F73 RID: 20339 RVA: 0x001AE168 File Offset: 0x001AC368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351409, XrefRangeEnd = 1351410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValidYear(int year, int era)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref era;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_IsValidYear_Internal_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F74 RID: 20340 RVA: 0x001AE1E0 File Offset: 0x001AC3E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351410, XrefRangeEnd = 1351420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetDatePart(long ticks, int part)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref part;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GregorianCalendarHelper.NativeMethodInfoPtr_GetDatePart_Internal_Virtual_New_Int32_Int64_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F75 RID: 20341 RVA: 0x001AE260 File Offset: 0x001AC460
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1351428, RefRangeEnd = 1351430, XrefRangeStart = 1351420, XrefRangeEnd = 1351428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetAbsoluteDate(int year, int month, int day)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetAbsoluteDate_Internal_Static_Int64_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F76 RID: 20342 RVA: 0x001AE2DC File Offset: 0x001AC4DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351430, XrefRangeEnd = 1351434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long DateToTicks(int year, int month, int day)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_DateToTicks_Internal_Static_Int64_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F77 RID: 20343 RVA: 0x001AE358 File Offset: 0x001AC558
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1351438, RefRangeEnd = 1351439, XrefRangeStart = 1351434, XrefRangeEnd = 1351438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long TimeToTicks(int hour, int minute, int second, int millisecond)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hour;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecond;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_TimeToTicks_Internal_Static_Int64_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F78 RID: 20344 RVA: 0x001AE3E4 File Offset: 0x001AC5E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351446, RefRangeEnd = 1351449, XrefRangeStart = 1351439, XrefRangeEnd = 1351446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckTicksRange(long ticks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_CheckTicksRange_Internal_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004F79 RID: 20345 RVA: 0x001AE438 File Offset: 0x001AC638
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351453, RefRangeEnd = 1351456, XrefRangeStart = 1351449, XrefRangeEnd = 1351453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDayOfMonth(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetDayOfMonth_Public_Int32_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004F7A RID: 20346 RVA: 0x001AE49C File Offset: 0x001AC69C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351462, RefRangeEnd = 1351465, XrefRangeStart = 1351456, XrefRangeEnd = 1351462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DayOfWeek GetDayOfWeek(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetDayOfWeek_Public_DayOfWeek_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x001AE500 File Offset: 0x001AC700
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351474, RefRangeEnd = 1351477, XrefRangeStart = 1351465, XrefRangeEnd = 1351474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDaysInMonth(int year, int month, int era)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref era;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetDaysInMonth_Public_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x001AE588 File Offset: 0x001AC788
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351478, RefRangeEnd = 1351481, XrefRangeStart = 1351477, XrefRangeEnd = 1351478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDaysInYear(int year, int era)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref era;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetDaysInYear_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x001AE600 File Offset: 0x001AC800
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351486, RefRangeEnd = 1351489, XrefRangeStart = 1351481, XrefRangeEnd = 1351486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetEra(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetEra_Public_Int32_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700138C RID: 5004
		// (get) Token: 0x06004F7E RID: 20350 RVA: 0x001AE664 File Offset: 0x001AC864
		public unsafe Il2CppStructArray<int> Eras
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1351497, RefRangeEnd = 1351500, XrefRangeStart = 1351489, XrefRangeEnd = 1351497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_get_Eras_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06004F7F RID: 20351 RVA: 0x001AE6BC File Offset: 0x001AC8BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351504, RefRangeEnd = 1351507, XrefRangeStart = 1351500, XrefRangeEnd = 1351504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetMonth(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetMonth_Public_Int32_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x001AE720 File Offset: 0x001AC920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351507, XrefRangeEnd = 1351508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetMonthsInYear(int year, int era)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref era;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetMonthsInYear_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F81 RID: 20353 RVA: 0x001AE798 File Offset: 0x001AC998
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351513, RefRangeEnd = 1351516, XrefRangeStart = 1351508, XrefRangeEnd = 1351513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetYear(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_GetYear_Public_Int32_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004F82 RID: 20354 RVA: 0x001AE7FC File Offset: 0x001AC9FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351517, RefRangeEnd = 1351520, XrefRangeStart = 1351516, XrefRangeEnd = 1351517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLeapYear(int year, int era)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref era;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_IsLeapYear_Public_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F83 RID: 20355 RVA: 0x001AE874 File Offset: 0x001ACA74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1351531, RefRangeEnd = 1351534, XrefRangeStart = 1351520, XrefRangeEnd = 1351531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hour;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecond;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref era;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_ToDateTime_Public_DateTime_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F84 RID: 20356 RVA: 0x001AE95C File Offset: 0x001ACB5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1351534, RefRangeEnd = 1351535, XrefRangeStart = 1351534, XrefRangeEnd = 1351534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ToFourDigitYear(int year, int twoDigitYearMax)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref twoDigitYearMax;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GregorianCalendarHelper.NativeMethodInfoPtr_ToFourDigitYear_Public_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004F85 RID: 20357 RVA: 0x001AE9D4 File Offset: 0x001ACBD4
		// Note: this type is marked as 'beforefieldinit'.
		static GregorianCalendarHelper()
		{
			Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "GregorianCalendarHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr);
			GregorianCalendarHelper.NativeFieldInfoPtr_DaysToMonth365 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, "DaysToMonth365");
			GregorianCalendarHelper.NativeFieldInfoPtr_DaysToMonth366 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, "DaysToMonth366");
			GregorianCalendarHelper.NativeFieldInfoPtr_m_maxYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, "m_maxYear");
			GregorianCalendarHelper.NativeFieldInfoPtr_m_minYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, "m_minYear");
			GregorianCalendarHelper.NativeFieldInfoPtr_m_Cal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, "m_Cal");
			GregorianCalendarHelper.NativeFieldInfoPtr_m_EraInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, "m_EraInfo");
			GregorianCalendarHelper.NativeFieldInfoPtr_m_eras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, "m_eras");
			GregorianCalendarHelper.NativeFieldInfoPtr_m_minDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, "m_minDate");
			GregorianCalendarHelper.NativeMethodInfoPtr_get_MaxYear_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673897);
			GregorianCalendarHelper.NativeMethodInfoPtr__ctor_Internal_Void_Calendar_Il2CppReferenceArray_1_EraInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673898);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetYearOffset_Private_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673899);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetGregorianYear_Internal_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673900);
			GregorianCalendarHelper.NativeMethodInfoPtr_IsValidYear_Internal_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673901);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetDatePart_Internal_Virtual_New_Int32_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673902);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetAbsoluteDate_Internal_Static_Int64_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673903);
			GregorianCalendarHelper.NativeMethodInfoPtr_DateToTicks_Internal_Static_Int64_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673904);
			GregorianCalendarHelper.NativeMethodInfoPtr_TimeToTicks_Internal_Static_Int64_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673905);
			GregorianCalendarHelper.NativeMethodInfoPtr_CheckTicksRange_Internal_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673906);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetDayOfMonth_Public_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673907);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetDayOfWeek_Public_DayOfWeek_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673908);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetDaysInMonth_Public_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673909);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetDaysInYear_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673910);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetEra_Public_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673911);
			GregorianCalendarHelper.NativeMethodInfoPtr_get_Eras_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673912);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetMonth_Public_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673913);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetMonthsInYear_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673914);
			GregorianCalendarHelper.NativeMethodInfoPtr_GetYear_Public_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673915);
			GregorianCalendarHelper.NativeMethodInfoPtr_IsLeapYear_Public_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673916);
			GregorianCalendarHelper.NativeMethodInfoPtr_ToDateTime_Public_DateTime_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673917);
			GregorianCalendarHelper.NativeMethodInfoPtr_ToFourDigitYear_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GregorianCalendarHelper>.NativeClassPtr, 100673918);
		}

		// Token: 0x06004F86 RID: 20358 RVA: 0x0000215C File Offset: 0x0000035C
		public GregorianCalendarHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x06004F87 RID: 20359 RVA: 0x001AEC5C File Offset: 0x001ACE5C
		// (set) Token: 0x06004F88 RID: 20360 RVA: 0x001AEC87 File Offset: 0x001ACE87
		public unsafe static Il2CppStructArray<int> DaysToMonth365
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GregorianCalendarHelper.NativeFieldInfoPtr_DaysToMonth365, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GregorianCalendarHelper.NativeFieldInfoPtr_DaysToMonth365, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x06004F89 RID: 20361 RVA: 0x001AEC9C File Offset: 0x001ACE9C
		// (set) Token: 0x06004F8A RID: 20362 RVA: 0x001AECC7 File Offset: 0x001ACEC7
		public unsafe static Il2CppStructArray<int> DaysToMonth366
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GregorianCalendarHelper.NativeFieldInfoPtr_DaysToMonth366, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GregorianCalendarHelper.NativeFieldInfoPtr_DaysToMonth366, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x06004F8B RID: 20363 RVA: 0x001AECDC File Offset: 0x001ACEDC
		// (set) Token: 0x06004F8C RID: 20364 RVA: 0x001AED04 File Offset: 0x001ACF04
		public unsafe int m_maxYear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_maxYear);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_maxYear)) = value;
			}
		}

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x06004F8D RID: 20365 RVA: 0x001AED28 File Offset: 0x001ACF28
		// (set) Token: 0x06004F8E RID: 20366 RVA: 0x001AED50 File Offset: 0x001ACF50
		public unsafe int m_minYear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_minYear);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_minYear)) = value;
			}
		}

		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x06004F8F RID: 20367 RVA: 0x001AED74 File Offset: 0x001ACF74
		// (set) Token: 0x06004F90 RID: 20368 RVA: 0x001AEDA8 File Offset: 0x001ACFA8
		public unsafe Calendar m_Cal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_Cal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Calendar>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_Cal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x06004F91 RID: 20369 RVA: 0x001AEDD0 File Offset: 0x001ACFD0
		// (set) Token: 0x06004F92 RID: 20370 RVA: 0x001AEE04 File Offset: 0x001AD004
		public unsafe Il2CppReferenceArray<EraInfo> m_EraInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_EraInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<EraInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_EraInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x06004F93 RID: 20371 RVA: 0x001AEE2C File Offset: 0x001AD02C
		// (set) Token: 0x06004F94 RID: 20372 RVA: 0x001AEE60 File Offset: 0x001AD060
		public unsafe Il2CppStructArray<int> m_eras
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_eras);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_eras), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x06004F95 RID: 20373 RVA: 0x001AEE88 File Offset: 0x001AD088
		// (set) Token: 0x06004F96 RID: 20374 RVA: 0x001AEEB0 File Offset: 0x001AD0B0
		public unsafe DateTime m_minDate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_minDate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GregorianCalendarHelper.NativeFieldInfoPtr_m_minDate)) = value;
			}
		}

		// Token: 0x0400436A RID: 17258
		private static readonly IntPtr NativeFieldInfoPtr_DaysToMonth365;

		// Token: 0x0400436B RID: 17259
		private static readonly IntPtr NativeFieldInfoPtr_DaysToMonth366;

		// Token: 0x0400436C RID: 17260
		private static readonly IntPtr NativeFieldInfoPtr_m_maxYear;

		// Token: 0x0400436D RID: 17261
		private static readonly IntPtr NativeFieldInfoPtr_m_minYear;

		// Token: 0x0400436E RID: 17262
		private static readonly IntPtr NativeFieldInfoPtr_m_Cal;

		// Token: 0x0400436F RID: 17263
		private static readonly IntPtr NativeFieldInfoPtr_m_EraInfo;

		// Token: 0x04004370 RID: 17264
		private static readonly IntPtr NativeFieldInfoPtr_m_eras;

		// Token: 0x04004371 RID: 17265
		private static readonly IntPtr NativeFieldInfoPtr_m_minDate;

		// Token: 0x04004372 RID: 17266
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxYear_Internal_get_Int32_0;

		// Token: 0x04004373 RID: 17267
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Calendar_Il2CppReferenceArray_1_EraInfo_0;

		// Token: 0x04004374 RID: 17268
		private static readonly IntPtr NativeMethodInfoPtr_GetYearOffset_Private_Int32_Int32_Int32_Boolean_0;

		// Token: 0x04004375 RID: 17269
		private static readonly IntPtr NativeMethodInfoPtr_GetGregorianYear_Internal_Int32_Int32_Int32_0;

		// Token: 0x04004376 RID: 17270
		private static readonly IntPtr NativeMethodInfoPtr_IsValidYear_Internal_Boolean_Int32_Int32_0;

		// Token: 0x04004377 RID: 17271
		private static readonly IntPtr NativeMethodInfoPtr_GetDatePart_Internal_Virtual_New_Int32_Int64_Int32_0;

		// Token: 0x04004378 RID: 17272
		private static readonly IntPtr NativeMethodInfoPtr_GetAbsoluteDate_Internal_Static_Int64_Int32_Int32_Int32_0;

		// Token: 0x04004379 RID: 17273
		private static readonly IntPtr NativeMethodInfoPtr_DateToTicks_Internal_Static_Int64_Int32_Int32_Int32_0;

		// Token: 0x0400437A RID: 17274
		private static readonly IntPtr NativeMethodInfoPtr_TimeToTicks_Internal_Static_Int64_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400437B RID: 17275
		private static readonly IntPtr NativeMethodInfoPtr_CheckTicksRange_Internal_Void_Int64_0;

		// Token: 0x0400437C RID: 17276
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfMonth_Public_Int32_DateTime_0;

		// Token: 0x0400437D RID: 17277
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfWeek_Public_DayOfWeek_DateTime_0;

		// Token: 0x0400437E RID: 17278
		private static readonly IntPtr NativeMethodInfoPtr_GetDaysInMonth_Public_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400437F RID: 17279
		private static readonly IntPtr NativeMethodInfoPtr_GetDaysInYear_Public_Int32_Int32_Int32_0;

		// Token: 0x04004380 RID: 17280
		private static readonly IntPtr NativeMethodInfoPtr_GetEra_Public_Int32_DateTime_0;

		// Token: 0x04004381 RID: 17281
		private static readonly IntPtr NativeMethodInfoPtr_get_Eras_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x04004382 RID: 17282
		private static readonly IntPtr NativeMethodInfoPtr_GetMonth_Public_Int32_DateTime_0;

		// Token: 0x04004383 RID: 17283
		private static readonly IntPtr NativeMethodInfoPtr_GetMonthsInYear_Public_Int32_Int32_Int32_0;

		// Token: 0x04004384 RID: 17284
		private static readonly IntPtr NativeMethodInfoPtr_GetYear_Public_Int32_DateTime_0;

		// Token: 0x04004385 RID: 17285
		private static readonly IntPtr NativeMethodInfoPtr_IsLeapYear_Public_Boolean_Int32_Int32_0;

		// Token: 0x04004386 RID: 17286
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_DateTime_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x04004387 RID: 17287
		private static readonly IntPtr NativeMethodInfoPtr_ToFourDigitYear_Public_Int32_Int32_Int32_0;
	}
}
