using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;

namespace Il2CppSystem
{
	// Token: 0x020000F3 RID: 243
	public sealed class DateTimeResult : ValueType
	{
		// Token: 0x06000CCA RID: 3274 RVA: 0x0004D2E8 File Offset: 0x0004B4E8
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 1229934, RefRangeEnd = 1229956, XrefRangeStart = 1229934, XrefRangeEnd = 1229934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(ReadOnlySpan<char> originalDateTimeString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(originalDateTimeString));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeResult.NativeMethodInfoPtr_Init_Internal_Void_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0004D34C File Offset: 0x0004B54C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 776680, RefRangeEnd = 776682, XrefRangeStart = 776680, XrefRangeEnd = 776682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDate(int year, int month, int day)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeResult.NativeMethodInfoPtr_SetDate_Internal_Void_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0004D3CC File Offset: 0x0004B5CC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1229961, RefRangeEnd = 1229968, XrefRangeStart = 1229956, XrefRangeEnd = 1229961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBadFormatSpecifierFailure()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeResult.NativeMethodInfoPtr_SetBadFormatSpecifierFailure_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0004D414 File Offset: 0x0004B614
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229970, RefRangeEnd = 1229971, XrefRangeStart = 1229968, XrefRangeEnd = 1229970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBadFormatSpecifierFailure(ReadOnlySpan<char> failedFormatSpecifier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(failedFormatSpecifier));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeResult.NativeMethodInfoPtr_SetBadFormatSpecifierFailure_Internal_Void_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0004D478 File Offset: 0x0004B678
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1229973, RefRangeEnd = 1229988, XrefRangeStart = 1229971, XrefRangeEnd = 1229973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBadDateTimeFailure()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeResult.NativeMethodInfoPtr_SetBadDateTimeFailure_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0004D4C0 File Offset: 0x0004B6C0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1229988, RefRangeEnd = 1229998, XrefRangeStart = 1229988, XrefRangeEnd = 1229988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFailure(ParseFailureKind failure, string failureMessageID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref failure;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(failureMessageID);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0004D534 File Offset: 0x0004B734
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1229998, RefRangeEnd = 1230012, XrefRangeStart = 1229998, XrefRangeEnd = 1229998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFailure(ParseFailureKind failure, string failureMessageID, Object failureMessageFormatArgument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref failure;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(failureMessageID);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(failureMessageFormatArgument);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0004D5C0 File Offset: 0x0004B7C0
		[CallerCount(0)]
		public unsafe void SetFailure(ParseFailureKind failure, string failureMessageID, Object failureMessageFormatArgument, string failureArgumentName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref failure;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(failureMessageID);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(failureMessageFormatArgument);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(failureArgumentName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0004D664 File Offset: 0x0004B864
		// Note: this type is marked as 'beforefieldinit'.
		static DateTimeResult()
		{
			Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "DateTimeResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr);
			DateTimeResult.NativeFieldInfoPtr_Year = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "Year");
			DateTimeResult.NativeFieldInfoPtr_Month = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "Month");
			DateTimeResult.NativeFieldInfoPtr_Day = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "Day");
			DateTimeResult.NativeFieldInfoPtr_Hour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "Hour");
			DateTimeResult.NativeFieldInfoPtr_Minute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "Minute");
			DateTimeResult.NativeFieldInfoPtr_Second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "Second");
			DateTimeResult.NativeFieldInfoPtr_fraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "fraction");
			DateTimeResult.NativeFieldInfoPtr_era = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "era");
			DateTimeResult.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "flags");
			DateTimeResult.NativeFieldInfoPtr_timeZoneOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "timeZoneOffset");
			DateTimeResult.NativeFieldInfoPtr_calendar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "calendar");
			DateTimeResult.NativeFieldInfoPtr_parsedDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "parsedDate");
			DateTimeResult.NativeFieldInfoPtr_failure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "failure");
			DateTimeResult.NativeFieldInfoPtr_failureMessageID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "failureMessageID");
			DateTimeResult.NativeFieldInfoPtr_failureMessageFormatArgument = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "failureMessageFormatArgument");
			DateTimeResult.NativeFieldInfoPtr_failureArgumentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "failureArgumentName");
			DateTimeResult.NativeFieldInfoPtr_originalDateTimeString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "originalDateTimeString");
			DateTimeResult.NativeFieldInfoPtr_failedFormatSpecifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, "failedFormatSpecifier");
			DateTimeResult.NativeMethodInfoPtr_Init_Internal_Void_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, 100665243);
			DateTimeResult.NativeMethodInfoPtr_SetDate_Internal_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, 100665244);
			DateTimeResult.NativeMethodInfoPtr_SetBadFormatSpecifierFailure_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, 100665245);
			DateTimeResult.NativeMethodInfoPtr_SetBadFormatSpecifierFailure_Internal_Void_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, 100665246);
			DateTimeResult.NativeMethodInfoPtr_SetBadDateTimeFailure_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, 100665247);
			DateTimeResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, 100665248);
			DateTimeResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, 100665249);
			DateTimeResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr, 100665250);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00007B0B File Offset: 0x00005D0B
		public DateTimeResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0004D89C File Offset: 0x0004BA9C
		public DateTimeResult()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DateTimeResult>.NativeClassPtr))
		{
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x0004D8B0 File Offset: 0x0004BAB0
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x0004D8D8 File Offset: 0x0004BAD8
		public unsafe int Year
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Year);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Year)) = value;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x0004D8FC File Offset: 0x0004BAFC
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x0004D924 File Offset: 0x0004BB24
		public unsafe int Month
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Month);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Month)) = value;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x0004D948 File Offset: 0x0004BB48
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x0004D970 File Offset: 0x0004BB70
		public unsafe int Day
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Day);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Day)) = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x0004D994 File Offset: 0x0004BB94
		// (set) Token: 0x06000CDC RID: 3292 RVA: 0x0004D9BC File Offset: 0x0004BBBC
		public unsafe int Hour
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Hour);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Hour)) = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x0004D9E0 File Offset: 0x0004BBE0
		// (set) Token: 0x06000CDE RID: 3294 RVA: 0x0004DA08 File Offset: 0x0004BC08
		public unsafe int Minute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Minute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Minute)) = value;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x0004DA2C File Offset: 0x0004BC2C
		// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x0004DA54 File Offset: 0x0004BC54
		public unsafe int Second
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Second);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_Second)) = value;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x0004DA78 File Offset: 0x0004BC78
		// (set) Token: 0x06000CE2 RID: 3298 RVA: 0x0004DAA0 File Offset: 0x0004BCA0
		public unsafe double fraction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_fraction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_fraction)) = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0004DAC4 File Offset: 0x0004BCC4
		// (set) Token: 0x06000CE4 RID: 3300 RVA: 0x0004DAEC File Offset: 0x0004BCEC
		public unsafe int era
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_era);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_era)) = value;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x0004DB10 File Offset: 0x0004BD10
		// (set) Token: 0x06000CE6 RID: 3302 RVA: 0x0004DB38 File Offset: 0x0004BD38
		public unsafe ParseFlags flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x0004DB5C File Offset: 0x0004BD5C
		// (set) Token: 0x06000CE8 RID: 3304 RVA: 0x0004DB84 File Offset: 0x0004BD84
		public unsafe TimeSpan timeZoneOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_timeZoneOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_timeZoneOffset)) = value;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x0004DBA8 File Offset: 0x0004BDA8
		// (set) Token: 0x06000CEA RID: 3306 RVA: 0x0004DBDC File Offset: 0x0004BDDC
		public unsafe Calendar calendar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_calendar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Calendar>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_calendar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x0004DC04 File Offset: 0x0004BE04
		// (set) Token: 0x06000CEC RID: 3308 RVA: 0x0004DC2C File Offset: 0x0004BE2C
		public unsafe DateTime parsedDate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_parsedDate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_parsedDate)) = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x0004DC50 File Offset: 0x0004BE50
		// (set) Token: 0x06000CEE RID: 3310 RVA: 0x0004DC78 File Offset: 0x0004BE78
		public unsafe ParseFailureKind failure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_failure);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_failure)) = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x0004DC9C File Offset: 0x0004BE9C
		// (set) Token: 0x06000CF0 RID: 3312 RVA: 0x0004DCC5 File Offset: 0x0004BEC5
		public unsafe string failureMessageID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_failureMessageID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_failureMessageID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x0004DCEC File Offset: 0x0004BEEC
		// (set) Token: 0x06000CF2 RID: 3314 RVA: 0x0004DD20 File Offset: 0x0004BF20
		public unsafe Object failureMessageFormatArgument
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_failureMessageFormatArgument);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_failureMessageFormatArgument), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x0004DD48 File Offset: 0x0004BF48
		// (set) Token: 0x06000CF4 RID: 3316 RVA: 0x0004DD71 File Offset: 0x0004BF71
		public unsafe string failureArgumentName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_failureArgumentName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_failureArgumentName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x0004DD98 File Offset: 0x0004BF98
		// (set) Token: 0x06000CF6 RID: 3318 RVA: 0x0004DDCA File Offset: 0x0004BFCA
		public ReadOnlySpan<char> originalDateTimeString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_originalDateTimeString);
				return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_originalDateTimeString), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x0004DE00 File Offset: 0x0004C000
		// (set) Token: 0x06000CF8 RID: 3320 RVA: 0x0004DE32 File Offset: 0x0004C032
		public ReadOnlySpan<char> failedFormatSpecifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_failedFormatSpecifier);
				return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeResult.NativeFieldInfoPtr_failedFormatSpecifier), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000BD8 RID: 3032
		private static readonly IntPtr NativeFieldInfoPtr_Year;

		// Token: 0x04000BD9 RID: 3033
		private static readonly IntPtr NativeFieldInfoPtr_Month;

		// Token: 0x04000BDA RID: 3034
		private static readonly IntPtr NativeFieldInfoPtr_Day;

		// Token: 0x04000BDB RID: 3035
		private static readonly IntPtr NativeFieldInfoPtr_Hour;

		// Token: 0x04000BDC RID: 3036
		private static readonly IntPtr NativeFieldInfoPtr_Minute;

		// Token: 0x04000BDD RID: 3037
		private static readonly IntPtr NativeFieldInfoPtr_Second;

		// Token: 0x04000BDE RID: 3038
		private static readonly IntPtr NativeFieldInfoPtr_fraction;

		// Token: 0x04000BDF RID: 3039
		private static readonly IntPtr NativeFieldInfoPtr_era;

		// Token: 0x04000BE0 RID: 3040
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04000BE1 RID: 3041
		private static readonly IntPtr NativeFieldInfoPtr_timeZoneOffset;

		// Token: 0x04000BE2 RID: 3042
		private static readonly IntPtr NativeFieldInfoPtr_calendar;

		// Token: 0x04000BE3 RID: 3043
		private static readonly IntPtr NativeFieldInfoPtr_parsedDate;

		// Token: 0x04000BE4 RID: 3044
		private static readonly IntPtr NativeFieldInfoPtr_failure;

		// Token: 0x04000BE5 RID: 3045
		private static readonly IntPtr NativeFieldInfoPtr_failureMessageID;

		// Token: 0x04000BE6 RID: 3046
		private static readonly IntPtr NativeFieldInfoPtr_failureMessageFormatArgument;

		// Token: 0x04000BE7 RID: 3047
		private static readonly IntPtr NativeFieldInfoPtr_failureArgumentName;

		// Token: 0x04000BE8 RID: 3048
		private static readonly IntPtr NativeFieldInfoPtr_originalDateTimeString;

		// Token: 0x04000BE9 RID: 3049
		private static readonly IntPtr NativeFieldInfoPtr_failedFormatSpecifier;

		// Token: 0x04000BEA RID: 3050
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_ReadOnlySpan_1_Char_0;

		// Token: 0x04000BEB RID: 3051
		private static readonly IntPtr NativeMethodInfoPtr_SetDate_Internal_Void_Int32_Int32_Int32_0;

		// Token: 0x04000BEC RID: 3052
		private static readonly IntPtr NativeMethodInfoPtr_SetBadFormatSpecifierFailure_Internal_Void_0;

		// Token: 0x04000BED RID: 3053
		private static readonly IntPtr NativeMethodInfoPtr_SetBadFormatSpecifierFailure_Internal_Void_ReadOnlySpan_1_Char_0;

		// Token: 0x04000BEE RID: 3054
		private static readonly IntPtr NativeMethodInfoPtr_SetBadDateTimeFailure_Internal_Void_0;

		// Token: 0x04000BEF RID: 3055
		private static readonly IntPtr NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_0;

		// Token: 0x04000BF0 RID: 3056
		private static readonly IntPtr NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_0;

		// Token: 0x04000BF1 RID: 3057
		private static readonly IntPtr NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_String_0;
	}
}
