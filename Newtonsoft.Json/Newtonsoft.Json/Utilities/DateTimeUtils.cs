using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Globalization;
using Il2CppSystem.IO;
using Il2CppSystem.Xml;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200005A RID: 90
	public static class DateTimeUtils : Object
	{
		// Token: 0x060004B4 RID: 1204 RVA: 0x0001A420 File Offset: 0x00018620
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 883387, RefRangeEnd = 883391, XrefRangeStart = 883381, XrefRangeEnd = 883387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan GetUtcOffset(this DateTime d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_GetUtcOffset_Public_Static_TimeSpan_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0001A474 File Offset: 0x00018674
		[CallerCount(0)]
		public unsafe static XmlDateTimeSerializationMode ToSerializationMode(DateTimeKind kind)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_ToSerializationMode_Public_Static_XmlDateTimeSerializationMode_DateTimeKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001A4C8 File Offset: 0x000186C8
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 883398, RefRangeEnd = 883407, XrefRangeStart = 883391, XrefRangeEnd = 883398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime EnsureDateTime(DateTime value, DateTimeZoneHandling timeZone)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeZone;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_EnsureDateTime_Internal_Static_DateTime_DateTime_DateTimeZoneHandling_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001A530 File Offset: 0x00018730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 883407, XrefRangeEnd = 883411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime SwitchToLocalTime(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_SwitchToLocalTime_Private_Static_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0001A584 File Offset: 0x00018784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 883411, XrefRangeEnd = 883418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime SwitchToUtcTime(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_SwitchToUtcTime_Private_Static_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001A5D8 File Offset: 0x000187D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 883418, XrefRangeEnd = 883431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToUniversalTicks(DateTime dateTime)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_ToUniversalTicks_Private_Static_Int64_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001A62C File Offset: 0x0001882C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 883449, RefRangeEnd = 883453, XrefRangeStart = 883431, XrefRangeEnd = 883449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToUniversalTicks(DateTime dateTime, TimeSpan offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_ToUniversalTicks_Private_Static_Int64_DateTime_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001A694 File Offset: 0x00018894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 883453, XrefRangeEnd = 883461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, TimeSpan offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_ConvertDateTimeToJavaScriptTicks_Internal_Static_Int64_DateTime_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0001A6FC File Offset: 0x000188FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883465, RefRangeEnd = 883466, XrefRangeStart = 883461, XrefRangeEnd = 883465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_ConvertDateTimeToJavaScriptTicks_Internal_Static_Int64_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001A750 File Offset: 0x00018950
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883496, RefRangeEnd = 883497, XrefRangeStart = 883466, XrefRangeEnd = 883496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ConvertDateTimeToJavaScriptTicks(DateTime dateTime, bool convertToUtc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref convertToUtc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_ConvertDateTimeToJavaScriptTicks_Internal_Static_Int64_DateTime_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001A7B8 File Offset: 0x000189B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 883497, XrefRangeEnd = 883501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long UniversalTicksToJavaScriptTicks(long universalTicks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref universalTicks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_UniversalTicksToJavaScriptTicks_Private_Static_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001A80C File Offset: 0x00018A0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 883506, RefRangeEnd = 883509, XrefRangeStart = 883501, XrefRangeEnd = 883506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ConvertJavaScriptTicksToDateTime(long javaScriptTicks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref javaScriptTicks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_ConvertJavaScriptTicksToDateTime_Internal_Static_DateTime_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001A860 File Offset: 0x00018A60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883577, RefRangeEnd = 883578, XrefRangeStart = 883509, XrefRangeEnd = 883577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseDateTimeIso(StringReference text, DateTimeZoneHandling dateTimeZoneHandling, out DateTime dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(text));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeZoneHandling;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeIso_Internal_Static_Boolean_StringReference_DateTimeZoneHandling_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001A8E4 File Offset: 0x00018AE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883610, RefRangeEnd = 883612, XrefRangeStart = 883578, XrefRangeEnd = 883610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseDateTimeOffsetIso(StringReference text, out DateTimeOffset dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(text));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeOffsetIso_Internal_Static_Boolean_StringReference_byref_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001A958 File Offset: 0x00018B58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883621, RefRangeEnd = 883623, XrefRangeStart = 883612, XrefRangeEnd = 883621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime CreateDateTime(DateTimeParser dateTimeParser)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(dateTimeParser));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_CreateDateTime_Private_Static_DateTime_DateTimeParser_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0001A9B8 File Offset: 0x00018BB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883650, RefRangeEnd = 883651, XrefRangeStart = 883623, XrefRangeEnd = 883650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseDateTime(StringReference s, DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, CultureInfo culture, out DateTime dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeZoneHandling;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dateFormatString);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseDateTime_Internal_Static_Boolean_StringReference_DateTimeZoneHandling_String_CultureInfo_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0001AA6C File Offset: 0x00018C6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 883674, RefRangeEnd = 883677, XrefRangeStart = 883651, XrefRangeEnd = 883674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseDateTime(string s, DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, CultureInfo culture, out DateTime dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeZoneHandling;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dateFormatString);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseDateTime_Internal_Static_Boolean_String_DateTimeZoneHandling_String_CultureInfo_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001AB1C File Offset: 0x00018D1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883704, RefRangeEnd = 883705, XrefRangeStart = 883677, XrefRangeEnd = 883704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseDateTimeOffset(StringReference s, string dateFormatString, CultureInfo culture, out DateTimeOffset dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dateFormatString);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeOffset_Internal_Static_Boolean_StringReference_String_CultureInfo_byref_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001ABC0 File Offset: 0x00018DC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883744, RefRangeEnd = 883746, XrefRangeStart = 883705, XrefRangeEnd = 883744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseDateTimeOffset(string s, string dateFormatString, CultureInfo culture, out DateTimeOffset dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dateFormatString);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeOffset_Internal_Static_Boolean_String_String_CultureInfo_byref_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001AC5C File Offset: 0x00018E5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883769, RefRangeEnd = 883771, XrefRangeStart = 883746, XrefRangeEnd = 883769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseMicrosoftDate(StringReference text, out long ticks, out TimeSpan offset, out DateTimeKind kind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(text));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ticks;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseMicrosoftDate_Private_Static_Boolean_StringReference_byref_Int64_byref_TimeSpan_byref_DateTimeKind_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001ACF8 File Offset: 0x00018EF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883791, RefRangeEnd = 883792, XrefRangeStart = 883771, XrefRangeEnd = 883791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseDateTimeMicrosoft(StringReference text, DateTimeZoneHandling dateTimeZoneHandling, out DateTime dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(text));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeZoneHandling;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeMicrosoft_Private_Static_Boolean_StringReference_DateTimeZoneHandling_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001AD7C File Offset: 0x00018F7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883801, RefRangeEnd = 883802, XrefRangeStart = 883792, XrefRangeEnd = 883801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseDateTimeExact(string text, DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, CultureInfo culture, out DateTime dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeZoneHandling;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dateFormatString);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeExact_Private_Static_Boolean_String_DateTimeZoneHandling_String_CultureInfo_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001AE2C File Offset: 0x0001902C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883820, RefRangeEnd = 883822, XrefRangeStart = 883802, XrefRangeEnd = 883820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseDateTimeOffsetMicrosoft(StringReference text, out DateTimeOffset dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(text));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeOffsetMicrosoft_Private_Static_Boolean_StringReference_byref_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001AEA0 File Offset: 0x000190A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883827, RefRangeEnd = 883829, XrefRangeStart = 883822, XrefRangeEnd = 883827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseDateTimeOffsetExact(string text, string dateFormatString, CultureInfo culture, out DateTimeOffset dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dateFormatString);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeOffsetExact_Private_Static_Boolean_String_String_CultureInfo_byref_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0001AF3C File Offset: 0x0001913C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883843, RefRangeEnd = 883844, XrefRangeStart = 883829, XrefRangeEnd = 883843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryReadOffset(StringReference offsetText, int startIndex, out TimeSpan offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(offsetText));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_TryReadOffset_Private_Static_Boolean_StringReference_Int32_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001AFC0 File Offset: 0x000191C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 883844, XrefRangeEnd = 883851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteDateTimeString(TextWriter writer, DateTime value, DateFormatHandling format, string formatString, CultureInfo culture)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(formatString);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_WriteDateTimeString_Internal_Static_Void_TextWriter_DateTime_DateFormatHandling_String_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0001B060 File Offset: 0x00019260
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 883905, RefRangeEnd = 883908, XrefRangeStart = 883851, XrefRangeEnd = 883905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WriteDateTimeString(Il2CppStructArray<char> chars, int start, DateTime value, Nullable<TimeSpan> offset, DateTimeKind kind, DateFormatHandling format)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(offset));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_WriteDateTimeString_Internal_Static_Int32_Il2CppStructArray_1_Char_Int32_DateTime_Nullable_1_TimeSpan_DateTimeKind_DateFormatHandling_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001B124 File Offset: 0x00019324
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883921, RefRangeEnd = 883922, XrefRangeStart = 883908, XrefRangeEnd = 883921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WriteDefaultIsoDate(Il2CppStructArray<char> chars, int start, DateTime dt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_WriteDefaultIsoDate_Internal_Static_Int32_Il2CppStructArray_1_Char_Int32_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001B1A4 File Offset: 0x000193A4
		[CallerCount(0)]
		public unsafe static void CopyIntToCharArray(Il2CppStructArray<char> chars, int start, int value, int digits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_CopyIntToCharArray_Private_Static_Void_Il2CppStructArray_1_Char_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001B228 File Offset: 0x00019428
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883941, RefRangeEnd = 883943, XrefRangeStart = 883922, XrefRangeEnd = 883941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WriteDateTimeOffset(Il2CppStructArray<char> chars, int start, TimeSpan offset, DateFormatHandling format)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_WriteDateTimeOffset_Internal_Static_Int32_Il2CppStructArray_1_Char_Int32_TimeSpan_DateFormatHandling_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001B2BC File Offset: 0x000194BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 883943, XrefRangeEnd = 883968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteDateTimeOffsetString(TextWriter writer, DateTimeOffset value, DateFormatHandling format, string formatString, CultureInfo culture)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(formatString);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_WriteDateTimeOffsetString_Internal_Static_Void_TextWriter_DateTimeOffset_DateFormatHandling_String_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001B35C File Offset: 0x0001955C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883981, RefRangeEnd = 883982, XrefRangeStart = 883968, XrefRangeEnd = 883981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDateValues(DateTime td, out int year, out int month, out int day)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref td;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &year;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &month;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &day;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeUtils.NativeMethodInfoPtr_GetDateValues_Private_Static_Void_DateTime_byref_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001B3E0 File Offset: 0x000195E0
		// Note: this type is marked as 'beforefieldinit'.
		static DateTimeUtils()
		{
			Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "DateTimeUtils");
			DateTimeUtils.NativeFieldInfoPtr_InitialJavaScriptDateTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, "InitialJavaScriptDateTicks");
			DateTimeUtils.NativeFieldInfoPtr_DaysToMonth365 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, "DaysToMonth365");
			DateTimeUtils.NativeFieldInfoPtr_DaysToMonth366 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, "DaysToMonth366");
			DateTimeUtils.NativeMethodInfoPtr_GetUtcOffset_Public_Static_TimeSpan_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663896);
			DateTimeUtils.NativeMethodInfoPtr_ToSerializationMode_Public_Static_XmlDateTimeSerializationMode_DateTimeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663897);
			DateTimeUtils.NativeMethodInfoPtr_EnsureDateTime_Internal_Static_DateTime_DateTime_DateTimeZoneHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663898);
			DateTimeUtils.NativeMethodInfoPtr_SwitchToLocalTime_Private_Static_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663899);
			DateTimeUtils.NativeMethodInfoPtr_SwitchToUtcTime_Private_Static_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663900);
			DateTimeUtils.NativeMethodInfoPtr_ToUniversalTicks_Private_Static_Int64_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663901);
			DateTimeUtils.NativeMethodInfoPtr_ToUniversalTicks_Private_Static_Int64_DateTime_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663902);
			DateTimeUtils.NativeMethodInfoPtr_ConvertDateTimeToJavaScriptTicks_Internal_Static_Int64_DateTime_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663903);
			DateTimeUtils.NativeMethodInfoPtr_ConvertDateTimeToJavaScriptTicks_Internal_Static_Int64_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663904);
			DateTimeUtils.NativeMethodInfoPtr_ConvertDateTimeToJavaScriptTicks_Internal_Static_Int64_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663905);
			DateTimeUtils.NativeMethodInfoPtr_UniversalTicksToJavaScriptTicks_Private_Static_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663906);
			DateTimeUtils.NativeMethodInfoPtr_ConvertJavaScriptTicksToDateTime_Internal_Static_DateTime_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663907);
			DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeIso_Internal_Static_Boolean_StringReference_DateTimeZoneHandling_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663908);
			DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeOffsetIso_Internal_Static_Boolean_StringReference_byref_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663909);
			DateTimeUtils.NativeMethodInfoPtr_CreateDateTime_Private_Static_DateTime_DateTimeParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663910);
			DateTimeUtils.NativeMethodInfoPtr_TryParseDateTime_Internal_Static_Boolean_StringReference_DateTimeZoneHandling_String_CultureInfo_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663911);
			DateTimeUtils.NativeMethodInfoPtr_TryParseDateTime_Internal_Static_Boolean_String_DateTimeZoneHandling_String_CultureInfo_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663912);
			DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeOffset_Internal_Static_Boolean_StringReference_String_CultureInfo_byref_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663913);
			DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeOffset_Internal_Static_Boolean_String_String_CultureInfo_byref_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663914);
			DateTimeUtils.NativeMethodInfoPtr_TryParseMicrosoftDate_Private_Static_Boolean_StringReference_byref_Int64_byref_TimeSpan_byref_DateTimeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663915);
			DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeMicrosoft_Private_Static_Boolean_StringReference_DateTimeZoneHandling_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663916);
			DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeExact_Private_Static_Boolean_String_DateTimeZoneHandling_String_CultureInfo_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663917);
			DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeOffsetMicrosoft_Private_Static_Boolean_StringReference_byref_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663918);
			DateTimeUtils.NativeMethodInfoPtr_TryParseDateTimeOffsetExact_Private_Static_Boolean_String_String_CultureInfo_byref_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663919);
			DateTimeUtils.NativeMethodInfoPtr_TryReadOffset_Private_Static_Boolean_StringReference_Int32_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663920);
			DateTimeUtils.NativeMethodInfoPtr_WriteDateTimeString_Internal_Static_Void_TextWriter_DateTime_DateFormatHandling_String_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663921);
			DateTimeUtils.NativeMethodInfoPtr_WriteDateTimeString_Internal_Static_Int32_Il2CppStructArray_1_Char_Int32_DateTime_Nullable_1_TimeSpan_DateTimeKind_DateFormatHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663922);
			DateTimeUtils.NativeMethodInfoPtr_WriteDefaultIsoDate_Internal_Static_Int32_Il2CppStructArray_1_Char_Int32_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663923);
			DateTimeUtils.NativeMethodInfoPtr_CopyIntToCharArray_Private_Static_Void_Il2CppStructArray_1_Char_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663924);
			DateTimeUtils.NativeMethodInfoPtr_WriteDateTimeOffset_Internal_Static_Int32_Il2CppStructArray_1_Char_Int32_TimeSpan_DateFormatHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663925);
			DateTimeUtils.NativeMethodInfoPtr_WriteDateTimeOffsetString_Internal_Static_Void_TextWriter_DateTimeOffset_DateFormatHandling_String_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663926);
			DateTimeUtils.NativeMethodInfoPtr_GetDateValues_Private_Static_Void_DateTime_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeUtils>.NativeClassPtr, 100663927);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00002B3B File Offset: 0x00000D3B
		public DateTimeUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001B6C4 File Offset: 0x000198C4
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x0001B6E2 File Offset: 0x000198E2
		public unsafe static long InitialJavaScriptDateTicks
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(DateTimeUtils.NativeFieldInfoPtr_InitialJavaScriptDateTicks, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeUtils.NativeFieldInfoPtr_InitialJavaScriptDateTicks, (void*)(&value));
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001B6F4 File Offset: 0x000198F4
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0001B71F File Offset: 0x0001991F
		public unsafe static Il2CppStructArray<int> DaysToMonth365
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeUtils.NativeFieldInfoPtr_DaysToMonth365, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeUtils.NativeFieldInfoPtr_DaysToMonth365, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0001B734 File Offset: 0x00019934
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x0001B75F File Offset: 0x0001995F
		public unsafe static Il2CppStructArray<int> DaysToMonth366
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeUtils.NativeFieldInfoPtr_DaysToMonth366, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeUtils.NativeFieldInfoPtr_DaysToMonth366, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeFieldInfoPtr_InitialJavaScriptDateTicks;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeFieldInfoPtr_DaysToMonth365;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeFieldInfoPtr_DaysToMonth366;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_GetUtcOffset_Public_Static_TimeSpan_DateTime_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_ToSerializationMode_Public_Static_XmlDateTimeSerializationMode_DateTimeKind_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_EnsureDateTime_Internal_Static_DateTime_DateTime_DateTimeZoneHandling_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToLocalTime_Private_Static_DateTime_DateTime_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToUtcTime_Private_Static_DateTime_DateTime_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_ToUniversalTicks_Private_Static_Int64_DateTime_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_ToUniversalTicks_Private_Static_Int64_DateTime_TimeSpan_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_ConvertDateTimeToJavaScriptTicks_Internal_Static_Int64_DateTime_TimeSpan_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_ConvertDateTimeToJavaScriptTicks_Internal_Static_Int64_DateTime_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_ConvertDateTimeToJavaScriptTicks_Internal_Static_Int64_DateTime_Boolean_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_UniversalTicksToJavaScriptTicks_Private_Static_Int64_Int64_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_ConvertJavaScriptTicksToDateTime_Internal_Static_DateTime_Int64_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDateTimeIso_Internal_Static_Boolean_StringReference_DateTimeZoneHandling_byref_DateTime_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDateTimeOffsetIso_Internal_Static_Boolean_StringReference_byref_DateTimeOffset_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_CreateDateTime_Private_Static_DateTime_DateTimeParser_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDateTime_Internal_Static_Boolean_StringReference_DateTimeZoneHandling_String_CultureInfo_byref_DateTime_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDateTime_Internal_Static_Boolean_String_DateTimeZoneHandling_String_CultureInfo_byref_DateTime_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDateTimeOffset_Internal_Static_Boolean_StringReference_String_CultureInfo_byref_DateTimeOffset_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDateTimeOffset_Internal_Static_Boolean_String_String_CultureInfo_byref_DateTimeOffset_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_TryParseMicrosoftDate_Private_Static_Boolean_StringReference_byref_Int64_byref_TimeSpan_byref_DateTimeKind_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDateTimeMicrosoft_Private_Static_Boolean_StringReference_DateTimeZoneHandling_byref_DateTime_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDateTimeExact_Private_Static_Boolean_String_DateTimeZoneHandling_String_CultureInfo_byref_DateTime_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDateTimeOffsetMicrosoft_Private_Static_Boolean_StringReference_byref_DateTimeOffset_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_TryParseDateTimeOffsetExact_Private_Static_Boolean_String_String_CultureInfo_byref_DateTimeOffset_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_TryReadOffset_Private_Static_Boolean_StringReference_Int32_byref_TimeSpan_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_WriteDateTimeString_Internal_Static_Void_TextWriter_DateTime_DateFormatHandling_String_CultureInfo_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_WriteDateTimeString_Internal_Static_Int32_Il2CppStructArray_1_Char_Int32_DateTime_Nullable_1_TimeSpan_DateTimeKind_DateFormatHandling_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_WriteDefaultIsoDate_Internal_Static_Int32_Il2CppStructArray_1_Char_Int32_DateTime_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_CopyIntToCharArray_Private_Static_Void_Il2CppStructArray_1_Char_Int32_Int32_Int32_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_WriteDateTimeOffset_Internal_Static_Int32_Il2CppStructArray_1_Char_Int32_TimeSpan_DateFormatHandling_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_WriteDateTimeOffsetString_Internal_Static_Void_TextWriter_DateTimeOffset_DateFormatHandling_String_CultureInfo_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_GetDateValues_Private_Static_Void_DateTime_byref_Int32_byref_Int32_byref_Int32_0;
	}
}
