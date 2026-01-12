using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200000E RID: 14
	public class FormatProvider : Object
	{
		// Token: 0x060000CE RID: 206 RVA: 0x00007530 File Offset: 0x00005730
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1153328, RefRangeEnd = 1153329, XrefRangeStart = 1153314, XrefRangeEnd = 1153328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FormatBigInteger(ref Il2CppSystem.Text.ValueStringBuilder sb, int precision, int scale, bool sign, ReadOnlySpan<char> format, NumberFormatInfo numberFormatInfo, Il2CppStructArray<char> digits, int startIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref precision;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sign;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(format);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(numberFormatInfo);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(digits);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.NativeMethodInfoPtr_FormatBigInteger_Internal_Static_Void_byref_ValueStringBuilder_Int32_Int32_Boolean_ReadOnlySpan_1_Char_NumberFormatInfo_Il2CppStructArray_1_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00007610 File Offset: 0x00005810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153329, XrefRangeEnd = 1153344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryStringToBigInteger(ReadOnlySpan<char> s, NumberStyles styles, NumberFormatInfo numberFormatInfo, StringBuilder receiver, out int precision, out int scale, out bool sign)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styles;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(numberFormatInfo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(receiver);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &precision;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scale;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sign;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.NativeMethodInfoPtr_TryStringToBigInteger_Internal_Static_Boolean_ReadOnlySpan_1_Char_NumberStyles_NumberFormatInfo_StringBuilder_byref_Int32_byref_Int32_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000076E8 File Offset: 0x000058E8
		// Note: this type is marked as 'beforefieldinit'.
		static FormatProvider()
		{
			Il2CppClassPointerStore<FormatProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Numerics.dll", "System.Globalization", "FormatProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FormatProvider>.NativeClassPtr);
			FormatProvider.NativeMethodInfoPtr_FormatBigInteger_Internal_Static_Void_byref_ValueStringBuilder_Int32_Int32_Boolean_ReadOnlySpan_1_Char_NumberFormatInfo_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider>.NativeClassPtr, 100663449);
			FormatProvider.NativeMethodInfoPtr_TryStringToBigInteger_Internal_Static_Boolean_ReadOnlySpan_1_Char_NumberStyles_NumberFormatInfo_StringBuilder_byref_Int32_byref_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider>.NativeClassPtr, 100663450);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000020F4 File Offset: 0x000002F4
		public FormatProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_FormatBigInteger_Internal_Static_Void_byref_ValueStringBuilder_Int32_Int32_Boolean_ReadOnlySpan_1_Char_NumberFormatInfo_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_TryStringToBigInteger_Internal_Static_Boolean_ReadOnlySpan_1_Char_NumberStyles_NumberFormatInfo_StringBuilder_byref_Int32_byref_Int32_byref_Boolean_0;

		// Token: 0x0200000F RID: 15
		public class Number : Object
		{
			// Token: 0x060000D2 RID: 210 RVA: 0x00007740 File Offset: 0x00005940
			[CallerCount(0)]
			public unsafe static bool IsWhite(char ch)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ch;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_IsWhite_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000D3 RID: 211 RVA: 0x00007794 File Offset: 0x00005994
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1152954, RefRangeEnd = 1152961, XrefRangeStart = 1152949, XrefRangeEnd = 1152954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static char* MatchChars(char* p, char* pEnd, string str)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pEnd);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_MatchChars_Private_Static_ptr_Char_ptr_Char_ptr_Char_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<char*>(intPtr3) : null;
			}

			// Token: 0x060000D4 RID: 212 RVA: 0x00007824 File Offset: 0x00005A24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152961, XrefRangeEnd = 1152962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static char* MatchChars(char* p, char* pEnd, char* str)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pEnd);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_MatchChars_Private_Static_ptr_Char_ptr_Char_ptr_Char_ptr_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<char*>(intPtr3) : null;
			}

			// Token: 0x060000D5 RID: 213 RVA: 0x000078B4 File Offset: 0x00005AB4
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1153052, RefRangeEnd = 1153055, XrefRangeStart = 1152962, XrefRangeEnd = 1153052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool ParseNumber(ref char* str, char* strEnd, NumberStyles options, ref FormatProvider.Number.NumberBuffer number, StringBuilder sb, NumberFormatInfo numfmt, bool parseDecimal)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &str;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(strEnd);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sb);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(numfmt);
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parseDecimal;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_ParseNumber_Private_Static_Boolean_byref_ptr_Char_ptr_Char_NumberStyles_byref_NumberBuffer_StringBuilder_NumberFormatInfo_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000D6 RID: 214 RVA: 0x0000798C File Offset: 0x00005B8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153055, XrefRangeEnd = 1153056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TrailingZeros(ReadOnlySpan<char> s, int index)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_TrailingZeros_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000D7 RID: 215 RVA: 0x000079F8 File Offset: 0x00005BF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153056, XrefRangeEnd = 1153068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool TryStringToNumber(ReadOnlySpan<char> str, NumberStyles options, ref FormatProvider.Number.NumberBuffer number, StringBuilder sb, NumberFormatInfo numfmt, bool parseDecimal)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(str);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sb);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(numfmt);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parseDecimal;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_TryStringToNumber_Internal_Static_Boolean_ReadOnlySpan_1_Char_NumberStyles_byref_NumberBuffer_StringBuilder_NumberFormatInfo_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000D8 RID: 216 RVA: 0x00007ABC File Offset: 0x00005CBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153068, XrefRangeEnd = 1153069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Int32ToDecChars(char* buffer, ref int index, uint value, int digits)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_Int32ToDecChars_Internal_Static_Void_ptr_Char_byref_Int32_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000D9 RID: 217 RVA: 0x00007B40 File Offset: 0x00005D40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153069, XrefRangeEnd = 1153075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static char ParseFormatSpecifier(ReadOnlySpan<char> format, out int digits)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(format);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &digits;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_ParseFormatSpecifier_Internal_Static_Char_ReadOnlySpan_1_Char_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000DA RID: 218 RVA: 0x00007BAC File Offset: 0x00005DAC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1153101, RefRangeEnd = 1153102, XrefRangeStart = 1153075, XrefRangeEnd = 1153101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void NumberToString(ref Il2CppSystem.Text.ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, char format, int nMaxDigits, NumberFormatInfo info, bool isDecimal)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMaxDigits;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDecimal;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_NumberToString_Internal_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Char_Int32_NumberFormatInfo_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000DB RID: 219 RVA: 0x00007C5C File Offset: 0x00005E5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153102, XrefRangeEnd = 1153121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void FormatCurrency(ref Il2CppSystem.Text.ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMinDigits;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMaxDigits;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_FormatCurrency_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000DC RID: 220 RVA: 0x00007CFC File Offset: 0x00005EFC
			[CallerCount(0)]
			public unsafe static int wcslen(char* s)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_wcslen_Private_Static_Int32_ptr_Char_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000DD RID: 221 RVA: 0x00007D54 File Offset: 0x00005F54
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1153152, RefRangeEnd = 1153156, XrefRangeStart = 1153121, XrefRangeEnd = 1153152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void FormatFixed(ref Il2CppSystem.Text.ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, Il2CppStructArray<int> groupDigits, string sDecimal, string sGroup)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMinDigits;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMaxDigits;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(groupDigits);
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sDecimal);
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sGroup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_FormatFixed_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_Il2CppStructArray_1_Int32_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000DE RID: 222 RVA: 0x00007E3C File Offset: 0x0000603C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153156, XrefRangeEnd = 1153173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void FormatNumber(ref Il2CppSystem.Text.ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMinDigits;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMaxDigits;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_FormatNumber_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000DF RID: 223 RVA: 0x00007EDC File Offset: 0x000060DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153173, XrefRangeEnd = 1153187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void FormatScientific(ref Il2CppSystem.Text.ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMinDigits;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMaxDigits;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expChar;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_FormatScientific_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000E0 RID: 224 RVA: 0x00007F8C File Offset: 0x0000618C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1153200, RefRangeEnd = 1153202, XrefRangeStart = 1153187, XrefRangeEnd = 1153200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void FormatExponent(ref Il2CppSystem.Text.ValueStringBuilder sb, NumberFormatInfo info, int value, char expChar, int minDigits, bool positiveSign)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expChar;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minDigits;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref positiveSign;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_FormatExponent_Private_Static_Void_byref_ValueStringBuilder_NumberFormatInfo_Int32_Char_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000E1 RID: 225 RVA: 0x0000803C File Offset: 0x0000623C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1153202, XrefRangeEnd = 1153221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void FormatGeneral(ref Il2CppSystem.Text.ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar, bool bSuppressScientific)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMinDigits;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMaxDigits;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expChar;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bSuppressScientific;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_FormatGeneral_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_Char_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000E2 RID: 226 RVA: 0x00008100 File Offset: 0x00006300
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1153240, RefRangeEnd = 1153241, XrefRangeStart = 1153221, XrefRangeEnd = 1153240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void FormatPercent(ref Il2CppSystem.Text.ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMinDigits;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nMaxDigits;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_FormatPercent_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000E3 RID: 227 RVA: 0x000081A0 File Offset: 0x000063A0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1153241, RefRangeEnd = 1153244, XrefRangeStart = 1153241, XrefRangeEnd = 1153241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void RoundNumber(ref FormatProvider.Number.NumberBuffer number, int pos)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &number;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_RoundNumber_Private_Static_Void_byref_NumberBuffer_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000E4 RID: 228 RVA: 0x000081FC File Offset: 0x000063FC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1153248, RefRangeEnd = 1153250, XrefRangeStart = 1153244, XrefRangeEnd = 1153248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int FindSection(ReadOnlySpan<char> format, int section)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(format);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref section;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_FindSection_Private_Static_Int32_ReadOnlySpan_1_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000E5 RID: 229 RVA: 0x00008268 File Offset: 0x00006468
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1153313, RefRangeEnd = 1153314, XrefRangeStart = 1153250, XrefRangeEnd = 1153313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void NumberToStringFormat(ref Il2CppSystem.Text.ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, ReadOnlySpan<char> format, NumberFormatInfo info)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(sb);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &number;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(format);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NativeMethodInfoPtr_NumberToStringFormat_Internal_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_ReadOnlySpan_1_Char_NumberFormatInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000E6 RID: 230 RVA: 0x000082F8 File Offset: 0x000064F8
			// Note: this type is marked as 'beforefieldinit'.
			static Number()
			{
				Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FormatProvider>.NativeClassPtr, "Number");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr);
				FormatProvider.Number.NativeFieldInfoPtr_s_posCurrencyFormats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, "s_posCurrencyFormats");
				FormatProvider.Number.NativeFieldInfoPtr_s_negCurrencyFormats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, "s_negCurrencyFormats");
				FormatProvider.Number.NativeFieldInfoPtr_s_posPercentFormats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, "s_posPercentFormats");
				FormatProvider.Number.NativeFieldInfoPtr_s_negPercentFormats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, "s_negPercentFormats");
				FormatProvider.Number.NativeFieldInfoPtr_s_negNumberFormats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, "s_negNumberFormats");
				FormatProvider.Number.NativeFieldInfoPtr_s_posNumberFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, "s_posNumberFormat");
				FormatProvider.Number.NativeMethodInfoPtr_IsWhite_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663451);
				FormatProvider.Number.NativeMethodInfoPtr_MatchChars_Private_Static_ptr_Char_ptr_Char_ptr_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663452);
				FormatProvider.Number.NativeMethodInfoPtr_MatchChars_Private_Static_ptr_Char_ptr_Char_ptr_Char_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663453);
				FormatProvider.Number.NativeMethodInfoPtr_ParseNumber_Private_Static_Boolean_byref_ptr_Char_ptr_Char_NumberStyles_byref_NumberBuffer_StringBuilder_NumberFormatInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663454);
				FormatProvider.Number.NativeMethodInfoPtr_TrailingZeros_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663455);
				FormatProvider.Number.NativeMethodInfoPtr_TryStringToNumber_Internal_Static_Boolean_ReadOnlySpan_1_Char_NumberStyles_byref_NumberBuffer_StringBuilder_NumberFormatInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663456);
				FormatProvider.Number.NativeMethodInfoPtr_Int32ToDecChars_Internal_Static_Void_ptr_Char_byref_Int32_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663457);
				FormatProvider.Number.NativeMethodInfoPtr_ParseFormatSpecifier_Internal_Static_Char_ReadOnlySpan_1_Char_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663458);
				FormatProvider.Number.NativeMethodInfoPtr_NumberToString_Internal_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Char_Int32_NumberFormatInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663459);
				FormatProvider.Number.NativeMethodInfoPtr_FormatCurrency_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663460);
				FormatProvider.Number.NativeMethodInfoPtr_wcslen_Private_Static_Int32_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663461);
				FormatProvider.Number.NativeMethodInfoPtr_FormatFixed_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_Il2CppStructArray_1_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663462);
				FormatProvider.Number.NativeMethodInfoPtr_FormatNumber_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663463);
				FormatProvider.Number.NativeMethodInfoPtr_FormatScientific_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663464);
				FormatProvider.Number.NativeMethodInfoPtr_FormatExponent_Private_Static_Void_byref_ValueStringBuilder_NumberFormatInfo_Int32_Char_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663465);
				FormatProvider.Number.NativeMethodInfoPtr_FormatGeneral_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663466);
				FormatProvider.Number.NativeMethodInfoPtr_FormatPercent_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663467);
				FormatProvider.Number.NativeMethodInfoPtr_RoundNumber_Private_Static_Void_byref_NumberBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663468);
				FormatProvider.Number.NativeMethodInfoPtr_FindSection_Private_Static_Int32_ReadOnlySpan_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663469);
				FormatProvider.Number.NativeMethodInfoPtr_NumberToStringFormat_Internal_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_ReadOnlySpan_1_Char_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, 100663470);
			}

			// Token: 0x060000E7 RID: 231 RVA: 0x000020F4 File Offset: 0x000002F4
			public Number(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000852C File Offset: 0x0000672C
			// (set) Token: 0x060000E9 RID: 233 RVA: 0x00008557 File Offset: 0x00006757
			public unsafe static Il2CppStringArray s_posCurrencyFormats
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FormatProvider.Number.NativeFieldInfoPtr_s_posCurrencyFormats, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FormatProvider.Number.NativeFieldInfoPtr_s_posCurrencyFormats, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x060000EA RID: 234 RVA: 0x0000856C File Offset: 0x0000676C
			// (set) Token: 0x060000EB RID: 235 RVA: 0x00008597 File Offset: 0x00006797
			public unsafe static Il2CppStringArray s_negCurrencyFormats
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FormatProvider.Number.NativeFieldInfoPtr_s_negCurrencyFormats, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FormatProvider.Number.NativeFieldInfoPtr_s_negCurrencyFormats, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x060000EC RID: 236 RVA: 0x000085AC File Offset: 0x000067AC
			// (set) Token: 0x060000ED RID: 237 RVA: 0x000085D7 File Offset: 0x000067D7
			public unsafe static Il2CppStringArray s_posPercentFormats
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FormatProvider.Number.NativeFieldInfoPtr_s_posPercentFormats, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FormatProvider.Number.NativeFieldInfoPtr_s_posPercentFormats, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x060000EE RID: 238 RVA: 0x000085EC File Offset: 0x000067EC
			// (set) Token: 0x060000EF RID: 239 RVA: 0x00008617 File Offset: 0x00006817
			public unsafe static Il2CppStringArray s_negPercentFormats
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FormatProvider.Number.NativeFieldInfoPtr_s_negPercentFormats, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FormatProvider.Number.NativeFieldInfoPtr_s_negPercentFormats, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000862C File Offset: 0x0000682C
			// (set) Token: 0x060000F1 RID: 241 RVA: 0x00008657 File Offset: 0x00006857
			public unsafe static Il2CppStringArray s_negNumberFormats
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FormatProvider.Number.NativeFieldInfoPtr_s_negNumberFormats, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FormatProvider.Number.NativeFieldInfoPtr_s_negNumberFormats, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x060000F2 RID: 242 RVA: 0x0000866C File Offset: 0x0000686C
			// (set) Token: 0x060000F3 RID: 243 RVA: 0x0000868C File Offset: 0x0000688C
			public unsafe static string s_posNumberFormat
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FormatProvider.Number.NativeFieldInfoPtr_s_posNumberFormat, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FormatProvider.Number.NativeFieldInfoPtr_s_posNumberFormat, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040000C2 RID: 194
			private static readonly IntPtr NativeFieldInfoPtr_s_posCurrencyFormats;

			// Token: 0x040000C3 RID: 195
			private static readonly IntPtr NativeFieldInfoPtr_s_negCurrencyFormats;

			// Token: 0x040000C4 RID: 196
			private static readonly IntPtr NativeFieldInfoPtr_s_posPercentFormats;

			// Token: 0x040000C5 RID: 197
			private static readonly IntPtr NativeFieldInfoPtr_s_negPercentFormats;

			// Token: 0x040000C6 RID: 198
			private static readonly IntPtr NativeFieldInfoPtr_s_negNumberFormats;

			// Token: 0x040000C7 RID: 199
			private static readonly IntPtr NativeFieldInfoPtr_s_posNumberFormat;

			// Token: 0x040000C8 RID: 200
			private static readonly IntPtr NativeMethodInfoPtr_IsWhite_Private_Static_Boolean_Char_0;

			// Token: 0x040000C9 RID: 201
			private static readonly IntPtr NativeMethodInfoPtr_MatchChars_Private_Static_ptr_Char_ptr_Char_ptr_Char_String_0;

			// Token: 0x040000CA RID: 202
			private static readonly IntPtr NativeMethodInfoPtr_MatchChars_Private_Static_ptr_Char_ptr_Char_ptr_Char_ptr_Char_0;

			// Token: 0x040000CB RID: 203
			private static readonly IntPtr NativeMethodInfoPtr_ParseNumber_Private_Static_Boolean_byref_ptr_Char_ptr_Char_NumberStyles_byref_NumberBuffer_StringBuilder_NumberFormatInfo_Boolean_0;

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeMethodInfoPtr_TrailingZeros_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_0;

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeMethodInfoPtr_TryStringToNumber_Internal_Static_Boolean_ReadOnlySpan_1_Char_NumberStyles_byref_NumberBuffer_StringBuilder_NumberFormatInfo_Boolean_0;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeMethodInfoPtr_Int32ToDecChars_Internal_Static_Void_ptr_Char_byref_Int32_UInt32_Int32_0;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeMethodInfoPtr_ParseFormatSpecifier_Internal_Static_Char_ReadOnlySpan_1_Char_byref_Int32_0;

			// Token: 0x040000D0 RID: 208
			private static readonly IntPtr NativeMethodInfoPtr_NumberToString_Internal_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Char_Int32_NumberFormatInfo_Boolean_0;

			// Token: 0x040000D1 RID: 209
			private static readonly IntPtr NativeMethodInfoPtr_FormatCurrency_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_0;

			// Token: 0x040000D2 RID: 210
			private static readonly IntPtr NativeMethodInfoPtr_wcslen_Private_Static_Int32_ptr_Char_0;

			// Token: 0x040000D3 RID: 211
			private static readonly IntPtr NativeMethodInfoPtr_FormatFixed_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_Il2CppStructArray_1_Int32_String_String_0;

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeMethodInfoPtr_FormatNumber_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_0;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeMethodInfoPtr_FormatScientific_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_Char_0;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeMethodInfoPtr_FormatExponent_Private_Static_Void_byref_ValueStringBuilder_NumberFormatInfo_Int32_Char_Int32_Boolean_0;

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeMethodInfoPtr_FormatGeneral_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_Char_Boolean_0;

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeMethodInfoPtr_FormatPercent_Private_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_Int32_Int32_NumberFormatInfo_0;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeMethodInfoPtr_RoundNumber_Private_Static_Void_byref_NumberBuffer_Int32_0;

			// Token: 0x040000DA RID: 218
			private static readonly IntPtr NativeMethodInfoPtr_FindSection_Private_Static_Int32_ReadOnlySpan_1_Char_Int32_0;

			// Token: 0x040000DB RID: 219
			private static readonly IntPtr NativeMethodInfoPtr_NumberToStringFormat_Internal_Static_Void_byref_ValueStringBuilder_byref_NumberBuffer_ReadOnlySpan_1_Char_NumberFormatInfo_0;

			// Token: 0x02000010 RID: 16
			[StructLayout(2)]
			public struct NumberBuffer
			{
				// Token: 0x1700001C RID: 28
				// (get) Token: 0x060000F4 RID: 244 RVA: 0x000086A4 File Offset: 0x000068A4
				public unsafe char* digits
				{
					[CallerCount(55)]
					[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatProvider.Number.NumberBuffer.NativeMethodInfoPtr_get_digits_Public_get_ptr_Char_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<char*>(intPtr3) : null;
					}
				}

				// Token: 0x060000F5 RID: 245 RVA: 0x000086EC File Offset: 0x000068EC
				// Note: this type is marked as 'beforefieldinit'.
				static NumberBuffer()
				{
					Il2CppClassPointerStore<FormatProvider.Number.NumberBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FormatProvider.Number>.NativeClassPtr, "NumberBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FormatProvider.Number.NumberBuffer>.NativeClassPtr);
					FormatProvider.Number.NumberBuffer.NativeFieldInfoPtr_precision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatProvider.Number.NumberBuffer>.NativeClassPtr, "precision");
					FormatProvider.Number.NumberBuffer.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatProvider.Number.NumberBuffer>.NativeClassPtr, "scale");
					FormatProvider.Number.NumberBuffer.NativeFieldInfoPtr_sign = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatProvider.Number.NumberBuffer>.NativeClassPtr, "sign");
					FormatProvider.Number.NumberBuffer.NativeFieldInfoPtr_overrideDigits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatProvider.Number.NumberBuffer>.NativeClassPtr, "overrideDigits");
					FormatProvider.Number.NumberBuffer.NativeMethodInfoPtr_get_digits_Public_get_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatProvider.Number.NumberBuffer>.NativeClassPtr, 100663472);
				}

				// Token: 0x060000F6 RID: 246 RVA: 0x0000877B File Offset: 0x0000697B
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FormatProvider.Number.NumberBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x040000DC RID: 220
				private static readonly IntPtr NativeFieldInfoPtr_precision;

				// Token: 0x040000DD RID: 221
				private static readonly IntPtr NativeFieldInfoPtr_scale;

				// Token: 0x040000DE RID: 222
				private static readonly IntPtr NativeFieldInfoPtr_sign;

				// Token: 0x040000DF RID: 223
				private static readonly IntPtr NativeFieldInfoPtr_overrideDigits;

				// Token: 0x040000E0 RID: 224
				private static readonly IntPtr NativeMethodInfoPtr_get_digits_Public_get_ptr_Char_0;

				// Token: 0x040000E1 RID: 225
				[FieldOffset(0)]
				public int precision;

				// Token: 0x040000E2 RID: 226
				[FieldOffset(4)]
				public int scale;

				// Token: 0x040000E3 RID: 227
				[FieldOffset(8)]
				[MarshalAs(4)]
				public bool sign;

				// Token: 0x040000E4 RID: 228
				[FieldOffset(16)]
				public IntPtr overrideDigits;
			}
		}
	}
}
