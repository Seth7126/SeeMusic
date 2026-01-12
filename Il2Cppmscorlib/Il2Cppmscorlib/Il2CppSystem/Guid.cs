using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000F6 RID: 246
	[Serializable]
	[StructLayout(2)]
	public struct Guid
	{
		// Token: 0x06000D0F RID: 3343 RVA: 0x0004E288 File Offset: 0x0004C488
		[CallerCount(104)]
		[CachedScanResults(RefRangeStart = 1230043, RefRangeEnd = 1230147, XrefRangeStart = 1230042, XrefRangeEnd = 1230043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Guid NewGuid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_NewGuid_Public_Static_Guid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0004E2CC File Offset: 0x0004C4CC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1230149, RefRangeEnd = 1230158, XrefRangeStart = 1230147, XrefRangeEnd = 1230149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Guid(Il2CppStructArray<byte> b)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0004E318 File Offset: 0x0004C518
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230159, RefRangeEnd = 1230160, XrefRangeStart = 1230158, XrefRangeEnd = 1230159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Guid(ReadOnlySpan<byte> b)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr__ctor_Public_Void_ReadOnlySpan_1_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0004E368 File Offset: 0x0004C568
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1230160, RefRangeEnd = 1230162, XrefRangeStart = 1230160, XrefRangeEnd = 1230160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Guid(int a, short b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref e;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref f;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref g;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref h;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref j;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int16_Int16_Byte_Byte_Byte_Byte_Byte_Byte_Byte_Byte_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0004E470 File Offset: 0x0004C670
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1230165, RefRangeEnd = 1230183, XrefRangeStart = 1230162, XrefRangeEnd = 1230165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Guid(string g)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(g);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr__ctor_Public_Void_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0004E4BC File Offset: 0x0004C6BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1230186, RefRangeEnd = 1230188, XrefRangeStart = 1230183, XrefRangeEnd = 1230186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Guid Parse(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_Parse_Public_Static_Guid_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0004E514 File Offset: 0x0004C714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230188, XrefRangeEnd = 1230189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Guid Parse(ReadOnlySpan<char> input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_Parse_Public_Static_Guid_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0004E574 File Offset: 0x0004C774
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230202, RefRangeEnd = 1230203, XrefRangeStart = 1230189, XrefRangeEnd = 1230202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseExact(string input, string format, out Guid result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_TryParseExact_Public_Static_Boolean_String_String_byref_Guid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0004E5F8 File Offset: 0x0004C7F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230203, XrefRangeEnd = 1230204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseExact(ReadOnlySpan<char> input, ReadOnlySpan<char> format, out Guid result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_TryParseExact_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_byref_Guid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0004E688 File Offset: 0x0004C888
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1230212, RefRangeEnd = 1230216, XrefRangeStart = 1230204, XrefRangeEnd = 1230212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseGuid(ReadOnlySpan<char> guidString, Guid.GuidStyles flags, ref Guid.GuidResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(guidString));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_TryParseGuid_Private_Static_Boolean_ReadOnlySpan_1_Char_GuidStyles_byref_GuidResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0004E714 File Offset: 0x0004C914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230216, XrefRangeEnd = 1230303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseGuidWithHexPrefix(ReadOnlySpan<char> guidString, ref Guid.GuidResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(guidString));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_TryParseGuidWithHexPrefix_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_GuidResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0004E78C File Offset: 0x0004C98C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230303, XrefRangeEnd = 1230327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseGuidWithNoStyle(ReadOnlySpan<char> guidString, ref Guid.GuidResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(guidString));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_TryParseGuidWithNoStyle_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_GuidResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0004E804 File Offset: 0x0004CA04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230327, XrefRangeEnd = 1230333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseGuidWithDashes(ReadOnlySpan<char> guidString, ref Guid.GuidResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(guidString));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_TryParseGuidWithDashes_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_GuidResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0004E87C File Offset: 0x0004CA7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230333, XrefRangeEnd = 1230334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StringToShort(ReadOnlySpan<char> str, int requiredLength, int flags, out short result, ref Guid.GuidResult parseResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(str));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requiredLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parseResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_StringToShort_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_Int32_byref_Int16_byref_GuidResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0004E92C File Offset: 0x0004CB2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230334, XrefRangeEnd = 1230335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StringToShort(ReadOnlySpan<char> str, ref int parsePos, int requiredLength, int flags, out short result, ref Guid.GuidResult parseResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(str));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &parsePos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requiredLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parseResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_StringToShort_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_Int32_Int32_Int32_byref_Int16_byref_GuidResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0004E9F0 File Offset: 0x0004CBF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230335, XrefRangeEnd = 1230336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StringToInt(ReadOnlySpan<char> str, int requiredLength, int flags, out int result, ref Guid.GuidResult parseResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(str));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requiredLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parseResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_StringToInt_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_Int32_byref_Int32_byref_GuidResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0004EAA0 File Offset: 0x0004CCA0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1230340, RefRangeEnd = 1230351, XrefRangeStart = 1230336, XrefRangeEnd = 1230340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StringToInt(ReadOnlySpan<char> str, ref int parsePos, int requiredLength, int flags, out int result, ref Guid.GuidResult parseResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(str));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &parsePos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requiredLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parseResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_StringToInt_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_Int32_Int32_Int32_byref_Int32_byref_GuidResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0004EB64 File Offset: 0x0004CD64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230352, RefRangeEnd = 1230353, XrefRangeStart = 1230351, XrefRangeEnd = 1230352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StringToLong(ReadOnlySpan<char> str, ref int parsePos, int flags, out long result, ref Guid.GuidResult parseResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(str));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &parsePos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parseResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_StringToLong_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_Int32_Int32_byref_Int64_byref_GuidResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0004EC18 File Offset: 0x0004CE18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230379, RefRangeEnd = 1230380, XrefRangeStart = 1230353, XrefRangeEnd = 1230379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<char> EatAllWhitespace(ReadOnlySpan<char> str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(str));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_EatAllWhitespace_Private_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0004EC70 File Offset: 0x0004CE70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1230382, RefRangeEnd = 1230385, XrefRangeStart = 1230380, XrefRangeEnd = 1230382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsHexPrefix(ReadOnlySpan<char> str, int i)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(str));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_IsHexPrefix_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0004ECE0 File Offset: 0x0004CEE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230385, RefRangeEnd = 1230386, XrefRangeStart = 1230385, XrefRangeEnd = 1230385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteByteHelper(Span<byte> destination)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_WriteByteHelper_Private_Void_Span_1_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x0004ED30 File Offset: 0x0004CF30
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1230393, RefRangeEnd = 1230402, XrefRangeStart = 1230386, XrefRangeEnd = 1230393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ToByteArray()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_ToByteArray_Public_Il2CppStructArray_1_Byte_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0004ED78 File Offset: 0x0004CF78
		[CallerCount(100)]
		[CachedScanResults(RefRangeStart = 1230405, RefRangeEnd = 1230505, XrefRangeStart = 1230402, XrefRangeEnd = 1230405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x0004EDB4 File Offset: 0x0004CFB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230505, RefRangeEnd = 1230506, XrefRangeStart = 1230505, XrefRangeEnd = 1230505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0004EDF8 File Offset: 0x0004CFF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230509, RefRangeEnd = 1230510, XrefRangeStart = 1230506, XrefRangeEnd = 1230509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0004EE50 File Offset: 0x0004D050
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230510, RefRangeEnd = 1230511, XrefRangeStart = 1230510, XrefRangeEnd = 1230510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(Guid g)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref g;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Guid_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0004EEA4 File Offset: 0x0004D0A4
		[CallerCount(0)]
		public unsafe int GetResult(uint me, uint them)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref me;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref them;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_GetResult_Private_Int32_UInt32_UInt32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x0004EF0C File Offset: 0x0004D10C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230511, XrefRangeEnd = 1230514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x0004EF64 File Offset: 0x0004D164
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230514, RefRangeEnd = 1230515, XrefRangeStart = 1230514, XrefRangeEnd = 1230514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Guid value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Guid_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0004EFB8 File Offset: 0x0004D1B8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1169978, RefRangeEnd = 1169992, XrefRangeStart = 1169978, XrefRangeEnd = 1169992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Guid a, Guid b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Guid_Guid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0004F020 File Offset: 0x0004D220
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1230515, RefRangeEnd = 1230516, XrefRangeStart = 1230515, XrefRangeEnd = 1230515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Guid a, Guid b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Guid_Guid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0004F088 File Offset: 0x0004D288
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1230517, RefRangeEnd = 1230529, XrefRangeStart = 1230516, XrefRangeEnd = 1230517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_ToString_Public_String_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x0004F0DC File Offset: 0x0004D2DC
		[CallerCount(0)]
		public unsafe static char HexToChar(int a)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_HexToChar_Private_Static_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0004F130 File Offset: 0x0004D330
		[CallerCount(0)]
		public unsafe static int HexsToChars(char* guidChars, int a, int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(guidChars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_HexsToChars_Private_Static_Int32_ptr_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x0004F1B0 File Offset: 0x0004D3B0
		[CallerCount(0)]
		public unsafe static int HexsToCharsHexOutput(char* guidChars, int a, int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(guidChars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_HexsToCharsHexOutput_Private_Static_Int32_ptr_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0004F230 File Offset: 0x0004D430
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1230545, RefRangeEnd = 1230548, XrefRangeStart = 1230529, XrefRangeEnd = 1230545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0004F29C File Offset: 0x0004D49C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1230565, RefRangeEnd = 1230567, XrefRangeStart = 1230548, XrefRangeEnd = 1230565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charsWritten;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_TryFormat_Public_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0004F32C File Offset: 0x0004D52C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230567, XrefRangeEnd = 1230568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_ISpanFormattable_TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charsWritten;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.NativeMethodInfoPtr_System_ISpanFormattable_TryFormat_Private_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0004F3D4 File Offset: 0x0004D5D4
		// Note: this type is marked as 'beforefieldinit'.
		static Guid()
		{
			Il2CppClassPointerStore<Guid>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Guid");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Guid>.NativeClassPtr);
			Guid.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "Empty");
			Guid.NativeFieldInfoPtr__a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_a");
			Guid.NativeFieldInfoPtr__b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_b");
			Guid.NativeFieldInfoPtr__c = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_c");
			Guid.NativeFieldInfoPtr__d = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_d");
			Guid.NativeFieldInfoPtr__e = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_e");
			Guid.NativeFieldInfoPtr__f = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_f");
			Guid.NativeFieldInfoPtr__g = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_g");
			Guid.NativeFieldInfoPtr__h = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_h");
			Guid.NativeFieldInfoPtr__i = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_i");
			Guid.NativeFieldInfoPtr__j = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_j");
			Guid.NativeFieldInfoPtr__k = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid>.NativeClassPtr, "_k");
			Guid.NativeMethodInfoPtr_NewGuid_Public_Static_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665252);
			Guid.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665253);
			Guid.NativeMethodInfoPtr__ctor_Public_Void_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665254);
			Guid.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int16_Int16_Byte_Byte_Byte_Byte_Byte_Byte_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665255);
			Guid.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665256);
			Guid.NativeMethodInfoPtr_Parse_Public_Static_Guid_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665257);
			Guid.NativeMethodInfoPtr_Parse_Public_Static_Guid_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665258);
			Guid.NativeMethodInfoPtr_TryParseExact_Public_Static_Boolean_String_String_byref_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665259);
			Guid.NativeMethodInfoPtr_TryParseExact_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_byref_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665260);
			Guid.NativeMethodInfoPtr_TryParseGuid_Private_Static_Boolean_ReadOnlySpan_1_Char_GuidStyles_byref_GuidResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665261);
			Guid.NativeMethodInfoPtr_TryParseGuidWithHexPrefix_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_GuidResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665262);
			Guid.NativeMethodInfoPtr_TryParseGuidWithNoStyle_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_GuidResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665263);
			Guid.NativeMethodInfoPtr_TryParseGuidWithDashes_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_GuidResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665264);
			Guid.NativeMethodInfoPtr_StringToShort_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_Int32_byref_Int16_byref_GuidResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665265);
			Guid.NativeMethodInfoPtr_StringToShort_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_Int32_Int32_Int32_byref_Int16_byref_GuidResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665266);
			Guid.NativeMethodInfoPtr_StringToInt_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_Int32_byref_Int32_byref_GuidResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665267);
			Guid.NativeMethodInfoPtr_StringToInt_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_Int32_Int32_Int32_byref_Int32_byref_GuidResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665268);
			Guid.NativeMethodInfoPtr_StringToLong_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_Int32_Int32_byref_Int64_byref_GuidResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665269);
			Guid.NativeMethodInfoPtr_EatAllWhitespace_Private_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665270);
			Guid.NativeMethodInfoPtr_IsHexPrefix_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665271);
			Guid.NativeMethodInfoPtr_WriteByteHelper_Private_Void_Span_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665272);
			Guid.NativeMethodInfoPtr_ToByteArray_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665273);
			Guid.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665274);
			Guid.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665275);
			Guid.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665276);
			Guid.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665277);
			Guid.NativeMethodInfoPtr_GetResult_Private_Int32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665278);
			Guid.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665279);
			Guid.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665280);
			Guid.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Guid_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665281);
			Guid.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Guid_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665282);
			Guid.NativeMethodInfoPtr_ToString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665283);
			Guid.NativeMethodInfoPtr_HexToChar_Private_Static_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665284);
			Guid.NativeMethodInfoPtr_HexsToChars_Private_Static_Int32_ptr_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665285);
			Guid.NativeMethodInfoPtr_HexsToCharsHexOutput_Private_Static_Int32_ptr_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665286);
			Guid.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665287);
			Guid.NativeMethodInfoPtr_TryFormat_Public_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665288);
			Guid.NativeMethodInfoPtr_System_ISpanFormattable_TryFormat_Private_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid>.NativeClassPtr, 100665289);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0004F7EC File Offset: 0x0004D9EC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Guid>.NativeClassPtr, ref this));
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x0004F800 File Offset: 0x0004DA00
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x0004F81E File Offset: 0x0004DA1E
		public unsafe static Guid Empty
		{
			get
			{
				Guid guid;
				IL2CPP.il2cpp_field_static_get_value(Guid.NativeFieldInfoPtr_Empty, (void*)(&guid));
				return guid;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Guid.NativeFieldInfoPtr_Empty, (void*)(&value));
			}
		}

		// Token: 0x04000C1D RID: 3101
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x04000C1E RID: 3102
		private static readonly IntPtr NativeFieldInfoPtr__a;

		// Token: 0x04000C1F RID: 3103
		private static readonly IntPtr NativeFieldInfoPtr__b;

		// Token: 0x04000C20 RID: 3104
		private static readonly IntPtr NativeFieldInfoPtr__c;

		// Token: 0x04000C21 RID: 3105
		private static readonly IntPtr NativeFieldInfoPtr__d;

		// Token: 0x04000C22 RID: 3106
		private static readonly IntPtr NativeFieldInfoPtr__e;

		// Token: 0x04000C23 RID: 3107
		private static readonly IntPtr NativeFieldInfoPtr__f;

		// Token: 0x04000C24 RID: 3108
		private static readonly IntPtr NativeFieldInfoPtr__g;

		// Token: 0x04000C25 RID: 3109
		private static readonly IntPtr NativeFieldInfoPtr__h;

		// Token: 0x04000C26 RID: 3110
		private static readonly IntPtr NativeFieldInfoPtr__i;

		// Token: 0x04000C27 RID: 3111
		private static readonly IntPtr NativeFieldInfoPtr__j;

		// Token: 0x04000C28 RID: 3112
		private static readonly IntPtr NativeFieldInfoPtr__k;

		// Token: 0x04000C29 RID: 3113
		private static readonly IntPtr NativeMethodInfoPtr_NewGuid_Public_Static_Guid_0;

		// Token: 0x04000C2A RID: 3114
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000C2B RID: 3115
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ReadOnlySpan_1_Byte_0;

		// Token: 0x04000C2C RID: 3116
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int16_Int16_Byte_Byte_Byte_Byte_Byte_Byte_Byte_Byte_0;

		// Token: 0x04000C2D RID: 3117
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000C2E RID: 3118
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_Guid_String_0;

		// Token: 0x04000C2F RID: 3119
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_Guid_ReadOnlySpan_1_Char_0;

		// Token: 0x04000C30 RID: 3120
		private static readonly IntPtr NativeMethodInfoPtr_TryParseExact_Public_Static_Boolean_String_String_byref_Guid_0;

		// Token: 0x04000C31 RID: 3121
		private static readonly IntPtr NativeMethodInfoPtr_TryParseExact_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_byref_Guid_0;

		// Token: 0x04000C32 RID: 3122
		private static readonly IntPtr NativeMethodInfoPtr_TryParseGuid_Private_Static_Boolean_ReadOnlySpan_1_Char_GuidStyles_byref_GuidResult_0;

		// Token: 0x04000C33 RID: 3123
		private static readonly IntPtr NativeMethodInfoPtr_TryParseGuidWithHexPrefix_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_GuidResult_0;

		// Token: 0x04000C34 RID: 3124
		private static readonly IntPtr NativeMethodInfoPtr_TryParseGuidWithNoStyle_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_GuidResult_0;

		// Token: 0x04000C35 RID: 3125
		private static readonly IntPtr NativeMethodInfoPtr_TryParseGuidWithDashes_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_GuidResult_0;

		// Token: 0x04000C36 RID: 3126
		private static readonly IntPtr NativeMethodInfoPtr_StringToShort_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_Int32_byref_Int16_byref_GuidResult_0;

		// Token: 0x04000C37 RID: 3127
		private static readonly IntPtr NativeMethodInfoPtr_StringToShort_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_Int32_Int32_Int32_byref_Int16_byref_GuidResult_0;

		// Token: 0x04000C38 RID: 3128
		private static readonly IntPtr NativeMethodInfoPtr_StringToInt_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_Int32_byref_Int32_byref_GuidResult_0;

		// Token: 0x04000C39 RID: 3129
		private static readonly IntPtr NativeMethodInfoPtr_StringToInt_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_Int32_Int32_Int32_byref_Int32_byref_GuidResult_0;

		// Token: 0x04000C3A RID: 3130
		private static readonly IntPtr NativeMethodInfoPtr_StringToLong_Private_Static_Boolean_ReadOnlySpan_1_Char_byref_Int32_Int32_byref_Int64_byref_GuidResult_0;

		// Token: 0x04000C3B RID: 3131
		private static readonly IntPtr NativeMethodInfoPtr_EatAllWhitespace_Private_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04000C3C RID: 3132
		private static readonly IntPtr NativeMethodInfoPtr_IsHexPrefix_Private_Static_Boolean_ReadOnlySpan_1_Char_Int32_0;

		// Token: 0x04000C3D RID: 3133
		private static readonly IntPtr NativeMethodInfoPtr_WriteByteHelper_Private_Void_Span_1_Byte_0;

		// Token: 0x04000C3E RID: 3134
		private static readonly IntPtr NativeMethodInfoPtr_ToByteArray_Public_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000C3F RID: 3135
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000C40 RID: 3136
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000C41 RID: 3137
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000C42 RID: 3138
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Guid_0;

		// Token: 0x04000C43 RID: 3139
		private static readonly IntPtr NativeMethodInfoPtr_GetResult_Private_Int32_UInt32_UInt32_0;

		// Token: 0x04000C44 RID: 3140
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000C45 RID: 3141
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Guid_0;

		// Token: 0x04000C46 RID: 3142
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Guid_Guid_0;

		// Token: 0x04000C47 RID: 3143
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Guid_Guid_0;

		// Token: 0x04000C48 RID: 3144
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_String_0;

		// Token: 0x04000C49 RID: 3145
		private static readonly IntPtr NativeMethodInfoPtr_HexToChar_Private_Static_Char_Int32_0;

		// Token: 0x04000C4A RID: 3146
		private static readonly IntPtr NativeMethodInfoPtr_HexsToChars_Private_Static_Int32_ptr_Char_Int32_Int32_0;

		// Token: 0x04000C4B RID: 3147
		private static readonly IntPtr NativeMethodInfoPtr_HexsToCharsHexOutput_Private_Static_Int32_ptr_Char_Int32_Int32_0;

		// Token: 0x04000C4C RID: 3148
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0;

		// Token: 0x04000C4D RID: 3149
		private static readonly IntPtr NativeMethodInfoPtr_TryFormat_Public_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_0;

		// Token: 0x04000C4E RID: 3150
		private static readonly IntPtr NativeMethodInfoPtr_System_ISpanFormattable_TryFormat_Private_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0;

		// Token: 0x04000C4F RID: 3151
		[FieldOffset(0)]
		public int _a;

		// Token: 0x04000C50 RID: 3152
		[FieldOffset(4)]
		public short _b;

		// Token: 0x04000C51 RID: 3153
		[FieldOffset(6)]
		public short _c;

		// Token: 0x04000C52 RID: 3154
		[FieldOffset(8)]
		public byte _d;

		// Token: 0x04000C53 RID: 3155
		[FieldOffset(9)]
		public byte _e;

		// Token: 0x04000C54 RID: 3156
		[FieldOffset(10)]
		public byte _f;

		// Token: 0x04000C55 RID: 3157
		[FieldOffset(11)]
		public byte _g;

		// Token: 0x04000C56 RID: 3158
		[FieldOffset(12)]
		public byte _h;

		// Token: 0x04000C57 RID: 3159
		[FieldOffset(13)]
		public byte _i;

		// Token: 0x04000C58 RID: 3160
		[FieldOffset(14)]
		public byte _j;

		// Token: 0x04000C59 RID: 3161
		[FieldOffset(15)]
		public byte _k;

		// Token: 0x020000F7 RID: 247
		[Flags]
		public enum GuidStyles
		{
			// Token: 0x04000C5B RID: 3163
			None = 0,
			// Token: 0x04000C5C RID: 3164
			AllowParenthesis = 1,
			// Token: 0x04000C5D RID: 3165
			AllowBraces = 2,
			// Token: 0x04000C5E RID: 3166
			AllowDashes = 4,
			// Token: 0x04000C5F RID: 3167
			AllowHexPrefix = 8,
			// Token: 0x04000C60 RID: 3168
			RequireParenthesis = 16,
			// Token: 0x04000C61 RID: 3169
			RequireBraces = 32,
			// Token: 0x04000C62 RID: 3170
			RequireDashes = 64,
			// Token: 0x04000C63 RID: 3171
			RequireHexPrefix = 128,
			// Token: 0x04000C64 RID: 3172
			HexFormat = 160,
			// Token: 0x04000C65 RID: 3173
			NumberFormat = 0,
			// Token: 0x04000C66 RID: 3174
			DigitFormat = 64,
			// Token: 0x04000C67 RID: 3175
			BraceFormat = 96,
			// Token: 0x04000C68 RID: 3176
			ParenthesisFormat = 80,
			// Token: 0x04000C69 RID: 3177
			Any = 15
		}

		// Token: 0x020000F8 RID: 248
		public enum GuidParseThrowStyle
		{
			// Token: 0x04000C6B RID: 3179
			None,
			// Token: 0x04000C6C RID: 3180
			All,
			// Token: 0x04000C6D RID: 3181
			AllButOverflow
		}

		// Token: 0x020000F9 RID: 249
		public enum ParseFailureKind
		{
			// Token: 0x04000C6F RID: 3183
			None,
			// Token: 0x04000C70 RID: 3184
			ArgumentNull,
			// Token: 0x04000C71 RID: 3185
			Format,
			// Token: 0x04000C72 RID: 3186
			FormatWithParameter,
			// Token: 0x04000C73 RID: 3187
			NativeException,
			// Token: 0x04000C74 RID: 3188
			FormatWithInnerException
		}

		// Token: 0x020000FA RID: 250
		public sealed class GuidResult : ValueType
		{
			// Token: 0x06000D39 RID: 3385 RVA: 0x0004F830 File Offset: 0x0004DA30
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Init(Guid.GuidParseThrowStyle canThrow)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref canThrow;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.GuidResult.NativeMethodInfoPtr_Init_Internal_Void_GuidParseThrowStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000D3A RID: 3386 RVA: 0x0004F88C File Offset: 0x0004DA8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230013, XrefRangeEnd = 1230014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetFailure(Exception nativeException)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nativeException);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.GuidResult.NativeMethodInfoPtr_SetFailure_Internal_Void_Exception_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000D3B RID: 3387 RVA: 0x0004F8EC File Offset: 0x0004DAEC
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1230018, RefRangeEnd = 1230023, XrefRangeStart = 1230014, XrefRangeEnd = 1230018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetFailure(Guid.ParseFailureKind failure, string failureMessageID)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.GuidResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D3C RID: 3388 RVA: 0x0004F960 File Offset: 0x0004DB60
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1230027, RefRangeEnd = 1230031, XrefRangeStart = 1230023, XrefRangeEnd = 1230027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetFailure(Guid.ParseFailureKind failure, string failureMessageID, Object failureMessageFormatArgument)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.GuidResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D3D RID: 3389 RVA: 0x0004F9EC File Offset: 0x0004DBEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230031, XrefRangeEnd = 1230035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetFailure(Guid.ParseFailureKind failure, string failureMessageID, Object failureMessageFormatArgument, string failureArgumentName, Exception innerException)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref failure;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(failureMessageID);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(failureMessageFormatArgument);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(failureArgumentName);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.GuidResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_String_Exception_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D3E RID: 3390 RVA: 0x0004FAA8 File Offset: 0x0004DCA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1230035, XrefRangeEnd = 1230042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Exception GetGuidParseException()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Guid.GuidResult.NativeMethodInfoPtr_GetGuidParseException_Internal_Exception_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}

			// Token: 0x06000D3F RID: 3391 RVA: 0x0004FB04 File Offset: 0x0004DD04
			// Note: this type is marked as 'beforefieldinit'.
			static GuidResult()
			{
				Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Guid>.NativeClassPtr, "GuidResult");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr);
				Guid.GuidResult.NativeFieldInfoPtr__parsedGuid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, "_parsedGuid");
				Guid.GuidResult.NativeFieldInfoPtr__throwStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, "_throwStyle");
				Guid.GuidResult.NativeFieldInfoPtr__failure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, "_failure");
				Guid.GuidResult.NativeFieldInfoPtr__failureMessageID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, "_failureMessageID");
				Guid.GuidResult.NativeFieldInfoPtr__failureMessageFormatArgument = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, "_failureMessageFormatArgument");
				Guid.GuidResult.NativeFieldInfoPtr__failureArgumentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, "_failureArgumentName");
				Guid.GuidResult.NativeFieldInfoPtr__innerException = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, "_innerException");
				Guid.GuidResult.NativeMethodInfoPtr_Init_Internal_Void_GuidParseThrowStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, 100665290);
				Guid.GuidResult.NativeMethodInfoPtr_SetFailure_Internal_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, 100665291);
				Guid.GuidResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, 100665292);
				Guid.GuidResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, 100665293);
				Guid.GuidResult.NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, 100665294);
				Guid.GuidResult.NativeMethodInfoPtr_GetGuidParseException_Internal_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr, 100665295);
			}

			// Token: 0x06000D40 RID: 3392 RVA: 0x00007B0B File Offset: 0x00005D0B
			public GuidResult(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000D41 RID: 3393 RVA: 0x0004FC33 File Offset: 0x0004DE33
			public GuidResult()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Guid.GuidResult>.NativeClassPtr))
			{
			}

			// Token: 0x17000250 RID: 592
			// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0004FC48 File Offset: 0x0004DE48
			// (set) Token: 0x06000D43 RID: 3395 RVA: 0x0004FC70 File Offset: 0x0004DE70
			public unsafe Guid _parsedGuid
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__parsedGuid);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__parsedGuid)) = value;
				}
			}

			// Token: 0x17000251 RID: 593
			// (get) Token: 0x06000D44 RID: 3396 RVA: 0x0004FC94 File Offset: 0x0004DE94
			// (set) Token: 0x06000D45 RID: 3397 RVA: 0x0004FCBC File Offset: 0x0004DEBC
			public unsafe Guid.GuidParseThrowStyle _throwStyle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__throwStyle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__throwStyle)) = value;
				}
			}

			// Token: 0x17000252 RID: 594
			// (get) Token: 0x06000D46 RID: 3398 RVA: 0x0004FCE0 File Offset: 0x0004DEE0
			// (set) Token: 0x06000D47 RID: 3399 RVA: 0x0004FD08 File Offset: 0x0004DF08
			public unsafe Guid.ParseFailureKind _failure
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__failure);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__failure)) = value;
				}
			}

			// Token: 0x17000253 RID: 595
			// (get) Token: 0x06000D48 RID: 3400 RVA: 0x0004FD2C File Offset: 0x0004DF2C
			// (set) Token: 0x06000D49 RID: 3401 RVA: 0x0004FD55 File Offset: 0x0004DF55
			public unsafe string _failureMessageID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__failureMessageID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__failureMessageID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000254 RID: 596
			// (get) Token: 0x06000D4A RID: 3402 RVA: 0x0004FD7C File Offset: 0x0004DF7C
			// (set) Token: 0x06000D4B RID: 3403 RVA: 0x0004FDB0 File Offset: 0x0004DFB0
			public unsafe Object _failureMessageFormatArgument
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__failureMessageFormatArgument);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__failureMessageFormatArgument), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000255 RID: 597
			// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0004FDD8 File Offset: 0x0004DFD8
			// (set) Token: 0x06000D4D RID: 3405 RVA: 0x0004FE01 File Offset: 0x0004E001
			public unsafe string _failureArgumentName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__failureArgumentName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__failureArgumentName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000256 RID: 598
			// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0004FE28 File Offset: 0x0004E028
			// (set) Token: 0x06000D4F RID: 3407 RVA: 0x0004FE5C File Offset: 0x0004E05C
			public unsafe Exception _innerException
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__innerException);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Guid.GuidResult.NativeFieldInfoPtr__innerException), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C75 RID: 3189
			private static readonly IntPtr NativeFieldInfoPtr__parsedGuid;

			// Token: 0x04000C76 RID: 3190
			private static readonly IntPtr NativeFieldInfoPtr__throwStyle;

			// Token: 0x04000C77 RID: 3191
			private static readonly IntPtr NativeFieldInfoPtr__failure;

			// Token: 0x04000C78 RID: 3192
			private static readonly IntPtr NativeFieldInfoPtr__failureMessageID;

			// Token: 0x04000C79 RID: 3193
			private static readonly IntPtr NativeFieldInfoPtr__failureMessageFormatArgument;

			// Token: 0x04000C7A RID: 3194
			private static readonly IntPtr NativeFieldInfoPtr__failureArgumentName;

			// Token: 0x04000C7B RID: 3195
			private static readonly IntPtr NativeFieldInfoPtr__innerException;

			// Token: 0x04000C7C RID: 3196
			private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_GuidParseThrowStyle_0;

			// Token: 0x04000C7D RID: 3197
			private static readonly IntPtr NativeMethodInfoPtr_SetFailure_Internal_Void_Exception_0;

			// Token: 0x04000C7E RID: 3198
			private static readonly IntPtr NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_0;

			// Token: 0x04000C7F RID: 3199
			private static readonly IntPtr NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_0;

			// Token: 0x04000C80 RID: 3200
			private static readonly IntPtr NativeMethodInfoPtr_SetFailure_Internal_Void_ParseFailureKind_String_Object_String_Exception_0;

			// Token: 0x04000C81 RID: 3201
			private static readonly IntPtr NativeMethodInfoPtr_GetGuidParseException_Internal_Exception_0;
		}
	}
}
