using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000C6 RID: 198
	public static class UriHelper : Object
	{
		// Token: 0x06000856 RID: 2134 RVA: 0x0002C5C8 File Offset: 0x0002A7C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569629, RefRangeEnd = 569630, XrefRangeStart = 569617, XrefRangeEnd = 569629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TestForSubPath(char* pMe, ushort meLength, char* pShe, ushort sheLength, bool ignoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pMe);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref meLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pShe);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sheLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_TestForSubPath_Internal_Static_Boolean_ptr_Char_UInt16_ptr_Char_UInt16_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0002C674 File Offset: 0x0002A874
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 569675, RefRangeEnd = 569682, XrefRangeStart = 569630, XrefRangeEnd = 569675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> EscapeString(string input, int start, int end, Il2CppStructArray<char> dest, ref int destPos, bool isUriString, char force1, char force2, char rsvd)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destPos;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isUriString;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref force1;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref force2;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rsvd;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_EscapeString_Internal_Static_Il2CppStructArray_1_Char_String_Int32_Int32_Il2CppStructArray_1_Char_byref_Int32_Boolean_Char_Char_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0002C774 File Offset: 0x0002A974
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 569686, RefRangeEnd = 569691, XrefRangeStart = 569682, XrefRangeEnd = 569686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> EnsureDestinationSize(char* pStr, Il2CppStructArray<char> dest, int currentInputPos, short charsToAdd, short minReallocateChars, ref int destPos, int prevInputPos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pStr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentInputPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charsToAdd;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minReallocateChars;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destPos;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prevInputPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_EnsureDestinationSize_Private_Static_Il2CppStructArray_1_Char_ptr_Char_Il2CppStructArray_1_Char_Int32_Int16_Int16_byref_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0002C84C File Offset: 0x0002AA4C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 569696, RefRangeEnd = 569703, XrefRangeStart = 569691, XrefRangeEnd = 569696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> UnescapeString(string input, int start, int end, Il2CppStructArray<char> dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destPosition;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rsvd1;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rsvd2;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rsvd3;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unescapeMode;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isQuery;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_UnescapeString_Internal_Static_Il2CppStructArray_1_Char_String_Int32_Int32_Il2CppStructArray_1_Char_byref_Int32_Char_Char_Char_UnescapeMode_UriParser_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0002C978 File Offset: 0x0002AB78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569772, RefRangeEnd = 569774, XrefRangeStart = 569703, XrefRangeEnd = 569772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> UnescapeString(char* pStr, int start, int end, Il2CppStructArray<char> dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pStr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destPosition;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rsvd1;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rsvd2;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rsvd3;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unescapeMode;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(syntax);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isQuery;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_UnescapeString_Internal_Static_Il2CppStructArray_1_Char_ptr_Char_Int32_Int32_Il2CppStructArray_1_Char_byref_Int32_Char_Char_Char_UnescapeMode_UriParser_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0002CAA4 File Offset: 0x0002ACA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569807, RefRangeEnd = 569808, XrefRangeStart = 569774, XrefRangeEnd = 569807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MatchUTF8Sequence(char* pDest, Il2CppStructArray<char> dest, ref int destOffset, Il2CppStructArray<char> unescapedChars, int charCount, Il2CppStructArray<byte> bytes, int byteCount, bool isQuery, bool iriParsing)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(unescapedChars);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isQuery;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref iriParsing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_MatchUTF8Sequence_Internal_Static_Void_ptr_Char_Il2CppStructArray_1_Char_byref_Int32_Il2CppStructArray_1_Char_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0002CB98 File Offset: 0x0002AD98
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 569813, RefRangeEnd = 569822, XrefRangeStart = 569808, XrefRangeEnd = 569813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EscapeAsciiChar(char ch, Il2CppStructArray<char> to, ref int pos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(to);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_EscapeAsciiChar_Internal_Static_Void_Char_Il2CppStructArray_1_Char_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0002CC0C File Offset: 0x0002AE0C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 569823, RefRangeEnd = 569830, XrefRangeStart = 569822, XrefRangeEnd = 569823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char EscapedAscii(char digit, char next)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref digit;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref next;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_EscapedAscii_Internal_Static_Char_Char_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0002CC74 File Offset: 0x0002AE74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569830, RefRangeEnd = 569832, XrefRangeStart = 569830, XrefRangeEnd = 569830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNotSafeForUnescape(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_IsNotSafeForUnescape_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0002CCC8 File Offset: 0x0002AEC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569847, RefRangeEnd = 569848, XrefRangeStart = 569832, XrefRangeEnd = 569847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsReservedUnreservedOrHash(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_IsReservedUnreservedOrHash_Private_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0002CD1C File Offset: 0x0002AF1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 569863, RefRangeEnd = 569865, XrefRangeStart = 569848, XrefRangeEnd = 569863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsUnreserved(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_IsUnreserved_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0002CD70 File Offset: 0x0002AF70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 569872, RefRangeEnd = 569873, XrefRangeStart = 569865, XrefRangeEnd = 569872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Is3986Unreserved(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriHelper.NativeMethodInfoPtr_Is3986Unreserved_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0002CDC4 File Offset: 0x0002AFC4
		// Note: this type is marked as 'beforefieldinit'.
		static UriHelper()
		{
			Il2CppClassPointerStore<UriHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "UriHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UriHelper>.NativeClassPtr);
			UriHelper.NativeFieldInfoPtr_HexUpperChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, "HexUpperChars");
			UriHelper.NativeMethodInfoPtr_TestForSubPath_Internal_Static_Boolean_ptr_Char_UInt16_ptr_Char_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664335);
			UriHelper.NativeMethodInfoPtr_EscapeString_Internal_Static_Il2CppStructArray_1_Char_String_Int32_Int32_Il2CppStructArray_1_Char_byref_Int32_Boolean_Char_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664336);
			UriHelper.NativeMethodInfoPtr_EnsureDestinationSize_Private_Static_Il2CppStructArray_1_Char_ptr_Char_Il2CppStructArray_1_Char_Int32_Int16_Int16_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664337);
			UriHelper.NativeMethodInfoPtr_UnescapeString_Internal_Static_Il2CppStructArray_1_Char_String_Int32_Int32_Il2CppStructArray_1_Char_byref_Int32_Char_Char_Char_UnescapeMode_UriParser_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664338);
			UriHelper.NativeMethodInfoPtr_UnescapeString_Internal_Static_Il2CppStructArray_1_Char_ptr_Char_Int32_Int32_Il2CppStructArray_1_Char_byref_Int32_Char_Char_Char_UnescapeMode_UriParser_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664339);
			UriHelper.NativeMethodInfoPtr_MatchUTF8Sequence_Internal_Static_Void_ptr_Char_Il2CppStructArray_1_Char_byref_Int32_Il2CppStructArray_1_Char_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664340);
			UriHelper.NativeMethodInfoPtr_EscapeAsciiChar_Internal_Static_Void_Char_Il2CppStructArray_1_Char_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664341);
			UriHelper.NativeMethodInfoPtr_EscapedAscii_Internal_Static_Char_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664342);
			UriHelper.NativeMethodInfoPtr_IsNotSafeForUnescape_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664343);
			UriHelper.NativeMethodInfoPtr_IsReservedUnreservedOrHash_Private_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664344);
			UriHelper.NativeMethodInfoPtr_IsUnreserved_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664345);
			UriHelper.NativeMethodInfoPtr_Is3986Unreserved_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriHelper>.NativeClassPtr, 100664346);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0000257C File Offset: 0x0000077C
		public UriHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x0002CEF8 File Offset: 0x0002B0F8
		// (set) Token: 0x06000865 RID: 2149 RVA: 0x0002CF23 File Offset: 0x0002B123
		public unsafe static Il2CppStructArray<char> HexUpperChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UriHelper.NativeFieldInfoPtr_HexUpperChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UriHelper.NativeFieldInfoPtr_HexUpperChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006C9 RID: 1737
		private static readonly IntPtr NativeFieldInfoPtr_HexUpperChars;

		// Token: 0x040006CA RID: 1738
		private static readonly IntPtr NativeMethodInfoPtr_TestForSubPath_Internal_Static_Boolean_ptr_Char_UInt16_ptr_Char_UInt16_Boolean_0;

		// Token: 0x040006CB RID: 1739
		private static readonly IntPtr NativeMethodInfoPtr_EscapeString_Internal_Static_Il2CppStructArray_1_Char_String_Int32_Int32_Il2CppStructArray_1_Char_byref_Int32_Boolean_Char_Char_Char_0;

		// Token: 0x040006CC RID: 1740
		private static readonly IntPtr NativeMethodInfoPtr_EnsureDestinationSize_Private_Static_Il2CppStructArray_1_Char_ptr_Char_Il2CppStructArray_1_Char_Int32_Int16_Int16_byref_Int32_Int32_0;

		// Token: 0x040006CD RID: 1741
		private static readonly IntPtr NativeMethodInfoPtr_UnescapeString_Internal_Static_Il2CppStructArray_1_Char_String_Int32_Int32_Il2CppStructArray_1_Char_byref_Int32_Char_Char_Char_UnescapeMode_UriParser_Boolean_0;

		// Token: 0x040006CE RID: 1742
		private static readonly IntPtr NativeMethodInfoPtr_UnescapeString_Internal_Static_Il2CppStructArray_1_Char_ptr_Char_Int32_Int32_Il2CppStructArray_1_Char_byref_Int32_Char_Char_Char_UnescapeMode_UriParser_Boolean_0;

		// Token: 0x040006CF RID: 1743
		private static readonly IntPtr NativeMethodInfoPtr_MatchUTF8Sequence_Internal_Static_Void_ptr_Char_Il2CppStructArray_1_Char_byref_Int32_Il2CppStructArray_1_Char_Int32_Il2CppStructArray_1_Byte_Int32_Boolean_Boolean_0;

		// Token: 0x040006D0 RID: 1744
		private static readonly IntPtr NativeMethodInfoPtr_EscapeAsciiChar_Internal_Static_Void_Char_Il2CppStructArray_1_Char_byref_Int32_0;

		// Token: 0x040006D1 RID: 1745
		private static readonly IntPtr NativeMethodInfoPtr_EscapedAscii_Internal_Static_Char_Char_Char_0;

		// Token: 0x040006D2 RID: 1746
		private static readonly IntPtr NativeMethodInfoPtr_IsNotSafeForUnescape_Internal_Static_Boolean_Char_0;

		// Token: 0x040006D3 RID: 1747
		private static readonly IntPtr NativeMethodInfoPtr_IsReservedUnreservedOrHash_Private_Static_Boolean_Char_0;

		// Token: 0x040006D4 RID: 1748
		private static readonly IntPtr NativeMethodInfoPtr_IsUnreserved_Internal_Static_Boolean_Char_0;

		// Token: 0x040006D5 RID: 1749
		private static readonly IntPtr NativeMethodInfoPtr_Is3986Unreserved_Internal_Static_Boolean_Char_0;
	}
}
