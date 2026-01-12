using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;
using Il2CppSystem.Text;

namespace Il2CppSystem.Numerics
{
	// Token: 0x02000009 RID: 9
	public static class BigNumber : Object
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x00006650 File Offset: 0x00004850
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1152661, RefRangeEnd = 1152665, XrefRangeStart = 1152656, XrefRangeEnd = 1152661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryValidateParseStyleInteger(NumberStyles style, out ArgumentException e)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref style;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BigNumber.NativeMethodInfoPtr_TryValidateParseStyleInteger_Internal_Static_Boolean_NumberStyles_byref_ArgumentException_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			e = ((intPtr4 == 0) ? null : new ArgumentException(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000066D4 File Offset: 0x000048D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1152694, RefRangeEnd = 1152697, XrefRangeStart = 1152665, XrefRangeEnd = 1152694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseBigInteger(ReadOnlySpan<char> value, NumberStyles style, NumberFormatInfo info, out BigInteger result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BigNumber.NativeMethodInfoPtr_TryParseBigInteger_Internal_Static_Boolean_ReadOnlySpan_1_Char_NumberStyles_NumberFormatInfo_byref_BigInteger_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new BigInteger(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00006788 File Offset: 0x00004988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152697, XrefRangeEnd = 1152708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BigInteger ParseBigInteger(string value, NumberStyles style, NumberFormatInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigNumber.NativeMethodInfoPtr_ParseBigInteger_Internal_Static_BigInteger_String_NumberStyles_NumberFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new BigInteger(intPtr);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00006808 File Offset: 0x00004A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152708, XrefRangeEnd = 1152717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BigInteger ParseBigInteger(ReadOnlySpan<char> value, NumberStyles style, NumberFormatInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigNumber.NativeMethodInfoPtr_ParseBigInteger_Internal_Static_BigInteger_ReadOnlySpan_1_Char_NumberStyles_NumberFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new BigInteger(intPtr);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00006888 File Offset: 0x00004A88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152717, XrefRangeEnd = 1152732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HexNumberToBigInteger(ref BigNumber.BigNumberBuffer number, ref BigInteger value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(number);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigNumber.NativeMethodInfoPtr_HexNumberToBigInteger_Private_Static_Boolean_byref_BigNumberBuffer_byref_BigInteger_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000068FC File Offset: 0x00004AFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1152758, RefRangeEnd = 1152759, XrefRangeStart = 1152732, XrefRangeEnd = 1152758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool NumberToBigInteger(ref BigNumber.BigNumberBuffer number, ref BigInteger value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(number);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigNumber.NativeMethodInfoPtr_NumberToBigInteger_Private_Static_Boolean_byref_BigNumberBuffer_byref_BigInteger_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00006970 File Offset: 0x00004B70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152759, XrefRangeEnd = 1152760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigNumber.NativeMethodInfoPtr_ParseFormatSpecifier_Internal_Static_Char_ReadOnlySpan_1_Char_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000069DC File Offset: 0x00004BDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1152839, RefRangeEnd = 1152840, XrefRangeStart = 1152760, XrefRangeEnd = 1152839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatBigIntegerToHex(bool targetSpan, BigInteger value, char format, int digits, NumberFormatInfo info, Span<char> destination, out int charsWritten, out bool spanSuccess)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetSpan;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref digits;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charsWritten;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &spanSuccess;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigNumber.NativeMethodInfoPtr_FormatBigIntegerToHex_Private_Static_String_Boolean_BigInteger_Char_Int32_NumberFormatInfo_Span_1_Char_byref_Int32_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00006AC8 File Offset: 0x00004CC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152840, XrefRangeEnd = 1152844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatBigInteger(BigInteger value, string format, NumberFormatInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigNumber.NativeMethodInfoPtr_FormatBigInteger_Internal_Static_String_BigInteger_String_NumberFormatInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00006B50 File Offset: 0x00004D50
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1152895, RefRangeEnd = 1152899, XrefRangeStart = 1152844, XrefRangeEnd = 1152895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatBigInteger(bool targetSpan, BigInteger value, string formatString, ReadOnlySpan<char> formatSpan, NumberFormatInfo info, Span<char> destination, out int charsWritten, out bool spanSuccess)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetSpan;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(formatString);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatSpan);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charsWritten;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &spanSuccess;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigNumber.NativeMethodInfoPtr_FormatBigInteger_Private_Static_String_Boolean_BigInteger_String_ReadOnlySpan_1_Char_NumberFormatInfo_Span_1_Char_byref_Int32_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00006C44 File Offset: 0x00004E44
		// Note: this type is marked as 'beforefieldinit'.
		static BigNumber()
		{
			Il2CppClassPointerStore<BigNumber>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Numerics.dll", "System.Numerics", "BigNumber");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BigNumber>.NativeClassPtr);
			BigNumber.NativeMethodInfoPtr_TryValidateParseStyleInteger_Internal_Static_Boolean_NumberStyles_byref_ArgumentException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, 100663427);
			BigNumber.NativeMethodInfoPtr_TryParseBigInteger_Internal_Static_Boolean_ReadOnlySpan_1_Char_NumberStyles_NumberFormatInfo_byref_BigInteger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, 100663428);
			BigNumber.NativeMethodInfoPtr_ParseBigInteger_Internal_Static_BigInteger_String_NumberStyles_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, 100663429);
			BigNumber.NativeMethodInfoPtr_ParseBigInteger_Internal_Static_BigInteger_ReadOnlySpan_1_Char_NumberStyles_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, 100663430);
			BigNumber.NativeMethodInfoPtr_HexNumberToBigInteger_Private_Static_Boolean_byref_BigNumberBuffer_byref_BigInteger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, 100663431);
			BigNumber.NativeMethodInfoPtr_NumberToBigInteger_Private_Static_Boolean_byref_BigNumberBuffer_byref_BigInteger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, 100663432);
			BigNumber.NativeMethodInfoPtr_ParseFormatSpecifier_Internal_Static_Char_ReadOnlySpan_1_Char_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, 100663433);
			BigNumber.NativeMethodInfoPtr_FormatBigIntegerToHex_Private_Static_String_Boolean_BigInteger_Char_Int32_NumberFormatInfo_Span_1_Char_byref_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, 100663434);
			BigNumber.NativeMethodInfoPtr_FormatBigInteger_Internal_Static_String_BigInteger_String_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, 100663435);
			BigNumber.NativeMethodInfoPtr_FormatBigInteger_Private_Static_String_Boolean_BigInteger_String_ReadOnlySpan_1_Char_NumberFormatInfo_Span_1_Char_byref_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, 100663436);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000020F4 File Offset: 0x000002F4
		public BigNumber(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_TryValidateParseStyleInteger_Internal_Static_Boolean_NumberStyles_byref_ArgumentException_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_TryParseBigInteger_Internal_Static_Boolean_ReadOnlySpan_1_Char_NumberStyles_NumberFormatInfo_byref_BigInteger_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_ParseBigInteger_Internal_Static_BigInteger_String_NumberStyles_NumberFormatInfo_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_ParseBigInteger_Internal_Static_BigInteger_ReadOnlySpan_1_Char_NumberStyles_NumberFormatInfo_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_HexNumberToBigInteger_Private_Static_Boolean_byref_BigNumberBuffer_byref_BigInteger_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_NumberToBigInteger_Private_Static_Boolean_byref_BigNumberBuffer_byref_BigInteger_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_ParseFormatSpecifier_Internal_Static_Char_ReadOnlySpan_1_Char_byref_Int32_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_FormatBigIntegerToHex_Private_Static_String_Boolean_BigInteger_Char_Int32_NumberFormatInfo_Span_1_Char_byref_Int32_byref_Boolean_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_FormatBigInteger_Internal_Static_String_BigInteger_String_NumberFormatInfo_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_FormatBigInteger_Private_Static_String_Boolean_BigInteger_String_ReadOnlySpan_1_Char_NumberFormatInfo_Span_1_Char_byref_Int32_byref_Boolean_0;

		// Token: 0x0200000A RID: 10
		public sealed class BigNumberBuffer : ValueType
		{
			// Token: 0x060000B0 RID: 176 RVA: 0x00006D3C File Offset: 0x00004F3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1152651, XrefRangeEnd = 1152656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static BigNumber.BigNumberBuffer Create()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BigNumber.BigNumberBuffer.NativeMethodInfoPtr_Create_Public_Static_BigNumberBuffer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new BigNumber.BigNumberBuffer(intPtr);
			}

			// Token: 0x060000B1 RID: 177 RVA: 0x00006D78 File Offset: 0x00004F78
			// Note: this type is marked as 'beforefieldinit'.
			static BigNumberBuffer()
			{
				Il2CppClassPointerStore<BigNumber.BigNumberBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BigNumber>.NativeClassPtr, "BigNumberBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BigNumber.BigNumberBuffer>.NativeClassPtr);
				BigNumber.BigNumberBuffer.NativeFieldInfoPtr_digits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BigNumber.BigNumberBuffer>.NativeClassPtr, "digits");
				BigNumber.BigNumberBuffer.NativeFieldInfoPtr_precision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BigNumber.BigNumberBuffer>.NativeClassPtr, "precision");
				BigNumber.BigNumberBuffer.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BigNumber.BigNumberBuffer>.NativeClassPtr, "scale");
				BigNumber.BigNumberBuffer.NativeFieldInfoPtr_sign = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BigNumber.BigNumberBuffer>.NativeClassPtr, "sign");
				BigNumber.BigNumberBuffer.NativeMethodInfoPtr_Create_Public_Static_BigNumberBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BigNumber.BigNumberBuffer>.NativeClassPtr, 100663437);
			}

			// Token: 0x060000B2 RID: 178 RVA: 0x00005528 File Offset: 0x00003728
			public BigNumberBuffer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000B3 RID: 179 RVA: 0x00006E07 File Offset: 0x00005007
			public BigNumberBuffer()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BigNumber.BigNumberBuffer>.NativeClassPtr))
			{
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x060000B4 RID: 180 RVA: 0x00006E1C File Offset: 0x0000501C
			// (set) Token: 0x060000B5 RID: 181 RVA: 0x00006E50 File Offset: 0x00005050
			public unsafe StringBuilder digits
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BigNumber.BigNumberBuffer.NativeFieldInfoPtr_digits);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BigNumber.BigNumberBuffer.NativeFieldInfoPtr_digits), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x060000B6 RID: 182 RVA: 0x00006E78 File Offset: 0x00005078
			// (set) Token: 0x060000B7 RID: 183 RVA: 0x00006EA0 File Offset: 0x000050A0
			public unsafe int precision
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BigNumber.BigNumberBuffer.NativeFieldInfoPtr_precision);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BigNumber.BigNumberBuffer.NativeFieldInfoPtr_precision)) = value;
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x060000B8 RID: 184 RVA: 0x00006EC4 File Offset: 0x000050C4
			// (set) Token: 0x060000B9 RID: 185 RVA: 0x00006EEC File Offset: 0x000050EC
			public unsafe int scale
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BigNumber.BigNumberBuffer.NativeFieldInfoPtr_scale);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BigNumber.BigNumberBuffer.NativeFieldInfoPtr_scale)) = value;
				}
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x060000BA RID: 186 RVA: 0x00006F10 File Offset: 0x00005110
			// (set) Token: 0x060000BB RID: 187 RVA: 0x00006F38 File Offset: 0x00005138
			public unsafe bool sign
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BigNumber.BigNumberBuffer.NativeFieldInfoPtr_sign);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BigNumber.BigNumberBuffer.NativeFieldInfoPtr_sign)) = value;
				}
			}

			// Token: 0x040000AC RID: 172
			private static readonly IntPtr NativeFieldInfoPtr_digits;

			// Token: 0x040000AD RID: 173
			private static readonly IntPtr NativeFieldInfoPtr_precision;

			// Token: 0x040000AE RID: 174
			private static readonly IntPtr NativeFieldInfoPtr_scale;

			// Token: 0x040000AF RID: 175
			private static readonly IntPtr NativeFieldInfoPtr_sign;

			// Token: 0x040000B0 RID: 176
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_BigNumberBuffer_0;
		}
	}
}
