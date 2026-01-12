using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000662 RID: 1634
	[Serializable]
	public sealed class DateTimeFormatInfo : Object
	{
		// Token: 0x170012BB RID: 4795
		// (get) Token: 0x06004CB6 RID: 19638 RVA: 0x001A1998 File Offset: 0x0019FB98
		public unsafe string CultureName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348348, XrefRangeEnd = 1348349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_CultureName_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012BC RID: 4796
		// (get) Token: 0x06004CB7 RID: 19639 RVA: 0x001A19E4 File Offset: 0x0019FBE4
		public unsafe CultureInfo Culture
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1348355, RefRangeEnd = 1348359, XrefRangeStart = 1348349, XrefRangeEnd = 1348355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_Culture_Private_get_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x170012BD RID: 4797
		// (get) Token: 0x06004CB8 RID: 19640 RVA: 0x001A1A3C File Offset: 0x0019FC3C
		public unsafe string LanguageName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1348360, RefRangeEnd = 1348361, XrefRangeStart = 1348359, XrefRangeEnd = 1348360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_LanguageName_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004CB9 RID: 19641 RVA: 0x001A1A88 File Offset: 0x0019FC88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348361, XrefRangeEnd = 1348362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray internalGetAbbreviatedDayOfWeekNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetAbbreviatedDayOfWeekNames_Private_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004CBA RID: 19642 RVA: 0x001A1AE0 File Offset: 0x0019FCE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1348364, RefRangeEnd = 1348368, XrefRangeStart = 1348362, XrefRangeEnd = 1348364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray internalGetAbbreviatedDayOfWeekNamesCore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetAbbreviatedDayOfWeekNamesCore_Private_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004CBB RID: 19643 RVA: 0x001A1B38 File Offset: 0x0019FD38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348368, XrefRangeEnd = 1348369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray internalGetDayOfWeekNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetDayOfWeekNames_Private_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004CBC RID: 19644 RVA: 0x001A1B90 File Offset: 0x0019FD90
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1348371, RefRangeEnd = 1348375, XrefRangeStart = 1348369, XrefRangeEnd = 1348371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray internalGetDayOfWeekNamesCore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetDayOfWeekNamesCore_Private_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004CBD RID: 19645 RVA: 0x001A1BE8 File Offset: 0x0019FDE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348375, XrefRangeEnd = 1348376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray internalGetAbbreviatedMonthNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetAbbreviatedMonthNames_Private_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004CBE RID: 19646 RVA: 0x001A1C40 File Offset: 0x0019FE40
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1348378, RefRangeEnd = 1348382, XrefRangeStart = 1348376, XrefRangeEnd = 1348378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray internalGetAbbreviatedMonthNamesCore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetAbbreviatedMonthNamesCore_Private_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004CBF RID: 19647 RVA: 0x001A1C98 File Offset: 0x0019FE98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348382, XrefRangeEnd = 1348383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray internalGetMonthNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetMonthNames_Private_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004CC0 RID: 19648 RVA: 0x001A1CF0 File Offset: 0x0019FEF0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1348385, RefRangeEnd = 1348389, XrefRangeStart = 1348383, XrefRangeEnd = 1348385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray internalGetMonthNamesCore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetMonthNamesCore_Private_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004CC1 RID: 19649 RVA: 0x001A1D48 File Offset: 0x0019FF48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1348416, RefRangeEnd = 1348418, XrefRangeStart = 1348389, XrefRangeEnd = 1348416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTimeFormatInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CC2 RID: 19650 RVA: 0x001A1D94 File Offset: 0x0019FF94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1348421, RefRangeEnd = 1348422, XrefRangeStart = 1348418, XrefRangeEnd = 1348421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTimeFormatInfo(CultureData cultureData, Calendar cal)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cultureData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cal);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr__ctor_Internal_Void_CultureData_Calendar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004CC3 RID: 19651 RVA: 0x001A1E10 File Offset: 0x001A0010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348422, XrefRangeEnd = 1348438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeOverridableProperties(CultureData cultureData, int calendarId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cultureData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref calendarId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_InitializeOverridableProperties_Private_Void_CultureData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170012BE RID: 4798
		// (get) Token: 0x06004CC4 RID: 19652 RVA: 0x001A1E7C File Offset: 0x001A007C
		public unsafe static DateTimeFormatInfo InvariantInfo
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1348456, RefRangeEnd = 1348472, XrefRangeStart = 1348438, XrefRangeEnd = 1348456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_InvariantInfo_Public_Static_get_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr3) : null;
			}
		}

		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x06004CC5 RID: 19653 RVA: 0x001A1EC4 File Offset: 0x001A00C4
		public unsafe static DateTimeFormatInfo CurrentInfo
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1348480, RefRangeEnd = 1348481, XrefRangeStart = 1348472, XrefRangeEnd = 1348480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_CurrentInfo_Public_Static_get_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06004CC6 RID: 19654 RVA: 0x001A1F0C File Offset: 0x001A010C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1348497, RefRangeEnd = 1348513, XrefRangeStart = 1348481, XrefRangeEnd = 1348497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeFormatInfo GetInstance(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetInstance_Public_Static_DateTimeFormatInfo_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06004CC7 RID: 19655 RVA: 0x001A1F6C File Offset: 0x001A016C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348513, XrefRangeEnd = 1348520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetFormat(Type formatType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(formatType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetFormat_Public_Virtual_Final_New_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004CC8 RID: 19656 RVA: 0x001A1FDC File Offset: 0x001A01DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1348528, RefRangeEnd = 1348532, XrefRangeStart = 1348520, XrefRangeEnd = 1348528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x170012C0 RID: 4800
		// (get) Token: 0x06004CC9 RID: 19657 RVA: 0x001A2034 File Offset: 0x001A0234
		public unsafe string AMDesignator
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1348533, RefRangeEnd = 1348548, XrefRangeStart = 1348532, XrefRangeEnd = 1348533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_AMDesignator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012C1 RID: 4801
		// (get) Token: 0x06004CCA RID: 19658 RVA: 0x001A2080 File Offset: 0x001A0280
		// (set) Token: 0x06004CCB RID: 19659 RVA: 0x001A20D8 File Offset: 0x001A02D8
		public unsafe Calendar Calendar
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_Calendar_Public_get_Calendar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Calendar>(intPtr3) : null;
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1348605, RefRangeEnd = 1348612, XrefRangeStart = 1348548, XrefRangeEnd = 1348605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_set_Calendar_Public_set_Void_Calendar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170012C2 RID: 4802
		// (get) Token: 0x06004CCC RID: 19660 RVA: 0x001A2134 File Offset: 0x001A0334
		public unsafe Il2CppStructArray<CalendarId> OptionalCalendars
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348612, XrefRangeEnd = 1348614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_OptionalCalendars_Private_get_Il2CppStructArray_1_CalendarId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<CalendarId>>(intPtr3) : null;
			}
		}

		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x06004CCD RID: 19661 RVA: 0x001A218C File Offset: 0x001A038C
		public unsafe Il2CppStringArray EraNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348614, XrefRangeEnd = 1348616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_EraNames_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06004CCE RID: 19662 RVA: 0x001A21E4 File Offset: 0x001A03E4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1348618, RefRangeEnd = 1348624, XrefRangeStart = 1348616, XrefRangeEnd = 1348618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetEraName(int era)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref era;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetEraName_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x06004CCF RID: 19663 RVA: 0x001A2244 File Offset: 0x001A0444
		public unsafe Il2CppStringArray AbbreviatedEraNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348624, XrefRangeEnd = 1348626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_AbbreviatedEraNames_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06004CD0 RID: 19664 RVA: 0x001A229C File Offset: 0x001A049C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1348628, RefRangeEnd = 1348631, XrefRangeStart = 1348626, XrefRangeEnd = 1348628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAbbreviatedEraName(int era)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref era;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetAbbreviatedEraName_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x06004CD1 RID: 19665 RVA: 0x001A22FC File Offset: 0x001A04FC
		public unsafe Il2CppStringArray AbbreviatedEnglishEraNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348631, XrefRangeEnd = 1348633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_AbbreviatedEnglishEraNames_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x06004CD2 RID: 19666 RVA: 0x001A2354 File Offset: 0x001A0554
		public unsafe string DateSeparator
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1348635, RefRangeEnd = 1348639, XrefRangeStart = 1348633, XrefRangeEnd = 1348635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_DateSeparator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x06004CD3 RID: 19667 RVA: 0x001A23A0 File Offset: 0x001A05A0
		public unsafe string FullDateTimePattern
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348639, XrefRangeEnd = 1348646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_FullDateTimePattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x06004CD4 RID: 19668 RVA: 0x001A23EC File Offset: 0x001A05EC
		public unsafe string LongDatePattern
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1348648, RefRangeEnd = 1348649, XrefRangeStart = 1348646, XrefRangeEnd = 1348648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_LongDatePattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x06004CD5 RID: 19669 RVA: 0x001A2438 File Offset: 0x001A0638
		public unsafe string LongTimePattern
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1348652, RefRangeEnd = 1348657, XrefRangeStart = 1348649, XrefRangeEnd = 1348652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_LongTimePattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x06004CD6 RID: 19670 RVA: 0x001A2484 File Offset: 0x001A0684
		public unsafe string MonthDayPattern
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 1348659, RefRangeEnd = 1348671, XrefRangeStart = 1348657, XrefRangeEnd = 1348659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_MonthDayPattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x06004CD7 RID: 19671 RVA: 0x001A24D0 File Offset: 0x001A06D0
		public unsafe string PMDesignator
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 1348672, RefRangeEnd = 1348686, XrefRangeStart = 1348671, XrefRangeEnd = 1348672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_PMDesignator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x06004CD8 RID: 19672 RVA: 0x001A251C File Offset: 0x001A071C
		public unsafe string RFC1123Pattern
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348686, XrefRangeEnd = 1348688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_RFC1123Pattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x06004CD9 RID: 19673 RVA: 0x001A2568 File Offset: 0x001A0768
		public unsafe string ShortDatePattern
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1348690, RefRangeEnd = 1348705, XrefRangeStart = 1348688, XrefRangeEnd = 1348690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_ShortDatePattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x06004CDA RID: 19674 RVA: 0x001A25B4 File Offset: 0x001A07B4
		public unsafe string ShortTimePattern
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1348708, RefRangeEnd = 1348714, XrefRangeStart = 1348705, XrefRangeEnd = 1348708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_ShortTimePattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x06004CDB RID: 19675 RVA: 0x001A2600 File Offset: 0x001A0800
		public unsafe string SortableDateTimePattern
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1348716, RefRangeEnd = 1348719, XrefRangeStart = 1348714, XrefRangeEnd = 1348716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_SortableDateTimePattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x06004CDC RID: 19676 RVA: 0x001A264C File Offset: 0x001A084C
		public unsafe string GeneralShortTimePattern
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1348726, RefRangeEnd = 1348727, XrefRangeStart = 1348719, XrefRangeEnd = 1348726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_GeneralShortTimePattern_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x06004CDD RID: 19677 RVA: 0x001A2698 File Offset: 0x001A0898
		public unsafe string GeneralLongTimePattern
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348727, XrefRangeEnd = 1348734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_GeneralLongTimePattern_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x06004CDE RID: 19678 RVA: 0x001A26E4 File Offset: 0x001A08E4
		public unsafe string DateTimeOffsetPattern
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1348752, RefRangeEnd = 1348753, XrefRangeStart = 1348734, XrefRangeEnd = 1348752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_DateTimeOffsetPattern_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x06004CDF RID: 19679 RVA: 0x001A2730 File Offset: 0x001A0930
		public unsafe string TimeSeparator
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1348754, RefRangeEnd = 1348757, XrefRangeStart = 1348753, XrefRangeEnd = 1348754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_TimeSeparator_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x06004CE0 RID: 19680 RVA: 0x001A277C File Offset: 0x001A097C
		public unsafe string UniversalSortableDateTimePattern
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1348759, RefRangeEnd = 1348760, XrefRangeStart = 1348757, XrefRangeEnd = 1348759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_UniversalSortableDateTimePattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x06004CE1 RID: 19681 RVA: 0x001A27C8 File Offset: 0x001A09C8
		public unsafe string YearMonthPattern
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1348762, RefRangeEnd = 1348767, XrefRangeStart = 1348760, XrefRangeEnd = 1348762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_YearMonthPattern_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x06004CE2 RID: 19682 RVA: 0x001A2814 File Offset: 0x001A0A14
		public unsafe Il2CppStringArray AbbreviatedDayNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348767, XrefRangeEnd = 1348771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_AbbreviatedDayNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x06004CE3 RID: 19683 RVA: 0x001A286C File Offset: 0x001A0A6C
		public unsafe Il2CppStringArray DayNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348771, XrefRangeEnd = 1348775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_DayNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x06004CE4 RID: 19684 RVA: 0x001A28C4 File Offset: 0x001A0AC4
		public unsafe Il2CppStringArray AbbreviatedMonthNames
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1348779, RefRangeEnd = 1348781, XrefRangeStart = 1348775, XrefRangeEnd = 1348779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_AbbreviatedMonthNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x06004CE5 RID: 19685 RVA: 0x001A291C File Offset: 0x001A0B1C
		public unsafe Il2CppStringArray MonthNames
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1348785, RefRangeEnd = 1348787, XrefRangeStart = 1348781, XrefRangeEnd = 1348785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_MonthNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x06004CE6 RID: 19686 RVA: 0x001A2974 File Offset: 0x001A0B74
		public unsafe bool HasSpacesInMonthNames
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1348788, RefRangeEnd = 1348790, XrefRangeStart = 1348787, XrefRangeEnd = 1348788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_HasSpacesInMonthNames_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x06004CE7 RID: 19687 RVA: 0x001A29C4 File Offset: 0x001A0BC4
		public unsafe bool HasSpacesInDayNames
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1348791, RefRangeEnd = 1348793, XrefRangeStart = 1348790, XrefRangeEnd = 1348791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_HasSpacesInDayNames_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004CE8 RID: 19688 RVA: 0x001A2A14 File Offset: 0x001A0C14
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1348801, RefRangeEnd = 1348804, XrefRangeStart = 1348793, XrefRangeEnd = 1348801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string internalGetMonthName(int month, MonthNameStyles style, bool abbreviated)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref month;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref abbreviated;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetMonthName_Internal_String_Int32_MonthNameStyles_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004CE9 RID: 19689 RVA: 0x001A2A98 File Offset: 0x001A0C98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1348806, RefRangeEnd = 1348807, XrefRangeStart = 1348804, XrefRangeEnd = 1348806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray internalGetGenitiveMonthNames(bool abbreviated)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref abbreviated;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetGenitiveMonthNames_Private_Il2CppStringArray_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06004CEA RID: 19690 RVA: 0x001A2B00 File Offset: 0x001A0D00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1348809, RefRangeEnd = 1348811, XrefRangeStart = 1348807, XrefRangeEnd = 1348809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray internalGetLeapYearMonthNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_internalGetLeapYearMonthNames_Internal_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004CEB RID: 19691 RVA: 0x001A2B58 File Offset: 0x001A0D58
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1348812, RefRangeEnd = 1348818, XrefRangeStart = 1348811, XrefRangeEnd = 1348812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAbbreviatedDayName(DayOfWeek dayofweek)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dayofweek;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetAbbreviatedDayName_Public_String_DayOfWeek_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004CEC RID: 19692 RVA: 0x001A2BB8 File Offset: 0x001A0DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348818, XrefRangeEnd = 1348826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetCombinedPatterns(Il2CppStringArray patterns1, Il2CppStringArray patterns2, string connectString)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(patterns1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(patterns2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(connectString);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetCombinedPatterns_Private_Static_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06004CED RID: 19693 RVA: 0x001A2C48 File Offset: 0x001A0E48
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1348838, RefRangeEnd = 1348843, XrefRangeStart = 1348826, XrefRangeEnd = 1348838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetAllDateTimePatterns(char format)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetAllDateTimePatterns_Public_Il2CppStringArray_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06004CEE RID: 19694 RVA: 0x001A2CB0 File Offset: 0x001A0EB0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1348844, RefRangeEnd = 1348849, XrefRangeStart = 1348843, XrefRangeEnd = 1348844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetDayName(DayOfWeek dayofweek)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dayofweek;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetDayName_Public_String_DayOfWeek_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004CEF RID: 19695 RVA: 0x001A2D10 File Offset: 0x001A0F10
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1348850, RefRangeEnd = 1348858, XrefRangeStart = 1348849, XrefRangeEnd = 1348850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAbbreviatedMonthName(int month)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref month;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetAbbreviatedMonthName_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004CF0 RID: 19696 RVA: 0x001A2D70 File Offset: 0x001A0F70
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1348859, RefRangeEnd = 1348869, XrefRangeStart = 1348858, XrefRangeEnd = 1348859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetMonthName(int month)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref month;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetMonthName_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004CF1 RID: 19697 RVA: 0x001A2DD0 File Offset: 0x001A0FD0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1348884, RefRangeEnd = 1348889, XrefRangeStart = 1348869, XrefRangeEnd = 1348884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetMergedPatterns(Il2CppStringArray patterns, string defaultPattern)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(patterns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultPattern);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetMergedPatterns_Private_Static_Il2CppStringArray_Il2CppStringArray_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x06004CF2 RID: 19698 RVA: 0x001A2E48 File Offset: 0x001A1048
		public unsafe Il2CppStringArray AllYearMonthPatterns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348889, XrefRangeEnd = 1348899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_AllYearMonthPatterns_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x06004CF3 RID: 19699 RVA: 0x001A2EA0 File Offset: 0x001A10A0
		public unsafe Il2CppStringArray AllShortDatePatterns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348899, XrefRangeEnd = 1348909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_AllShortDatePatterns_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x06004CF4 RID: 19700 RVA: 0x001A2EF8 File Offset: 0x001A10F8
		public unsafe Il2CppStringArray AllShortTimePatterns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348909, XrefRangeEnd = 1348917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_AllShortTimePatterns_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x06004CF5 RID: 19701 RVA: 0x001A2F50 File Offset: 0x001A1150
		public unsafe Il2CppStringArray AllLongDatePatterns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348917, XrefRangeEnd = 1348927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_AllLongDatePatterns_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x06004CF6 RID: 19702 RVA: 0x001A2FA8 File Offset: 0x001A11A8
		public unsafe Il2CppStringArray AllLongTimePatterns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348927, XrefRangeEnd = 1348935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_AllLongTimePatterns_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x06004CF7 RID: 19703 RVA: 0x001A3000 File Offset: 0x001A1200
		public unsafe Il2CppStringArray UnclonedYearMonthPatterns
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1348937, RefRangeEnd = 1348939, XrefRangeStart = 1348935, XrefRangeEnd = 1348937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_UnclonedYearMonthPatterns_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x06004CF8 RID: 19704 RVA: 0x001A3058 File Offset: 0x001A1258
		public unsafe Il2CppStringArray UnclonedShortDatePatterns
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1348941, RefRangeEnd = 1348946, XrefRangeStart = 1348939, XrefRangeEnd = 1348941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_UnclonedShortDatePatterns_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x06004CF9 RID: 19705 RVA: 0x001A30B0 File Offset: 0x001A12B0
		public unsafe Il2CppStringArray UnclonedLongDatePatterns
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1348948, RefRangeEnd = 1348951, XrefRangeStart = 1348946, XrefRangeEnd = 1348948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_UnclonedLongDatePatterns_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x06004CFA RID: 19706 RVA: 0x001A3108 File Offset: 0x001A1308
		public unsafe Il2CppStringArray UnclonedShortTimePatterns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348951, XrefRangeEnd = 1348953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_UnclonedShortTimePatterns_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x06004CFB RID: 19707 RVA: 0x001A3160 File Offset: 0x001A1360
		public unsafe Il2CppStringArray UnclonedLongTimePatterns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348953, XrefRangeEnd = 1348955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_UnclonedLongTimePatterns_Private_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x06004CFC RID: 19708 RVA: 0x001A31B8 File Offset: 0x001A13B8
		public unsafe bool IsReadOnly
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348955, XrefRangeEnd = 1348962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_IsReadOnly_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x06004CFD RID: 19709 RVA: 0x001A3208 File Offset: 0x001A1408
		public unsafe Il2CppStringArray MonthGenitiveNames
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1348967, RefRangeEnd = 1348968, XrefRangeStart = 1348962, XrefRangeEnd = 1348967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_MonthGenitiveNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x06004CFE RID: 19710 RVA: 0x001A3260 File Offset: 0x001A1460
		public unsafe string FullTimeSpanPositivePattern
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1348979, RefRangeEnd = 1348981, XrefRangeStart = 1348968, XrefRangeEnd = 1348979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_FullTimeSpanPositivePattern_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x06004CFF RID: 19711 RVA: 0x001A32AC File Offset: 0x001A14AC
		public unsafe string FullTimeSpanNegativePattern
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1348996, RefRangeEnd = 1348998, XrefRangeStart = 1348981, XrefRangeEnd = 1348996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_FullTimeSpanNegativePattern_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x06004D00 RID: 19712 RVA: 0x001A32F8 File Offset: 0x001A14F8
		public unsafe CompareInfo CompareInfo
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1349007, RefRangeEnd = 1349008, XrefRangeStart = 1348998, XrefRangeEnd = 1349007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_CompareInfo_Internal_get_CompareInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06004D01 RID: 19713 RVA: 0x001A3350 File Offset: 0x001A1550
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1349008, RefRangeEnd = 1349013, XrefRangeStart = 1349008, XrefRangeEnd = 1349008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateStyles(DateTimeStyles style, string parameterName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref style;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parameterName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_ValidateStyles_Internal_Static_Void_DateTimeStyles_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x06004D02 RID: 19714 RVA: 0x001A33B0 File Offset: 0x001A15B0
		public unsafe DateTimeFormatFlags FormatFlags
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1349014, RefRangeEnd = 1349021, XrefRangeStart = 1349013, XrefRangeEnd = 1349014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_FormatFlags_Internal_get_DateTimeFormatFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004D03 RID: 19715 RVA: 0x001A3400 File Offset: 0x001A1600
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1349062, RefRangeEnd = 1349070, XrefRangeStart = 1349021, XrefRangeEnd = 1349062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTimeFormatFlags InitializeFormatFlags()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_InitializeFormatFlags_Private_DateTimeFormatFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x06004D04 RID: 19716 RVA: 0x001A3450 File Offset: 0x001A1650
		public unsafe bool HasForceTwoDigitYears
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1349070, RefRangeEnd = 1349072, XrefRangeStart = 1349070, XrefRangeEnd = 1349070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_HasForceTwoDigitYears_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x06004D05 RID: 19717 RVA: 0x001A34A0 File Offset: 0x001A16A0
		public unsafe bool HasYearMonthAdjustment
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349072, XrefRangeEnd = 1349073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_get_HasYearMonthAdjustment_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004D06 RID: 19718 RVA: 0x001A34F0 File Offset: 0x001A16F0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1349075, RefRangeEnd = 1349080, XrefRangeStart = 1349073, XrefRangeEnd = 1349075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool YearMonthAdjustment(ref int year, ref int month, bool parsedMonthName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parsedMonthName;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_YearMonthAdjustment_Internal_Boolean_byref_Int32_byref_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004D07 RID: 19719 RVA: 0x001A357C File Offset: 0x001A177C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349080, XrefRangeEnd = 1349109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeFormatInfo GetJapaneseCalendarDTFI()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetJapaneseCalendarDTFI_Internal_Static_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr3) : null;
		}

		// Token: 0x06004D08 RID: 19720 RVA: 0x001A35C4 File Offset: 0x001A17C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349109, XrefRangeEnd = 1349138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeFormatInfo GetTaiwanCalendarDTFI()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_GetTaiwanCalendarDTFI_Internal_Static_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr3) : null;
		}

		// Token: 0x06004D09 RID: 19721 RVA: 0x001A360C File Offset: 0x001A180C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349138, XrefRangeEnd = 1349139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearTokenHashTable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_ClearTokenHashTable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004D0A RID: 19722 RVA: 0x001A3650 File Offset: 0x001A1850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349139, XrefRangeEnd = 1349274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DateTimeFormatInfo.TokenHashValue> CreateTokenHashTable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_CreateTokenHashTable_Internal_Il2CppReferenceArray_1_TokenHashValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DateTimeFormatInfo.TokenHashValue>>(intPtr3) : null;
		}

		// Token: 0x06004D0B RID: 19723 RVA: 0x001A36A8 File Offset: 0x001A18A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1349482, RefRangeEnd = 1349483, XrefRangeStart = 1349274, XrefRangeEnd = 1349482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateSpecialTokenHashTable(Il2CppReferenceArray<DateTimeFormatInfo.TokenHashValue> temp, ref bool useDateSepAsIgnorableSymbol)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(temp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &useDateSepAsIgnorableSymbol;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_PopulateSpecialTokenHashTable_Private_Void_Il2CppReferenceArray_1_TokenHashValue_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004D0C RID: 19724 RVA: 0x001A3718 File Offset: 0x001A1918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349483, XrefRangeEnd = 1349505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsJapaneseCalendar(Calendar calendar)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(calendar);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_IsJapaneseCalendar_Private_Static_Boolean_Calendar_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004D0D RID: 19725 RVA: 0x001A3770 File Offset: 0x001A1970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349505, XrefRangeEnd = 1349510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddMonthNames(Il2CppReferenceArray<DateTimeFormatInfo.TokenHashValue> temp, string monthPostfix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(temp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(monthPostfix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_AddMonthNames_Private_Void_Il2CppReferenceArray_1_TokenHashValue_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004D0E RID: 19726 RVA: 0x001A37E4 File Offset: 0x001A19E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349510, XrefRangeEnd = 1349524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseHebrewNumber(ref __DTString str, out bool badFormat, out int number)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &badFormat;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_TryParseHebrewNumber_Private_Static_Boolean_byref___DTString_byref_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004D0F RID: 19727 RVA: 0x001A3868 File Offset: 0x001A1A68
		[CallerCount(0)]
		public unsafe static bool IsHebrewChar(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_IsHebrewChar_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004D10 RID: 19728 RVA: 0x001A38BC File Offset: 0x001A1ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349524, XrefRangeEnd = 1349534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAllowedJapaneseTokenFollowedByNonSpaceLetter(string tokenString, char nextCh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tokenString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextCh;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_IsAllowedJapaneseTokenFollowedByNonSpaceLetter_Private_Boolean_String_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004D11 RID: 19729 RVA: 0x001A3938 File Offset: 0x001A1B38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1349567, RefRangeEnd = 1349569, XrefRangeStart = 1349534, XrefRangeEnd = 1349567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Tokenize(TokenType TokenMask, out TokenType tokenType, out int tokenValue, ref __DTString str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref TokenMask;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &tokenType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &tokenValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_Tokenize_Internal_Boolean_TokenType_byref_TokenType_byref_Int32_byref___DTString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004D12 RID: 19730 RVA: 0x001A39DC File Offset: 0x001A1BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349569, XrefRangeEnd = 1349580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertAtCurrentHashNode(Il2CppReferenceArray<DateTimeFormatInfo.TokenHashValue> hashTable, string str, char ch, TokenType tokenType, int tokenValue, int pos, int hashcode, int hashProbe)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hashTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ch;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tokenType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tokenValue;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashcode;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashProbe;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_InsertAtCurrentHashNode_Private_Void_Il2CppReferenceArray_1_TokenHashValue_String_Char_TokenType_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004D13 RID: 19731 RVA: 0x001A3AC0 File Offset: 0x001A1CC0
		[CallerCount(58)]
		[CachedScanResults(RefRangeStart = 1349597, RefRangeEnd = 1349655, XrefRangeStart = 1349580, XrefRangeEnd = 1349597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertHash(Il2CppReferenceArray<DateTimeFormatInfo.TokenHashValue> hashTable, string str, TokenType tokenType, int tokenValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hashTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tokenType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tokenValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_InsertHash_Private_Void_Il2CppReferenceArray_1_TokenHashValue_String_TokenType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004D14 RID: 19732 RVA: 0x001A3B58 File Offset: 0x001A1D58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349655, XrefRangeEnd = 1349657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CompareStringIgnoreCaseOptimized(string string1, int offset1, int length1, string string2, int offset2, int length2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(string1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(string2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.NativeMethodInfoPtr_CompareStringIgnoreCaseOptimized_Private_Boolean_String_Int32_Int32_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004D15 RID: 19733 RVA: 0x001A3C24 File Offset: 0x001A1E24
		// Note: this type is marked as 'beforefieldinit'.
		static DateTimeFormatInfo()
		{
			Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "DateTimeFormatInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr);
			DateTimeFormatInfo.NativeFieldInfoPtr_s_invariantInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "s_invariantInfo");
			DateTimeFormatInfo.NativeFieldInfoPtr__cultureData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "_cultureData");
			DateTimeFormatInfo.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "_name");
			DateTimeFormatInfo.NativeFieldInfoPtr__langName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "_langName");
			DateTimeFormatInfo.NativeFieldInfoPtr__compareInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "_compareInfo");
			DateTimeFormatInfo.NativeFieldInfoPtr__cultureInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "_cultureInfo");
			DateTimeFormatInfo.NativeFieldInfoPtr_amDesignator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "amDesignator");
			DateTimeFormatInfo.NativeFieldInfoPtr_pmDesignator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "pmDesignator");
			DateTimeFormatInfo.NativeFieldInfoPtr_dateSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "dateSeparator");
			DateTimeFormatInfo.NativeFieldInfoPtr_generalShortTimePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "generalShortTimePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_generalLongTimePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "generalLongTimePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_timeSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "timeSeparator");
			DateTimeFormatInfo.NativeFieldInfoPtr_monthDayPattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "monthDayPattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_dateTimeOffsetPattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "dateTimeOffsetPattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_rfc1123Pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "rfc1123Pattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_sortableDateTimePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "sortableDateTimePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_universalSortableDateTimePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "universalSortableDateTimePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_calendar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "calendar");
			DateTimeFormatInfo.NativeFieldInfoPtr_firstDayOfWeek = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "firstDayOfWeek");
			DateTimeFormatInfo.NativeFieldInfoPtr_calendarWeekRule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "calendarWeekRule");
			DateTimeFormatInfo.NativeFieldInfoPtr_fullDateTimePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "fullDateTimePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_abbreviatedDayNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "abbreviatedDayNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_m_superShortDayNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "m_superShortDayNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_dayNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "dayNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_abbreviatedMonthNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "abbreviatedMonthNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_monthNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "monthNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_genitiveMonthNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "genitiveMonthNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_m_genitiveAbbreviatedMonthNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "m_genitiveAbbreviatedMonthNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_leapYearMonthNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "leapYearMonthNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_longDatePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "longDatePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_shortDatePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "shortDatePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_yearMonthPattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "yearMonthPattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_longTimePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "longTimePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_shortTimePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "shortTimePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_allYearMonthPatterns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "allYearMonthPatterns");
			DateTimeFormatInfo.NativeFieldInfoPtr_allShortDatePatterns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "allShortDatePatterns");
			DateTimeFormatInfo.NativeFieldInfoPtr_allLongDatePatterns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "allLongDatePatterns");
			DateTimeFormatInfo.NativeFieldInfoPtr_allShortTimePatterns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "allShortTimePatterns");
			DateTimeFormatInfo.NativeFieldInfoPtr_allLongTimePatterns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "allLongTimePatterns");
			DateTimeFormatInfo.NativeFieldInfoPtr_m_eraNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "m_eraNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_m_abbrevEraNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "m_abbrevEraNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_m_abbrevEnglishEraNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "m_abbrevEnglishEraNames");
			DateTimeFormatInfo.NativeFieldInfoPtr_optionalCalendars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "optionalCalendars");
			DateTimeFormatInfo.NativeFieldInfoPtr_DEFAULT_ALL_DATETIMES_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "DEFAULT_ALL_DATETIMES_SIZE");
			DateTimeFormatInfo.NativeFieldInfoPtr__isReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "_isReadOnly");
			DateTimeFormatInfo.NativeFieldInfoPtr_formatFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "formatFlags");
			DateTimeFormatInfo.NativeFieldInfoPtr_s_monthSpaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "s_monthSpaces");
			DateTimeFormatInfo.NativeFieldInfoPtr_RoundtripFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "RoundtripFormat");
			DateTimeFormatInfo.NativeFieldInfoPtr_RoundtripDateTimeUnfixed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "RoundtripDateTimeUnfixed");
			DateTimeFormatInfo.NativeFieldInfoPtr__fullTimeSpanPositivePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "_fullTimeSpanPositivePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr__fullTimeSpanNegativePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "_fullTimeSpanNegativePattern");
			DateTimeFormatInfo.NativeFieldInfoPtr_InvalidDateTimeStyles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "InvalidDateTimeStyles");
			DateTimeFormatInfo.NativeFieldInfoPtr__dtfiTokenHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "_dtfiTokenHash");
			DateTimeFormatInfo.NativeFieldInfoPtr_TOKEN_HASH_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "TOKEN_HASH_SIZE");
			DateTimeFormatInfo.NativeFieldInfoPtr_SECOND_PRIME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "SECOND_PRIME");
			DateTimeFormatInfo.NativeFieldInfoPtr_dateSeparatorOrTimeZoneOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "dateSeparatorOrTimeZoneOffset");
			DateTimeFormatInfo.NativeFieldInfoPtr_invariantDateSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "invariantDateSeparator");
			DateTimeFormatInfo.NativeFieldInfoPtr_invariantTimeSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "invariantTimeSeparator");
			DateTimeFormatInfo.NativeFieldInfoPtr_IgnorablePeriod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "IgnorablePeriod");
			DateTimeFormatInfo.NativeFieldInfoPtr_IgnorableComma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "IgnorableComma");
			DateTimeFormatInfo.NativeFieldInfoPtr_CJKYearSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "CJKYearSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_CJKMonthSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "CJKMonthSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_CJKDaySuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "CJKDaySuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_KoreanYearSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "KoreanYearSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_KoreanMonthSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "KoreanMonthSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_KoreanDaySuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "KoreanDaySuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_KoreanHourSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "KoreanHourSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_KoreanMinuteSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "KoreanMinuteSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_KoreanSecondSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "KoreanSecondSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_CJKHourSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "CJKHourSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_ChineseHourSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "ChineseHourSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_CJKMinuteSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "CJKMinuteSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_CJKSecondSuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "CJKSecondSuff");
			DateTimeFormatInfo.NativeFieldInfoPtr_JapaneseEraStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "JapaneseEraStart");
			DateTimeFormatInfo.NativeFieldInfoPtr_LocalTimeMark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "LocalTimeMark");
			DateTimeFormatInfo.NativeFieldInfoPtr_GMTName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "GMTName");
			DateTimeFormatInfo.NativeFieldInfoPtr_ZuluName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "ZuluName");
			DateTimeFormatInfo.NativeFieldInfoPtr_KoreanLangName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "KoreanLangName");
			DateTimeFormatInfo.NativeFieldInfoPtr_JapaneseLangName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "JapaneseLangName");
			DateTimeFormatInfo.NativeFieldInfoPtr_EnglishLangName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "EnglishLangName");
			DateTimeFormatInfo.NativeFieldInfoPtr_s_jajpDTFI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "s_jajpDTFI");
			DateTimeFormatInfo.NativeFieldInfoPtr_s_zhtwDTFI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "s_zhtwDTFI");
			DateTimeFormatInfo.NativeMethodInfoPtr_get_CultureName_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673652);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_Culture_Private_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673653);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_LanguageName_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673654);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetAbbreviatedDayOfWeekNames_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673655);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetAbbreviatedDayOfWeekNamesCore_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673656);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetDayOfWeekNames_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673657);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetDayOfWeekNamesCore_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673658);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetAbbreviatedMonthNames_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673659);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetAbbreviatedMonthNamesCore_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673660);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetMonthNames_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673661);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetMonthNamesCore_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673662);
			DateTimeFormatInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673663);
			DateTimeFormatInfo.NativeMethodInfoPtr__ctor_Internal_Void_CultureData_Calendar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673664);
			DateTimeFormatInfo.NativeMethodInfoPtr_InitializeOverridableProperties_Private_Void_CultureData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673665);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_InvariantInfo_Public_Static_get_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673666);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_CurrentInfo_Public_Static_get_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673667);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetInstance_Public_Static_DateTimeFormatInfo_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673668);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetFormat_Public_Virtual_Final_New_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673669);
			DateTimeFormatInfo.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673670);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_AMDesignator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673671);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_Calendar_Public_get_Calendar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673672);
			DateTimeFormatInfo.NativeMethodInfoPtr_set_Calendar_Public_set_Void_Calendar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673673);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_OptionalCalendars_Private_get_Il2CppStructArray_1_CalendarId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673674);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_EraNames_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673675);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetEraName_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673676);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_AbbreviatedEraNames_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673677);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetAbbreviatedEraName_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673678);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_AbbreviatedEnglishEraNames_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673679);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_DateSeparator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673680);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_FullDateTimePattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673681);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_LongDatePattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673682);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_LongTimePattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673683);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_MonthDayPattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673684);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_PMDesignator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673685);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_RFC1123Pattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673686);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_ShortDatePattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673687);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_ShortTimePattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673688);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_SortableDateTimePattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673689);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_GeneralShortTimePattern_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673690);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_GeneralLongTimePattern_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673691);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_DateTimeOffsetPattern_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673692);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_TimeSeparator_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673693);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_UniversalSortableDateTimePattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673694);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_YearMonthPattern_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673695);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_AbbreviatedDayNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673696);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_DayNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673697);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_AbbreviatedMonthNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673698);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_MonthNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673699);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_HasSpacesInMonthNames_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673700);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_HasSpacesInDayNames_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673701);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetMonthName_Internal_String_Int32_MonthNameStyles_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673702);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetGenitiveMonthNames_Private_Il2CppStringArray_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673703);
			DateTimeFormatInfo.NativeMethodInfoPtr_internalGetLeapYearMonthNames_Internal_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673704);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetAbbreviatedDayName_Public_String_DayOfWeek_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673705);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetCombinedPatterns_Private_Static_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673706);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetAllDateTimePatterns_Public_Il2CppStringArray_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673707);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetDayName_Public_String_DayOfWeek_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673708);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetAbbreviatedMonthName_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673709);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetMonthName_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673710);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetMergedPatterns_Private_Static_Il2CppStringArray_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673711);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_AllYearMonthPatterns_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673712);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_AllShortDatePatterns_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673713);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_AllShortTimePatterns_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673714);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_AllLongDatePatterns_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673715);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_AllLongTimePatterns_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673716);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_UnclonedYearMonthPatterns_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673717);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_UnclonedShortDatePatterns_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673718);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_UnclonedLongDatePatterns_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673719);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_UnclonedShortTimePatterns_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673720);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_UnclonedLongTimePatterns_Private_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673721);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_IsReadOnly_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673722);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_MonthGenitiveNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673723);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_FullTimeSpanPositivePattern_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673724);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_FullTimeSpanNegativePattern_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673725);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_CompareInfo_Internal_get_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673726);
			DateTimeFormatInfo.NativeMethodInfoPtr_ValidateStyles_Internal_Static_Void_DateTimeStyles_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673727);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_FormatFlags_Internal_get_DateTimeFormatFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673728);
			DateTimeFormatInfo.NativeMethodInfoPtr_InitializeFormatFlags_Private_DateTimeFormatFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673729);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_HasForceTwoDigitYears_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673730);
			DateTimeFormatInfo.NativeMethodInfoPtr_get_HasYearMonthAdjustment_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673731);
			DateTimeFormatInfo.NativeMethodInfoPtr_YearMonthAdjustment_Internal_Boolean_byref_Int32_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673732);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetJapaneseCalendarDTFI_Internal_Static_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673733);
			DateTimeFormatInfo.NativeMethodInfoPtr_GetTaiwanCalendarDTFI_Internal_Static_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673734);
			DateTimeFormatInfo.NativeMethodInfoPtr_ClearTokenHashTable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673735);
			DateTimeFormatInfo.NativeMethodInfoPtr_CreateTokenHashTable_Internal_Il2CppReferenceArray_1_TokenHashValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673736);
			DateTimeFormatInfo.NativeMethodInfoPtr_PopulateSpecialTokenHashTable_Private_Void_Il2CppReferenceArray_1_TokenHashValue_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673737);
			DateTimeFormatInfo.NativeMethodInfoPtr_IsJapaneseCalendar_Private_Static_Boolean_Calendar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673738);
			DateTimeFormatInfo.NativeMethodInfoPtr_AddMonthNames_Private_Void_Il2CppReferenceArray_1_TokenHashValue_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673739);
			DateTimeFormatInfo.NativeMethodInfoPtr_TryParseHebrewNumber_Private_Static_Boolean_byref___DTString_byref_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673740);
			DateTimeFormatInfo.NativeMethodInfoPtr_IsHebrewChar_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673741);
			DateTimeFormatInfo.NativeMethodInfoPtr_IsAllowedJapaneseTokenFollowedByNonSpaceLetter_Private_Boolean_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673742);
			DateTimeFormatInfo.NativeMethodInfoPtr_Tokenize_Internal_Boolean_TokenType_byref_TokenType_byref_Int32_byref___DTString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673743);
			DateTimeFormatInfo.NativeMethodInfoPtr_InsertAtCurrentHashNode_Private_Void_Il2CppReferenceArray_1_TokenHashValue_String_Char_TokenType_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673744);
			DateTimeFormatInfo.NativeMethodInfoPtr_InsertHash_Private_Void_Il2CppReferenceArray_1_TokenHashValue_String_TokenType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673745);
			DateTimeFormatInfo.NativeMethodInfoPtr_CompareStringIgnoreCaseOptimized_Private_Boolean_String_Int32_Int32_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, 100673746);
		}

		// Token: 0x06004D16 RID: 19734 RVA: 0x0000215C File Offset: 0x0000035C
		public DateTimeFormatInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06004D17 RID: 19735 RVA: 0x001A4A28 File Offset: 0x001A2C28
		// (set) Token: 0x06004D18 RID: 19736 RVA: 0x001A4A53 File Offset: 0x001A2C53
		public unsafe static DateTimeFormatInfo s_invariantInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_s_invariantInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_s_invariantInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x06004D19 RID: 19737 RVA: 0x001A4A68 File Offset: 0x001A2C68
		// (set) Token: 0x06004D1A RID: 19738 RVA: 0x001A4A9C File Offset: 0x001A2C9C
		public unsafe CultureData _cultureData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__cultureData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__cultureData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x06004D1B RID: 19739 RVA: 0x001A4AC4 File Offset: 0x001A2CC4
		// (set) Token: 0x06004D1C RID: 19740 RVA: 0x001A4AED File Offset: 0x001A2CED
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x06004D1D RID: 19741 RVA: 0x001A4B14 File Offset: 0x001A2D14
		// (set) Token: 0x06004D1E RID: 19742 RVA: 0x001A4B3D File Offset: 0x001A2D3D
		public unsafe string _langName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__langName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__langName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x06004D1F RID: 19743 RVA: 0x001A4B64 File Offset: 0x001A2D64
		// (set) Token: 0x06004D20 RID: 19744 RVA: 0x001A4B98 File Offset: 0x001A2D98
		public unsafe CompareInfo _compareInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__compareInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__compareInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x06004D21 RID: 19745 RVA: 0x001A4BC0 File Offset: 0x001A2DC0
		// (set) Token: 0x06004D22 RID: 19746 RVA: 0x001A4BF4 File Offset: 0x001A2DF4
		public unsafe CultureInfo _cultureInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__cultureInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__cultureInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x06004D23 RID: 19747 RVA: 0x001A4C1C File Offset: 0x001A2E1C
		// (set) Token: 0x06004D24 RID: 19748 RVA: 0x001A4C45 File Offset: 0x001A2E45
		public unsafe string amDesignator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_amDesignator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_amDesignator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x06004D25 RID: 19749 RVA: 0x001A4C6C File Offset: 0x001A2E6C
		// (set) Token: 0x06004D26 RID: 19750 RVA: 0x001A4C95 File Offset: 0x001A2E95
		public unsafe string pmDesignator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_pmDesignator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_pmDesignator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x06004D27 RID: 19751 RVA: 0x001A4CBC File Offset: 0x001A2EBC
		// (set) Token: 0x06004D28 RID: 19752 RVA: 0x001A4CE5 File Offset: 0x001A2EE5
		public unsafe string dateSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_dateSeparator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_dateSeparator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x06004D29 RID: 19753 RVA: 0x001A4D0C File Offset: 0x001A2F0C
		// (set) Token: 0x06004D2A RID: 19754 RVA: 0x001A4D35 File Offset: 0x001A2F35
		public unsafe string generalShortTimePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_generalShortTimePattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_generalShortTimePattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x06004D2B RID: 19755 RVA: 0x001A4D5C File Offset: 0x001A2F5C
		// (set) Token: 0x06004D2C RID: 19756 RVA: 0x001A4D85 File Offset: 0x001A2F85
		public unsafe string generalLongTimePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_generalLongTimePattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_generalLongTimePattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x06004D2D RID: 19757 RVA: 0x001A4DAC File Offset: 0x001A2FAC
		// (set) Token: 0x06004D2E RID: 19758 RVA: 0x001A4DD5 File Offset: 0x001A2FD5
		public unsafe string timeSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_timeSeparator);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_timeSeparator), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x06004D2F RID: 19759 RVA: 0x001A4DFC File Offset: 0x001A2FFC
		// (set) Token: 0x06004D30 RID: 19760 RVA: 0x001A4E25 File Offset: 0x001A3025
		public unsafe string monthDayPattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_monthDayPattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_monthDayPattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x06004D31 RID: 19761 RVA: 0x001A4E4C File Offset: 0x001A304C
		// (set) Token: 0x06004D32 RID: 19762 RVA: 0x001A4E75 File Offset: 0x001A3075
		public unsafe string dateTimeOffsetPattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_dateTimeOffsetPattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_dateTimeOffsetPattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x06004D33 RID: 19763 RVA: 0x001A4E9C File Offset: 0x001A309C
		// (set) Token: 0x06004D34 RID: 19764 RVA: 0x001A4EBC File Offset: 0x001A30BC
		public unsafe static string rfc1123Pattern
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_rfc1123Pattern, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_rfc1123Pattern, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x06004D35 RID: 19765 RVA: 0x001A4ED4 File Offset: 0x001A30D4
		// (set) Token: 0x06004D36 RID: 19766 RVA: 0x001A4EF4 File Offset: 0x001A30F4
		public unsafe static string sortableDateTimePattern
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_sortableDateTimePattern, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_sortableDateTimePattern, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x06004D37 RID: 19767 RVA: 0x001A4F0C File Offset: 0x001A310C
		// (set) Token: 0x06004D38 RID: 19768 RVA: 0x001A4F2C File Offset: 0x001A312C
		public unsafe static string universalSortableDateTimePattern
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_universalSortableDateTimePattern, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_universalSortableDateTimePattern, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06004D39 RID: 19769 RVA: 0x001A4F44 File Offset: 0x001A3144
		// (set) Token: 0x06004D3A RID: 19770 RVA: 0x001A4F78 File Offset: 0x001A3178
		public unsafe Calendar calendar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_calendar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Calendar>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_calendar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x06004D3B RID: 19771 RVA: 0x001A4FA0 File Offset: 0x001A31A0
		// (set) Token: 0x06004D3C RID: 19772 RVA: 0x001A4FC8 File Offset: 0x001A31C8
		public unsafe int firstDayOfWeek
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_firstDayOfWeek);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_firstDayOfWeek)) = value;
			}
		}

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x06004D3D RID: 19773 RVA: 0x001A4FEC File Offset: 0x001A31EC
		// (set) Token: 0x06004D3E RID: 19774 RVA: 0x001A5014 File Offset: 0x001A3214
		public unsafe int calendarWeekRule
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_calendarWeekRule);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_calendarWeekRule)) = value;
			}
		}

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06004D3F RID: 19775 RVA: 0x001A5038 File Offset: 0x001A3238
		// (set) Token: 0x06004D40 RID: 19776 RVA: 0x001A5061 File Offset: 0x001A3261
		public unsafe string fullDateTimePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_fullDateTimePattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_fullDateTimePattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06004D41 RID: 19777 RVA: 0x001A5088 File Offset: 0x001A3288
		// (set) Token: 0x06004D42 RID: 19778 RVA: 0x001A50BC File Offset: 0x001A32BC
		public unsafe Il2CppStringArray abbreviatedDayNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_abbreviatedDayNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_abbreviatedDayNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06004D43 RID: 19779 RVA: 0x001A50E4 File Offset: 0x001A32E4
		// (set) Token: 0x06004D44 RID: 19780 RVA: 0x001A5118 File Offset: 0x001A3318
		public unsafe Il2CppStringArray m_superShortDayNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_m_superShortDayNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_m_superShortDayNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x06004D45 RID: 19781 RVA: 0x001A5140 File Offset: 0x001A3340
		// (set) Token: 0x06004D46 RID: 19782 RVA: 0x001A5174 File Offset: 0x001A3374
		public unsafe Il2CppStringArray dayNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_dayNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_dayNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x06004D47 RID: 19783 RVA: 0x001A519C File Offset: 0x001A339C
		// (set) Token: 0x06004D48 RID: 19784 RVA: 0x001A51D0 File Offset: 0x001A33D0
		public unsafe Il2CppStringArray abbreviatedMonthNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_abbreviatedMonthNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_abbreviatedMonthNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x06004D49 RID: 19785 RVA: 0x001A51F8 File Offset: 0x001A33F8
		// (set) Token: 0x06004D4A RID: 19786 RVA: 0x001A522C File Offset: 0x001A342C
		public unsafe Il2CppStringArray monthNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_monthNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_monthNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06004D4B RID: 19787 RVA: 0x001A5254 File Offset: 0x001A3454
		// (set) Token: 0x06004D4C RID: 19788 RVA: 0x001A5288 File Offset: 0x001A3488
		public unsafe Il2CppStringArray genitiveMonthNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_genitiveMonthNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_genitiveMonthNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06004D4D RID: 19789 RVA: 0x001A52B0 File Offset: 0x001A34B0
		// (set) Token: 0x06004D4E RID: 19790 RVA: 0x001A52E4 File Offset: 0x001A34E4
		public unsafe Il2CppStringArray m_genitiveAbbreviatedMonthNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_m_genitiveAbbreviatedMonthNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_m_genitiveAbbreviatedMonthNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06004D4F RID: 19791 RVA: 0x001A530C File Offset: 0x001A350C
		// (set) Token: 0x06004D50 RID: 19792 RVA: 0x001A5340 File Offset: 0x001A3540
		public unsafe Il2CppStringArray leapYearMonthNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_leapYearMonthNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_leapYearMonthNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06004D51 RID: 19793 RVA: 0x001A5368 File Offset: 0x001A3568
		// (set) Token: 0x06004D52 RID: 19794 RVA: 0x001A5391 File Offset: 0x001A3591
		public unsafe string longDatePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_longDatePattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_longDatePattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x06004D53 RID: 19795 RVA: 0x001A53B8 File Offset: 0x001A35B8
		// (set) Token: 0x06004D54 RID: 19796 RVA: 0x001A53E1 File Offset: 0x001A35E1
		public unsafe string shortDatePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_shortDatePattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_shortDatePattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x06004D55 RID: 19797 RVA: 0x001A5408 File Offset: 0x001A3608
		// (set) Token: 0x06004D56 RID: 19798 RVA: 0x001A5431 File Offset: 0x001A3631
		public unsafe string yearMonthPattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_yearMonthPattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_yearMonthPattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x06004D57 RID: 19799 RVA: 0x001A5458 File Offset: 0x001A3658
		// (set) Token: 0x06004D58 RID: 19800 RVA: 0x001A5481 File Offset: 0x001A3681
		public unsafe string longTimePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_longTimePattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_longTimePattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x06004D59 RID: 19801 RVA: 0x001A54A8 File Offset: 0x001A36A8
		// (set) Token: 0x06004D5A RID: 19802 RVA: 0x001A54D1 File Offset: 0x001A36D1
		public unsafe string shortTimePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_shortTimePattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_shortTimePattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x06004D5B RID: 19803 RVA: 0x001A54F8 File Offset: 0x001A36F8
		// (set) Token: 0x06004D5C RID: 19804 RVA: 0x001A552C File Offset: 0x001A372C
		public unsafe Il2CppStringArray allYearMonthPatterns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_allYearMonthPatterns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_allYearMonthPatterns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x06004D5D RID: 19805 RVA: 0x001A5554 File Offset: 0x001A3754
		// (set) Token: 0x06004D5E RID: 19806 RVA: 0x001A5588 File Offset: 0x001A3788
		public unsafe Il2CppStringArray allShortDatePatterns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_allShortDatePatterns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_allShortDatePatterns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x06004D5F RID: 19807 RVA: 0x001A55B0 File Offset: 0x001A37B0
		// (set) Token: 0x06004D60 RID: 19808 RVA: 0x001A55E4 File Offset: 0x001A37E4
		public unsafe Il2CppStringArray allLongDatePatterns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_allLongDatePatterns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_allLongDatePatterns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x06004D61 RID: 19809 RVA: 0x001A560C File Offset: 0x001A380C
		// (set) Token: 0x06004D62 RID: 19810 RVA: 0x001A5640 File Offset: 0x001A3840
		public unsafe Il2CppStringArray allShortTimePatterns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_allShortTimePatterns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_allShortTimePatterns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x06004D63 RID: 19811 RVA: 0x001A5668 File Offset: 0x001A3868
		// (set) Token: 0x06004D64 RID: 19812 RVA: 0x001A569C File Offset: 0x001A389C
		public unsafe Il2CppStringArray allLongTimePatterns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_allLongTimePatterns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_allLongTimePatterns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x06004D65 RID: 19813 RVA: 0x001A56C4 File Offset: 0x001A38C4
		// (set) Token: 0x06004D66 RID: 19814 RVA: 0x001A56F8 File Offset: 0x001A38F8
		public unsafe Il2CppStringArray m_eraNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_m_eraNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_m_eraNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x06004D67 RID: 19815 RVA: 0x001A5720 File Offset: 0x001A3920
		// (set) Token: 0x06004D68 RID: 19816 RVA: 0x001A5754 File Offset: 0x001A3954
		public unsafe Il2CppStringArray m_abbrevEraNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_m_abbrevEraNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_m_abbrevEraNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06004D69 RID: 19817 RVA: 0x001A577C File Offset: 0x001A397C
		// (set) Token: 0x06004D6A RID: 19818 RVA: 0x001A57B0 File Offset: 0x001A39B0
		public unsafe Il2CppStringArray m_abbrevEnglishEraNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_m_abbrevEnglishEraNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_m_abbrevEnglishEraNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x06004D6B RID: 19819 RVA: 0x001A57D8 File Offset: 0x001A39D8
		// (set) Token: 0x06004D6C RID: 19820 RVA: 0x001A580C File Offset: 0x001A3A0C
		public unsafe Il2CppStructArray<CalendarId> optionalCalendars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_optionalCalendars);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<CalendarId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_optionalCalendars), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x06004D6D RID: 19821 RVA: 0x001A5834 File Offset: 0x001A3A34
		// (set) Token: 0x06004D6E RID: 19822 RVA: 0x001A5852 File Offset: 0x001A3A52
		public unsafe static int DEFAULT_ALL_DATETIMES_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_DEFAULT_ALL_DATETIMES_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_DEFAULT_ALL_DATETIMES_SIZE, (void*)(&value));
			}
		}

		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x06004D6F RID: 19823 RVA: 0x001A5864 File Offset: 0x001A3A64
		// (set) Token: 0x06004D70 RID: 19824 RVA: 0x001A588C File Offset: 0x001A3A8C
		public unsafe bool _isReadOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__isReadOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__isReadOnly)) = value;
			}
		}

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x06004D71 RID: 19825 RVA: 0x001A58B0 File Offset: 0x001A3AB0
		// (set) Token: 0x06004D72 RID: 19826 RVA: 0x001A58D8 File Offset: 0x001A3AD8
		public unsafe DateTimeFormatFlags formatFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_formatFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr_formatFlags)) = value;
			}
		}

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x06004D73 RID: 19827 RVA: 0x001A58FC File Offset: 0x001A3AFC
		// (set) Token: 0x06004D74 RID: 19828 RVA: 0x001A5927 File Offset: 0x001A3B27
		public unsafe static Il2CppStructArray<char> s_monthSpaces
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_s_monthSpaces, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_s_monthSpaces, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x06004D75 RID: 19829 RVA: 0x001A593C File Offset: 0x001A3B3C
		// (set) Token: 0x06004D76 RID: 19830 RVA: 0x001A595C File Offset: 0x001A3B5C
		public unsafe static string RoundtripFormat
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_RoundtripFormat, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_RoundtripFormat, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x06004D77 RID: 19831 RVA: 0x001A5974 File Offset: 0x001A3B74
		// (set) Token: 0x06004D78 RID: 19832 RVA: 0x001A5994 File Offset: 0x001A3B94
		public unsafe static string RoundtripDateTimeUnfixed
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_RoundtripDateTimeUnfixed, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_RoundtripDateTimeUnfixed, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x06004D79 RID: 19833 RVA: 0x001A59AC File Offset: 0x001A3BAC
		// (set) Token: 0x06004D7A RID: 19834 RVA: 0x001A59D5 File Offset: 0x001A3BD5
		public unsafe string _fullTimeSpanPositivePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__fullTimeSpanPositivePattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__fullTimeSpanPositivePattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06004D7B RID: 19835 RVA: 0x001A59FC File Offset: 0x001A3BFC
		// (set) Token: 0x06004D7C RID: 19836 RVA: 0x001A5A25 File Offset: 0x001A3C25
		public unsafe string _fullTimeSpanNegativePattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__fullTimeSpanNegativePattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__fullTimeSpanNegativePattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x06004D7D RID: 19837 RVA: 0x001A5A4C File Offset: 0x001A3C4C
		// (set) Token: 0x06004D7E RID: 19838 RVA: 0x001A5A6A File Offset: 0x001A3C6A
		public unsafe static DateTimeStyles InvalidDateTimeStyles
		{
			get
			{
				DateTimeStyles dateTimeStyles;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_InvalidDateTimeStyles, (void*)(&dateTimeStyles));
				return dateTimeStyles;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_InvalidDateTimeStyles, (void*)(&value));
			}
		}

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x06004D7F RID: 19839 RVA: 0x001A5A7C File Offset: 0x001A3C7C
		// (set) Token: 0x06004D80 RID: 19840 RVA: 0x001A5AB0 File Offset: 0x001A3CB0
		public unsafe Il2CppReferenceArray<DateTimeFormatInfo.TokenHashValue> _dtfiTokenHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__dtfiTokenHash);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DateTimeFormatInfo.TokenHashValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.NativeFieldInfoPtr__dtfiTokenHash), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x06004D81 RID: 19841 RVA: 0x001A5AD8 File Offset: 0x001A3CD8
		// (set) Token: 0x06004D82 RID: 19842 RVA: 0x001A5AF6 File Offset: 0x001A3CF6
		public unsafe static int TOKEN_HASH_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_TOKEN_HASH_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_TOKEN_HASH_SIZE, (void*)(&value));
			}
		}

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06004D83 RID: 19843 RVA: 0x001A5B08 File Offset: 0x001A3D08
		// (set) Token: 0x06004D84 RID: 19844 RVA: 0x001A5B26 File Offset: 0x001A3D26
		public unsafe static int SECOND_PRIME
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_SECOND_PRIME, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_SECOND_PRIME, (void*)(&value));
			}
		}

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06004D85 RID: 19845 RVA: 0x001A5B38 File Offset: 0x001A3D38
		// (set) Token: 0x06004D86 RID: 19846 RVA: 0x001A5B58 File Offset: 0x001A3D58
		public unsafe static string dateSeparatorOrTimeZoneOffset
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_dateSeparatorOrTimeZoneOffset, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_dateSeparatorOrTimeZoneOffset, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06004D87 RID: 19847 RVA: 0x001A5B70 File Offset: 0x001A3D70
		// (set) Token: 0x06004D88 RID: 19848 RVA: 0x001A5B90 File Offset: 0x001A3D90
		public unsafe static string invariantDateSeparator
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_invariantDateSeparator, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_invariantDateSeparator, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06004D89 RID: 19849 RVA: 0x001A5BA8 File Offset: 0x001A3DA8
		// (set) Token: 0x06004D8A RID: 19850 RVA: 0x001A5BC8 File Offset: 0x001A3DC8
		public unsafe static string invariantTimeSeparator
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_invariantTimeSeparator, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_invariantTimeSeparator, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06004D8B RID: 19851 RVA: 0x001A5BE0 File Offset: 0x001A3DE0
		// (set) Token: 0x06004D8C RID: 19852 RVA: 0x001A5C00 File Offset: 0x001A3E00
		public unsafe static string IgnorablePeriod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_IgnorablePeriod, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_IgnorablePeriod, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06004D8D RID: 19853 RVA: 0x001A5C18 File Offset: 0x001A3E18
		// (set) Token: 0x06004D8E RID: 19854 RVA: 0x001A5C38 File Offset: 0x001A3E38
		public unsafe static string IgnorableComma
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_IgnorableComma, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_IgnorableComma, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x06004D8F RID: 19855 RVA: 0x001A5C50 File Offset: 0x001A3E50
		// (set) Token: 0x06004D90 RID: 19856 RVA: 0x001A5C70 File Offset: 0x001A3E70
		public unsafe static string CJKYearSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKYearSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKYearSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x06004D91 RID: 19857 RVA: 0x001A5C88 File Offset: 0x001A3E88
		// (set) Token: 0x06004D92 RID: 19858 RVA: 0x001A5CA8 File Offset: 0x001A3EA8
		public unsafe static string CJKMonthSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKMonthSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKMonthSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x06004D93 RID: 19859 RVA: 0x001A5CC0 File Offset: 0x001A3EC0
		// (set) Token: 0x06004D94 RID: 19860 RVA: 0x001A5CE0 File Offset: 0x001A3EE0
		public unsafe static string CJKDaySuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKDaySuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKDaySuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x06004D95 RID: 19861 RVA: 0x001A5CF8 File Offset: 0x001A3EF8
		// (set) Token: 0x06004D96 RID: 19862 RVA: 0x001A5D18 File Offset: 0x001A3F18
		public unsafe static string KoreanYearSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanYearSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanYearSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06004D97 RID: 19863 RVA: 0x001A5D30 File Offset: 0x001A3F30
		// (set) Token: 0x06004D98 RID: 19864 RVA: 0x001A5D50 File Offset: 0x001A3F50
		public unsafe static string KoreanMonthSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanMonthSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanMonthSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06004D99 RID: 19865 RVA: 0x001A5D68 File Offset: 0x001A3F68
		// (set) Token: 0x06004D9A RID: 19866 RVA: 0x001A5D88 File Offset: 0x001A3F88
		public unsafe static string KoreanDaySuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanDaySuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanDaySuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06004D9B RID: 19867 RVA: 0x001A5DA0 File Offset: 0x001A3FA0
		// (set) Token: 0x06004D9C RID: 19868 RVA: 0x001A5DC0 File Offset: 0x001A3FC0
		public unsafe static string KoreanHourSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanHourSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanHourSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06004D9D RID: 19869 RVA: 0x001A5DD8 File Offset: 0x001A3FD8
		// (set) Token: 0x06004D9E RID: 19870 RVA: 0x001A5DF8 File Offset: 0x001A3FF8
		public unsafe static string KoreanMinuteSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanMinuteSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanMinuteSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06004D9F RID: 19871 RVA: 0x001A5E10 File Offset: 0x001A4010
		// (set) Token: 0x06004DA0 RID: 19872 RVA: 0x001A5E30 File Offset: 0x001A4030
		public unsafe static string KoreanSecondSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanSecondSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanSecondSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06004DA1 RID: 19873 RVA: 0x001A5E48 File Offset: 0x001A4048
		// (set) Token: 0x06004DA2 RID: 19874 RVA: 0x001A5E68 File Offset: 0x001A4068
		public unsafe static string CJKHourSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKHourSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKHourSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06004DA3 RID: 19875 RVA: 0x001A5E80 File Offset: 0x001A4080
		// (set) Token: 0x06004DA4 RID: 19876 RVA: 0x001A5EA0 File Offset: 0x001A40A0
		public unsafe static string ChineseHourSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_ChineseHourSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_ChineseHourSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x06004DA5 RID: 19877 RVA: 0x001A5EB8 File Offset: 0x001A40B8
		// (set) Token: 0x06004DA6 RID: 19878 RVA: 0x001A5ED8 File Offset: 0x001A40D8
		public unsafe static string CJKMinuteSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKMinuteSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKMinuteSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06004DA7 RID: 19879 RVA: 0x001A5EF0 File Offset: 0x001A40F0
		// (set) Token: 0x06004DA8 RID: 19880 RVA: 0x001A5F10 File Offset: 0x001A4110
		public unsafe static string CJKSecondSuff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKSecondSuff, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_CJKSecondSuff, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012B2 RID: 4786
		// (get) Token: 0x06004DA9 RID: 19881 RVA: 0x001A5F28 File Offset: 0x001A4128
		// (set) Token: 0x06004DAA RID: 19882 RVA: 0x001A5F48 File Offset: 0x001A4148
		public unsafe static string JapaneseEraStart
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_JapaneseEraStart, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_JapaneseEraStart, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x06004DAB RID: 19883 RVA: 0x001A5F60 File Offset: 0x001A4160
		// (set) Token: 0x06004DAC RID: 19884 RVA: 0x001A5F80 File Offset: 0x001A4180
		public unsafe static string LocalTimeMark
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_LocalTimeMark, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_LocalTimeMark, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x06004DAD RID: 19885 RVA: 0x001A5F98 File Offset: 0x001A4198
		// (set) Token: 0x06004DAE RID: 19886 RVA: 0x001A5FB8 File Offset: 0x001A41B8
		public unsafe static string GMTName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_GMTName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_GMTName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x06004DAF RID: 19887 RVA: 0x001A5FD0 File Offset: 0x001A41D0
		// (set) Token: 0x06004DB0 RID: 19888 RVA: 0x001A5FF0 File Offset: 0x001A41F0
		public unsafe static string ZuluName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_ZuluName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_ZuluName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x06004DB1 RID: 19889 RVA: 0x001A6008 File Offset: 0x001A4208
		// (set) Token: 0x06004DB2 RID: 19890 RVA: 0x001A6028 File Offset: 0x001A4228
		public unsafe static string KoreanLangName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanLangName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_KoreanLangName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012B7 RID: 4791
		// (get) Token: 0x06004DB3 RID: 19891 RVA: 0x001A6040 File Offset: 0x001A4240
		// (set) Token: 0x06004DB4 RID: 19892 RVA: 0x001A6060 File Offset: 0x001A4260
		public unsafe static string JapaneseLangName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_JapaneseLangName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_JapaneseLangName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x06004DB5 RID: 19893 RVA: 0x001A6078 File Offset: 0x001A4278
		// (set) Token: 0x06004DB6 RID: 19894 RVA: 0x001A6098 File Offset: 0x001A4298
		public unsafe static string EnglishLangName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_EnglishLangName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_EnglishLangName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x06004DB7 RID: 19895 RVA: 0x001A60B0 File Offset: 0x001A42B0
		// (set) Token: 0x06004DB8 RID: 19896 RVA: 0x001A60DB File Offset: 0x001A42DB
		public unsafe static DateTimeFormatInfo s_jajpDTFI
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_s_jajpDTFI, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_s_jajpDTFI, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170012BA RID: 4794
		// (get) Token: 0x06004DB9 RID: 19897 RVA: 0x001A60F0 File Offset: 0x001A42F0
		// (set) Token: 0x06004DBA RID: 19898 RVA: 0x001A611B File Offset: 0x001A431B
		public unsafe static DateTimeFormatInfo s_zhtwDTFI
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfo.NativeFieldInfoPtr_s_zhtwDTFI, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfo.NativeFieldInfoPtr_s_zhtwDTFI, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040040FB RID: 16635
		private static readonly IntPtr NativeFieldInfoPtr_s_invariantInfo;

		// Token: 0x040040FC RID: 16636
		private static readonly IntPtr NativeFieldInfoPtr__cultureData;

		// Token: 0x040040FD RID: 16637
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x040040FE RID: 16638
		private static readonly IntPtr NativeFieldInfoPtr__langName;

		// Token: 0x040040FF RID: 16639
		private static readonly IntPtr NativeFieldInfoPtr__compareInfo;

		// Token: 0x04004100 RID: 16640
		private static readonly IntPtr NativeFieldInfoPtr__cultureInfo;

		// Token: 0x04004101 RID: 16641
		private static readonly IntPtr NativeFieldInfoPtr_amDesignator;

		// Token: 0x04004102 RID: 16642
		private static readonly IntPtr NativeFieldInfoPtr_pmDesignator;

		// Token: 0x04004103 RID: 16643
		private static readonly IntPtr NativeFieldInfoPtr_dateSeparator;

		// Token: 0x04004104 RID: 16644
		private static readonly IntPtr NativeFieldInfoPtr_generalShortTimePattern;

		// Token: 0x04004105 RID: 16645
		private static readonly IntPtr NativeFieldInfoPtr_generalLongTimePattern;

		// Token: 0x04004106 RID: 16646
		private static readonly IntPtr NativeFieldInfoPtr_timeSeparator;

		// Token: 0x04004107 RID: 16647
		private static readonly IntPtr NativeFieldInfoPtr_monthDayPattern;

		// Token: 0x04004108 RID: 16648
		private static readonly IntPtr NativeFieldInfoPtr_dateTimeOffsetPattern;

		// Token: 0x04004109 RID: 16649
		private static readonly IntPtr NativeFieldInfoPtr_rfc1123Pattern;

		// Token: 0x0400410A RID: 16650
		private static readonly IntPtr NativeFieldInfoPtr_sortableDateTimePattern;

		// Token: 0x0400410B RID: 16651
		private static readonly IntPtr NativeFieldInfoPtr_universalSortableDateTimePattern;

		// Token: 0x0400410C RID: 16652
		private static readonly IntPtr NativeFieldInfoPtr_calendar;

		// Token: 0x0400410D RID: 16653
		private static readonly IntPtr NativeFieldInfoPtr_firstDayOfWeek;

		// Token: 0x0400410E RID: 16654
		private static readonly IntPtr NativeFieldInfoPtr_calendarWeekRule;

		// Token: 0x0400410F RID: 16655
		private static readonly IntPtr NativeFieldInfoPtr_fullDateTimePattern;

		// Token: 0x04004110 RID: 16656
		private static readonly IntPtr NativeFieldInfoPtr_abbreviatedDayNames;

		// Token: 0x04004111 RID: 16657
		private static readonly IntPtr NativeFieldInfoPtr_m_superShortDayNames;

		// Token: 0x04004112 RID: 16658
		private static readonly IntPtr NativeFieldInfoPtr_dayNames;

		// Token: 0x04004113 RID: 16659
		private static readonly IntPtr NativeFieldInfoPtr_abbreviatedMonthNames;

		// Token: 0x04004114 RID: 16660
		private static readonly IntPtr NativeFieldInfoPtr_monthNames;

		// Token: 0x04004115 RID: 16661
		private static readonly IntPtr NativeFieldInfoPtr_genitiveMonthNames;

		// Token: 0x04004116 RID: 16662
		private static readonly IntPtr NativeFieldInfoPtr_m_genitiveAbbreviatedMonthNames;

		// Token: 0x04004117 RID: 16663
		private static readonly IntPtr NativeFieldInfoPtr_leapYearMonthNames;

		// Token: 0x04004118 RID: 16664
		private static readonly IntPtr NativeFieldInfoPtr_longDatePattern;

		// Token: 0x04004119 RID: 16665
		private static readonly IntPtr NativeFieldInfoPtr_shortDatePattern;

		// Token: 0x0400411A RID: 16666
		private static readonly IntPtr NativeFieldInfoPtr_yearMonthPattern;

		// Token: 0x0400411B RID: 16667
		private static readonly IntPtr NativeFieldInfoPtr_longTimePattern;

		// Token: 0x0400411C RID: 16668
		private static readonly IntPtr NativeFieldInfoPtr_shortTimePattern;

		// Token: 0x0400411D RID: 16669
		private static readonly IntPtr NativeFieldInfoPtr_allYearMonthPatterns;

		// Token: 0x0400411E RID: 16670
		private static readonly IntPtr NativeFieldInfoPtr_allShortDatePatterns;

		// Token: 0x0400411F RID: 16671
		private static readonly IntPtr NativeFieldInfoPtr_allLongDatePatterns;

		// Token: 0x04004120 RID: 16672
		private static readonly IntPtr NativeFieldInfoPtr_allShortTimePatterns;

		// Token: 0x04004121 RID: 16673
		private static readonly IntPtr NativeFieldInfoPtr_allLongTimePatterns;

		// Token: 0x04004122 RID: 16674
		private static readonly IntPtr NativeFieldInfoPtr_m_eraNames;

		// Token: 0x04004123 RID: 16675
		private static readonly IntPtr NativeFieldInfoPtr_m_abbrevEraNames;

		// Token: 0x04004124 RID: 16676
		private static readonly IntPtr NativeFieldInfoPtr_m_abbrevEnglishEraNames;

		// Token: 0x04004125 RID: 16677
		private static readonly IntPtr NativeFieldInfoPtr_optionalCalendars;

		// Token: 0x04004126 RID: 16678
		private static readonly IntPtr NativeFieldInfoPtr_DEFAULT_ALL_DATETIMES_SIZE;

		// Token: 0x04004127 RID: 16679
		private static readonly IntPtr NativeFieldInfoPtr__isReadOnly;

		// Token: 0x04004128 RID: 16680
		private static readonly IntPtr NativeFieldInfoPtr_formatFlags;

		// Token: 0x04004129 RID: 16681
		private static readonly IntPtr NativeFieldInfoPtr_s_monthSpaces;

		// Token: 0x0400412A RID: 16682
		private static readonly IntPtr NativeFieldInfoPtr_RoundtripFormat;

		// Token: 0x0400412B RID: 16683
		private static readonly IntPtr NativeFieldInfoPtr_RoundtripDateTimeUnfixed;

		// Token: 0x0400412C RID: 16684
		private static readonly IntPtr NativeFieldInfoPtr__fullTimeSpanPositivePattern;

		// Token: 0x0400412D RID: 16685
		private static readonly IntPtr NativeFieldInfoPtr__fullTimeSpanNegativePattern;

		// Token: 0x0400412E RID: 16686
		private static readonly IntPtr NativeFieldInfoPtr_InvalidDateTimeStyles;

		// Token: 0x0400412F RID: 16687
		private static readonly IntPtr NativeFieldInfoPtr__dtfiTokenHash;

		// Token: 0x04004130 RID: 16688
		private static readonly IntPtr NativeFieldInfoPtr_TOKEN_HASH_SIZE;

		// Token: 0x04004131 RID: 16689
		private static readonly IntPtr NativeFieldInfoPtr_SECOND_PRIME;

		// Token: 0x04004132 RID: 16690
		private static readonly IntPtr NativeFieldInfoPtr_dateSeparatorOrTimeZoneOffset;

		// Token: 0x04004133 RID: 16691
		private static readonly IntPtr NativeFieldInfoPtr_invariantDateSeparator;

		// Token: 0x04004134 RID: 16692
		private static readonly IntPtr NativeFieldInfoPtr_invariantTimeSeparator;

		// Token: 0x04004135 RID: 16693
		private static readonly IntPtr NativeFieldInfoPtr_IgnorablePeriod;

		// Token: 0x04004136 RID: 16694
		private static readonly IntPtr NativeFieldInfoPtr_IgnorableComma;

		// Token: 0x04004137 RID: 16695
		private static readonly IntPtr NativeFieldInfoPtr_CJKYearSuff;

		// Token: 0x04004138 RID: 16696
		private static readonly IntPtr NativeFieldInfoPtr_CJKMonthSuff;

		// Token: 0x04004139 RID: 16697
		private static readonly IntPtr NativeFieldInfoPtr_CJKDaySuff;

		// Token: 0x0400413A RID: 16698
		private static readonly IntPtr NativeFieldInfoPtr_KoreanYearSuff;

		// Token: 0x0400413B RID: 16699
		private static readonly IntPtr NativeFieldInfoPtr_KoreanMonthSuff;

		// Token: 0x0400413C RID: 16700
		private static readonly IntPtr NativeFieldInfoPtr_KoreanDaySuff;

		// Token: 0x0400413D RID: 16701
		private static readonly IntPtr NativeFieldInfoPtr_KoreanHourSuff;

		// Token: 0x0400413E RID: 16702
		private static readonly IntPtr NativeFieldInfoPtr_KoreanMinuteSuff;

		// Token: 0x0400413F RID: 16703
		private static readonly IntPtr NativeFieldInfoPtr_KoreanSecondSuff;

		// Token: 0x04004140 RID: 16704
		private static readonly IntPtr NativeFieldInfoPtr_CJKHourSuff;

		// Token: 0x04004141 RID: 16705
		private static readonly IntPtr NativeFieldInfoPtr_ChineseHourSuff;

		// Token: 0x04004142 RID: 16706
		private static readonly IntPtr NativeFieldInfoPtr_CJKMinuteSuff;

		// Token: 0x04004143 RID: 16707
		private static readonly IntPtr NativeFieldInfoPtr_CJKSecondSuff;

		// Token: 0x04004144 RID: 16708
		private static readonly IntPtr NativeFieldInfoPtr_JapaneseEraStart;

		// Token: 0x04004145 RID: 16709
		private static readonly IntPtr NativeFieldInfoPtr_LocalTimeMark;

		// Token: 0x04004146 RID: 16710
		private static readonly IntPtr NativeFieldInfoPtr_GMTName;

		// Token: 0x04004147 RID: 16711
		private static readonly IntPtr NativeFieldInfoPtr_ZuluName;

		// Token: 0x04004148 RID: 16712
		private static readonly IntPtr NativeFieldInfoPtr_KoreanLangName;

		// Token: 0x04004149 RID: 16713
		private static readonly IntPtr NativeFieldInfoPtr_JapaneseLangName;

		// Token: 0x0400414A RID: 16714
		private static readonly IntPtr NativeFieldInfoPtr_EnglishLangName;

		// Token: 0x0400414B RID: 16715
		private static readonly IntPtr NativeFieldInfoPtr_s_jajpDTFI;

		// Token: 0x0400414C RID: 16716
		private static readonly IntPtr NativeFieldInfoPtr_s_zhtwDTFI;

		// Token: 0x0400414D RID: 16717
		private static readonly IntPtr NativeMethodInfoPtr_get_CultureName_Private_get_String_0;

		// Token: 0x0400414E RID: 16718
		private static readonly IntPtr NativeMethodInfoPtr_get_Culture_Private_get_CultureInfo_0;

		// Token: 0x0400414F RID: 16719
		private static readonly IntPtr NativeMethodInfoPtr_get_LanguageName_Private_get_String_0;

		// Token: 0x04004150 RID: 16720
		private static readonly IntPtr NativeMethodInfoPtr_internalGetAbbreviatedDayOfWeekNames_Private_Il2CppStringArray_0;

		// Token: 0x04004151 RID: 16721
		private static readonly IntPtr NativeMethodInfoPtr_internalGetAbbreviatedDayOfWeekNamesCore_Private_Il2CppStringArray_0;

		// Token: 0x04004152 RID: 16722
		private static readonly IntPtr NativeMethodInfoPtr_internalGetDayOfWeekNames_Private_Il2CppStringArray_0;

		// Token: 0x04004153 RID: 16723
		private static readonly IntPtr NativeMethodInfoPtr_internalGetDayOfWeekNamesCore_Private_Il2CppStringArray_0;

		// Token: 0x04004154 RID: 16724
		private static readonly IntPtr NativeMethodInfoPtr_internalGetAbbreviatedMonthNames_Private_Il2CppStringArray_0;

		// Token: 0x04004155 RID: 16725
		private static readonly IntPtr NativeMethodInfoPtr_internalGetAbbreviatedMonthNamesCore_Private_Il2CppStringArray_0;

		// Token: 0x04004156 RID: 16726
		private static readonly IntPtr NativeMethodInfoPtr_internalGetMonthNames_Private_Il2CppStringArray_0;

		// Token: 0x04004157 RID: 16727
		private static readonly IntPtr NativeMethodInfoPtr_internalGetMonthNamesCore_Private_Il2CppStringArray_0;

		// Token: 0x04004158 RID: 16728
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004159 RID: 16729
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CultureData_Calendar_0;

		// Token: 0x0400415A RID: 16730
		private static readonly IntPtr NativeMethodInfoPtr_InitializeOverridableProperties_Private_Void_CultureData_Int32_0;

		// Token: 0x0400415B RID: 16731
		private static readonly IntPtr NativeMethodInfoPtr_get_InvariantInfo_Public_Static_get_DateTimeFormatInfo_0;

		// Token: 0x0400415C RID: 16732
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentInfo_Public_Static_get_DateTimeFormatInfo_0;

		// Token: 0x0400415D RID: 16733
		private static readonly IntPtr NativeMethodInfoPtr_GetInstance_Public_Static_DateTimeFormatInfo_IFormatProvider_0;

		// Token: 0x0400415E RID: 16734
		private static readonly IntPtr NativeMethodInfoPtr_GetFormat_Public_Virtual_Final_New_Object_Type_0;

		// Token: 0x0400415F RID: 16735
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

		// Token: 0x04004160 RID: 16736
		private static readonly IntPtr NativeMethodInfoPtr_get_AMDesignator_Public_get_String_0;

		// Token: 0x04004161 RID: 16737
		private static readonly IntPtr NativeMethodInfoPtr_get_Calendar_Public_get_Calendar_0;

		// Token: 0x04004162 RID: 16738
		private static readonly IntPtr NativeMethodInfoPtr_set_Calendar_Public_set_Void_Calendar_0;

		// Token: 0x04004163 RID: 16739
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalCalendars_Private_get_Il2CppStructArray_1_CalendarId_0;

		// Token: 0x04004164 RID: 16740
		private static readonly IntPtr NativeMethodInfoPtr_get_EraNames_Internal_get_Il2CppStringArray_0;

		// Token: 0x04004165 RID: 16741
		private static readonly IntPtr NativeMethodInfoPtr_GetEraName_Public_String_Int32_0;

		// Token: 0x04004166 RID: 16742
		private static readonly IntPtr NativeMethodInfoPtr_get_AbbreviatedEraNames_Internal_get_Il2CppStringArray_0;

		// Token: 0x04004167 RID: 16743
		private static readonly IntPtr NativeMethodInfoPtr_GetAbbreviatedEraName_Public_String_Int32_0;

		// Token: 0x04004168 RID: 16744
		private static readonly IntPtr NativeMethodInfoPtr_get_AbbreviatedEnglishEraNames_Internal_get_Il2CppStringArray_0;

		// Token: 0x04004169 RID: 16745
		private static readonly IntPtr NativeMethodInfoPtr_get_DateSeparator_Public_get_String_0;

		// Token: 0x0400416A RID: 16746
		private static readonly IntPtr NativeMethodInfoPtr_get_FullDateTimePattern_Public_get_String_0;

		// Token: 0x0400416B RID: 16747
		private static readonly IntPtr NativeMethodInfoPtr_get_LongDatePattern_Public_get_String_0;

		// Token: 0x0400416C RID: 16748
		private static readonly IntPtr NativeMethodInfoPtr_get_LongTimePattern_Public_get_String_0;

		// Token: 0x0400416D RID: 16749
		private static readonly IntPtr NativeMethodInfoPtr_get_MonthDayPattern_Public_get_String_0;

		// Token: 0x0400416E RID: 16750
		private static readonly IntPtr NativeMethodInfoPtr_get_PMDesignator_Public_get_String_0;

		// Token: 0x0400416F RID: 16751
		private static readonly IntPtr NativeMethodInfoPtr_get_RFC1123Pattern_Public_get_String_0;

		// Token: 0x04004170 RID: 16752
		private static readonly IntPtr NativeMethodInfoPtr_get_ShortDatePattern_Public_get_String_0;

		// Token: 0x04004171 RID: 16753
		private static readonly IntPtr NativeMethodInfoPtr_get_ShortTimePattern_Public_get_String_0;

		// Token: 0x04004172 RID: 16754
		private static readonly IntPtr NativeMethodInfoPtr_get_SortableDateTimePattern_Public_get_String_0;

		// Token: 0x04004173 RID: 16755
		private static readonly IntPtr NativeMethodInfoPtr_get_GeneralShortTimePattern_Internal_get_String_0;

		// Token: 0x04004174 RID: 16756
		private static readonly IntPtr NativeMethodInfoPtr_get_GeneralLongTimePattern_Internal_get_String_0;

		// Token: 0x04004175 RID: 16757
		private static readonly IntPtr NativeMethodInfoPtr_get_DateTimeOffsetPattern_Internal_get_String_0;

		// Token: 0x04004176 RID: 16758
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeSeparator_Public_get_String_0;

		// Token: 0x04004177 RID: 16759
		private static readonly IntPtr NativeMethodInfoPtr_get_UniversalSortableDateTimePattern_Public_get_String_0;

		// Token: 0x04004178 RID: 16760
		private static readonly IntPtr NativeMethodInfoPtr_get_YearMonthPattern_Public_get_String_0;

		// Token: 0x04004179 RID: 16761
		private static readonly IntPtr NativeMethodInfoPtr_get_AbbreviatedDayNames_Public_get_Il2CppStringArray_0;

		// Token: 0x0400417A RID: 16762
		private static readonly IntPtr NativeMethodInfoPtr_get_DayNames_Public_get_Il2CppStringArray_0;

		// Token: 0x0400417B RID: 16763
		private static readonly IntPtr NativeMethodInfoPtr_get_AbbreviatedMonthNames_Public_get_Il2CppStringArray_0;

		// Token: 0x0400417C RID: 16764
		private static readonly IntPtr NativeMethodInfoPtr_get_MonthNames_Public_get_Il2CppStringArray_0;

		// Token: 0x0400417D RID: 16765
		private static readonly IntPtr NativeMethodInfoPtr_get_HasSpacesInMonthNames_Internal_get_Boolean_0;

		// Token: 0x0400417E RID: 16766
		private static readonly IntPtr NativeMethodInfoPtr_get_HasSpacesInDayNames_Internal_get_Boolean_0;

		// Token: 0x0400417F RID: 16767
		private static readonly IntPtr NativeMethodInfoPtr_internalGetMonthName_Internal_String_Int32_MonthNameStyles_Boolean_0;

		// Token: 0x04004180 RID: 16768
		private static readonly IntPtr NativeMethodInfoPtr_internalGetGenitiveMonthNames_Private_Il2CppStringArray_Boolean_0;

		// Token: 0x04004181 RID: 16769
		private static readonly IntPtr NativeMethodInfoPtr_internalGetLeapYearMonthNames_Internal_Il2CppStringArray_0;

		// Token: 0x04004182 RID: 16770
		private static readonly IntPtr NativeMethodInfoPtr_GetAbbreviatedDayName_Public_String_DayOfWeek_0;

		// Token: 0x04004183 RID: 16771
		private static readonly IntPtr NativeMethodInfoPtr_GetCombinedPatterns_Private_Static_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_String_0;

		// Token: 0x04004184 RID: 16772
		private static readonly IntPtr NativeMethodInfoPtr_GetAllDateTimePatterns_Public_Il2CppStringArray_Char_0;

		// Token: 0x04004185 RID: 16773
		private static readonly IntPtr NativeMethodInfoPtr_GetDayName_Public_String_DayOfWeek_0;

		// Token: 0x04004186 RID: 16774
		private static readonly IntPtr NativeMethodInfoPtr_GetAbbreviatedMonthName_Public_String_Int32_0;

		// Token: 0x04004187 RID: 16775
		private static readonly IntPtr NativeMethodInfoPtr_GetMonthName_Public_String_Int32_0;

		// Token: 0x04004188 RID: 16776
		private static readonly IntPtr NativeMethodInfoPtr_GetMergedPatterns_Private_Static_Il2CppStringArray_Il2CppStringArray_String_0;

		// Token: 0x04004189 RID: 16777
		private static readonly IntPtr NativeMethodInfoPtr_get_AllYearMonthPatterns_Private_get_Il2CppStringArray_0;

		// Token: 0x0400418A RID: 16778
		private static readonly IntPtr NativeMethodInfoPtr_get_AllShortDatePatterns_Private_get_Il2CppStringArray_0;

		// Token: 0x0400418B RID: 16779
		private static readonly IntPtr NativeMethodInfoPtr_get_AllShortTimePatterns_Private_get_Il2CppStringArray_0;

		// Token: 0x0400418C RID: 16780
		private static readonly IntPtr NativeMethodInfoPtr_get_AllLongDatePatterns_Private_get_Il2CppStringArray_0;

		// Token: 0x0400418D RID: 16781
		private static readonly IntPtr NativeMethodInfoPtr_get_AllLongTimePatterns_Private_get_Il2CppStringArray_0;

		// Token: 0x0400418E RID: 16782
		private static readonly IntPtr NativeMethodInfoPtr_get_UnclonedYearMonthPatterns_Private_get_Il2CppStringArray_0;

		// Token: 0x0400418F RID: 16783
		private static readonly IntPtr NativeMethodInfoPtr_get_UnclonedShortDatePatterns_Private_get_Il2CppStringArray_0;

		// Token: 0x04004190 RID: 16784
		private static readonly IntPtr NativeMethodInfoPtr_get_UnclonedLongDatePatterns_Private_get_Il2CppStringArray_0;

		// Token: 0x04004191 RID: 16785
		private static readonly IntPtr NativeMethodInfoPtr_get_UnclonedShortTimePatterns_Private_get_Il2CppStringArray_0;

		// Token: 0x04004192 RID: 16786
		private static readonly IntPtr NativeMethodInfoPtr_get_UnclonedLongTimePatterns_Private_get_Il2CppStringArray_0;

		// Token: 0x04004193 RID: 16787
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_get_Boolean_0;

		// Token: 0x04004194 RID: 16788
		private static readonly IntPtr NativeMethodInfoPtr_get_MonthGenitiveNames_Public_get_Il2CppStringArray_0;

		// Token: 0x04004195 RID: 16789
		private static readonly IntPtr NativeMethodInfoPtr_get_FullTimeSpanPositivePattern_Internal_get_String_0;

		// Token: 0x04004196 RID: 16790
		private static readonly IntPtr NativeMethodInfoPtr_get_FullTimeSpanNegativePattern_Internal_get_String_0;

		// Token: 0x04004197 RID: 16791
		private static readonly IntPtr NativeMethodInfoPtr_get_CompareInfo_Internal_get_CompareInfo_0;

		// Token: 0x04004198 RID: 16792
		private static readonly IntPtr NativeMethodInfoPtr_ValidateStyles_Internal_Static_Void_DateTimeStyles_String_0;

		// Token: 0x04004199 RID: 16793
		private static readonly IntPtr NativeMethodInfoPtr_get_FormatFlags_Internal_get_DateTimeFormatFlags_0;

		// Token: 0x0400419A RID: 16794
		private static readonly IntPtr NativeMethodInfoPtr_InitializeFormatFlags_Private_DateTimeFormatFlags_0;

		// Token: 0x0400419B RID: 16795
		private static readonly IntPtr NativeMethodInfoPtr_get_HasForceTwoDigitYears_Internal_get_Boolean_0;

		// Token: 0x0400419C RID: 16796
		private static readonly IntPtr NativeMethodInfoPtr_get_HasYearMonthAdjustment_Internal_get_Boolean_0;

		// Token: 0x0400419D RID: 16797
		private static readonly IntPtr NativeMethodInfoPtr_YearMonthAdjustment_Internal_Boolean_byref_Int32_byref_Int32_Boolean_0;

		// Token: 0x0400419E RID: 16798
		private static readonly IntPtr NativeMethodInfoPtr_GetJapaneseCalendarDTFI_Internal_Static_DateTimeFormatInfo_0;

		// Token: 0x0400419F RID: 16799
		private static readonly IntPtr NativeMethodInfoPtr_GetTaiwanCalendarDTFI_Internal_Static_DateTimeFormatInfo_0;

		// Token: 0x040041A0 RID: 16800
		private static readonly IntPtr NativeMethodInfoPtr_ClearTokenHashTable_Private_Void_0;

		// Token: 0x040041A1 RID: 16801
		private static readonly IntPtr NativeMethodInfoPtr_CreateTokenHashTable_Internal_Il2CppReferenceArray_1_TokenHashValue_0;

		// Token: 0x040041A2 RID: 16802
		private static readonly IntPtr NativeMethodInfoPtr_PopulateSpecialTokenHashTable_Private_Void_Il2CppReferenceArray_1_TokenHashValue_byref_Boolean_0;

		// Token: 0x040041A3 RID: 16803
		private static readonly IntPtr NativeMethodInfoPtr_IsJapaneseCalendar_Private_Static_Boolean_Calendar_0;

		// Token: 0x040041A4 RID: 16804
		private static readonly IntPtr NativeMethodInfoPtr_AddMonthNames_Private_Void_Il2CppReferenceArray_1_TokenHashValue_String_0;

		// Token: 0x040041A5 RID: 16805
		private static readonly IntPtr NativeMethodInfoPtr_TryParseHebrewNumber_Private_Static_Boolean_byref___DTString_byref_Boolean_byref_Int32_0;

		// Token: 0x040041A6 RID: 16806
		private static readonly IntPtr NativeMethodInfoPtr_IsHebrewChar_Private_Static_Boolean_Char_0;

		// Token: 0x040041A7 RID: 16807
		private static readonly IntPtr NativeMethodInfoPtr_IsAllowedJapaneseTokenFollowedByNonSpaceLetter_Private_Boolean_String_Char_0;

		// Token: 0x040041A8 RID: 16808
		private static readonly IntPtr NativeMethodInfoPtr_Tokenize_Internal_Boolean_TokenType_byref_TokenType_byref_Int32_byref___DTString_0;

		// Token: 0x040041A9 RID: 16809
		private static readonly IntPtr NativeMethodInfoPtr_InsertAtCurrentHashNode_Private_Void_Il2CppReferenceArray_1_TokenHashValue_String_Char_TokenType_Int32_Int32_Int32_Int32_0;

		// Token: 0x040041AA RID: 16810
		private static readonly IntPtr NativeMethodInfoPtr_InsertHash_Private_Void_Il2CppReferenceArray_1_TokenHashValue_String_TokenType_Int32_0;

		// Token: 0x040041AB RID: 16811
		private static readonly IntPtr NativeMethodInfoPtr_CompareStringIgnoreCaseOptimized_Private_Boolean_String_Int32_Int32_String_Int32_Int32_0;

		// Token: 0x02000663 RID: 1635
		public class TokenHashValue : Object
		{
			// Token: 0x06004DBB RID: 19899 RVA: 0x001A6130 File Offset: 0x001A4330
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 501865, RefRangeEnd = 501866, XrefRangeStart = 501865, XrefRangeEnd = 501866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TokenHashValue(string tokenString, TokenType tokenType, int tokenValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DateTimeFormatInfo.TokenHashValue>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(tokenString);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tokenType;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tokenValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfo.TokenHashValue.NativeMethodInfoPtr__ctor_Internal_Void_String_TokenType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004DBC RID: 19900 RVA: 0x001A61B8 File Offset: 0x001A43B8
			// Note: this type is marked as 'beforefieldinit'.
			static TokenHashValue()
			{
				Il2CppClassPointerStore<DateTimeFormatInfo.TokenHashValue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DateTimeFormatInfo>.NativeClassPtr, "TokenHashValue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DateTimeFormatInfo.TokenHashValue>.NativeClassPtr);
				DateTimeFormatInfo.TokenHashValue.NativeFieldInfoPtr_tokenString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo.TokenHashValue>.NativeClassPtr, "tokenString");
				DateTimeFormatInfo.TokenHashValue.NativeFieldInfoPtr_tokenType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo.TokenHashValue>.NativeClassPtr, "tokenType");
				DateTimeFormatInfo.TokenHashValue.NativeFieldInfoPtr_tokenValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfo.TokenHashValue>.NativeClassPtr, "tokenValue");
				DateTimeFormatInfo.TokenHashValue.NativeMethodInfoPtr__ctor_Internal_Void_String_TokenType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfo.TokenHashValue>.NativeClassPtr, 100673748);
			}

			// Token: 0x06004DBD RID: 19901 RVA: 0x0000215C File Offset: 0x0000035C
			public TokenHashValue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170012EE RID: 4846
			// (get) Token: 0x06004DBE RID: 19902 RVA: 0x001A6234 File Offset: 0x001A4434
			// (set) Token: 0x06004DBF RID: 19903 RVA: 0x001A625D File Offset: 0x001A445D
			public unsafe string tokenString
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.TokenHashValue.NativeFieldInfoPtr_tokenString);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.TokenHashValue.NativeFieldInfoPtr_tokenString), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170012EF RID: 4847
			// (get) Token: 0x06004DC0 RID: 19904 RVA: 0x001A6284 File Offset: 0x001A4484
			// (set) Token: 0x06004DC1 RID: 19905 RVA: 0x001A62AC File Offset: 0x001A44AC
			public unsafe TokenType tokenType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.TokenHashValue.NativeFieldInfoPtr_tokenType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.TokenHashValue.NativeFieldInfoPtr_tokenType)) = value;
				}
			}

			// Token: 0x170012F0 RID: 4848
			// (get) Token: 0x06004DC2 RID: 19906 RVA: 0x001A62D0 File Offset: 0x001A44D0
			// (set) Token: 0x06004DC3 RID: 19907 RVA: 0x001A62F8 File Offset: 0x001A44F8
			public unsafe int tokenValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.TokenHashValue.NativeFieldInfoPtr_tokenValue);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfo.TokenHashValue.NativeFieldInfoPtr_tokenValue)) = value;
				}
			}

			// Token: 0x040041AC RID: 16812
			private static readonly IntPtr NativeFieldInfoPtr_tokenString;

			// Token: 0x040041AD RID: 16813
			private static readonly IntPtr NativeFieldInfoPtr_tokenType;

			// Token: 0x040041AE RID: 16814
			private static readonly IntPtr NativeFieldInfoPtr_tokenValue;

			// Token: 0x040041AF RID: 16815
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_TokenType_Int32_0;
		}
	}
}
