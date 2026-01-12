using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200067F RID: 1663
	[Serializable]
	public class Calendar : Object
	{
		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x06004E89 RID: 20105 RVA: 0x001AA01C File Offset: 0x001A821C
		public unsafe virtual DateTime MinSupportedDateTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350936, XrefRangeEnd = 1350940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_get_MinSupportedDateTime_Public_Virtual_New_get_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x06004E8A RID: 20106 RVA: 0x001AA078 File Offset: 0x001A8278
		public unsafe virtual DateTime MaxSupportedDateTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350940, XrefRangeEnd = 1350944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_get_MaxSupportedDateTime_Public_Virtual_New_get_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E8B RID: 20107 RVA: 0x001AA0D4 File Offset: 0x001A82D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350944, XrefRangeEnd = 1350945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Calendar()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Calendar>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Calendar.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x06004E8C RID: 20108 RVA: 0x001AA120 File Offset: 0x001A8320
		public unsafe virtual int ID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_get_ID_Internal_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x06004E8D RID: 20109 RVA: 0x001AA17C File Offset: 0x001A837C
		public unsafe virtual int BaseCalendarID
		{
			[CallerCount(32)]
			[CachedScanResults(RefRangeStart = 503809, RefRangeEnd = 503841, XrefRangeStart = 503809, XrefRangeEnd = 503841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_get_BaseCalendarID_Internal_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E8E RID: 20110 RVA: 0x001AA1D8 File Offset: 0x001A83D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350945, XrefRangeEnd = 1350948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06004E8F RID: 20111 RVA: 0x001AA23C File Offset: 0x001A843C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1350948, RefRangeEnd = 1350955, XrefRangeStart = 1350948, XrefRangeEnd = 1350948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VerifyWritable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Calendar.NativeMethodInfoPtr_VerifyWritable_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004E90 RID: 20112 RVA: 0x001AA280 File Offset: 0x001A8480
		[CallerCount(0)]
		public unsafe void SetReadOnlyState(bool readOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readOnly;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Calendar.NativeMethodInfoPtr_SetReadOnlyState_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x06004E91 RID: 20113 RVA: 0x001AA2D4 File Offset: 0x001A84D4
		public unsafe virtual int CurrentEraValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350955, XrefRangeEnd = 1350995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_get_CurrentEraValue_Internal_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E92 RID: 20114 RVA: 0x001AA330 File Offset: 0x001A8530
		[CallerCount(0)]
		public unsafe virtual int GetDayOfMonth(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_GetDayOfMonth_Public_Abstract_Virtual_New_Int32_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E93 RID: 20115 RVA: 0x001AA3A0 File Offset: 0x001A85A0
		[CallerCount(0)]
		public unsafe virtual DayOfWeek GetDayOfWeek(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_GetDayOfWeek_Public_Abstract_Virtual_New_DayOfWeek_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E94 RID: 20116 RVA: 0x001AA410 File Offset: 0x001A8610
		[CallerCount(0)]
		public unsafe virtual int GetDaysInMonth(int year, int month, int era)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_GetDaysInMonth_Public_Abstract_Virtual_New_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E95 RID: 20117 RVA: 0x001AA4A4 File Offset: 0x001A86A4
		[CallerCount(0)]
		public unsafe virtual int GetDaysInYear(int year, int era)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_GetDaysInYear_Public_Abstract_Virtual_New_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E96 RID: 20118 RVA: 0x001AA524 File Offset: 0x001A8724
		[CallerCount(0)]
		public unsafe virtual int GetEra(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_GetEra_Public_Abstract_Virtual_New_Int32_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x06004E97 RID: 20119 RVA: 0x001AA594 File Offset: 0x001A8794
		public unsafe virtual Il2CppStructArray<int> Eras
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_get_Eras_Public_Abstract_Virtual_New_get_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06004E98 RID: 20120 RVA: 0x001AA5F8 File Offset: 0x001A87F8
		[CallerCount(0)]
		public unsafe virtual int GetMonth(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_GetMonth_Public_Abstract_Virtual_New_Int32_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E99 RID: 20121 RVA: 0x001AA668 File Offset: 0x001A8868
		[CallerCount(0)]
		public unsafe virtual int GetMonthsInYear(int year, int era)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_GetMonthsInYear_Public_Abstract_Virtual_New_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E9A RID: 20122 RVA: 0x001AA6E8 File Offset: 0x001A88E8
		[CallerCount(0)]
		public unsafe virtual int GetYear(DateTime time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_GetYear_Public_Abstract_Virtual_New_Int32_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E9B RID: 20123 RVA: 0x001AA758 File Offset: 0x001A8958
		[CallerCount(0)]
		public unsafe virtual bool IsLeapYear(int year)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_IsLeapYear_Public_Virtual_New_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E9C RID: 20124 RVA: 0x001AA7C8 File Offset: 0x001A89C8
		[CallerCount(0)]
		public unsafe virtual bool IsLeapYear(int year, int era)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_IsLeapYear_Public_Abstract_Virtual_New_Boolean_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E9D RID: 20125 RVA: 0x001AA848 File Offset: 0x001A8A48
		[CallerCount(0)]
		public unsafe virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hour;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecond;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_ToDateTime_Public_Virtual_New_DateTime_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E9E RID: 20126 RVA: 0x001AA928 File Offset: 0x001A8B28
		[CallerCount(0)]
		public unsafe virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_ToDateTime_Public_Abstract_Virtual_New_DateTime_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E9F RID: 20127 RVA: 0x001AAA1C File Offset: 0x001A8C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350995, XrefRangeEnd = 1351000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hour;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minute;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref second;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecond;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref era;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_TryToDateTime_Internal_Virtual_New_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_byref_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004EA0 RID: 20128 RVA: 0x001AAB24 File Offset: 0x001A8D24
		[CallerCount(0)]
		public unsafe virtual bool IsValidYear(int year, int era)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_IsValidYear_Internal_Virtual_New_Boolean_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004EA1 RID: 20129 RVA: 0x001AABA4 File Offset: 0x001A8DA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351000, XrefRangeEnd = 1351001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsValidMonth(int year, int month, int era)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_IsValidMonth_Internal_Virtual_New_Boolean_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004EA2 RID: 20130 RVA: 0x001AAC38 File Offset: 0x001A8E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351001, XrefRangeEnd = 1351002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsValidDay(int year, int month, int day, int era)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref era;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_IsValidDay_Internal_Virtual_New_Boolean_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x06004EA3 RID: 20131 RVA: 0x001AACE0 File Offset: 0x001A8EE0
		// (set) Token: 0x06004EA4 RID: 20132 RVA: 0x001AAD3C File Offset: 0x001A8F3C
		public unsafe virtual int TwoDigitYearMax
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_get_TwoDigitYearMax_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351002, XrefRangeEnd = 1351003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_set_TwoDigitYearMax_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06004EA5 RID: 20133 RVA: 0x001AAD9C File Offset: 0x001A8F9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1351003, RefRangeEnd = 1351004, XrefRangeStart = 1351003, XrefRangeEnd = 1351003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int ToFourDigitYear(int year)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Calendar.NativeMethodInfoPtr_ToFourDigitYear_Public_Virtual_New_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004EA6 RID: 20134 RVA: 0x001AAE0C File Offset: 0x001A900C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1351008, RefRangeEnd = 1351010, XrefRangeStart = 1351004, XrefRangeEnd = 1351008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Calendar.NativeMethodInfoPtr_TimeToTicks_Internal_Static_Int64_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004EA7 RID: 20135 RVA: 0x001AAE98 File Offset: 0x001A9098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351010, XrefRangeEnd = 1351013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetSystemTwoDigitYearSetting(int CalID, int defaultYearValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref CalID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultYearValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Calendar.NativeMethodInfoPtr_GetSystemTwoDigitYearSetting_Internal_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004EA8 RID: 20136 RVA: 0x001AAF00 File Offset: 0x001A9100
		// Note: this type is marked as 'beforefieldinit'.
		static Calendar()
		{
			Il2CppClassPointerStore<Calendar>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "Calendar");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Calendar>.NativeClassPtr);
			Calendar.NativeFieldInfoPtr_TicksPerMillisecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "TicksPerMillisecond");
			Calendar.NativeFieldInfoPtr_TicksPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "TicksPerSecond");
			Calendar.NativeFieldInfoPtr_TicksPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "TicksPerMinute");
			Calendar.NativeFieldInfoPtr_TicksPerHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "TicksPerHour");
			Calendar.NativeFieldInfoPtr_TicksPerDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "TicksPerDay");
			Calendar.NativeFieldInfoPtr_MillisPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "MillisPerSecond");
			Calendar.NativeFieldInfoPtr_MillisPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "MillisPerMinute");
			Calendar.NativeFieldInfoPtr_MillisPerHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "MillisPerHour");
			Calendar.NativeFieldInfoPtr_MillisPerDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "MillisPerDay");
			Calendar.NativeFieldInfoPtr_DaysPerYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "DaysPerYear");
			Calendar.NativeFieldInfoPtr_DaysPer4Years = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "DaysPer4Years");
			Calendar.NativeFieldInfoPtr_DaysPer100Years = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "DaysPer100Years");
			Calendar.NativeFieldInfoPtr_DaysPer400Years = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "DaysPer400Years");
			Calendar.NativeFieldInfoPtr_DaysTo10000 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "DaysTo10000");
			Calendar.NativeFieldInfoPtr_MaxMillis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "MaxMillis");
			Calendar.NativeFieldInfoPtr_CAL_GREGORIAN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_GREGORIAN");
			Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_US = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_GREGORIAN_US");
			Calendar.NativeFieldInfoPtr_CAL_JAPAN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_JAPAN");
			Calendar.NativeFieldInfoPtr_CAL_TAIWAN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_TAIWAN");
			Calendar.NativeFieldInfoPtr_CAL_KOREA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_KOREA");
			Calendar.NativeFieldInfoPtr_CAL_HIJRI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_HIJRI");
			Calendar.NativeFieldInfoPtr_CAL_THAI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_THAI");
			Calendar.NativeFieldInfoPtr_CAL_HEBREW = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_HEBREW");
			Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_ME_FRENCH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_GREGORIAN_ME_FRENCH");
			Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_ARABIC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_GREGORIAN_ARABIC");
			Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_XLIT_ENGLISH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_GREGORIAN_XLIT_ENGLISH");
			Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_XLIT_FRENCH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_GREGORIAN_XLIT_FRENCH");
			Calendar.NativeFieldInfoPtr_CAL_JULIAN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_JULIAN");
			Calendar.NativeFieldInfoPtr_CAL_JAPANESELUNISOLAR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_JAPANESELUNISOLAR");
			Calendar.NativeFieldInfoPtr_CAL_CHINESELUNISOLAR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_CHINESELUNISOLAR");
			Calendar.NativeFieldInfoPtr_CAL_SAKA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_SAKA");
			Calendar.NativeFieldInfoPtr_CAL_LUNAR_ETO_CHN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_LUNAR_ETO_CHN");
			Calendar.NativeFieldInfoPtr_CAL_LUNAR_ETO_KOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_LUNAR_ETO_KOR");
			Calendar.NativeFieldInfoPtr_CAL_LUNAR_ETO_ROKUYOU = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_LUNAR_ETO_ROKUYOU");
			Calendar.NativeFieldInfoPtr_CAL_KOREANLUNISOLAR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_KOREANLUNISOLAR");
			Calendar.NativeFieldInfoPtr_CAL_TAIWANLUNISOLAR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_TAIWANLUNISOLAR");
			Calendar.NativeFieldInfoPtr_CAL_PERSIAN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_PERSIAN");
			Calendar.NativeFieldInfoPtr_CAL_UMALQURA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CAL_UMALQURA");
			Calendar.NativeFieldInfoPtr_m_currentEraValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "m_currentEraValue");
			Calendar.NativeFieldInfoPtr_m_isReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "m_isReadOnly");
			Calendar.NativeFieldInfoPtr_CurrentEra = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "CurrentEra");
			Calendar.NativeFieldInfoPtr_twoDigitYearMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Calendar>.NativeClassPtr, "twoDigitYearMax");
			Calendar.NativeMethodInfoPtr_get_MinSupportedDateTime_Public_Virtual_New_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673827);
			Calendar.NativeMethodInfoPtr_get_MaxSupportedDateTime_Public_Virtual_New_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673828);
			Calendar.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673829);
			Calendar.NativeMethodInfoPtr_get_ID_Internal_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673830);
			Calendar.NativeMethodInfoPtr_get_BaseCalendarID_Internal_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673831);
			Calendar.NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673832);
			Calendar.NativeMethodInfoPtr_VerifyWritable_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673833);
			Calendar.NativeMethodInfoPtr_SetReadOnlyState_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673834);
			Calendar.NativeMethodInfoPtr_get_CurrentEraValue_Internal_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673835);
			Calendar.NativeMethodInfoPtr_GetDayOfMonth_Public_Abstract_Virtual_New_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673836);
			Calendar.NativeMethodInfoPtr_GetDayOfWeek_Public_Abstract_Virtual_New_DayOfWeek_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673837);
			Calendar.NativeMethodInfoPtr_GetDaysInMonth_Public_Abstract_Virtual_New_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673838);
			Calendar.NativeMethodInfoPtr_GetDaysInYear_Public_Abstract_Virtual_New_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673839);
			Calendar.NativeMethodInfoPtr_GetEra_Public_Abstract_Virtual_New_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673840);
			Calendar.NativeMethodInfoPtr_get_Eras_Public_Abstract_Virtual_New_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673841);
			Calendar.NativeMethodInfoPtr_GetMonth_Public_Abstract_Virtual_New_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673842);
			Calendar.NativeMethodInfoPtr_GetMonthsInYear_Public_Abstract_Virtual_New_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673843);
			Calendar.NativeMethodInfoPtr_GetYear_Public_Abstract_Virtual_New_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673844);
			Calendar.NativeMethodInfoPtr_IsLeapYear_Public_Virtual_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673845);
			Calendar.NativeMethodInfoPtr_IsLeapYear_Public_Abstract_Virtual_New_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673846);
			Calendar.NativeMethodInfoPtr_ToDateTime_Public_Virtual_New_DateTime_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673847);
			Calendar.NativeMethodInfoPtr_ToDateTime_Public_Abstract_Virtual_New_DateTime_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673848);
			Calendar.NativeMethodInfoPtr_TryToDateTime_Internal_Virtual_New_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673849);
			Calendar.NativeMethodInfoPtr_IsValidYear_Internal_Virtual_New_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673850);
			Calendar.NativeMethodInfoPtr_IsValidMonth_Internal_Virtual_New_Boolean_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673851);
			Calendar.NativeMethodInfoPtr_IsValidDay_Internal_Virtual_New_Boolean_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673852);
			Calendar.NativeMethodInfoPtr_get_TwoDigitYearMax_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673853);
			Calendar.NativeMethodInfoPtr_set_TwoDigitYearMax_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673854);
			Calendar.NativeMethodInfoPtr_ToFourDigitYear_Public_Virtual_New_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673855);
			Calendar.NativeMethodInfoPtr_TimeToTicks_Internal_Static_Int64_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673856);
			Calendar.NativeMethodInfoPtr_GetSystemTwoDigitYearSetting_Internal_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Calendar>.NativeClassPtr, 100673857);
		}

		// Token: 0x06004EA9 RID: 20137 RVA: 0x0000215C File Offset: 0x0000035C
		public Calendar(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x06004EAA RID: 20138 RVA: 0x001AB4E4 File Offset: 0x001A96E4
		// (set) Token: 0x06004EAB RID: 20139 RVA: 0x001AB502 File Offset: 0x001A9702
		public unsafe static long TicksPerMillisecond
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_TicksPerMillisecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_TicksPerMillisecond, (void*)(&value));
			}
		}

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x06004EAC RID: 20140 RVA: 0x001AB514 File Offset: 0x001A9714
		// (set) Token: 0x06004EAD RID: 20141 RVA: 0x001AB532 File Offset: 0x001A9732
		public unsafe static long TicksPerSecond
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_TicksPerSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_TicksPerSecond, (void*)(&value));
			}
		}

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x06004EAE RID: 20142 RVA: 0x001AB544 File Offset: 0x001A9744
		// (set) Token: 0x06004EAF RID: 20143 RVA: 0x001AB562 File Offset: 0x001A9762
		public unsafe static long TicksPerMinute
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_TicksPerMinute, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_TicksPerMinute, (void*)(&value));
			}
		}

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x06004EB0 RID: 20144 RVA: 0x001AB574 File Offset: 0x001A9774
		// (set) Token: 0x06004EB1 RID: 20145 RVA: 0x001AB592 File Offset: 0x001A9792
		public unsafe static long TicksPerHour
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_TicksPerHour, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_TicksPerHour, (void*)(&value));
			}
		}

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x06004EB2 RID: 20146 RVA: 0x001AB5A4 File Offset: 0x001A97A4
		// (set) Token: 0x06004EB3 RID: 20147 RVA: 0x001AB5C2 File Offset: 0x001A97C2
		public unsafe static long TicksPerDay
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_TicksPerDay, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_TicksPerDay, (void*)(&value));
			}
		}

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x06004EB4 RID: 20148 RVA: 0x001AB5D4 File Offset: 0x001A97D4
		// (set) Token: 0x06004EB5 RID: 20149 RVA: 0x001AB5F2 File Offset: 0x001A97F2
		public unsafe static int MillisPerSecond
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_MillisPerSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_MillisPerSecond, (void*)(&value));
			}
		}

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x06004EB6 RID: 20150 RVA: 0x001AB604 File Offset: 0x001A9804
		// (set) Token: 0x06004EB7 RID: 20151 RVA: 0x001AB622 File Offset: 0x001A9822
		public unsafe static int MillisPerMinute
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_MillisPerMinute, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_MillisPerMinute, (void*)(&value));
			}
		}

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x06004EB8 RID: 20152 RVA: 0x001AB634 File Offset: 0x001A9834
		// (set) Token: 0x06004EB9 RID: 20153 RVA: 0x001AB652 File Offset: 0x001A9852
		public unsafe static int MillisPerHour
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_MillisPerHour, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_MillisPerHour, (void*)(&value));
			}
		}

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x06004EBA RID: 20154 RVA: 0x001AB664 File Offset: 0x001A9864
		// (set) Token: 0x06004EBB RID: 20155 RVA: 0x001AB682 File Offset: 0x001A9882
		public unsafe static int MillisPerDay
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_MillisPerDay, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_MillisPerDay, (void*)(&value));
			}
		}

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x06004EBC RID: 20156 RVA: 0x001AB694 File Offset: 0x001A9894
		// (set) Token: 0x06004EBD RID: 20157 RVA: 0x001AB6B2 File Offset: 0x001A98B2
		public unsafe static int DaysPerYear
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_DaysPerYear, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_DaysPerYear, (void*)(&value));
			}
		}

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x06004EBE RID: 20158 RVA: 0x001AB6C4 File Offset: 0x001A98C4
		// (set) Token: 0x06004EBF RID: 20159 RVA: 0x001AB6E2 File Offset: 0x001A98E2
		public unsafe static int DaysPer4Years
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_DaysPer4Years, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_DaysPer4Years, (void*)(&value));
			}
		}

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x06004EC0 RID: 20160 RVA: 0x001AB6F4 File Offset: 0x001A98F4
		// (set) Token: 0x06004EC1 RID: 20161 RVA: 0x001AB712 File Offset: 0x001A9912
		public unsafe static int DaysPer100Years
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_DaysPer100Years, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_DaysPer100Years, (void*)(&value));
			}
		}

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x06004EC2 RID: 20162 RVA: 0x001AB724 File Offset: 0x001A9924
		// (set) Token: 0x06004EC3 RID: 20163 RVA: 0x001AB742 File Offset: 0x001A9942
		public unsafe static int DaysPer400Years
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_DaysPer400Years, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_DaysPer400Years, (void*)(&value));
			}
		}

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x06004EC4 RID: 20164 RVA: 0x001AB754 File Offset: 0x001A9954
		// (set) Token: 0x06004EC5 RID: 20165 RVA: 0x001AB772 File Offset: 0x001A9972
		public unsafe static int DaysTo10000
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_DaysTo10000, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_DaysTo10000, (void*)(&value));
			}
		}

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x06004EC6 RID: 20166 RVA: 0x001AB784 File Offset: 0x001A9984
		// (set) Token: 0x06004EC7 RID: 20167 RVA: 0x001AB7A2 File Offset: 0x001A99A2
		public unsafe static long MaxMillis
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_MaxMillis, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_MaxMillis, (void*)(&value));
			}
		}

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x06004EC8 RID: 20168 RVA: 0x001AB7B4 File Offset: 0x001A99B4
		// (set) Token: 0x06004EC9 RID: 20169 RVA: 0x001AB7D2 File Offset: 0x001A99D2
		public unsafe static int CAL_GREGORIAN
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN, (void*)(&value));
			}
		}

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x06004ECA RID: 20170 RVA: 0x001AB7E4 File Offset: 0x001A99E4
		// (set) Token: 0x06004ECB RID: 20171 RVA: 0x001AB802 File Offset: 0x001A9A02
		public unsafe static int CAL_GREGORIAN_US
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_US, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_US, (void*)(&value));
			}
		}

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x06004ECC RID: 20172 RVA: 0x001AB814 File Offset: 0x001A9A14
		// (set) Token: 0x06004ECD RID: 20173 RVA: 0x001AB832 File Offset: 0x001A9A32
		public unsafe static int CAL_JAPAN
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_JAPAN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_JAPAN, (void*)(&value));
			}
		}

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x06004ECE RID: 20174 RVA: 0x001AB844 File Offset: 0x001A9A44
		// (set) Token: 0x06004ECF RID: 20175 RVA: 0x001AB862 File Offset: 0x001A9A62
		public unsafe static int CAL_TAIWAN
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_TAIWAN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_TAIWAN, (void*)(&value));
			}
		}

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x06004ED0 RID: 20176 RVA: 0x001AB874 File Offset: 0x001A9A74
		// (set) Token: 0x06004ED1 RID: 20177 RVA: 0x001AB892 File Offset: 0x001A9A92
		public unsafe static int CAL_KOREA
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_KOREA, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_KOREA, (void*)(&value));
			}
		}

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x06004ED2 RID: 20178 RVA: 0x001AB8A4 File Offset: 0x001A9AA4
		// (set) Token: 0x06004ED3 RID: 20179 RVA: 0x001AB8C2 File Offset: 0x001A9AC2
		public unsafe static int CAL_HIJRI
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_HIJRI, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_HIJRI, (void*)(&value));
			}
		}

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x06004ED4 RID: 20180 RVA: 0x001AB8D4 File Offset: 0x001A9AD4
		// (set) Token: 0x06004ED5 RID: 20181 RVA: 0x001AB8F2 File Offset: 0x001A9AF2
		public unsafe static int CAL_THAI
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_THAI, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_THAI, (void*)(&value));
			}
		}

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x06004ED6 RID: 20182 RVA: 0x001AB904 File Offset: 0x001A9B04
		// (set) Token: 0x06004ED7 RID: 20183 RVA: 0x001AB922 File Offset: 0x001A9B22
		public unsafe static int CAL_HEBREW
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_HEBREW, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_HEBREW, (void*)(&value));
			}
		}

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x06004ED8 RID: 20184 RVA: 0x001AB934 File Offset: 0x001A9B34
		// (set) Token: 0x06004ED9 RID: 20185 RVA: 0x001AB952 File Offset: 0x001A9B52
		public unsafe static int CAL_GREGORIAN_ME_FRENCH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_ME_FRENCH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_ME_FRENCH, (void*)(&value));
			}
		}

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x06004EDA RID: 20186 RVA: 0x001AB964 File Offset: 0x001A9B64
		// (set) Token: 0x06004EDB RID: 20187 RVA: 0x001AB982 File Offset: 0x001A9B82
		public unsafe static int CAL_GREGORIAN_ARABIC
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_ARABIC, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_ARABIC, (void*)(&value));
			}
		}

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x06004EDC RID: 20188 RVA: 0x001AB994 File Offset: 0x001A9B94
		// (set) Token: 0x06004EDD RID: 20189 RVA: 0x001AB9B2 File Offset: 0x001A9BB2
		public unsafe static int CAL_GREGORIAN_XLIT_ENGLISH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_XLIT_ENGLISH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_XLIT_ENGLISH, (void*)(&value));
			}
		}

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x06004EDE RID: 20190 RVA: 0x001AB9C4 File Offset: 0x001A9BC4
		// (set) Token: 0x06004EDF RID: 20191 RVA: 0x001AB9E2 File Offset: 0x001A9BE2
		public unsafe static int CAL_GREGORIAN_XLIT_FRENCH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_XLIT_FRENCH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_GREGORIAN_XLIT_FRENCH, (void*)(&value));
			}
		}

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x06004EE0 RID: 20192 RVA: 0x001AB9F4 File Offset: 0x001A9BF4
		// (set) Token: 0x06004EE1 RID: 20193 RVA: 0x001ABA12 File Offset: 0x001A9C12
		public unsafe static int CAL_JULIAN
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_JULIAN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_JULIAN, (void*)(&value));
			}
		}

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x06004EE2 RID: 20194 RVA: 0x001ABA24 File Offset: 0x001A9C24
		// (set) Token: 0x06004EE3 RID: 20195 RVA: 0x001ABA42 File Offset: 0x001A9C42
		public unsafe static int CAL_JAPANESELUNISOLAR
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_JAPANESELUNISOLAR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_JAPANESELUNISOLAR, (void*)(&value));
			}
		}

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x06004EE4 RID: 20196 RVA: 0x001ABA54 File Offset: 0x001A9C54
		// (set) Token: 0x06004EE5 RID: 20197 RVA: 0x001ABA72 File Offset: 0x001A9C72
		public unsafe static int CAL_CHINESELUNISOLAR
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_CHINESELUNISOLAR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_CHINESELUNISOLAR, (void*)(&value));
			}
		}

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x06004EE6 RID: 20198 RVA: 0x001ABA84 File Offset: 0x001A9C84
		// (set) Token: 0x06004EE7 RID: 20199 RVA: 0x001ABAA2 File Offset: 0x001A9CA2
		public unsafe static int CAL_SAKA
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_SAKA, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_SAKA, (void*)(&value));
			}
		}

		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x06004EE8 RID: 20200 RVA: 0x001ABAB4 File Offset: 0x001A9CB4
		// (set) Token: 0x06004EE9 RID: 20201 RVA: 0x001ABAD2 File Offset: 0x001A9CD2
		public unsafe static int CAL_LUNAR_ETO_CHN
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_LUNAR_ETO_CHN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_LUNAR_ETO_CHN, (void*)(&value));
			}
		}

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x06004EEA RID: 20202 RVA: 0x001ABAE4 File Offset: 0x001A9CE4
		// (set) Token: 0x06004EEB RID: 20203 RVA: 0x001ABB02 File Offset: 0x001A9D02
		public unsafe static int CAL_LUNAR_ETO_KOR
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_LUNAR_ETO_KOR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_LUNAR_ETO_KOR, (void*)(&value));
			}
		}

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x06004EEC RID: 20204 RVA: 0x001ABB14 File Offset: 0x001A9D14
		// (set) Token: 0x06004EED RID: 20205 RVA: 0x001ABB32 File Offset: 0x001A9D32
		public unsafe static int CAL_LUNAR_ETO_ROKUYOU
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_LUNAR_ETO_ROKUYOU, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_LUNAR_ETO_ROKUYOU, (void*)(&value));
			}
		}

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x06004EEE RID: 20206 RVA: 0x001ABB44 File Offset: 0x001A9D44
		// (set) Token: 0x06004EEF RID: 20207 RVA: 0x001ABB62 File Offset: 0x001A9D62
		public unsafe static int CAL_KOREANLUNISOLAR
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_KOREANLUNISOLAR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_KOREANLUNISOLAR, (void*)(&value));
			}
		}

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x06004EF0 RID: 20208 RVA: 0x001ABB74 File Offset: 0x001A9D74
		// (set) Token: 0x06004EF1 RID: 20209 RVA: 0x001ABB92 File Offset: 0x001A9D92
		public unsafe static int CAL_TAIWANLUNISOLAR
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_TAIWANLUNISOLAR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_TAIWANLUNISOLAR, (void*)(&value));
			}
		}

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x06004EF2 RID: 20210 RVA: 0x001ABBA4 File Offset: 0x001A9DA4
		// (set) Token: 0x06004EF3 RID: 20211 RVA: 0x001ABBC2 File Offset: 0x001A9DC2
		public unsafe static int CAL_PERSIAN
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_PERSIAN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_PERSIAN, (void*)(&value));
			}
		}

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x06004EF4 RID: 20212 RVA: 0x001ABBD4 File Offset: 0x001A9DD4
		// (set) Token: 0x06004EF5 RID: 20213 RVA: 0x001ABBF2 File Offset: 0x001A9DF2
		public unsafe static int CAL_UMALQURA
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CAL_UMALQURA, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CAL_UMALQURA, (void*)(&value));
			}
		}

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x06004EF6 RID: 20214 RVA: 0x001ABC04 File Offset: 0x001A9E04
		// (set) Token: 0x06004EF7 RID: 20215 RVA: 0x001ABC2C File Offset: 0x001A9E2C
		public unsafe int m_currentEraValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Calendar.NativeFieldInfoPtr_m_currentEraValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Calendar.NativeFieldInfoPtr_m_currentEraValue)) = value;
			}
		}

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x06004EF8 RID: 20216 RVA: 0x001ABC50 File Offset: 0x001A9E50
		// (set) Token: 0x06004EF9 RID: 20217 RVA: 0x001ABC78 File Offset: 0x001A9E78
		public unsafe bool m_isReadOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Calendar.NativeFieldInfoPtr_m_isReadOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Calendar.NativeFieldInfoPtr_m_isReadOnly)) = value;
			}
		}

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x06004EFA RID: 20218 RVA: 0x001ABC9C File Offset: 0x001A9E9C
		// (set) Token: 0x06004EFB RID: 20219 RVA: 0x001ABCBA File Offset: 0x001A9EBA
		public unsafe static int CurrentEra
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Calendar.NativeFieldInfoPtr_CurrentEra, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Calendar.NativeFieldInfoPtr_CurrentEra, (void*)(&value));
			}
		}

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x06004EFC RID: 20220 RVA: 0x001ABCCC File Offset: 0x001A9ECC
		// (set) Token: 0x06004EFD RID: 20221 RVA: 0x001ABCF4 File Offset: 0x001A9EF4
		public unsafe int twoDigitYearMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Calendar.NativeFieldInfoPtr_twoDigitYearMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Calendar.NativeFieldInfoPtr_twoDigitYearMax)) = value;
			}
		}

		// Token: 0x040042D9 RID: 17113
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerMillisecond;

		// Token: 0x040042DA RID: 17114
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerSecond;

		// Token: 0x040042DB RID: 17115
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerMinute;

		// Token: 0x040042DC RID: 17116
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerHour;

		// Token: 0x040042DD RID: 17117
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerDay;

		// Token: 0x040042DE RID: 17118
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerSecond;

		// Token: 0x040042DF RID: 17119
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerMinute;

		// Token: 0x040042E0 RID: 17120
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerHour;

		// Token: 0x040042E1 RID: 17121
		private static readonly IntPtr NativeFieldInfoPtr_MillisPerDay;

		// Token: 0x040042E2 RID: 17122
		private static readonly IntPtr NativeFieldInfoPtr_DaysPerYear;

		// Token: 0x040042E3 RID: 17123
		private static readonly IntPtr NativeFieldInfoPtr_DaysPer4Years;

		// Token: 0x040042E4 RID: 17124
		private static readonly IntPtr NativeFieldInfoPtr_DaysPer100Years;

		// Token: 0x040042E5 RID: 17125
		private static readonly IntPtr NativeFieldInfoPtr_DaysPer400Years;

		// Token: 0x040042E6 RID: 17126
		private static readonly IntPtr NativeFieldInfoPtr_DaysTo10000;

		// Token: 0x040042E7 RID: 17127
		private static readonly IntPtr NativeFieldInfoPtr_MaxMillis;

		// Token: 0x040042E8 RID: 17128
		private static readonly IntPtr NativeFieldInfoPtr_CAL_GREGORIAN;

		// Token: 0x040042E9 RID: 17129
		private static readonly IntPtr NativeFieldInfoPtr_CAL_GREGORIAN_US;

		// Token: 0x040042EA RID: 17130
		private static readonly IntPtr NativeFieldInfoPtr_CAL_JAPAN;

		// Token: 0x040042EB RID: 17131
		private static readonly IntPtr NativeFieldInfoPtr_CAL_TAIWAN;

		// Token: 0x040042EC RID: 17132
		private static readonly IntPtr NativeFieldInfoPtr_CAL_KOREA;

		// Token: 0x040042ED RID: 17133
		private static readonly IntPtr NativeFieldInfoPtr_CAL_HIJRI;

		// Token: 0x040042EE RID: 17134
		private static readonly IntPtr NativeFieldInfoPtr_CAL_THAI;

		// Token: 0x040042EF RID: 17135
		private static readonly IntPtr NativeFieldInfoPtr_CAL_HEBREW;

		// Token: 0x040042F0 RID: 17136
		private static readonly IntPtr NativeFieldInfoPtr_CAL_GREGORIAN_ME_FRENCH;

		// Token: 0x040042F1 RID: 17137
		private static readonly IntPtr NativeFieldInfoPtr_CAL_GREGORIAN_ARABIC;

		// Token: 0x040042F2 RID: 17138
		private static readonly IntPtr NativeFieldInfoPtr_CAL_GREGORIAN_XLIT_ENGLISH;

		// Token: 0x040042F3 RID: 17139
		private static readonly IntPtr NativeFieldInfoPtr_CAL_GREGORIAN_XLIT_FRENCH;

		// Token: 0x040042F4 RID: 17140
		private static readonly IntPtr NativeFieldInfoPtr_CAL_JULIAN;

		// Token: 0x040042F5 RID: 17141
		private static readonly IntPtr NativeFieldInfoPtr_CAL_JAPANESELUNISOLAR;

		// Token: 0x040042F6 RID: 17142
		private static readonly IntPtr NativeFieldInfoPtr_CAL_CHINESELUNISOLAR;

		// Token: 0x040042F7 RID: 17143
		private static readonly IntPtr NativeFieldInfoPtr_CAL_SAKA;

		// Token: 0x040042F8 RID: 17144
		private static readonly IntPtr NativeFieldInfoPtr_CAL_LUNAR_ETO_CHN;

		// Token: 0x040042F9 RID: 17145
		private static readonly IntPtr NativeFieldInfoPtr_CAL_LUNAR_ETO_KOR;

		// Token: 0x040042FA RID: 17146
		private static readonly IntPtr NativeFieldInfoPtr_CAL_LUNAR_ETO_ROKUYOU;

		// Token: 0x040042FB RID: 17147
		private static readonly IntPtr NativeFieldInfoPtr_CAL_KOREANLUNISOLAR;

		// Token: 0x040042FC RID: 17148
		private static readonly IntPtr NativeFieldInfoPtr_CAL_TAIWANLUNISOLAR;

		// Token: 0x040042FD RID: 17149
		private static readonly IntPtr NativeFieldInfoPtr_CAL_PERSIAN;

		// Token: 0x040042FE RID: 17150
		private static readonly IntPtr NativeFieldInfoPtr_CAL_UMALQURA;

		// Token: 0x040042FF RID: 17151
		private static readonly IntPtr NativeFieldInfoPtr_m_currentEraValue;

		// Token: 0x04004300 RID: 17152
		private static readonly IntPtr NativeFieldInfoPtr_m_isReadOnly;

		// Token: 0x04004301 RID: 17153
		private static readonly IntPtr NativeFieldInfoPtr_CurrentEra;

		// Token: 0x04004302 RID: 17154
		private static readonly IntPtr NativeFieldInfoPtr_twoDigitYearMax;

		// Token: 0x04004303 RID: 17155
		private static readonly IntPtr NativeMethodInfoPtr_get_MinSupportedDateTime_Public_Virtual_New_get_DateTime_0;

		// Token: 0x04004304 RID: 17156
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxSupportedDateTime_Public_Virtual_New_get_DateTime_0;

		// Token: 0x04004305 RID: 17157
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04004306 RID: 17158
		private static readonly IntPtr NativeMethodInfoPtr_get_ID_Internal_Virtual_New_get_Int32_0;

		// Token: 0x04004307 RID: 17159
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseCalendarID_Internal_Virtual_New_get_Int32_0;

		// Token: 0x04004308 RID: 17160
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0;

		// Token: 0x04004309 RID: 17161
		private static readonly IntPtr NativeMethodInfoPtr_VerifyWritable_Internal_Void_0;

		// Token: 0x0400430A RID: 17162
		private static readonly IntPtr NativeMethodInfoPtr_SetReadOnlyState_Internal_Void_Boolean_0;

		// Token: 0x0400430B RID: 17163
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentEraValue_Internal_Virtual_New_get_Int32_0;

		// Token: 0x0400430C RID: 17164
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfMonth_Public_Abstract_Virtual_New_Int32_DateTime_0;

		// Token: 0x0400430D RID: 17165
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfWeek_Public_Abstract_Virtual_New_DayOfWeek_DateTime_0;

		// Token: 0x0400430E RID: 17166
		private static readonly IntPtr NativeMethodInfoPtr_GetDaysInMonth_Public_Abstract_Virtual_New_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400430F RID: 17167
		private static readonly IntPtr NativeMethodInfoPtr_GetDaysInYear_Public_Abstract_Virtual_New_Int32_Int32_Int32_0;

		// Token: 0x04004310 RID: 17168
		private static readonly IntPtr NativeMethodInfoPtr_GetEra_Public_Abstract_Virtual_New_Int32_DateTime_0;

		// Token: 0x04004311 RID: 17169
		private static readonly IntPtr NativeMethodInfoPtr_get_Eras_Public_Abstract_Virtual_New_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x04004312 RID: 17170
		private static readonly IntPtr NativeMethodInfoPtr_GetMonth_Public_Abstract_Virtual_New_Int32_DateTime_0;

		// Token: 0x04004313 RID: 17171
		private static readonly IntPtr NativeMethodInfoPtr_GetMonthsInYear_Public_Abstract_Virtual_New_Int32_Int32_Int32_0;

		// Token: 0x04004314 RID: 17172
		private static readonly IntPtr NativeMethodInfoPtr_GetYear_Public_Abstract_Virtual_New_Int32_DateTime_0;

		// Token: 0x04004315 RID: 17173
		private static readonly IntPtr NativeMethodInfoPtr_IsLeapYear_Public_Virtual_New_Boolean_Int32_0;

		// Token: 0x04004316 RID: 17174
		private static readonly IntPtr NativeMethodInfoPtr_IsLeapYear_Public_Abstract_Virtual_New_Boolean_Int32_Int32_0;

		// Token: 0x04004317 RID: 17175
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Virtual_New_DateTime_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x04004318 RID: 17176
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Abstract_Virtual_New_DateTime_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x04004319 RID: 17177
		private static readonly IntPtr NativeMethodInfoPtr_TryToDateTime_Internal_Virtual_New_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_byref_DateTime_0;

		// Token: 0x0400431A RID: 17178
		private static readonly IntPtr NativeMethodInfoPtr_IsValidYear_Internal_Virtual_New_Boolean_Int32_Int32_0;

		// Token: 0x0400431B RID: 17179
		private static readonly IntPtr NativeMethodInfoPtr_IsValidMonth_Internal_Virtual_New_Boolean_Int32_Int32_Int32_0;

		// Token: 0x0400431C RID: 17180
		private static readonly IntPtr NativeMethodInfoPtr_IsValidDay_Internal_Virtual_New_Boolean_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400431D RID: 17181
		private static readonly IntPtr NativeMethodInfoPtr_get_TwoDigitYearMax_Public_Virtual_New_get_Int32_0;

		// Token: 0x0400431E RID: 17182
		private static readonly IntPtr NativeMethodInfoPtr_set_TwoDigitYearMax_Public_Virtual_New_set_Void_Int32_0;

		// Token: 0x0400431F RID: 17183
		private static readonly IntPtr NativeMethodInfoPtr_ToFourDigitYear_Public_Virtual_New_Int32_Int32_0;

		// Token: 0x04004320 RID: 17184
		private static readonly IntPtr NativeMethodInfoPtr_TimeToTicks_Internal_Static_Int64_Int32_Int32_Int32_Int32_0;

		// Token: 0x04004321 RID: 17185
		private static readonly IntPtr NativeMethodInfoPtr_GetSystemTwoDigitYearSetting_Internal_Static_Int32_Int32_Int32_0;
	}
}
