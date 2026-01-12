using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000272 RID: 626
	[StructLayout(2)]
	public struct XsdDuration
	{
		// Token: 0x06003158 RID: 12632 RVA: 0x00108BE4 File Offset: 0x00106DE4
		[CallerCount(0)]
		public unsafe XsdDuration(bool isNegative, int years, int months, int days, int hours, int minutes, int seconds, int nanoseconds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isNegative;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref years;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref months;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref days;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hours;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minutes;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seconds;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nanoseconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003159 RID: 12633 RVA: 0x00108CB0 File Offset: 0x00106EB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 558135, RefRangeEnd = 558136, XrefRangeStart = 558134, XrefRangeEnd = 558135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdDuration(TimeSpan timeSpan)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeSpan;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr__ctor_Public_Void_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600315A RID: 12634 RVA: 0x00108CF8 File Offset: 0x00106EF8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 558139, RefRangeEnd = 558143, XrefRangeStart = 558136, XrefRangeEnd = 558139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdDuration(TimeSpan timeSpan, XsdDuration.DurationType durationType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeSpan;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr__ctor_Public_Void_TimeSpan_DurationType_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600315B RID: 12635 RVA: 0x00108D50 File Offset: 0x00106F50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 558144, RefRangeEnd = 558145, XrefRangeStart = 558143, XrefRangeEnd = 558144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdDuration(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr__ctor_Public_Void_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600315C RID: 12636 RVA: 0x00108D9C File Offset: 0x00106F9C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 558146, RefRangeEnd = 558150, XrefRangeStart = 558145, XrefRangeEnd = 558146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdDuration(string s, XsdDuration.DurationType durationType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr__ctor_Public_Void_String_DurationType_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x0600315D RID: 12637 RVA: 0x00108DFC File Offset: 0x00106FFC
		public unsafe bool IsNegative
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_get_IsNegative_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x0600315E RID: 12638 RVA: 0x00108E40 File Offset: 0x00107040
		public unsafe int Years
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_get_Years_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x0600315F RID: 12639 RVA: 0x00108E84 File Offset: 0x00107084
		public unsafe int Months
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_get_Months_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06003160 RID: 12640 RVA: 0x00108EC8 File Offset: 0x001070C8
		public unsafe int Days
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_get_Days_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06003161 RID: 12641 RVA: 0x00108F0C File Offset: 0x0010710C
		public unsafe int Hours
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_get_Hours_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06003162 RID: 12642 RVA: 0x00108F50 File Offset: 0x00107150
		public unsafe int Minutes
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_get_Minutes_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06003163 RID: 12643 RVA: 0x00108F94 File Offset: 0x00107194
		public unsafe int Seconds
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_get_Seconds_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x06003164 RID: 12644 RVA: 0x00108FD8 File Offset: 0x001071D8
		public unsafe int Nanoseconds
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_get_Nanoseconds_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003165 RID: 12645 RVA: 0x0010901C File Offset: 0x0010721C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 558151, RefRangeEnd = 558152, XrefRangeStart = 558150, XrefRangeEnd = 558151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan ToTimeSpan()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_ToTimeSpan_Public_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003166 RID: 12646 RVA: 0x00109060 File Offset: 0x00107260
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 558153, RefRangeEnd = 558156, XrefRangeStart = 558152, XrefRangeEnd = 558153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan ToTimeSpan(XsdDuration.DurationType durationType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref durationType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_ToTimeSpan_Public_TimeSpan_DurationType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003167 RID: 12647 RVA: 0x001090B4 File Offset: 0x001072B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 558157, RefRangeEnd = 558158, XrefRangeStart = 558156, XrefRangeEnd = 558157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception TryToTimeSpan(out TimeSpan result)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_TryToTimeSpan_Internal_Exception_byref_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06003168 RID: 12648 RVA: 0x00109110 File Offset: 0x00107310
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 558163, RefRangeEnd = 558168, XrefRangeStart = 558158, XrefRangeEnd = 558163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception TryToTimeSpan(XsdDuration.DurationType durationType, out TimeSpan result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref durationType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_TryToTimeSpan_Internal_Exception_DurationType_byref_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06003169 RID: 12649 RVA: 0x00109180 File Offset: 0x00107380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 558169, RefRangeEnd = 558170, XrefRangeStart = 558168, XrefRangeEnd = 558169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600316A RID: 12650 RVA: 0x001091BC File Offset: 0x001073BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 558226, RefRangeEnd = 558230, XrefRangeStart = 558170, XrefRangeEnd = 558226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(XsdDuration.DurationType durationType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref durationType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_ToString_Internal_String_DurationType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x0010920C File Offset: 0x0010740C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 558231, RefRangeEnd = 558232, XrefRangeStart = 558230, XrefRangeEnd = 558231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryParse(string s, out XsdDuration result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_TryParse_Internal_Static_Exception_String_byref_XsdDuration_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600316C RID: 12652 RVA: 0x00109280 File Offset: 0x00107480
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 558301, RefRangeEnd = 558305, XrefRangeStart = 558232, XrefRangeEnd = 558301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryParse(string s, XsdDuration.DurationType durationType, out XsdDuration result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_TryParse_Internal_Static_Exception_String_DurationType_byref_XsdDuration_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x00109308 File Offset: 0x00107508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 558305, XrefRangeEnd = 558309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TryParseDigits(string s, ref int offset, bool eatDigits, out int result, out int numDigits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eatDigits;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &numDigits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDuration.NativeMethodInfoPtr_TryParseDigits_Private_Static_String_String_byref_Int32_Boolean_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x001093AC File Offset: 0x001075AC
		// Note: this type is marked as 'beforefieldinit'.
		static XsdDuration()
		{
			Il2CppClassPointerStore<XsdDuration>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XsdDuration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr);
			XsdDuration.NativeFieldInfoPtr_years = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, "years");
			XsdDuration.NativeFieldInfoPtr_months = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, "months");
			XsdDuration.NativeFieldInfoPtr_days = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, "days");
			XsdDuration.NativeFieldInfoPtr_hours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, "hours");
			XsdDuration.NativeFieldInfoPtr_minutes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, "minutes");
			XsdDuration.NativeFieldInfoPtr_seconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, "seconds");
			XsdDuration.NativeFieldInfoPtr_nanoseconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, "nanoseconds");
			XsdDuration.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669802);
			XsdDuration.NativeMethodInfoPtr__ctor_Public_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669803);
			XsdDuration.NativeMethodInfoPtr__ctor_Public_Void_TimeSpan_DurationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669804);
			XsdDuration.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669805);
			XsdDuration.NativeMethodInfoPtr__ctor_Public_Void_String_DurationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669806);
			XsdDuration.NativeMethodInfoPtr_get_IsNegative_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669807);
			XsdDuration.NativeMethodInfoPtr_get_Years_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669808);
			XsdDuration.NativeMethodInfoPtr_get_Months_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669809);
			XsdDuration.NativeMethodInfoPtr_get_Days_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669810);
			XsdDuration.NativeMethodInfoPtr_get_Hours_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669811);
			XsdDuration.NativeMethodInfoPtr_get_Minutes_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669812);
			XsdDuration.NativeMethodInfoPtr_get_Seconds_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669813);
			XsdDuration.NativeMethodInfoPtr_get_Nanoseconds_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669814);
			XsdDuration.NativeMethodInfoPtr_ToTimeSpan_Public_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669815);
			XsdDuration.NativeMethodInfoPtr_ToTimeSpan_Public_TimeSpan_DurationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669816);
			XsdDuration.NativeMethodInfoPtr_TryToTimeSpan_Internal_Exception_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669817);
			XsdDuration.NativeMethodInfoPtr_TryToTimeSpan_Internal_Exception_DurationType_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669818);
			XsdDuration.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669819);
			XsdDuration.NativeMethodInfoPtr_ToString_Internal_String_DurationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669820);
			XsdDuration.NativeMethodInfoPtr_TryParse_Internal_Static_Exception_String_byref_XsdDuration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669821);
			XsdDuration.NativeMethodInfoPtr_TryParse_Internal_Static_Exception_String_DurationType_byref_XsdDuration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669822);
			XsdDuration.NativeMethodInfoPtr_TryParseDigits_Private_Static_String_String_byref_Int32_Boolean_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, 100669823);
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x00109620 File Offset: 0x00107820
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XsdDuration>.NativeClassPtr, ref this));
		}

		// Token: 0x040026DA RID: 9946
		private static readonly IntPtr NativeFieldInfoPtr_years;

		// Token: 0x040026DB RID: 9947
		private static readonly IntPtr NativeFieldInfoPtr_months;

		// Token: 0x040026DC RID: 9948
		private static readonly IntPtr NativeFieldInfoPtr_days;

		// Token: 0x040026DD RID: 9949
		private static readonly IntPtr NativeFieldInfoPtr_hours;

		// Token: 0x040026DE RID: 9950
		private static readonly IntPtr NativeFieldInfoPtr_minutes;

		// Token: 0x040026DF RID: 9951
		private static readonly IntPtr NativeFieldInfoPtr_seconds;

		// Token: 0x040026E0 RID: 9952
		private static readonly IntPtr NativeFieldInfoPtr_nanoseconds;

		// Token: 0x040026E1 RID: 9953
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x040026E2 RID: 9954
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TimeSpan_0;

		// Token: 0x040026E3 RID: 9955
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TimeSpan_DurationType_0;

		// Token: 0x040026E4 RID: 9956
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040026E5 RID: 9957
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_DurationType_0;

		// Token: 0x040026E6 RID: 9958
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNegative_Public_get_Boolean_0;

		// Token: 0x040026E7 RID: 9959
		private static readonly IntPtr NativeMethodInfoPtr_get_Years_Public_get_Int32_0;

		// Token: 0x040026E8 RID: 9960
		private static readonly IntPtr NativeMethodInfoPtr_get_Months_Public_get_Int32_0;

		// Token: 0x040026E9 RID: 9961
		private static readonly IntPtr NativeMethodInfoPtr_get_Days_Public_get_Int32_0;

		// Token: 0x040026EA RID: 9962
		private static readonly IntPtr NativeMethodInfoPtr_get_Hours_Public_get_Int32_0;

		// Token: 0x040026EB RID: 9963
		private static readonly IntPtr NativeMethodInfoPtr_get_Minutes_Public_get_Int32_0;

		// Token: 0x040026EC RID: 9964
		private static readonly IntPtr NativeMethodInfoPtr_get_Seconds_Public_get_Int32_0;

		// Token: 0x040026ED RID: 9965
		private static readonly IntPtr NativeMethodInfoPtr_get_Nanoseconds_Public_get_Int32_0;

		// Token: 0x040026EE RID: 9966
		private static readonly IntPtr NativeMethodInfoPtr_ToTimeSpan_Public_TimeSpan_0;

		// Token: 0x040026EF RID: 9967
		private static readonly IntPtr NativeMethodInfoPtr_ToTimeSpan_Public_TimeSpan_DurationType_0;

		// Token: 0x040026F0 RID: 9968
		private static readonly IntPtr NativeMethodInfoPtr_TryToTimeSpan_Internal_Exception_byref_TimeSpan_0;

		// Token: 0x040026F1 RID: 9969
		private static readonly IntPtr NativeMethodInfoPtr_TryToTimeSpan_Internal_Exception_DurationType_byref_TimeSpan_0;

		// Token: 0x040026F2 RID: 9970
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040026F3 RID: 9971
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_String_DurationType_0;

		// Token: 0x040026F4 RID: 9972
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Internal_Static_Exception_String_byref_XsdDuration_0;

		// Token: 0x040026F5 RID: 9973
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Internal_Static_Exception_String_DurationType_byref_XsdDuration_0;

		// Token: 0x040026F6 RID: 9974
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDigits_Private_Static_String_String_byref_Int32_Boolean_byref_Int32_byref_Int32_0;

		// Token: 0x040026F7 RID: 9975
		[FieldOffset(0)]
		public int years;

		// Token: 0x040026F8 RID: 9976
		[FieldOffset(4)]
		public int months;

		// Token: 0x040026F9 RID: 9977
		[FieldOffset(8)]
		public int days;

		// Token: 0x040026FA RID: 9978
		[FieldOffset(12)]
		public int hours;

		// Token: 0x040026FB RID: 9979
		[FieldOffset(16)]
		public int minutes;

		// Token: 0x040026FC RID: 9980
		[FieldOffset(20)]
		public int seconds;

		// Token: 0x040026FD RID: 9981
		[FieldOffset(24)]
		public uint nanoseconds;

		// Token: 0x02000273 RID: 627
		public enum Parts
		{
			// Token: 0x040026FF RID: 9983
			HasNone,
			// Token: 0x04002700 RID: 9984
			HasYears,
			// Token: 0x04002701 RID: 9985
			HasMonths,
			// Token: 0x04002702 RID: 9986
			HasDays = 4,
			// Token: 0x04002703 RID: 9987
			HasHours = 8,
			// Token: 0x04002704 RID: 9988
			HasMinutes = 16,
			// Token: 0x04002705 RID: 9989
			HasSeconds = 32
		}

		// Token: 0x02000274 RID: 628
		public enum DurationType
		{
			// Token: 0x04002707 RID: 9991
			Duration,
			// Token: 0x04002708 RID: 9992
			YearMonthDuration,
			// Token: 0x04002709 RID: 9993
			DayTimeDuration
		}
	}
}
