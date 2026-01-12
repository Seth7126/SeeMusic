using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;
using Il2CppSystem.Text;

namespace Il2CppSystem
{
	// Token: 0x020000E6 RID: 230
	public static class DateTimeParse : Object
	{
		// Token: 0x06000C29 RID: 3113 RVA: 0x00048840 File Offset: 0x00046A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227862, XrefRangeEnd = 1227872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseExact_Internal_Static_DateTime_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x000488E8 File Offset: 0x00046AE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227872, XrefRangeEnd = 1227886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, out TimeSpan offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseExact_Internal_Static_DateTime_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x000489A4 File Offset: 0x00046BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227886, XrefRangeEnd = 1227905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_TryParseExact_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x00048A60 File Offset: 0x00046C60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227905, XrefRangeEnd = 1227928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result, out TimeSpan offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_TryParseExact_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x00048B30 File Offset: 0x00046D30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227928, XrefRangeEnd = 1227939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_TryParseExact_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00048BF0 File Offset: 0x00046DF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227939, XrefRangeEnd = 1227944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ParseExactMultiple(ReadOnlySpan<char> s, Il2CppStringArray formats, DateTimeFormatInfo dtfi, DateTimeStyles style)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formats);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseExactMultiple_Internal_Static_DateTime_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00048C90 File Offset: 0x00046E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227944, XrefRangeEnd = 1227953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ParseExactMultiple(ReadOnlySpan<char> s, Il2CppStringArray formats, DateTimeFormatInfo dtfi, DateTimeStyles style, out TimeSpan offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formats);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseExactMultiple_Internal_Static_DateTime_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00048D44 File Offset: 0x00046F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227953, XrefRangeEnd = 1227967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseExactMultiple(ReadOnlySpan<char> s, Il2CppStringArray formats, DateTimeFormatInfo dtfi, DateTimeStyles style, out DateTime result, out TimeSpan offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formats);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_TryParseExactMultiple_Internal_Static_Boolean_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00048E0C File Offset: 0x0004700C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1227991, RefRangeEnd = 1227997, XrefRangeStart = 1227967, XrefRangeEnd = 1227991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseExactMultiple(ReadOnlySpan<char> s, Il2CppStringArray formats, DateTimeFormatInfo dtfi, DateTimeStyles style, ref DateTimeResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formats);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_TryParseExactMultiple_Internal_Static_Boolean_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00048EC8 File Offset: 0x000470C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228013, RefRangeEnd = 1228015, XrefRangeStart = 1227997, XrefRangeEnd = 1228013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchWord(ref __DTString str, string target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_MatchWord_Private_Static_Boolean_byref___DTString_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x00048F3C File Offset: 0x0004713C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228015, XrefRangeEnd = 1228026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetTimeZoneName(ref __DTString str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetTimeZoneName_Private_Static_Boolean_byref___DTString_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00048F98 File Offset: 0x00047198
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 510403, RefRangeEnd = 510415, XrefRangeStart = 510403, XrefRangeEnd = 510415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDigit(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_IsDigit_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00048FEC File Offset: 0x000471EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228034, RefRangeEnd = 1228036, XrefRangeStart = 1228026, XrefRangeEnd = 1228034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseFraction(ref __DTString str, out double result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseFraction_Private_Static_Boolean_byref___DTString_byref_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0004905C File Offset: 0x0004725C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228064, RefRangeEnd = 1228066, XrefRangeStart = 1228036, XrefRangeEnd = 1228064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseTimeZone(ref __DTString str, ref TimeSpan result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseTimeZone_Private_Static_Boolean_byref___DTString_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x000490CC File Offset: 0x000472CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1228084, RefRangeEnd = 1228085, XrefRangeStart = 1228066, XrefRangeEnd = 1228084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HandleTimeZone(ref __DTString str, ref DateTimeResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_HandleTimeZone_Private_Static_Boolean_byref___DTString_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00049140 File Offset: 0x00047340
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1228113, RefRangeEnd = 1228114, XrefRangeStart = 1228085, XrefRangeEnd = 1228113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Lex(DateTimeParse.DS dps, ref __DTString str, ref DateTimeToken dtok, ref DateTimeRawInfo raw, ref DateTimeResult result, ref DateTimeFormatInfo dtfi, DateTimeStyles styles)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dps;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dtok;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_Lex_Private_Static_Boolean_DS_byref___DTString_byref_DateTimeToken_byref_DateTimeRawInfo_byref_DateTimeResult_byref_DateTimeFormatInfo_DateTimeStyles_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dtfi = ((intPtr4 == 0) ? null : new DateTimeFormatInfo(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x00049238 File Offset: 0x00047438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228114, XrefRangeEnd = 1228131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Calendar GetJapaneseCalendarDefaultInstance()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetJapaneseCalendarDefaultInstance_Private_Static_Calendar_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Calendar>(intPtr3) : null;
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00049280 File Offset: 0x00047480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228131, XrefRangeEnd = 1228148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Calendar GetTaiwanCalendarDefaultInstance()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetTaiwanCalendarDefaultInstance_Internal_Static_Calendar_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Calendar>(intPtr3) : null;
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x000492C8 File Offset: 0x000474C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228158, RefRangeEnd = 1228160, XrefRangeStart = 1228148, XrefRangeEnd = 1228158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool VerifyValidPunctuation(ref __DTString str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_VerifyValidPunctuation_Private_Static_Boolean_byref___DTString_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00049324 File Offset: 0x00047524
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1228169, RefRangeEnd = 1228175, XrefRangeStart = 1228160, XrefRangeEnd = 1228169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetYearMonthDayOrder(string datePattern, DateTimeFormatInfo dtfi, out int order)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(datePattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &order;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetYearMonthDayOrder_Private_Static_Boolean_String_DateTimeFormatInfo_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x000493A8 File Offset: 0x000475A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228181, RefRangeEnd = 1228183, XrefRangeStart = 1228175, XrefRangeEnd = 1228181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetYearMonthOrder(string pattern, DateTimeFormatInfo dtfi, out int order)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &order;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetYearMonthOrder_Private_Static_Boolean_String_DateTimeFormatInfo_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0004942C File Offset: 0x0004762C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1228190, RefRangeEnd = 1228196, XrefRangeStart = 1228183, XrefRangeEnd = 1228190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetMonthDayOrder(string pattern, DateTimeFormatInfo dtfi, out int order)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &order;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetMonthDayOrder_Private_Static_Boolean_String_DateTimeFormatInfo_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x000494B0 File Offset: 0x000476B0
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1228197, RefRangeEnd = 1228212, XrefRangeStart = 1228196, XrefRangeEnd = 1228197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryAdjustYear(ref DateTimeResult result, int year, out int adjustedYear)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref year;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &adjustedYear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_TryAdjustYear_Private_Static_Boolean_byref_DateTimeResult_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x00049530 File Offset: 0x00047730
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1228212, RefRangeEnd = 1228227, XrefRangeStart = 1228212, XrefRangeEnd = 1228212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetDateYMD(ref DateTimeResult result, int year, int month, int day)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref year;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_SetDateYMD_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x000495C4 File Offset: 0x000477C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228227, XrefRangeEnd = 1228231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetDateMDY(ref DateTimeResult result, int month, int day, int year)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref year;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_SetDateMDY_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00049658 File Offset: 0x00047858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228231, XrefRangeEnd = 1228235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetDateDMY(ref DateTimeResult result, int day, int month, int year)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref year;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_SetDateDMY_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x000496EC File Offset: 0x000478EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228235, XrefRangeEnd = 1228239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetDateYDM(ref DateTimeResult result, int year, int day, int month)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref year;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_SetDateYDM_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00049780 File Offset: 0x00047980
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1228243, RefRangeEnd = 1228248, XrefRangeStart = 1228239, XrefRangeEnd = 1228243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDefaultYear(ref DateTimeResult result, ref DateTimeStyles styles)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &styles;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDefaultYear_Private_Static_Void_byref_DateTimeResult_byref_DateTimeStyles_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x000497E0 File Offset: 0x000479E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228248, XrefRangeEnd = 1228268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDayOfNN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &styles;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDayOfNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0004987C File Offset: 0x00047A7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1228316, RefRangeEnd = 1228317, XrefRangeStart = 1228268, XrefRangeEnd = 1228316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDayOfNNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDayOfNNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x00049904 File Offset: 0x00047B04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1228349, RefRangeEnd = 1228350, XrefRangeStart = 1228317, XrefRangeEnd = 1228349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDayOfMN(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &styles;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDayOfMN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x000499A0 File Offset: 0x00047BA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228350, XrefRangeEnd = 1228358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetHebrewDayOfNM(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetHebrewDayOfNM_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00049A28 File Offset: 0x00047C28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1228390, RefRangeEnd = 1228391, XrefRangeStart = 1228358, XrefRangeEnd = 1228390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDayOfNM(ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &styles;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDayOfNM_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x00049AC4 File Offset: 0x00047CC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228423, RefRangeEnd = 1228425, XrefRangeStart = 1228391, XrefRangeEnd = 1228423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDayOfMNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDayOfMNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00049B4C File Offset: 0x00047D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228425, XrefRangeEnd = 1228440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDayOfYNN(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDayOfYNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x00049BD4 File Offset: 0x00047DD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228459, RefRangeEnd = 1228461, XrefRangeStart = 1228440, XrefRangeEnd = 1228459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDayOfNNY(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDayOfNNY_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00049C5C File Offset: 0x00047E5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228466, RefRangeEnd = 1228468, XrefRangeStart = 1228461, XrefRangeEnd = 1228466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDayOfYMN(ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDayOfYMN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00049CCC File Offset: 0x00047ECC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228468, XrefRangeEnd = 1228473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDayOfYN(ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDayOfYN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00049D3C File Offset: 0x00047F3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228477, RefRangeEnd = 1228479, XrefRangeStart = 1228473, XrefRangeEnd = 1228477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDayOfYM(ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDayOfYM_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00049DAC File Offset: 0x00047FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228479, XrefRangeEnd = 1228485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AdjustTimeMark(DateTimeFormatInfo dtfi, ref DateTimeRawInfo raw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_AdjustTimeMark_Private_Static_Void_DateTimeFormatInfo_byref_DateTimeRawInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00049E0C File Offset: 0x0004800C
		[CallerCount(0)]
		public unsafe static bool AdjustHour(ref int hour, DateTimeParse.TM timeMark)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &hour;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeMark;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_AdjustHour_Private_Static_Boolean_byref_Int32_TM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00049E74 File Offset: 0x00048074
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228486, RefRangeEnd = 1228488, XrefRangeStart = 1228485, XrefRangeEnd = 1228486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetTimeOfN(ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetTimeOfN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00049EE4 File Offset: 0x000480E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228490, RefRangeEnd = 1228492, XrefRangeStart = 1228488, XrefRangeEnd = 1228490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetTimeOfNN(ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetTimeOfNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x00049F54 File Offset: 0x00048154
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228495, RefRangeEnd = 1228497, XrefRangeStart = 1228492, XrefRangeEnd = 1228495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetTimeOfNNN(ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetTimeOfNNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00049FC4 File Offset: 0x000481C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228497, XrefRangeEnd = 1228498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDateOfDSN(ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDateOfDSN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0004A034 File Offset: 0x00048234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228498, XrefRangeEnd = 1228503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDateOfNDS(ref DateTimeResult result, ref DateTimeRawInfo raw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDateOfNDS_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0004A0A4 File Offset: 0x000482A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1228536, RefRangeEnd = 1228537, XrefRangeStart = 1228503, XrefRangeEnd = 1228536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDateOfNNDS(ref DateTimeResult result, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDateOfNNDS_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0004A12C File Offset: 0x0004832C
		[CallerCount(0)]
		public unsafe static bool ProcessDateTimeSuffix(ref DateTimeResult result, ref DateTimeRawInfo raw, ref DateTimeToken dtok)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dtok;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ProcessDateTimeSuffix_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_byref_DateTimeToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x0004A1B0 File Offset: 0x000483B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1228599, RefRangeEnd = 1228600, XrefRangeStart = 1228537, XrefRangeEnd = 1228599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessHebrewTerminalState(DateTimeParse.DS dps, ref __DTString str, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dps;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &styles;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ProcessHebrewTerminalState_Internal_Static_Boolean_DS_byref___DTString_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0004A278 File Offset: 0x00048478
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1228701, RefRangeEnd = 1228702, XrefRangeStart = 1228600, XrefRangeEnd = 1228701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessTerminalState(DateTimeParse.DS dps, ref __DTString str, ref DateTimeResult result, ref DateTimeStyles styles, ref DateTimeRawInfo raw, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dps;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &styles;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &raw;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ProcessTerminalState_Internal_Static_Boolean_DS_byref___DTString_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x0004A340 File Offset: 0x00048540
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228707, RefRangeEnd = 1228709, XrefRangeStart = 1228702, XrefRangeEnd = 1228707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime Parse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_Parse_Internal_Static_DateTime_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x0004A3C8 File Offset: 0x000485C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228709, XrefRangeEnd = 1228714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime Parse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out TimeSpan offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_Parse_Internal_Static_DateTime_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x0004A464 File Offset: 0x00048664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228714, XrefRangeEnd = 1228724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out DateTime result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0004A500 File Offset: 0x00048700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1228724, XrefRangeEnd = 1228738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, out DateTime result, out TimeSpan offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0004A5B0 File Offset: 0x000487B0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1228828, RefRangeEnd = 1228835, XrefRangeStart = 1228738, XrefRangeEnd = 1228828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(ReadOnlySpan<char> s, DateTimeFormatInfo dtfi, DateTimeStyles styles, ref DateTimeResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0004A654 File Offset: 0x00048854
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228870, RefRangeEnd = 1228872, XrefRangeStart = 1228835, XrefRangeEnd = 1228870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DetermineTimeZoneAdjustments(ref __DTString str, ref DateTimeResult result, DateTimeStyles styles, bool bTimeOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bTimeOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_DetermineTimeZoneAdjustments_Private_Static_Boolean_byref___DTString_byref_DateTimeResult_DateTimeStyles_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x0004A6EC File Offset: 0x000488EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1228898, RefRangeEnd = 1228899, XrefRangeStart = 1228872, XrefRangeEnd = 1228898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DateTimeOffsetTimeZonePostProcessing(ref __DTString str, ref DateTimeResult result, DateTimeStyles styles)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_DateTimeOffsetTimeZonePostProcessing_Private_Static_Boolean_byref___DTString_byref_DateTimeResult_DateTimeStyles_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0004A774 File Offset: 0x00048974
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1228910, RefRangeEnd = 1228912, XrefRangeStart = 1228899, XrefRangeEnd = 1228910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AdjustTimeZoneToUniversal(ref DateTimeResult result)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_AdjustTimeZoneToUniversal_Private_Static_Boolean_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x0004A7D0 File Offset: 0x000489D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1228946, RefRangeEnd = 1228947, XrefRangeStart = 1228912, XrefRangeEnd = 1228946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AdjustTimeZoneToLocal(ref DateTimeResult result, bool bTimeOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bTimeOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_AdjustTimeZoneToLocal_Private_Static_Boolean_byref_DateTimeResult_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0004A83C File Offset: 0x00048A3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229047, RefRangeEnd = 1229048, XrefRangeStart = 1228947, XrefRangeEnd = 1229047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseISO8601(ref DateTimeRawInfo raw, ref __DTString str, DateTimeStyles styles, ref DateTimeResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &raw;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseISO8601_Private_Static_Boolean_byref_DateTimeRawInfo_byref___DTString_DateTimeStyles_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0004A8D8 File Offset: 0x00048AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229048, XrefRangeEnd = 1229060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchHebrewDigits(ref __DTString str, int digitLen, out int number)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digitLen;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_MatchHebrewDigits_Internal_Static_Boolean_byref___DTString_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0004A958 File Offset: 0x00048B58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229066, RefRangeEnd = 1229067, XrefRangeStart = 1229060, XrefRangeEnd = 1229066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseDigits(ref __DTString str, int digitLen, out int result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digitLen;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseDigits_Internal_Static_Boolean_byref___DTString_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x0004A9D8 File Offset: 0x00048BD8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1229076, RefRangeEnd = 1229083, XrefRangeStart = 1229067, XrefRangeEnd = 1229076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseDigits(ref __DTString str, int minDigitLen, int maxDigitLen, out int result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minDigitLen;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDigitLen;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseDigits_Internal_Static_Boolean_byref___DTString_Int32_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0004AA6C File Offset: 0x00048C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229083, XrefRangeEnd = 1229098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseFractionExact(ref __DTString str, int maxDigitLen, ref double result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDigitLen;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseFractionExact_Private_Static_Boolean_byref___DTString_Int32_byref_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0004AAEC File Offset: 0x00048CEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229098, XrefRangeEnd = 1229105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseSign(ref __DTString str, ref bool result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseSign_Private_Static_Boolean_byref___DTString_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x0004AB5C File Offset: 0x00048D5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229135, RefRangeEnd = 1229136, XrefRangeStart = 1229105, XrefRangeEnd = 1229135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseTimeZoneOffset(ref __DTString str, int len, ref TimeSpan result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseTimeZoneOffset_Private_Static_Boolean_byref___DTString_Int32_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0004ABDC File Offset: 0x00048DDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229136, XrefRangeEnd = 1229155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchAbbreviatedMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_MatchAbbreviatedMonthName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x0004AC64 File Offset: 0x00048E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229155, XrefRangeEnd = 1229179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchMonthName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_MatchMonthName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0004ACEC File Offset: 0x00048EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229179, XrefRangeEnd = 1229192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchAbbreviatedDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_MatchAbbreviatedDayName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0004AD74 File Offset: 0x00048F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229192, XrefRangeEnd = 1229205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchDayName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_MatchDayName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0004ADFC File Offset: 0x00048FFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229205, XrefRangeEnd = 1229219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchEraName(ref __DTString str, DateTimeFormatInfo dtfi, ref int result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_MatchEraName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0004AE84 File Offset: 0x00049084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229219, XrefRangeEnd = 1229229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref DateTimeParse.TM result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_MatchTimeMark_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_TM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0004AF0C File Offset: 0x0004910C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229229, XrefRangeEnd = 1229245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchAbbreviatedTimeMark(ref __DTString str, DateTimeFormatInfo dtfi, ref DateTimeParse.TM result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_MatchAbbreviatedTimeMark_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_TM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0004AF94 File Offset: 0x00049194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229245, XrefRangeEnd = 1229252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckNewValue(ref int currentValue, int newValue, char patternChar, ref DateTimeResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &currentValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref patternChar;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_CheckNewValue_Private_Static_Boolean_byref_Int32_Int32_Char_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0004B028 File Offset: 0x00049228
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229266, RefRangeEnd = 1229267, XrefRangeStart = 1229252, XrefRangeEnd = 1229266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime GetDateTimeNow(ref DateTimeResult result, ref DateTimeStyles styles)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &styles;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDateTimeNow_Private_Static_DateTime_byref_DateTimeResult_byref_DateTimeStyles_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0004B098 File Offset: 0x00049298
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229272, RefRangeEnd = 1229273, XrefRangeStart = 1229267, XrefRangeEnd = 1229272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckDefaultDateTime(ref DateTimeResult result, ref Calendar cal, DateTimeStyles styles)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(cal);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_CheckDefaultDateTime_Private_Static_Boolean_byref_DateTimeResult_byref_Calendar_DateTimeStyles_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			cal = ((intPtr4 == 0) ? null : new Calendar(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0004B13C File Offset: 0x0004933C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229338, RefRangeEnd = 1229339, XrefRangeStart = 1229273, XrefRangeEnd = 1229338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ExpandPredefinedFormat(ReadOnlySpan<char> format, ref DateTimeFormatInfo dtfi, ref ParsingInfo parseInfo, ref DateTimeResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parseInfo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ExpandPredefinedFormat_Private_Static_String_ReadOnlySpan_1_Char_byref_DateTimeFormatInfo_byref_ParsingInfo_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			dtfi = ((intPtr4 == 0) ? null : new DateTimeFormatInfo(intPtr4));
			return IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0004B200 File Offset: 0x00049400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229339, XrefRangeEnd = 1229348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseJapaneseEraStart(ref __DTString str, DateTimeFormatInfo dtfi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseJapaneseEraStart_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x0004B274 File Offset: 0x00049474
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229447, RefRangeEnd = 1229448, XrefRangeStart = 1229348, XrefRangeEnd = 1229447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseByFormat(ref __DTString str, ref __DTString format, ref ParsingInfo parseInfo, DateTimeFormatInfo dtfi, ref DateTimeResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parseInfo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_ParseByFormat_Private_Static_Boolean_byref___DTString_byref___DTString_byref_ParsingInfo_DateTimeFormatInfo_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0004B330 File Offset: 0x00049530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229448, XrefRangeEnd = 1229451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseQuoteString(ReadOnlySpan<char> format, int pos, StringBuilder result, out int returnValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &returnValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_TryParseQuoteString_Internal_Static_Boolean_ReadOnlySpan_1_Char_Int32_StringBuilder_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0004B3CC File Offset: 0x000495CC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1229528, RefRangeEnd = 1229538, XrefRangeStart = 1229451, XrefRangeEnd = 1229528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DoStrictParse(ReadOnlySpan<char> s, ReadOnlySpan<char> formatParam, DateTimeStyles styles, DateTimeFormatInfo dtfi, ref DateTimeResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(formatParam));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_DoStrictParse_Private_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeStyles_DateTimeFormatInfo_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x0004B48C File Offset: 0x0004968C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229538, XrefRangeEnd = 1229544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetDateTimeParseException(ref DateTimeResult result)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.NativeMethodInfoPtr_GetDateTimeParseException_Private_Static_Exception_byref_DateTimeResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0004B4EC File Offset: 0x000496EC
		// Note: this type is marked as 'beforefieldinit'.
		static DateTimeParse()
		{
			Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "DateTimeParse");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr);
			DateTimeParse.NativeFieldInfoPtr_m_hebrewNumberParser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, "m_hebrewNumberParser");
			DateTimeParse.NativeFieldInfoPtr_dateParsingStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, "dateParsingStates");
			DateTimeParse.NativeMethodInfoPtr_ParseExact_Internal_Static_DateTime_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665125);
			DateTimeParse.NativeMethodInfoPtr_ParseExact_Internal_Static_DateTime_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665126);
			DateTimeParse.NativeMethodInfoPtr_TryParseExact_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665127);
			DateTimeParse.NativeMethodInfoPtr_TryParseExact_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665128);
			DateTimeParse.NativeMethodInfoPtr_TryParseExact_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665129);
			DateTimeParse.NativeMethodInfoPtr_ParseExactMultiple_Internal_Static_DateTime_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665130);
			DateTimeParse.NativeMethodInfoPtr_ParseExactMultiple_Internal_Static_DateTime_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665131);
			DateTimeParse.NativeMethodInfoPtr_TryParseExactMultiple_Internal_Static_Boolean_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665132);
			DateTimeParse.NativeMethodInfoPtr_TryParseExactMultiple_Internal_Static_Boolean_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665133);
			DateTimeParse.NativeMethodInfoPtr_MatchWord_Private_Static_Boolean_byref___DTString_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665134);
			DateTimeParse.NativeMethodInfoPtr_GetTimeZoneName_Private_Static_Boolean_byref___DTString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665135);
			DateTimeParse.NativeMethodInfoPtr_IsDigit_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665136);
			DateTimeParse.NativeMethodInfoPtr_ParseFraction_Private_Static_Boolean_byref___DTString_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665137);
			DateTimeParse.NativeMethodInfoPtr_ParseTimeZone_Private_Static_Boolean_byref___DTString_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665138);
			DateTimeParse.NativeMethodInfoPtr_HandleTimeZone_Private_Static_Boolean_byref___DTString_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665139);
			DateTimeParse.NativeMethodInfoPtr_Lex_Private_Static_Boolean_DS_byref___DTString_byref_DateTimeToken_byref_DateTimeRawInfo_byref_DateTimeResult_byref_DateTimeFormatInfo_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665140);
			DateTimeParse.NativeMethodInfoPtr_GetJapaneseCalendarDefaultInstance_Private_Static_Calendar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665141);
			DateTimeParse.NativeMethodInfoPtr_GetTaiwanCalendarDefaultInstance_Internal_Static_Calendar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665142);
			DateTimeParse.NativeMethodInfoPtr_VerifyValidPunctuation_Private_Static_Boolean_byref___DTString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665143);
			DateTimeParse.NativeMethodInfoPtr_GetYearMonthDayOrder_Private_Static_Boolean_String_DateTimeFormatInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665144);
			DateTimeParse.NativeMethodInfoPtr_GetYearMonthOrder_Private_Static_Boolean_String_DateTimeFormatInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665145);
			DateTimeParse.NativeMethodInfoPtr_GetMonthDayOrder_Private_Static_Boolean_String_DateTimeFormatInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665146);
			DateTimeParse.NativeMethodInfoPtr_TryAdjustYear_Private_Static_Boolean_byref_DateTimeResult_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665147);
			DateTimeParse.NativeMethodInfoPtr_SetDateYMD_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665148);
			DateTimeParse.NativeMethodInfoPtr_SetDateMDY_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665149);
			DateTimeParse.NativeMethodInfoPtr_SetDateDMY_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665150);
			DateTimeParse.NativeMethodInfoPtr_SetDateYDM_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665151);
			DateTimeParse.NativeMethodInfoPtr_GetDefaultYear_Private_Static_Void_byref_DateTimeResult_byref_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665152);
			DateTimeParse.NativeMethodInfoPtr_GetDayOfNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665153);
			DateTimeParse.NativeMethodInfoPtr_GetDayOfNNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665154);
			DateTimeParse.NativeMethodInfoPtr_GetDayOfMN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665155);
			DateTimeParse.NativeMethodInfoPtr_GetHebrewDayOfNM_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665156);
			DateTimeParse.NativeMethodInfoPtr_GetDayOfNM_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665157);
			DateTimeParse.NativeMethodInfoPtr_GetDayOfMNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665158);
			DateTimeParse.NativeMethodInfoPtr_GetDayOfYNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665159);
			DateTimeParse.NativeMethodInfoPtr_GetDayOfNNY_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665160);
			DateTimeParse.NativeMethodInfoPtr_GetDayOfYMN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665161);
			DateTimeParse.NativeMethodInfoPtr_GetDayOfYN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665162);
			DateTimeParse.NativeMethodInfoPtr_GetDayOfYM_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665163);
			DateTimeParse.NativeMethodInfoPtr_AdjustTimeMark_Private_Static_Void_DateTimeFormatInfo_byref_DateTimeRawInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665164);
			DateTimeParse.NativeMethodInfoPtr_AdjustHour_Private_Static_Boolean_byref_Int32_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665165);
			DateTimeParse.NativeMethodInfoPtr_GetTimeOfN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665166);
			DateTimeParse.NativeMethodInfoPtr_GetTimeOfNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665167);
			DateTimeParse.NativeMethodInfoPtr_GetTimeOfNNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665168);
			DateTimeParse.NativeMethodInfoPtr_GetDateOfDSN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665169);
			DateTimeParse.NativeMethodInfoPtr_GetDateOfNDS_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665170);
			DateTimeParse.NativeMethodInfoPtr_GetDateOfNNDS_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665171);
			DateTimeParse.NativeMethodInfoPtr_ProcessDateTimeSuffix_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_byref_DateTimeToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665172);
			DateTimeParse.NativeMethodInfoPtr_ProcessHebrewTerminalState_Internal_Static_Boolean_DS_byref___DTString_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665173);
			DateTimeParse.NativeMethodInfoPtr_ProcessTerminalState_Internal_Static_Boolean_DS_byref___DTString_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665174);
			DateTimeParse.NativeMethodInfoPtr_Parse_Internal_Static_DateTime_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665175);
			DateTimeParse.NativeMethodInfoPtr_Parse_Internal_Static_DateTime_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665176);
			DateTimeParse.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665177);
			DateTimeParse.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665178);
			DateTimeParse.NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665179);
			DateTimeParse.NativeMethodInfoPtr_DetermineTimeZoneAdjustments_Private_Static_Boolean_byref___DTString_byref_DateTimeResult_DateTimeStyles_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665180);
			DateTimeParse.NativeMethodInfoPtr_DateTimeOffsetTimeZonePostProcessing_Private_Static_Boolean_byref___DTString_byref_DateTimeResult_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665181);
			DateTimeParse.NativeMethodInfoPtr_AdjustTimeZoneToUniversal_Private_Static_Boolean_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665182);
			DateTimeParse.NativeMethodInfoPtr_AdjustTimeZoneToLocal_Private_Static_Boolean_byref_DateTimeResult_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665183);
			DateTimeParse.NativeMethodInfoPtr_ParseISO8601_Private_Static_Boolean_byref_DateTimeRawInfo_byref___DTString_DateTimeStyles_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665184);
			DateTimeParse.NativeMethodInfoPtr_MatchHebrewDigits_Internal_Static_Boolean_byref___DTString_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665185);
			DateTimeParse.NativeMethodInfoPtr_ParseDigits_Internal_Static_Boolean_byref___DTString_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665186);
			DateTimeParse.NativeMethodInfoPtr_ParseDigits_Internal_Static_Boolean_byref___DTString_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665187);
			DateTimeParse.NativeMethodInfoPtr_ParseFractionExact_Private_Static_Boolean_byref___DTString_Int32_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665188);
			DateTimeParse.NativeMethodInfoPtr_ParseSign_Private_Static_Boolean_byref___DTString_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665189);
			DateTimeParse.NativeMethodInfoPtr_ParseTimeZoneOffset_Private_Static_Boolean_byref___DTString_Int32_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665190);
			DateTimeParse.NativeMethodInfoPtr_MatchAbbreviatedMonthName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665191);
			DateTimeParse.NativeMethodInfoPtr_MatchMonthName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665192);
			DateTimeParse.NativeMethodInfoPtr_MatchAbbreviatedDayName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665193);
			DateTimeParse.NativeMethodInfoPtr_MatchDayName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665194);
			DateTimeParse.NativeMethodInfoPtr_MatchEraName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665195);
			DateTimeParse.NativeMethodInfoPtr_MatchTimeMark_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665196);
			DateTimeParse.NativeMethodInfoPtr_MatchAbbreviatedTimeMark_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_TM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665197);
			DateTimeParse.NativeMethodInfoPtr_CheckNewValue_Private_Static_Boolean_byref_Int32_Int32_Char_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665198);
			DateTimeParse.NativeMethodInfoPtr_GetDateTimeNow_Private_Static_DateTime_byref_DateTimeResult_byref_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665199);
			DateTimeParse.NativeMethodInfoPtr_CheckDefaultDateTime_Private_Static_Boolean_byref_DateTimeResult_byref_Calendar_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665200);
			DateTimeParse.NativeMethodInfoPtr_ExpandPredefinedFormat_Private_Static_String_ReadOnlySpan_1_Char_byref_DateTimeFormatInfo_byref_ParsingInfo_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665201);
			DateTimeParse.NativeMethodInfoPtr_ParseJapaneseEraStart_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665202);
			DateTimeParse.NativeMethodInfoPtr_ParseByFormat_Private_Static_Boolean_byref___DTString_byref___DTString_byref_ParsingInfo_DateTimeFormatInfo_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665203);
			DateTimeParse.NativeMethodInfoPtr_TryParseQuoteString_Internal_Static_Boolean_ReadOnlySpan_1_Char_Int32_StringBuilder_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665204);
			DateTimeParse.NativeMethodInfoPtr_DoStrictParse_Private_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeStyles_DateTimeFormatInfo_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665205);
			DateTimeParse.NativeMethodInfoPtr_GetDateTimeParseException_Private_Static_Exception_byref_DateTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, 100665206);
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0000215C File Offset: 0x0000035C
		public DateTimeParse(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0004BBAC File Offset: 0x00049DAC
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x0004BBD7 File Offset: 0x00049DD7
		public unsafe static DateTimeParse.MatchNumberDelegate m_hebrewNumberParser
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParse.NativeFieldInfoPtr_m_hebrewNumberParser, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DateTimeParse.MatchNumberDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParse.NativeFieldInfoPtr_m_hebrewNumberParser, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x0004BBEC File Offset: 0x00049DEC
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x0004BC17 File Offset: 0x00049E17
		public unsafe static Il2CppReferenceArray<Il2CppStructArray<DateTimeParse.DS>> dateParsingStates
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeParse.NativeFieldInfoPtr_dateParsingStates, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<DateTimeParse.DS>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeParse.NativeFieldInfoPtr_dateParsingStates, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000ADD RID: 2781
		private static readonly IntPtr NativeFieldInfoPtr_m_hebrewNumberParser;

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeFieldInfoPtr_dateParsingStates;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeMethodInfoPtr_ParseExact_Internal_Static_DateTime_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_0;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeMethodInfoPtr_ParseExact_Internal_Static_DateTime_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_TimeSpan_0;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeMethodInfoPtr_TryParseExact_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_0;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeMethodInfoPtr_TryParseExact_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_byref_TimeSpan_0;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeMethodInfoPtr_TryParseExact_Internal_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTimeResult_0;

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeMethodInfoPtr_ParseExactMultiple_Internal_Static_DateTime_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_0;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeMethodInfoPtr_ParseExactMultiple_Internal_Static_DateTime_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_byref_TimeSpan_0;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeMethodInfoPtr_TryParseExactMultiple_Internal_Static_Boolean_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_byref_TimeSpan_0;

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeMethodInfoPtr_TryParseExactMultiple_Internal_Static_Boolean_ReadOnlySpan_1_Char_Il2CppStringArray_DateTimeFormatInfo_DateTimeStyles_byref_DateTimeResult_0;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeMethodInfoPtr_MatchWord_Private_Static_Boolean_byref___DTString_String_0;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeZoneName_Private_Static_Boolean_byref___DTString_0;

		// Token: 0x04000AEA RID: 2794
		private static readonly IntPtr NativeMethodInfoPtr_IsDigit_Internal_Static_Boolean_Char_0;

		// Token: 0x04000AEB RID: 2795
		private static readonly IntPtr NativeMethodInfoPtr_ParseFraction_Private_Static_Boolean_byref___DTString_byref_Double_0;

		// Token: 0x04000AEC RID: 2796
		private static readonly IntPtr NativeMethodInfoPtr_ParseTimeZone_Private_Static_Boolean_byref___DTString_byref_TimeSpan_0;

		// Token: 0x04000AED RID: 2797
		private static readonly IntPtr NativeMethodInfoPtr_HandleTimeZone_Private_Static_Boolean_byref___DTString_byref_DateTimeResult_0;

		// Token: 0x04000AEE RID: 2798
		private static readonly IntPtr NativeMethodInfoPtr_Lex_Private_Static_Boolean_DS_byref___DTString_byref_DateTimeToken_byref_DateTimeRawInfo_byref_DateTimeResult_byref_DateTimeFormatInfo_DateTimeStyles_0;

		// Token: 0x04000AEF RID: 2799
		private static readonly IntPtr NativeMethodInfoPtr_GetJapaneseCalendarDefaultInstance_Private_Static_Calendar_0;

		// Token: 0x04000AF0 RID: 2800
		private static readonly IntPtr NativeMethodInfoPtr_GetTaiwanCalendarDefaultInstance_Internal_Static_Calendar_0;

		// Token: 0x04000AF1 RID: 2801
		private static readonly IntPtr NativeMethodInfoPtr_VerifyValidPunctuation_Private_Static_Boolean_byref___DTString_0;

		// Token: 0x04000AF2 RID: 2802
		private static readonly IntPtr NativeMethodInfoPtr_GetYearMonthDayOrder_Private_Static_Boolean_String_DateTimeFormatInfo_byref_Int32_0;

		// Token: 0x04000AF3 RID: 2803
		private static readonly IntPtr NativeMethodInfoPtr_GetYearMonthOrder_Private_Static_Boolean_String_DateTimeFormatInfo_byref_Int32_0;

		// Token: 0x04000AF4 RID: 2804
		private static readonly IntPtr NativeMethodInfoPtr_GetMonthDayOrder_Private_Static_Boolean_String_DateTimeFormatInfo_byref_Int32_0;

		// Token: 0x04000AF5 RID: 2805
		private static readonly IntPtr NativeMethodInfoPtr_TryAdjustYear_Private_Static_Boolean_byref_DateTimeResult_Int32_byref_Int32_0;

		// Token: 0x04000AF6 RID: 2806
		private static readonly IntPtr NativeMethodInfoPtr_SetDateYMD_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0;

		// Token: 0x04000AF7 RID: 2807
		private static readonly IntPtr NativeMethodInfoPtr_SetDateMDY_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0;

		// Token: 0x04000AF8 RID: 2808
		private static readonly IntPtr NativeMethodInfoPtr_SetDateDMY_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0;

		// Token: 0x04000AF9 RID: 2809
		private static readonly IntPtr NativeMethodInfoPtr_SetDateYDM_Private_Static_Boolean_byref_DateTimeResult_Int32_Int32_Int32_0;

		// Token: 0x04000AFA RID: 2810
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultYear_Private_Static_Void_byref_DateTimeResult_byref_DateTimeStyles_0;

		// Token: 0x04000AFB RID: 2811
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000AFC RID: 2812
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfNNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000AFD RID: 2813
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfMN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000AFE RID: 2814
		private static readonly IntPtr NativeMethodInfoPtr_GetHebrewDayOfNM_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000AFF RID: 2815
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfNM_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000B00 RID: 2816
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfMNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfYNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfNNY_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000B03 RID: 2819
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfYMN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0;

		// Token: 0x04000B04 RID: 2820
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfYN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0;

		// Token: 0x04000B05 RID: 2821
		private static readonly IntPtr NativeMethodInfoPtr_GetDayOfYM_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0;

		// Token: 0x04000B06 RID: 2822
		private static readonly IntPtr NativeMethodInfoPtr_AdjustTimeMark_Private_Static_Void_DateTimeFormatInfo_byref_DateTimeRawInfo_0;

		// Token: 0x04000B07 RID: 2823
		private static readonly IntPtr NativeMethodInfoPtr_AdjustHour_Private_Static_Boolean_byref_Int32_TM_0;

		// Token: 0x04000B08 RID: 2824
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeOfN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0;

		// Token: 0x04000B09 RID: 2825
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeOfNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0;

		// Token: 0x04000B0A RID: 2826
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeOfNNN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0;

		// Token: 0x04000B0B RID: 2827
		private static readonly IntPtr NativeMethodInfoPtr_GetDateOfDSN_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0;

		// Token: 0x04000B0C RID: 2828
		private static readonly IntPtr NativeMethodInfoPtr_GetDateOfNDS_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_0;

		// Token: 0x04000B0D RID: 2829
		private static readonly IntPtr NativeMethodInfoPtr_GetDateOfNNDS_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000B0E RID: 2830
		private static readonly IntPtr NativeMethodInfoPtr_ProcessDateTimeSuffix_Private_Static_Boolean_byref_DateTimeResult_byref_DateTimeRawInfo_byref_DateTimeToken_0;

		// Token: 0x04000B0F RID: 2831
		private static readonly IntPtr NativeMethodInfoPtr_ProcessHebrewTerminalState_Internal_Static_Boolean_DS_byref___DTString_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000B10 RID: 2832
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTerminalState_Internal_Static_Boolean_DS_byref___DTString_byref_DateTimeResult_byref_DateTimeStyles_byref_DateTimeRawInfo_DateTimeFormatInfo_0;

		// Token: 0x04000B11 RID: 2833
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Internal_Static_DateTime_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_0;

		// Token: 0x04000B12 RID: 2834
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Internal_Static_DateTime_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_TimeSpan_0;

		// Token: 0x04000B13 RID: 2835
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_0;

		// Token: 0x04000B14 RID: 2836
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTime_byref_TimeSpan_0;

		// Token: 0x04000B15 RID: 2837
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Internal_Static_Boolean_ReadOnlySpan_1_Char_DateTimeFormatInfo_DateTimeStyles_byref_DateTimeResult_0;

		// Token: 0x04000B16 RID: 2838
		private static readonly IntPtr NativeMethodInfoPtr_DetermineTimeZoneAdjustments_Private_Static_Boolean_byref___DTString_byref_DateTimeResult_DateTimeStyles_Boolean_0;

		// Token: 0x04000B17 RID: 2839
		private static readonly IntPtr NativeMethodInfoPtr_DateTimeOffsetTimeZonePostProcessing_Private_Static_Boolean_byref___DTString_byref_DateTimeResult_DateTimeStyles_0;

		// Token: 0x04000B18 RID: 2840
		private static readonly IntPtr NativeMethodInfoPtr_AdjustTimeZoneToUniversal_Private_Static_Boolean_byref_DateTimeResult_0;

		// Token: 0x04000B19 RID: 2841
		private static readonly IntPtr NativeMethodInfoPtr_AdjustTimeZoneToLocal_Private_Static_Boolean_byref_DateTimeResult_Boolean_0;

		// Token: 0x04000B1A RID: 2842
		private static readonly IntPtr NativeMethodInfoPtr_ParseISO8601_Private_Static_Boolean_byref_DateTimeRawInfo_byref___DTString_DateTimeStyles_byref_DateTimeResult_0;

		// Token: 0x04000B1B RID: 2843
		private static readonly IntPtr NativeMethodInfoPtr_MatchHebrewDigits_Internal_Static_Boolean_byref___DTString_Int32_byref_Int32_0;

		// Token: 0x04000B1C RID: 2844
		private static readonly IntPtr NativeMethodInfoPtr_ParseDigits_Internal_Static_Boolean_byref___DTString_Int32_byref_Int32_0;

		// Token: 0x04000B1D RID: 2845
		private static readonly IntPtr NativeMethodInfoPtr_ParseDigits_Internal_Static_Boolean_byref___DTString_Int32_Int32_byref_Int32_0;

		// Token: 0x04000B1E RID: 2846
		private static readonly IntPtr NativeMethodInfoPtr_ParseFractionExact_Private_Static_Boolean_byref___DTString_Int32_byref_Double_0;

		// Token: 0x04000B1F RID: 2847
		private static readonly IntPtr NativeMethodInfoPtr_ParseSign_Private_Static_Boolean_byref___DTString_byref_Boolean_0;

		// Token: 0x04000B20 RID: 2848
		private static readonly IntPtr NativeMethodInfoPtr_ParseTimeZoneOffset_Private_Static_Boolean_byref___DTString_Int32_byref_TimeSpan_0;

		// Token: 0x04000B21 RID: 2849
		private static readonly IntPtr NativeMethodInfoPtr_MatchAbbreviatedMonthName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0;

		// Token: 0x04000B22 RID: 2850
		private static readonly IntPtr NativeMethodInfoPtr_MatchMonthName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0;

		// Token: 0x04000B23 RID: 2851
		private static readonly IntPtr NativeMethodInfoPtr_MatchAbbreviatedDayName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0;

		// Token: 0x04000B24 RID: 2852
		private static readonly IntPtr NativeMethodInfoPtr_MatchDayName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0;

		// Token: 0x04000B25 RID: 2853
		private static readonly IntPtr NativeMethodInfoPtr_MatchEraName_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_Int32_0;

		// Token: 0x04000B26 RID: 2854
		private static readonly IntPtr NativeMethodInfoPtr_MatchTimeMark_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_TM_0;

		// Token: 0x04000B27 RID: 2855
		private static readonly IntPtr NativeMethodInfoPtr_MatchAbbreviatedTimeMark_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_byref_TM_0;

		// Token: 0x04000B28 RID: 2856
		private static readonly IntPtr NativeMethodInfoPtr_CheckNewValue_Private_Static_Boolean_byref_Int32_Int32_Char_byref_DateTimeResult_0;

		// Token: 0x04000B29 RID: 2857
		private static readonly IntPtr NativeMethodInfoPtr_GetDateTimeNow_Private_Static_DateTime_byref_DateTimeResult_byref_DateTimeStyles_0;

		// Token: 0x04000B2A RID: 2858
		private static readonly IntPtr NativeMethodInfoPtr_CheckDefaultDateTime_Private_Static_Boolean_byref_DateTimeResult_byref_Calendar_DateTimeStyles_0;

		// Token: 0x04000B2B RID: 2859
		private static readonly IntPtr NativeMethodInfoPtr_ExpandPredefinedFormat_Private_Static_String_ReadOnlySpan_1_Char_byref_DateTimeFormatInfo_byref_ParsingInfo_byref_DateTimeResult_0;

		// Token: 0x04000B2C RID: 2860
		private static readonly IntPtr NativeMethodInfoPtr_ParseJapaneseEraStart_Private_Static_Boolean_byref___DTString_DateTimeFormatInfo_0;

		// Token: 0x04000B2D RID: 2861
		private static readonly IntPtr NativeMethodInfoPtr_ParseByFormat_Private_Static_Boolean_byref___DTString_byref___DTString_byref_ParsingInfo_DateTimeFormatInfo_byref_DateTimeResult_0;

		// Token: 0x04000B2E RID: 2862
		private static readonly IntPtr NativeMethodInfoPtr_TryParseQuoteString_Internal_Static_Boolean_ReadOnlySpan_1_Char_Int32_StringBuilder_byref_Int32_0;

		// Token: 0x04000B2F RID: 2863
		private static readonly IntPtr NativeMethodInfoPtr_DoStrictParse_Private_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_DateTimeStyles_DateTimeFormatInfo_byref_DateTimeResult_0;

		// Token: 0x04000B30 RID: 2864
		private static readonly IntPtr NativeMethodInfoPtr_GetDateTimeParseException_Private_Static_Exception_byref_DateTimeResult_0;

		// Token: 0x020000E7 RID: 231
		public sealed class MatchNumberDelegate : MulticastDelegate
		{
			// Token: 0x06000C81 RID: 3201 RVA: 0x0004BC2C File Offset: 0x00049E2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227844, XrefRangeEnd = 1227851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MatchNumberDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DateTimeParse.MatchNumberDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.MatchNumberDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C82 RID: 3202 RVA: 0x0004BCA4 File Offset: 0x00049EA4
			[CallerCount(0)]
			public unsafe bool Invoke(ref __DTString str, int digitLen, out int result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(str);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digitLen;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.MatchNumberDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_byref___DTString_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000C83 RID: 3203 RVA: 0x0004BD33 File Offset: 0x00049F33
			// Note: this type is marked as 'beforefieldinit'.
			static MatchNumberDelegate()
			{
				Il2CppClassPointerStore<DateTimeParse.MatchNumberDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, "MatchNumberDelegate");
				DateTimeParse.MatchNumberDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse.MatchNumberDelegate>.NativeClassPtr, 100665208);
				DateTimeParse.MatchNumberDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_byref___DTString_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse.MatchNumberDelegate>.NativeClassPtr, 100665209);
			}

			// Token: 0x06000C84 RID: 3204 RVA: 0x00005EF1 File Offset: 0x000040F1
			public MatchNumberDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B31 RID: 2865
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000B32 RID: 2866
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_byref___DTString_Int32_byref_Int32_0;
		}

		// Token: 0x020000E8 RID: 232
		[ObfuscatedName("System.DateTimeParse/DTT")]
		public enum EnumNInternalSealedvaEnNuMoNuDaMoYeNuTiUnique
		{
			// Token: 0x04000B34 RID: 2868
			End,
			// Token: 0x04000B35 RID: 2869
			NumEnd,
			// Token: 0x04000B36 RID: 2870
			NumAmpm,
			// Token: 0x04000B37 RID: 2871
			NumSpace,
			// Token: 0x04000B38 RID: 2872
			NumDatesep,
			// Token: 0x04000B39 RID: 2873
			NumTimesep,
			// Token: 0x04000B3A RID: 2874
			MonthEnd,
			// Token: 0x04000B3B RID: 2875
			MonthSpace,
			// Token: 0x04000B3C RID: 2876
			MonthDatesep,
			// Token: 0x04000B3D RID: 2877
			NumDatesuff,
			// Token: 0x04000B3E RID: 2878
			NumTimesuff,
			// Token: 0x04000B3F RID: 2879
			DayOfWeek,
			// Token: 0x04000B40 RID: 2880
			YearSpace,
			// Token: 0x04000B41 RID: 2881
			YearDateSep,
			// Token: 0x04000B42 RID: 2882
			YearEnd,
			// Token: 0x04000B43 RID: 2883
			TimeZone,
			// Token: 0x04000B44 RID: 2884
			Era,
			// Token: 0x04000B45 RID: 2885
			NumUTCTimeMark,
			// Token: 0x04000B46 RID: 2886
			Unk,
			// Token: 0x04000B47 RID: 2887
			NumLocalTimeMark,
			// Token: 0x04000B48 RID: 2888
			Max
		}

		// Token: 0x020000E9 RID: 233
		public enum TM
		{
			// Token: 0x04000B4A RID: 2890
			NotSet = -1,
			// Token: 0x04000B4B RID: 2891
			AM,
			// Token: 0x04000B4C RID: 2892
			PM
		}

		// Token: 0x020000EA RID: 234
		public enum DS
		{
			// Token: 0x04000B4E RID: 2894
			EnumValue0,
			// Token: 0x04000B4F RID: 2895
			N,
			// Token: 0x04000B50 RID: 2896
			NN,
			// Token: 0x04000B51 RID: 2897
			D_Nd,
			// Token: 0x04000B52 RID: 2898
			D_NN,
			// Token: 0x04000B53 RID: 2899
			D_NNd,
			// Token: 0x04000B54 RID: 2900
			D_M,
			// Token: 0x04000B55 RID: 2901
			D_MN,
			// Token: 0x04000B56 RID: 2902
			D_NM,
			// Token: 0x04000B57 RID: 2903
			D_MNd,
			// Token: 0x04000B58 RID: 2904
			D_NDS,
			// Token: 0x04000B59 RID: 2905
			D_Y,
			// Token: 0x04000B5A RID: 2906
			D_YN,
			// Token: 0x04000B5B RID: 2907
			D_YNd,
			// Token: 0x04000B5C RID: 2908
			D_YM,
			// Token: 0x04000B5D RID: 2909
			D_YMd,
			// Token: 0x04000B5E RID: 2910
			D_S,
			// Token: 0x04000B5F RID: 2911
			T_S,
			// Token: 0x04000B60 RID: 2912
			T_Nt,
			// Token: 0x04000B61 RID: 2913
			T_NNt,
			// Token: 0x04000B62 RID: 2914
			EnumValue20,
			// Token: 0x04000B63 RID: 2915
			DX_NN,
			// Token: 0x04000B64 RID: 2916
			DX_NNN,
			// Token: 0x04000B65 RID: 2917
			DX_MN,
			// Token: 0x04000B66 RID: 2918
			DX_NM,
			// Token: 0x04000B67 RID: 2919
			DX_MNN,
			// Token: 0x04000B68 RID: 2920
			DX_DS,
			// Token: 0x04000B69 RID: 2921
			DX_DSN,
			// Token: 0x04000B6A RID: 2922
			DX_NDS,
			// Token: 0x04000B6B RID: 2923
			DX_NNDS,
			// Token: 0x04000B6C RID: 2924
			DX_YNN,
			// Token: 0x04000B6D RID: 2925
			DX_YMN,
			// Token: 0x04000B6E RID: 2926
			DX_YN,
			// Token: 0x04000B6F RID: 2927
			DX_YM,
			// Token: 0x04000B70 RID: 2928
			TX_N,
			// Token: 0x04000B71 RID: 2929
			TX_NN,
			// Token: 0x04000B72 RID: 2930
			TX_NNN,
			// Token: 0x04000B73 RID: 2931
			TX_TS,
			// Token: 0x04000B74 RID: 2932
			DX_NNY
		}

		// Token: 0x020000EB RID: 235
		[ObfuscatedName("System.DateTimeParse/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique : Object
		{
			// Token: 0x06000C85 RID: 3205 RVA: 0x0004BD74 File Offset: 0x00049F74
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C86 RID: 3206 RVA: 0x0004BDC0 File Offset: 0x00049FC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1227851, XrefRangeEnd = 1227862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DateTimeParse.MatchNumberDelegate _DoStrictParse_b__98_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeMethodInfoPtr__DoStrictParse_b__98_0_Internal_MatchNumberDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DateTimeParse.MatchNumberDelegate>(intPtr3) : null;
			}

			// Token: 0x06000C87 RID: 3207 RVA: 0x0004BE18 File Offset: 0x0004A018
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique()
			{
				Il2CppClassPointerStore<DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DateTimeParse>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr);
				DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr, "<>9");
				DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9__98_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr, "<>9__98_0");
				DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr, 100665211);
				DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeMethodInfoPtr__DoStrictParse_b__98_0_Internal_MatchNumberDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>.NativeClassPtr, 100665212);
			}

			// Token: 0x06000C88 RID: 3208 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000224 RID: 548
			// (get) Token: 0x06000C89 RID: 3209 RVA: 0x0004BE94 File Offset: 0x0004A094
			// (set) Token: 0x06000C8A RID: 3210 RVA: 0x0004BEBF File Offset: 0x0004A0BF
			public unsafe static DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000225 RID: 549
			// (get) Token: 0x06000C8B RID: 3211 RVA: 0x0004BED4 File Offset: 0x0004A0D4
			// (set) Token: 0x06000C8C RID: 3212 RVA: 0x0004BEFF File Offset: 0x0004A0FF
			public unsafe static Func<DateTimeParse.MatchNumberDelegate> __9__98_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9__98_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DateTimeParse.MatchNumberDelegate>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DateTimeParse.ObjectCompilerGeneratedNPrivateSealedObFu1MaUnique.NativeFieldInfoPtr___9__98_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000B75 RID: 2933
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000B76 RID: 2934
			private static readonly IntPtr NativeFieldInfoPtr___9__98_0;

			// Token: 0x04000B77 RID: 2935
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000B78 RID: 2936
			private static readonly IntPtr NativeMethodInfoPtr__DoStrictParse_b__98_0_Internal_MatchNumberDelegate_0;
		}
	}
}
