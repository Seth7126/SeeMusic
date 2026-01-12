using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200026E RID: 622
	[StructLayout(2)]
	public struct XsdDateTime
	{
		// Token: 0x060030E5 RID: 12517 RVA: 0x00107080 File Offset: 0x00105280
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 557619, RefRangeEnd = 557639, XrefRangeStart = 557611, XrefRangeEnd = 557619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdDateTime(string text, XsdDateTimeFlags kinds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kinds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr__ctor_Public_Void_String_XsdDateTimeFlags_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x001070E0 File Offset: 0x001052E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557639, XrefRangeEnd = 557643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdDateTime(XsdDateTime.Parser parser)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parser));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr__ctor_Private_Void_Parser_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x00107130 File Offset: 0x00105330
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 557648, RefRangeEnd = 557651, XrefRangeStart = 557643, XrefRangeEnd = 557648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitiateXsdDateTime(XsdDateTime.Parser parser)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parser));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_InitiateXsdDateTime_Private_Void_Parser_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x00107180 File Offset: 0x00105380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 557660, RefRangeEnd = 557661, XrefRangeStart = 557651, XrefRangeEnd = 557660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string text, XsdDateTimeFlags kinds, out XsdDateTime result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kinds;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_String_XsdDateTimeFlags_byref_XsdDateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x00107200 File Offset: 0x00105400
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 557687, RefRangeEnd = 557696, XrefRangeStart = 557661, XrefRangeEnd = 557687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdDateTime(DateTime dateTime, XsdDateTimeFlags kinds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kinds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr__ctor_Public_Void_DateTime_XsdDateTimeFlags_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x00107258 File Offset: 0x00105458
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 557700, RefRangeEnd = 557701, XrefRangeStart = 557696, XrefRangeEnd = 557700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdDateTime(DateTimeOffset dateTimeOffset)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTimeOffset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr__ctor_Public_Void_DateTimeOffset_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x001072A0 File Offset: 0x001054A0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 557724, RefRangeEnd = 557733, XrefRangeStart = 557701, XrefRangeEnd = 557724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XsdDateTime(DateTimeOffset dateTimeOffset, XsdDateTimeFlags kinds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTimeOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kinds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr__ctor_Public_Void_DateTimeOffset_XsdDateTimeFlags_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x060030EC RID: 12524 RVA: 0x001072F8 File Offset: 0x001054F8
		public unsafe XsdDateTime.DateTimeTypeCode InternalTypeCode
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_InternalTypeCode_Private_get_DateTimeTypeCode_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x060030ED RID: 12525 RVA: 0x0010733C File Offset: 0x0010553C
		public unsafe XsdDateTime.XsdDateTimeKind InternalKind
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_InternalKind_Private_get_XsdDateTimeKind_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x060030EE RID: 12526 RVA: 0x00107380 File Offset: 0x00105580
		public unsafe int Year
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 557737, RefRangeEnd = 557739, XrefRangeStart = 557733, XrefRangeEnd = 557737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_Year_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x060030EF RID: 12527 RVA: 0x001073C4 File Offset: 0x001055C4
		public unsafe int Month
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 557743, RefRangeEnd = 557746, XrefRangeStart = 557739, XrefRangeEnd = 557743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_Month_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x060030F0 RID: 12528 RVA: 0x00107408 File Offset: 0x00105608
		public unsafe int Day
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 557750, RefRangeEnd = 557751, XrefRangeStart = 557746, XrefRangeEnd = 557750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_Day_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x060030F1 RID: 12529 RVA: 0x0010744C File Offset: 0x0010564C
		public unsafe int Hour
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557751, XrefRangeEnd = 557755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_Hour_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x060030F2 RID: 12530 RVA: 0x00107490 File Offset: 0x00105690
		public unsafe int Minute
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557755, XrefRangeEnd = 557759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_Minute_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x060030F3 RID: 12531 RVA: 0x001074D4 File Offset: 0x001056D4
		public unsafe int Second
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557759, XrefRangeEnd = 557763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_Second_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x060030F4 RID: 12532 RVA: 0x00107518 File Offset: 0x00105718
		public unsafe int Fraction
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 557775, RefRangeEnd = 557776, XrefRangeStart = 557763, XrefRangeEnd = 557775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_Fraction_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x060030F5 RID: 12533 RVA: 0x0010755C File Offset: 0x0010575C
		public unsafe int ZoneHour
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_ZoneHour_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x060030F6 RID: 12534 RVA: 0x001075A0 File Offset: 0x001057A0
		public unsafe int ZoneMinute
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_get_ZoneMinute_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x001075E4 File Offset: 0x001057E4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 557884, RefRangeEnd = 557895, XrefRangeStart = 557776, XrefRangeEnd = 557884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator DateTime(XsdDateTime xdt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref xdt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_op_Implicit_Public_Static_DateTime_XsdDateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x00107638 File Offset: 0x00105838
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 557962, RefRangeEnd = 557972, XrefRangeStart = 557895, XrefRangeEnd = 557962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator DateTimeOffset(XsdDateTime xdt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref xdt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_op_Implicit_Public_Static_DateTimeOffset_XsdDateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x0010768C File Offset: 0x0010588C
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 558043, RefRangeEnd = 558061, XrefRangeStart = 557972, XrefRangeEnd = 558043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x001076C8 File Offset: 0x001058C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 558087, RefRangeEnd = 558089, XrefRangeStart = 558061, XrefRangeEnd = 558087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrintDate(StringBuilder sb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_PrintDate_Private_Void_StringBuilder_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x00107714 File Offset: 0x00105914
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 558119, RefRangeEnd = 558120, XrefRangeStart = 558089, XrefRangeEnd = 558119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrintTime(StringBuilder sb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_PrintTime_Private_Void_StringBuilder_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x00107760 File Offset: 0x00105960
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 558133, RefRangeEnd = 558134, XrefRangeStart = 558120, XrefRangeEnd = 558133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrintZone(StringBuilder sb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_PrintZone_Private_Void_StringBuilder_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x001077AC File Offset: 0x001059AC
		[CallerCount(0)]
		public unsafe void IntToCharArray(Il2CppStructArray<char> text, int start, int value, int digits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_IntToCharArray_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x00107830 File Offset: 0x00105A30
		[CallerCount(0)]
		public unsafe void ShortToCharArray(Il2CppStructArray<char> text, int start, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.NativeMethodInfoPtr_ShortToCharArray_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x001078A0 File Offset: 0x00105AA0
		// Note: this type is marked as 'beforefieldinit'.
		static XsdDateTime()
		{
			Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XsdDateTime");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr);
			XsdDateTime.NativeFieldInfoPtr_dt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "dt");
			XsdDateTime.NativeFieldInfoPtr_extra = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "extra");
			XsdDateTime.NativeFieldInfoPtr_Lzyyyy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lzyyyy");
			XsdDateTime.NativeFieldInfoPtr_Lzyyyy_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lzyyyy_");
			XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lzyyyy_MM");
			XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lzyyyy_MM_");
			XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM_dd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lzyyyy_MM_dd");
			XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM_ddT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lzyyyy_MM_ddT");
			XsdDateTime.NativeFieldInfoPtr_LzHH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "LzHH");
			XsdDateTime.NativeFieldInfoPtr_LzHH_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "LzHH_");
			XsdDateTime.NativeFieldInfoPtr_LzHH_mm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "LzHH_mm");
			XsdDateTime.NativeFieldInfoPtr_LzHH_mm_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "LzHH_mm_");
			XsdDateTime.NativeFieldInfoPtr_LzHH_mm_ss = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "LzHH_mm_ss");
			XsdDateTime.NativeFieldInfoPtr_Lz_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz_");
			XsdDateTime.NativeFieldInfoPtr_Lz_zz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz_zz");
			XsdDateTime.NativeFieldInfoPtr_Lz_zz_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz_zz_");
			XsdDateTime.NativeFieldInfoPtr_Lz_zz_zz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz_zz_zz");
			XsdDateTime.NativeFieldInfoPtr_Lz__ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz__");
			XsdDateTime.NativeFieldInfoPtr_Lz__mm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz__mm");
			XsdDateTime.NativeFieldInfoPtr_Lz__mm_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz__mm_");
			XsdDateTime.NativeFieldInfoPtr_Lz__mm__ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz__mm__");
			XsdDateTime.NativeFieldInfoPtr_Lz__mm_dd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz__mm_dd");
			XsdDateTime.NativeFieldInfoPtr_Lz___ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz___");
			XsdDateTime.NativeFieldInfoPtr_Lz___dd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Lz___dd");
			XsdDateTime.NativeFieldInfoPtr_typeCodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "typeCodes");
			XsdDateTime.NativeMethodInfoPtr__ctor_Public_Void_String_XsdDateTimeFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669764);
			XsdDateTime.NativeMethodInfoPtr__ctor_Private_Void_Parser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669765);
			XsdDateTime.NativeMethodInfoPtr_InitiateXsdDateTime_Private_Void_Parser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669766);
			XsdDateTime.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_String_XsdDateTimeFlags_byref_XsdDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669767);
			XsdDateTime.NativeMethodInfoPtr__ctor_Public_Void_DateTime_XsdDateTimeFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669768);
			XsdDateTime.NativeMethodInfoPtr__ctor_Public_Void_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669769);
			XsdDateTime.NativeMethodInfoPtr__ctor_Public_Void_DateTimeOffset_XsdDateTimeFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669770);
			XsdDateTime.NativeMethodInfoPtr_get_InternalTypeCode_Private_get_DateTimeTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669771);
			XsdDateTime.NativeMethodInfoPtr_get_InternalKind_Private_get_XsdDateTimeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669772);
			XsdDateTime.NativeMethodInfoPtr_get_Year_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669773);
			XsdDateTime.NativeMethodInfoPtr_get_Month_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669774);
			XsdDateTime.NativeMethodInfoPtr_get_Day_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669775);
			XsdDateTime.NativeMethodInfoPtr_get_Hour_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669776);
			XsdDateTime.NativeMethodInfoPtr_get_Minute_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669777);
			XsdDateTime.NativeMethodInfoPtr_get_Second_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669778);
			XsdDateTime.NativeMethodInfoPtr_get_Fraction_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669779);
			XsdDateTime.NativeMethodInfoPtr_get_ZoneHour_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669780);
			XsdDateTime.NativeMethodInfoPtr_get_ZoneMinute_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669781);
			XsdDateTime.NativeMethodInfoPtr_op_Implicit_Public_Static_DateTime_XsdDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669782);
			XsdDateTime.NativeMethodInfoPtr_op_Implicit_Public_Static_DateTimeOffset_XsdDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669783);
			XsdDateTime.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669784);
			XsdDateTime.NativeMethodInfoPtr_PrintDate_Private_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669785);
			XsdDateTime.NativeMethodInfoPtr_PrintTime_Private_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669786);
			XsdDateTime.NativeMethodInfoPtr_PrintZone_Private_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669787);
			XsdDateTime.NativeMethodInfoPtr_IntToCharArray_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669788);
			XsdDateTime.NativeMethodInfoPtr_ShortToCharArray_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, 100669789);
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x00107CCC File Offset: 0x00105ECC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, ref this));
		}

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x06003101 RID: 12545 RVA: 0x00107CE0 File Offset: 0x00105EE0
		// (set) Token: 0x06003102 RID: 12546 RVA: 0x00107CFE File Offset: 0x00105EFE
		public unsafe static int Lzyyyy
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy, (void*)(&value));
			}
		}

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x06003103 RID: 12547 RVA: 0x00107D10 File Offset: 0x00105F10
		// (set) Token: 0x06003104 RID: 12548 RVA: 0x00107D2E File Offset: 0x00105F2E
		public unsafe static int Lzyyyy_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy_, (void*)(&value));
			}
		}

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x06003105 RID: 12549 RVA: 0x00107D40 File Offset: 0x00105F40
		// (set) Token: 0x06003106 RID: 12550 RVA: 0x00107D5E File Offset: 0x00105F5E
		public unsafe static int Lzyyyy_MM
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM, (void*)(&value));
			}
		}

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x06003107 RID: 12551 RVA: 0x00107D70 File Offset: 0x00105F70
		// (set) Token: 0x06003108 RID: 12552 RVA: 0x00107D8E File Offset: 0x00105F8E
		public unsafe static int Lzyyyy_MM_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM_, (void*)(&value));
			}
		}

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x06003109 RID: 12553 RVA: 0x00107DA0 File Offset: 0x00105FA0
		// (set) Token: 0x0600310A RID: 12554 RVA: 0x00107DBE File Offset: 0x00105FBE
		public unsafe static int Lzyyyy_MM_dd
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM_dd, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM_dd, (void*)(&value));
			}
		}

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x0600310B RID: 12555 RVA: 0x00107DD0 File Offset: 0x00105FD0
		// (set) Token: 0x0600310C RID: 12556 RVA: 0x00107DEE File Offset: 0x00105FEE
		public unsafe static int Lzyyyy_MM_ddT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM_ddT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lzyyyy_MM_ddT, (void*)(&value));
			}
		}

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x0600310D RID: 12557 RVA: 0x00107E00 File Offset: 0x00106000
		// (set) Token: 0x0600310E RID: 12558 RVA: 0x00107E1E File Offset: 0x0010601E
		public unsafe static int LzHH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_LzHH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_LzHH, (void*)(&value));
			}
		}

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x0600310F RID: 12559 RVA: 0x00107E30 File Offset: 0x00106030
		// (set) Token: 0x06003110 RID: 12560 RVA: 0x00107E4E File Offset: 0x0010604E
		public unsafe static int LzHH_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_LzHH_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_LzHH_, (void*)(&value));
			}
		}

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x06003111 RID: 12561 RVA: 0x00107E60 File Offset: 0x00106060
		// (set) Token: 0x06003112 RID: 12562 RVA: 0x00107E7E File Offset: 0x0010607E
		public unsafe static int LzHH_mm
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_LzHH_mm, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_LzHH_mm, (void*)(&value));
			}
		}

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x06003113 RID: 12563 RVA: 0x00107E90 File Offset: 0x00106090
		// (set) Token: 0x06003114 RID: 12564 RVA: 0x00107EAE File Offset: 0x001060AE
		public unsafe static int LzHH_mm_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_LzHH_mm_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_LzHH_mm_, (void*)(&value));
			}
		}

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x06003115 RID: 12565 RVA: 0x00107EC0 File Offset: 0x001060C0
		// (set) Token: 0x06003116 RID: 12566 RVA: 0x00107EDE File Offset: 0x001060DE
		public unsafe static int LzHH_mm_ss
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_LzHH_mm_ss, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_LzHH_mm_ss, (void*)(&value));
			}
		}

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x06003117 RID: 12567 RVA: 0x00107EF0 File Offset: 0x001060F0
		// (set) Token: 0x06003118 RID: 12568 RVA: 0x00107F0E File Offset: 0x0010610E
		public unsafe static int Lz_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz_, (void*)(&value));
			}
		}

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x06003119 RID: 12569 RVA: 0x00107F20 File Offset: 0x00106120
		// (set) Token: 0x0600311A RID: 12570 RVA: 0x00107F3E File Offset: 0x0010613E
		public unsafe static int Lz_zz
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz_zz, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz_zz, (void*)(&value));
			}
		}

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x0600311B RID: 12571 RVA: 0x00107F50 File Offset: 0x00106150
		// (set) Token: 0x0600311C RID: 12572 RVA: 0x00107F6E File Offset: 0x0010616E
		public unsafe static int Lz_zz_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz_zz_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz_zz_, (void*)(&value));
			}
		}

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x0600311D RID: 12573 RVA: 0x00107F80 File Offset: 0x00106180
		// (set) Token: 0x0600311E RID: 12574 RVA: 0x00107F9E File Offset: 0x0010619E
		public unsafe static int Lz_zz_zz
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz_zz_zz, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz_zz_zz, (void*)(&value));
			}
		}

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x0600311F RID: 12575 RVA: 0x00107FB0 File Offset: 0x001061B0
		// (set) Token: 0x06003120 RID: 12576 RVA: 0x00107FCE File Offset: 0x001061CE
		public unsafe static int Lz__
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz__, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz__, (void*)(&value));
			}
		}

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x06003121 RID: 12577 RVA: 0x00107FE0 File Offset: 0x001061E0
		// (set) Token: 0x06003122 RID: 12578 RVA: 0x00107FFE File Offset: 0x001061FE
		public unsafe static int Lz__mm
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz__mm, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz__mm, (void*)(&value));
			}
		}

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x06003123 RID: 12579 RVA: 0x00108010 File Offset: 0x00106210
		// (set) Token: 0x06003124 RID: 12580 RVA: 0x0010802E File Offset: 0x0010622E
		public unsafe static int Lz__mm_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz__mm_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz__mm_, (void*)(&value));
			}
		}

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x06003125 RID: 12581 RVA: 0x00108040 File Offset: 0x00106240
		// (set) Token: 0x06003126 RID: 12582 RVA: 0x0010805E File Offset: 0x0010625E
		public unsafe static int Lz__mm__
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz__mm__, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz__mm__, (void*)(&value));
			}
		}

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x06003127 RID: 12583 RVA: 0x00108070 File Offset: 0x00106270
		// (set) Token: 0x06003128 RID: 12584 RVA: 0x0010808E File Offset: 0x0010628E
		public unsafe static int Lz__mm_dd
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz__mm_dd, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz__mm_dd, (void*)(&value));
			}
		}

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x06003129 RID: 12585 RVA: 0x001080A0 File Offset: 0x001062A0
		// (set) Token: 0x0600312A RID: 12586 RVA: 0x001080BE File Offset: 0x001062BE
		public unsafe static int Lz___
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz___, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz___, (void*)(&value));
			}
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x0600312B RID: 12587 RVA: 0x001080D0 File Offset: 0x001062D0
		// (set) Token: 0x0600312C RID: 12588 RVA: 0x001080EE File Offset: 0x001062EE
		public unsafe static int Lz___dd
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_Lz___dd, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_Lz___dd, (void*)(&value));
			}
		}

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x0600312D RID: 12589 RVA: 0x00108100 File Offset: 0x00106300
		// (set) Token: 0x0600312E RID: 12590 RVA: 0x0010812B File Offset: 0x0010632B
		public unsafe static Il2CppStructArray<XmlTypeCode> typeCodes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XsdDateTime.NativeFieldInfoPtr_typeCodes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XmlTypeCode>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XsdDateTime.NativeFieldInfoPtr_typeCodes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400267E RID: 9854
		private static readonly IntPtr NativeFieldInfoPtr_dt;

		// Token: 0x0400267F RID: 9855
		private static readonly IntPtr NativeFieldInfoPtr_extra;

		// Token: 0x04002680 RID: 9856
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy;

		// Token: 0x04002681 RID: 9857
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy_;

		// Token: 0x04002682 RID: 9858
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy_MM;

		// Token: 0x04002683 RID: 9859
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy_MM_;

		// Token: 0x04002684 RID: 9860
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy_MM_dd;

		// Token: 0x04002685 RID: 9861
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy_MM_ddT;

		// Token: 0x04002686 RID: 9862
		private static readonly IntPtr NativeFieldInfoPtr_LzHH;

		// Token: 0x04002687 RID: 9863
		private static readonly IntPtr NativeFieldInfoPtr_LzHH_;

		// Token: 0x04002688 RID: 9864
		private static readonly IntPtr NativeFieldInfoPtr_LzHH_mm;

		// Token: 0x04002689 RID: 9865
		private static readonly IntPtr NativeFieldInfoPtr_LzHH_mm_;

		// Token: 0x0400268A RID: 9866
		private static readonly IntPtr NativeFieldInfoPtr_LzHH_mm_ss;

		// Token: 0x0400268B RID: 9867
		private static readonly IntPtr NativeFieldInfoPtr_Lz_;

		// Token: 0x0400268C RID: 9868
		private static readonly IntPtr NativeFieldInfoPtr_Lz_zz;

		// Token: 0x0400268D RID: 9869
		private static readonly IntPtr NativeFieldInfoPtr_Lz_zz_;

		// Token: 0x0400268E RID: 9870
		private static readonly IntPtr NativeFieldInfoPtr_Lz_zz_zz;

		// Token: 0x0400268F RID: 9871
		private static readonly IntPtr NativeFieldInfoPtr_Lz__;

		// Token: 0x04002690 RID: 9872
		private static readonly IntPtr NativeFieldInfoPtr_Lz__mm;

		// Token: 0x04002691 RID: 9873
		private static readonly IntPtr NativeFieldInfoPtr_Lz__mm_;

		// Token: 0x04002692 RID: 9874
		private static readonly IntPtr NativeFieldInfoPtr_Lz__mm__;

		// Token: 0x04002693 RID: 9875
		private static readonly IntPtr NativeFieldInfoPtr_Lz__mm_dd;

		// Token: 0x04002694 RID: 9876
		private static readonly IntPtr NativeFieldInfoPtr_Lz___;

		// Token: 0x04002695 RID: 9877
		private static readonly IntPtr NativeFieldInfoPtr_Lz___dd;

		// Token: 0x04002696 RID: 9878
		private static readonly IntPtr NativeFieldInfoPtr_typeCodes;

		// Token: 0x04002697 RID: 9879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_XsdDateTimeFlags_0;

		// Token: 0x04002698 RID: 9880
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Parser_0;

		// Token: 0x04002699 RID: 9881
		private static readonly IntPtr NativeMethodInfoPtr_InitiateXsdDateTime_Private_Void_Parser_0;

		// Token: 0x0400269A RID: 9882
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_String_XsdDateTimeFlags_byref_XsdDateTime_0;

		// Token: 0x0400269B RID: 9883
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DateTime_XsdDateTimeFlags_0;

		// Token: 0x0400269C RID: 9884
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DateTimeOffset_0;

		// Token: 0x0400269D RID: 9885
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DateTimeOffset_XsdDateTimeFlags_0;

		// Token: 0x0400269E RID: 9886
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalTypeCode_Private_get_DateTimeTypeCode_0;

		// Token: 0x0400269F RID: 9887
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalKind_Private_get_XsdDateTimeKind_0;

		// Token: 0x040026A0 RID: 9888
		private static readonly IntPtr NativeMethodInfoPtr_get_Year_Public_get_Int32_0;

		// Token: 0x040026A1 RID: 9889
		private static readonly IntPtr NativeMethodInfoPtr_get_Month_Public_get_Int32_0;

		// Token: 0x040026A2 RID: 9890
		private static readonly IntPtr NativeMethodInfoPtr_get_Day_Public_get_Int32_0;

		// Token: 0x040026A3 RID: 9891
		private static readonly IntPtr NativeMethodInfoPtr_get_Hour_Public_get_Int32_0;

		// Token: 0x040026A4 RID: 9892
		private static readonly IntPtr NativeMethodInfoPtr_get_Minute_Public_get_Int32_0;

		// Token: 0x040026A5 RID: 9893
		private static readonly IntPtr NativeMethodInfoPtr_get_Second_Public_get_Int32_0;

		// Token: 0x040026A6 RID: 9894
		private static readonly IntPtr NativeMethodInfoPtr_get_Fraction_Public_get_Int32_0;

		// Token: 0x040026A7 RID: 9895
		private static readonly IntPtr NativeMethodInfoPtr_get_ZoneHour_Public_get_Int32_0;

		// Token: 0x040026A8 RID: 9896
		private static readonly IntPtr NativeMethodInfoPtr_get_ZoneMinute_Public_get_Int32_0;

		// Token: 0x040026A9 RID: 9897
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_DateTime_XsdDateTime_0;

		// Token: 0x040026AA RID: 9898
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_DateTimeOffset_XsdDateTime_0;

		// Token: 0x040026AB RID: 9899
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040026AC RID: 9900
		private static readonly IntPtr NativeMethodInfoPtr_PrintDate_Private_Void_StringBuilder_0;

		// Token: 0x040026AD RID: 9901
		private static readonly IntPtr NativeMethodInfoPtr_PrintTime_Private_Void_StringBuilder_0;

		// Token: 0x040026AE RID: 9902
		private static readonly IntPtr NativeMethodInfoPtr_PrintZone_Private_Void_StringBuilder_0;

		// Token: 0x040026AF RID: 9903
		private static readonly IntPtr NativeMethodInfoPtr_IntToCharArray_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_Int32_0;

		// Token: 0x040026B0 RID: 9904
		private static readonly IntPtr NativeMethodInfoPtr_ShortToCharArray_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040026B1 RID: 9905
		[FieldOffset(0)]
		public DateTime dt;

		// Token: 0x040026B2 RID: 9906
		[FieldOffset(8)]
		public uint extra;

		// Token: 0x0200026F RID: 623
		public enum DateTimeTypeCode
		{
			// Token: 0x040026B4 RID: 9908
			DateTime,
			// Token: 0x040026B5 RID: 9909
			Time,
			// Token: 0x040026B6 RID: 9910
			Date,
			// Token: 0x040026B7 RID: 9911
			GYearMonth,
			// Token: 0x040026B8 RID: 9912
			GYear,
			// Token: 0x040026B9 RID: 9913
			GMonthDay,
			// Token: 0x040026BA RID: 9914
			GDay,
			// Token: 0x040026BB RID: 9915
			GMonth,
			// Token: 0x040026BC RID: 9916
			XdrDateTime
		}

		// Token: 0x02000270 RID: 624
		public enum XsdDateTimeKind
		{
			// Token: 0x040026BE RID: 9918
			Unspecified,
			// Token: 0x040026BF RID: 9919
			Zulu,
			// Token: 0x040026C0 RID: 9920
			LocalWestOfZulu,
			// Token: 0x040026C1 RID: 9921
			LocalEastOfZulu
		}

		// Token: 0x02000271 RID: 625
		public sealed class Parser : ValueType
		{
			// Token: 0x0600312F RID: 12591 RVA: 0x00108140 File Offset: 0x00106340
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 557465, RefRangeEnd = 557467, XrefRangeStart = 557431, XrefRangeEnd = 557465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Parse(string text, XsdDateTimeFlags kinds)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kinds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.Parser.NativeMethodInfoPtr_Parse_Public_Boolean_String_XsdDateTimeFlags_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06003130 RID: 12592 RVA: 0x001081C0 File Offset: 0x001063C0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 557502, RefRangeEnd = 557503, XrefRangeStart = 557467, XrefRangeEnd = 557502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseDate(int start)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref start;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.Parser.NativeMethodInfoPtr_ParseDate_Private_Boolean_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003131 RID: 12593 RVA: 0x00108228 File Offset: 0x00106428
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557503, XrefRangeEnd = 557510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseTimeAndZoneAndWhitespace(int start)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref start;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.Parser.NativeMethodInfoPtr_ParseTimeAndZoneAndWhitespace_Private_Boolean_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003132 RID: 12594 RVA: 0x00108290 File Offset: 0x00106490
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 557510, XrefRangeEnd = 557514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseTimeAndWhitespace(int start)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref start;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.Parser.NativeMethodInfoPtr_ParseTimeAndWhitespace_Private_Boolean_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003133 RID: 12595 RVA: 0x001082F8 File Offset: 0x001064F8
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 557558, RefRangeEnd = 557561, XrefRangeStart = 557514, XrefRangeEnd = 557558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseTime(ref int start)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &start;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.Parser.NativeMethodInfoPtr_ParseTime_Private_Boolean_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003134 RID: 12596 RVA: 0x00108360 File Offset: 0x00106560
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 557595, RefRangeEnd = 557597, XrefRangeStart = 557561, XrefRangeEnd = 557595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ParseZoneAndWhitespace(int start)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref start;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.Parser.NativeMethodInfoPtr_ParseZoneAndWhitespace_Private_Boolean_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003135 RID: 12597 RVA: 0x001083C8 File Offset: 0x001065C8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 557602, RefRangeEnd = 557603, XrefRangeStart = 557597, XrefRangeEnd = 557602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Parse4Dig(int start, ref int num)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref start;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &num;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.Parser.NativeMethodInfoPtr_Parse4Dig_Private_Boolean_Int32_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06003136 RID: 12598 RVA: 0x00108444 File Offset: 0x00106644
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 557606, RefRangeEnd = 557611, XrefRangeStart = 557603, XrefRangeEnd = 557606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Parse2Dig(int start, ref int num)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref start;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &num;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.Parser.NativeMethodInfoPtr_Parse2Dig_Private_Boolean_Int32_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06003137 RID: 12599 RVA: 0x001084C0 File Offset: 0x001066C0
			[CallerCount(0)]
			public unsafe bool ParseChar(int start, char ch)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref start;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.Parser.NativeMethodInfoPtr_ParseChar_Private_Boolean_Int32_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06003138 RID: 12600 RVA: 0x0010853C File Offset: 0x0010673C
			[CallerCount(0)]
			public unsafe static bool Test(XsdDateTimeFlags left, XsdDateTimeFlags right)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref left;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XsdDateTime.Parser.NativeMethodInfoPtr_Test_Private_Static_Boolean_XsdDateTimeFlags_XsdDateTimeFlags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06003139 RID: 12601 RVA: 0x001085A4 File Offset: 0x001067A4
			// Note: this type is marked as 'beforefieldinit'.
			static Parser()
			{
				Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XsdDateTime>.NativeClassPtr, "Parser");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr);
				XsdDateTime.Parser.NativeFieldInfoPtr_typeCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "typeCode");
				XsdDateTime.Parser.NativeFieldInfoPtr_year = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "year");
				XsdDateTime.Parser.NativeFieldInfoPtr_month = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "month");
				XsdDateTime.Parser.NativeFieldInfoPtr_day = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "day");
				XsdDateTime.Parser.NativeFieldInfoPtr_hour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "hour");
				XsdDateTime.Parser.NativeFieldInfoPtr_minute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "minute");
				XsdDateTime.Parser.NativeFieldInfoPtr_second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "second");
				XsdDateTime.Parser.NativeFieldInfoPtr_fraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "fraction");
				XsdDateTime.Parser.NativeFieldInfoPtr_kind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "kind");
				XsdDateTime.Parser.NativeFieldInfoPtr_zoneHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "zoneHour");
				XsdDateTime.Parser.NativeFieldInfoPtr_zoneMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "zoneMinute");
				XsdDateTime.Parser.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "text");
				XsdDateTime.Parser.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "length");
				XsdDateTime.Parser.NativeFieldInfoPtr_Power10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, "Power10");
				XsdDateTime.Parser.NativeMethodInfoPtr_Parse_Public_Boolean_String_XsdDateTimeFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, 100669791);
				XsdDateTime.Parser.NativeMethodInfoPtr_ParseDate_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, 100669792);
				XsdDateTime.Parser.NativeMethodInfoPtr_ParseTimeAndZoneAndWhitespace_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, 100669793);
				XsdDateTime.Parser.NativeMethodInfoPtr_ParseTimeAndWhitespace_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, 100669794);
				XsdDateTime.Parser.NativeMethodInfoPtr_ParseTime_Private_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, 100669795);
				XsdDateTime.Parser.NativeMethodInfoPtr_ParseZoneAndWhitespace_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, 100669796);
				XsdDateTime.Parser.NativeMethodInfoPtr_Parse4Dig_Private_Boolean_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, 100669797);
				XsdDateTime.Parser.NativeMethodInfoPtr_Parse2Dig_Private_Boolean_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, 100669798);
				XsdDateTime.Parser.NativeMethodInfoPtr_ParseChar_Private_Boolean_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, 100669799);
				XsdDateTime.Parser.NativeMethodInfoPtr_Test_Private_Static_Boolean_XsdDateTimeFlags_XsdDateTimeFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr, 100669800);
			}

			// Token: 0x0600313A RID: 12602 RVA: 0x0000A113 File Offset: 0x00008313
			public Parser(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600313B RID: 12603 RVA: 0x001087AF File Offset: 0x001069AF
			public Parser()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XsdDateTime.Parser>.NativeClassPtr))
			{
			}

			// Token: 0x17001047 RID: 4167
			// (get) Token: 0x0600313C RID: 12604 RVA: 0x001087C4 File Offset: 0x001069C4
			// (set) Token: 0x0600313D RID: 12605 RVA: 0x001087EC File Offset: 0x001069EC
			public unsafe XsdDateTime.DateTimeTypeCode typeCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_typeCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_typeCode)) = value;
				}
			}

			// Token: 0x17001048 RID: 4168
			// (get) Token: 0x0600313E RID: 12606 RVA: 0x00108810 File Offset: 0x00106A10
			// (set) Token: 0x0600313F RID: 12607 RVA: 0x00108838 File Offset: 0x00106A38
			public unsafe int year
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_year);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_year)) = value;
				}
			}

			// Token: 0x17001049 RID: 4169
			// (get) Token: 0x06003140 RID: 12608 RVA: 0x0010885C File Offset: 0x00106A5C
			// (set) Token: 0x06003141 RID: 12609 RVA: 0x00108884 File Offset: 0x00106A84
			public unsafe int month
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_month);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_month)) = value;
				}
			}

			// Token: 0x1700104A RID: 4170
			// (get) Token: 0x06003142 RID: 12610 RVA: 0x001088A8 File Offset: 0x00106AA8
			// (set) Token: 0x06003143 RID: 12611 RVA: 0x001088D0 File Offset: 0x00106AD0
			public unsafe int day
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_day);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_day)) = value;
				}
			}

			// Token: 0x1700104B RID: 4171
			// (get) Token: 0x06003144 RID: 12612 RVA: 0x001088F4 File Offset: 0x00106AF4
			// (set) Token: 0x06003145 RID: 12613 RVA: 0x0010891C File Offset: 0x00106B1C
			public unsafe int hour
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_hour);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_hour)) = value;
				}
			}

			// Token: 0x1700104C RID: 4172
			// (get) Token: 0x06003146 RID: 12614 RVA: 0x00108940 File Offset: 0x00106B40
			// (set) Token: 0x06003147 RID: 12615 RVA: 0x00108968 File Offset: 0x00106B68
			public unsafe int minute
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_minute);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_minute)) = value;
				}
			}

			// Token: 0x1700104D RID: 4173
			// (get) Token: 0x06003148 RID: 12616 RVA: 0x0010898C File Offset: 0x00106B8C
			// (set) Token: 0x06003149 RID: 12617 RVA: 0x001089B4 File Offset: 0x00106BB4
			public unsafe int second
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_second);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_second)) = value;
				}
			}

			// Token: 0x1700104E RID: 4174
			// (get) Token: 0x0600314A RID: 12618 RVA: 0x001089D8 File Offset: 0x00106BD8
			// (set) Token: 0x0600314B RID: 12619 RVA: 0x00108A00 File Offset: 0x00106C00
			public unsafe int fraction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_fraction);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_fraction)) = value;
				}
			}

			// Token: 0x1700104F RID: 4175
			// (get) Token: 0x0600314C RID: 12620 RVA: 0x00108A24 File Offset: 0x00106C24
			// (set) Token: 0x0600314D RID: 12621 RVA: 0x00108A4C File Offset: 0x00106C4C
			public unsafe XsdDateTime.XsdDateTimeKind kind
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_kind);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_kind)) = value;
				}
			}

			// Token: 0x17001050 RID: 4176
			// (get) Token: 0x0600314E RID: 12622 RVA: 0x00108A70 File Offset: 0x00106C70
			// (set) Token: 0x0600314F RID: 12623 RVA: 0x00108A98 File Offset: 0x00106C98
			public unsafe int zoneHour
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_zoneHour);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_zoneHour)) = value;
				}
			}

			// Token: 0x17001051 RID: 4177
			// (get) Token: 0x06003150 RID: 12624 RVA: 0x00108ABC File Offset: 0x00106CBC
			// (set) Token: 0x06003151 RID: 12625 RVA: 0x00108AE4 File Offset: 0x00106CE4
			public unsafe int zoneMinute
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_zoneMinute);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_zoneMinute)) = value;
				}
			}

			// Token: 0x17001052 RID: 4178
			// (get) Token: 0x06003152 RID: 12626 RVA: 0x00108B08 File Offset: 0x00106D08
			// (set) Token: 0x06003153 RID: 12627 RVA: 0x00108B31 File Offset: 0x00106D31
			public unsafe string text
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_text);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17001053 RID: 4179
			// (get) Token: 0x06003154 RID: 12628 RVA: 0x00108B58 File Offset: 0x00106D58
			// (set) Token: 0x06003155 RID: 12629 RVA: 0x00108B80 File Offset: 0x00106D80
			public unsafe int length
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_length);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XsdDateTime.Parser.NativeFieldInfoPtr_length)) = value;
				}
			}

			// Token: 0x17001054 RID: 4180
			// (get) Token: 0x06003156 RID: 12630 RVA: 0x00108BA4 File Offset: 0x00106DA4
			// (set) Token: 0x06003157 RID: 12631 RVA: 0x00108BCF File Offset: 0x00106DCF
			public unsafe static Il2CppStructArray<int> Power10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XsdDateTime.Parser.NativeFieldInfoPtr_Power10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XsdDateTime.Parser.NativeFieldInfoPtr_Power10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040026C2 RID: 9922
			private static readonly IntPtr NativeFieldInfoPtr_typeCode;

			// Token: 0x040026C3 RID: 9923
			private static readonly IntPtr NativeFieldInfoPtr_year;

			// Token: 0x040026C4 RID: 9924
			private static readonly IntPtr NativeFieldInfoPtr_month;

			// Token: 0x040026C5 RID: 9925
			private static readonly IntPtr NativeFieldInfoPtr_day;

			// Token: 0x040026C6 RID: 9926
			private static readonly IntPtr NativeFieldInfoPtr_hour;

			// Token: 0x040026C7 RID: 9927
			private static readonly IntPtr NativeFieldInfoPtr_minute;

			// Token: 0x040026C8 RID: 9928
			private static readonly IntPtr NativeFieldInfoPtr_second;

			// Token: 0x040026C9 RID: 9929
			private static readonly IntPtr NativeFieldInfoPtr_fraction;

			// Token: 0x040026CA RID: 9930
			private static readonly IntPtr NativeFieldInfoPtr_kind;

			// Token: 0x040026CB RID: 9931
			private static readonly IntPtr NativeFieldInfoPtr_zoneHour;

			// Token: 0x040026CC RID: 9932
			private static readonly IntPtr NativeFieldInfoPtr_zoneMinute;

			// Token: 0x040026CD RID: 9933
			private static readonly IntPtr NativeFieldInfoPtr_text;

			// Token: 0x040026CE RID: 9934
			private static readonly IntPtr NativeFieldInfoPtr_length;

			// Token: 0x040026CF RID: 9935
			private static readonly IntPtr NativeFieldInfoPtr_Power10;

			// Token: 0x040026D0 RID: 9936
			private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Boolean_String_XsdDateTimeFlags_0;

			// Token: 0x040026D1 RID: 9937
			private static readonly IntPtr NativeMethodInfoPtr_ParseDate_Private_Boolean_Int32_0;

			// Token: 0x040026D2 RID: 9938
			private static readonly IntPtr NativeMethodInfoPtr_ParseTimeAndZoneAndWhitespace_Private_Boolean_Int32_0;

			// Token: 0x040026D3 RID: 9939
			private static readonly IntPtr NativeMethodInfoPtr_ParseTimeAndWhitespace_Private_Boolean_Int32_0;

			// Token: 0x040026D4 RID: 9940
			private static readonly IntPtr NativeMethodInfoPtr_ParseTime_Private_Boolean_byref_Int32_0;

			// Token: 0x040026D5 RID: 9941
			private static readonly IntPtr NativeMethodInfoPtr_ParseZoneAndWhitespace_Private_Boolean_Int32_0;

			// Token: 0x040026D6 RID: 9942
			private static readonly IntPtr NativeMethodInfoPtr_Parse4Dig_Private_Boolean_Int32_byref_Int32_0;

			// Token: 0x040026D7 RID: 9943
			private static readonly IntPtr NativeMethodInfoPtr_Parse2Dig_Private_Boolean_Int32_byref_Int32_0;

			// Token: 0x040026D8 RID: 9944
			private static readonly IntPtr NativeMethodInfoPtr_ParseChar_Private_Boolean_Int32_Char_0;

			// Token: 0x040026D9 RID: 9945
			private static readonly IntPtr NativeMethodInfoPtr_Test_Private_Static_Boolean_XsdDateTimeFlags_XsdDateTimeFlags_0;
		}
	}
}
