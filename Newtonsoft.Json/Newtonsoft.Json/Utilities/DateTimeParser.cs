using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000059 RID: 89
	public sealed class DateTimeParser : ValueType
	{
		// Token: 0x06000475 RID: 1141 RVA: 0x00019748 File Offset: 0x00017948
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883315, RefRangeEnd = 883317, XrefRangeStart = 883303, XrefRangeEnd = 883315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Parse(Il2CppStructArray<char> text, int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParser.NativeMethodInfoPtr_Parse_Public_Boolean_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x000197DC File Offset: 0x000179DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883335, RefRangeEnd = 883336, XrefRangeStart = 883317, XrefRangeEnd = 883335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseDate(int start)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParser.NativeMethodInfoPtr_ParseDate_Private_Boolean_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00019844 File Offset: 0x00017A44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883340, RefRangeEnd = 883341, XrefRangeStart = 883336, XrefRangeEnd = 883340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseTimeAndZoneAndWhitespace(int start)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParser.NativeMethodInfoPtr_ParseTimeAndZoneAndWhitespace_Private_Boolean_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000198AC File Offset: 0x00017AAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883360, RefRangeEnd = 883361, XrefRangeStart = 883341, XrefRangeEnd = 883360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseTime(ref int start)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &start;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParser.NativeMethodInfoPtr_ParseTime_Private_Boolean_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00019914 File Offset: 0x00017B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 883361, XrefRangeEnd = 883379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseZone(int start)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParser.NativeMethodInfoPtr_ParseZone_Private_Boolean_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001997C File Offset: 0x00017B7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883379, RefRangeEnd = 883380, XrefRangeStart = 883379, XrefRangeEnd = 883379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Parse4Digit(int start, out int num)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParser.NativeMethodInfoPtr_Parse4Digit_Private_Boolean_Int32_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000199F8 File Offset: 0x00017BF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883380, RefRangeEnd = 883381, XrefRangeStart = 883380, XrefRangeEnd = 883380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Parse2Digit(int start, out int num)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParser.NativeMethodInfoPtr_Parse2Digit_Private_Boolean_Int32_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00019A74 File Offset: 0x00017C74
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParser.NativeMethodInfoPtr_ParseChar_Private_Boolean_Int32_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00019AF0 File Offset: 0x00017CF0
		// Note: this type is marked as 'beforefieldinit'.
		static DateTimeParser()
		{
			Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "DateTimeParser");
			DateTimeParser.NativeFieldInfoPtr_Year = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Year");
			DateTimeParser.NativeFieldInfoPtr_Month = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Month");
			DateTimeParser.NativeFieldInfoPtr_Day = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Day");
			DateTimeParser.NativeFieldInfoPtr_Hour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Hour");
			DateTimeParser.NativeFieldInfoPtr_Minute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Minute");
			DateTimeParser.NativeFieldInfoPtr_Second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Second");
			DateTimeParser.NativeFieldInfoPtr_Fraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Fraction");
			DateTimeParser.NativeFieldInfoPtr_ZoneHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "ZoneHour");
			DateTimeParser.NativeFieldInfoPtr_ZoneMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "ZoneMinute");
			DateTimeParser.NativeFieldInfoPtr_Zone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Zone");
			DateTimeParser.NativeFieldInfoPtr__text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "_text");
			DateTimeParser.NativeFieldInfoPtr__end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "_end");
			DateTimeParser.NativeFieldInfoPtr_Power10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Power10");
			DateTimeParser.NativeFieldInfoPtr_Lzyyyy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Lzyyyy");
			DateTimeParser.NativeFieldInfoPtr_Lzyyyy_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Lzyyyy_");
			DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Lzyyyy_MM");
			DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Lzyyyy_MM_");
			DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM_dd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Lzyyyy_MM_dd");
			DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM_ddT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Lzyyyy_MM_ddT");
			DateTimeParser.NativeFieldInfoPtr_LzHH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "LzHH");
			DateTimeParser.NativeFieldInfoPtr_LzHH_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "LzHH_");
			DateTimeParser.NativeFieldInfoPtr_LzHH_mm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "LzHH_mm");
			DateTimeParser.NativeFieldInfoPtr_LzHH_mm_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "LzHH_mm_");
			DateTimeParser.NativeFieldInfoPtr_LzHH_mm_ss = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "LzHH_mm_ss");
			DateTimeParser.NativeFieldInfoPtr_Lz_ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Lz_");
			DateTimeParser.NativeFieldInfoPtr_Lz_zz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, "Lz_zz");
			DateTimeParser.NativeMethodInfoPtr_Parse_Public_Boolean_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, 100663887);
			DateTimeParser.NativeMethodInfoPtr_ParseDate_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, 100663888);
			DateTimeParser.NativeMethodInfoPtr_ParseTimeAndZoneAndWhitespace_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, 100663889);
			DateTimeParser.NativeMethodInfoPtr_ParseTime_Private_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, 100663890);
			DateTimeParser.NativeMethodInfoPtr_ParseZone_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, 100663891);
			DateTimeParser.NativeMethodInfoPtr_Parse4Digit_Private_Boolean_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, 100663892);
			DateTimeParser.NativeMethodInfoPtr_Parse2Digit_Private_Boolean_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, 100663893);
			DateTimeParser.NativeMethodInfoPtr_ParseChar_Private_Boolean_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr, 100663894);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00005830 File Offset: 0x00003A30
		public DateTimeParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00019DBE File Offset: 0x00017FBE
		public DateTimeParser()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DateTimeParser>.NativeClassPtr))
		{
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00019DD0 File Offset: 0x00017FD0
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x00019DF8 File Offset: 0x00017FF8
		public unsafe int Year
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Year);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Year)) = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x00019E1C File Offset: 0x0001801C
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x00019E44 File Offset: 0x00018044
		public unsafe int Month
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Month);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Month)) = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00019E68 File Offset: 0x00018068
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x00019E90 File Offset: 0x00018090
		public unsafe int Day
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Day);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Day)) = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00019EB4 File Offset: 0x000180B4
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x00019EDC File Offset: 0x000180DC
		public unsafe int Hour
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Hour);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Hour)) = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00019F00 File Offset: 0x00018100
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x00019F28 File Offset: 0x00018128
		public unsafe int Minute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Minute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Minute)) = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00019F4C File Offset: 0x0001814C
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x00019F74 File Offset: 0x00018174
		public unsafe int Second
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Second);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Second)) = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00019F98 File Offset: 0x00018198
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x00019FC0 File Offset: 0x000181C0
		public unsafe int Fraction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Fraction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Fraction)) = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00019FE4 File Offset: 0x000181E4
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x0001A00C File Offset: 0x0001820C
		public unsafe int ZoneHour
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_ZoneHour);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_ZoneHour)) = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0001A030 File Offset: 0x00018230
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x0001A058 File Offset: 0x00018258
		public unsafe int ZoneMinute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_ZoneMinute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_ZoneMinute)) = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0001A07C File Offset: 0x0001827C
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x0001A0A4 File Offset: 0x000182A4
		public unsafe ParserTimeZone Zone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Zone);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr_Zone)) = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0001A0C8 File Offset: 0x000182C8
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x0001A0FC File Offset: 0x000182FC
		public unsafe Il2CppStructArray<char> _text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr__text);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr__text), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0001A124 File Offset: 0x00018324
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0001A14C File Offset: 0x0001834C
		public unsafe int _end
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr__end);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeParser.NativeFieldInfoPtr__end)) = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0001A170 File Offset: 0x00018370
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x0001A19B File Offset: 0x0001839B
		public unsafe static Il2CppStructArray<int> Power10
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_Power10, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_Power10, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0001A1B0 File Offset: 0x000183B0
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x0001A1CE File Offset: 0x000183CE
		public unsafe static int Lzyyyy
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy, (void*)(&value));
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0001A1E0 File Offset: 0x000183E0
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0001A1FE File Offset: 0x000183FE
		public unsafe static int Lzyyyy_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy_, (void*)(&value));
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0001A210 File Offset: 0x00018410
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x0001A22E File Offset: 0x0001842E
		public unsafe static int Lzyyyy_MM
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM, (void*)(&value));
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0001A240 File Offset: 0x00018440
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x0001A25E File Offset: 0x0001845E
		public unsafe static int Lzyyyy_MM_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM_, (void*)(&value));
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0001A270 File Offset: 0x00018470
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x0001A28E File Offset: 0x0001848E
		public unsafe static int Lzyyyy_MM_dd
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM_dd, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM_dd, (void*)(&value));
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0001A2A0 File Offset: 0x000184A0
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x0001A2BE File Offset: 0x000184BE
		public unsafe static int Lzyyyy_MM_ddT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM_ddT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_Lzyyyy_MM_ddT, (void*)(&value));
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0001A2D0 File Offset: 0x000184D0
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x0001A2EE File Offset: 0x000184EE
		public unsafe static int LzHH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_LzHH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_LzHH, (void*)(&value));
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0001A300 File Offset: 0x00018500
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x0001A31E File Offset: 0x0001851E
		public unsafe static int LzHH_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_LzHH_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_LzHH_, (void*)(&value));
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0001A330 File Offset: 0x00018530
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x0001A34E File Offset: 0x0001854E
		public unsafe static int LzHH_mm
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_LzHH_mm, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_LzHH_mm, (void*)(&value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0001A360 File Offset: 0x00018560
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x0001A37E File Offset: 0x0001857E
		public unsafe static int LzHH_mm_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_LzHH_mm_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_LzHH_mm_, (void*)(&value));
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0001A390 File Offset: 0x00018590
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x0001A3AE File Offset: 0x000185AE
		public unsafe static int LzHH_mm_ss
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_LzHH_mm_ss, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_LzHH_mm_ss, (void*)(&value));
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0001A3C0 File Offset: 0x000185C0
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x0001A3DE File Offset: 0x000185DE
		public unsafe static int Lz_
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_Lz_, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_Lz_, (void*)(&value));
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0001A3F0 File Offset: 0x000185F0
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x0001A40E File Offset: 0x0001860E
		public unsafe static int Lz_zz
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParser.NativeFieldInfoPtr_Lz_zz, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParser.NativeFieldInfoPtr_Lz_zz, (void*)(&value));
			}
		}

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeFieldInfoPtr_Year;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeFieldInfoPtr_Month;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeFieldInfoPtr_Day;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeFieldInfoPtr_Hour;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeFieldInfoPtr_Minute;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeFieldInfoPtr_Second;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeFieldInfoPtr_Fraction;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeFieldInfoPtr_ZoneHour;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeFieldInfoPtr_ZoneMinute;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeFieldInfoPtr_Zone;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeFieldInfoPtr__text;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeFieldInfoPtr__end;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeFieldInfoPtr_Power10;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy_;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy_MM;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy_MM_;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy_MM_dd;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeFieldInfoPtr_Lzyyyy_MM_ddT;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeFieldInfoPtr_LzHH;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeFieldInfoPtr_LzHH_;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeFieldInfoPtr_LzHH_mm;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeFieldInfoPtr_LzHH_mm_;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeFieldInfoPtr_LzHH_mm_ss;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeFieldInfoPtr_Lz_;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeFieldInfoPtr_Lz_zz;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Boolean_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_ParseDate_Private_Boolean_Int32_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_ParseTimeAndZoneAndWhitespace_Private_Boolean_Int32_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_ParseTime_Private_Boolean_byref_Int32_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_ParseZone_Private_Boolean_Int32_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr_Parse4Digit_Private_Boolean_Int32_byref_Int32_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_Parse2Digit_Private_Boolean_Int32_byref_Int32_0;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeMethodInfoPtr_ParseChar_Private_Boolean_Int32_Char_0;
	}
}
