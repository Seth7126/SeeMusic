using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;

namespace Il2CppSystem
{
	// Token: 0x020000EC RID: 236
	public sealed class __DTString : ValueType
	{
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x0004BF14 File Offset: 0x0004A114
		public unsafe int Length
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1229545, RefRangeEnd = 1229552, XrefRangeStart = 1229544, XrefRangeEnd = 1229545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x0004BF6C File Offset: 0x0004A16C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1229562, RefRangeEnd = 1229564, XrefRangeStart = 1229552, XrefRangeEnd = 1229562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe __DTString(ReadOnlySpan<char> str, DateTimeFormatInfo dtfi, bool checkDigitToken)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__DTString>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(str));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkDigitToken;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_DateTimeFormatInfo_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0004C004 File Offset: 0x0004A204
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229568, RefRangeEnd = 1229569, XrefRangeStart = 1229564, XrefRangeEnd = 1229568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe __DTString(ReadOnlySpan<char> str, DateTimeFormatInfo dtfi)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__DTString>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(str));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_DateTimeFormatInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0004C088 File Offset: 0x0004A288
		public unsafe CompareInfo CompareInfo
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_get_CompareInfo_Internal_get_CompareInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0004C0E4 File Offset: 0x0004A2E4
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1229573, RefRangeEnd = 1229592, XrefRangeStart = 1229569, XrefRangeEnd = 1229573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_GetNext_Internal_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x0004C13C File Offset: 0x0004A33C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229596, RefRangeEnd = 1229597, XrefRangeStart = 1229592, XrefRangeEnd = 1229596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AtEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_AtEnd_Internal_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x0004C194 File Offset: 0x0004A394
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1229601, RefRangeEnd = 1229603, XrefRangeStart = 1229597, XrefRangeEnd = 1229601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Advance(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_Advance_Internal_Boolean_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x0004C1FC File Offset: 0x0004A3FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229632, RefRangeEnd = 1229633, XrefRangeStart = 1229603, XrefRangeEnd = 1229632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetRegularToken(out TokenType tokenType, out int tokenValue, DateTimeFormatInfo dtfi)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &tokenType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &tokenValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_GetRegularToken_Internal_Void_byref_TokenType_byref_Int32_DateTimeFormatInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0004C284 File Offset: 0x0004A484
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229654, RefRangeEnd = 1229655, XrefRangeStart = 1229633, XrefRangeEnd = 1229654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TokenType GetSeparatorToken(DateTimeFormatInfo dtfi, out int indexBeforeSeparator, out char charBeforeSeparator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &indexBeforeSeparator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charBeforeSeparator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_GetSeparatorToken_Internal_TokenType_DateTimeFormatInfo_byref_Int32_byref_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x0004C318 File Offset: 0x0004A518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229655, XrefRangeEnd = 1229660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchSpecifiedWord(string target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_MatchSpecifiedWord_Internal_Boolean_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0004C384 File Offset: 0x0004A584
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1229700, RefRangeEnd = 1229705, XrefRangeStart = 1229660, XrefRangeEnd = 1229700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchSpecifiedWords(string target, bool checkWordBoundary, ref int matchLength)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkWordBoundary;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &matchLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_MatchSpecifiedWords_Internal_Boolean_String_Boolean_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0004C418 File Offset: 0x0004A618
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229716, RefRangeEnd = 1229717, XrefRangeStart = 1229705, XrefRangeEnd = 1229716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Match(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_Match_Internal_Boolean_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0004C484 File Offset: 0x0004A684
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1229721, RefRangeEnd = 1229726, XrefRangeStart = 1229717, XrefRangeEnd = 1229721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Match(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_Match_Internal_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0004C4EC File Offset: 0x0004A6EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1229731, RefRangeEnd = 1229734, XrefRangeStart = 1229726, XrefRangeEnd = 1229731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int MatchLongestWords(Il2CppStringArray words, ref int maxMatchStrLen)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(words);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxMatchStrLen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_MatchLongestWords_Internal_Int32_Il2CppStringArray_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0004C56C File Offset: 0x0004A76C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1229739, RefRangeEnd = 1229742, XrefRangeStart = 1229734, XrefRangeEnd = 1229739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetRepeatCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_GetRepeatCount_Internal_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0004C5C4 File Offset: 0x0004A7C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229742, XrefRangeEnd = 1229747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetNextDigit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_GetNextDigit_Internal_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0004C61C File Offset: 0x0004A81C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1229747, RefRangeEnd = 1229756, XrefRangeStart = 1229747, XrefRangeEnd = 1229747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char GetChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_GetChar_Internal_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0004C674 File Offset: 0x0004A874
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1229756, RefRangeEnd = 1229759, XrefRangeStart = 1229756, XrefRangeEnd = 1229756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDigit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_GetDigit_Internal_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0004C6CC File Offset: 0x0004A8CC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1229768, RefRangeEnd = 1229779, XrefRangeStart = 1229759, XrefRangeEnd = 1229768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipWhiteSpaces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_SkipWhiteSpaces_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0004C714 File Offset: 0x0004A914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1229779, XrefRangeEnd = 1229793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SkipWhiteSpaceCurrent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_SkipWhiteSpaceCurrent_Internal_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0004C76C File Offset: 0x0004A96C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1229805, RefRangeEnd = 1229807, XrefRangeStart = 1229793, XrefRangeEnd = 1229805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrimTail()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_TrimTail_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0004C7B4 File Offset: 0x0004A9B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229834, RefRangeEnd = 1229835, XrefRangeStart = 1229807, XrefRangeEnd = 1229834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveTrailingInQuoteSpaces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_RemoveTrailingInQuoteSpaces_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0004C7FC File Offset: 0x0004A9FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1229868, RefRangeEnd = 1229869, XrefRangeStart = 1229835, XrefRangeEnd = 1229868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveLeadingInQuoteSpaces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_RemoveLeadingInQuoteSpaces_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0004C844 File Offset: 0x0004AA44
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1229873, RefRangeEnd = 1229877, XrefRangeStart = 1229869, XrefRangeEnd = 1229873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DTSubString GetSubString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_GetSubString_Internal_DTSubString_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new DTSubString(intPtr);
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0004C894 File Offset: 0x0004AA94
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1229881, RefRangeEnd = 1229885, XrefRangeStart = 1229877, XrefRangeEnd = 1229881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConsumeSubString(DTSubString sub)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sub));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__DTString.NativeMethodInfoPtr_ConsumeSubString_Internal_Void_DTSubString_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0004C8F8 File Offset: 0x0004AAF8
		// Note: this type is marked as 'beforefieldinit'.
		static __DTString()
		{
			Il2CppClassPointerStore<__DTString>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "__DTString");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__DTString>.NativeClassPtr);
			__DTString.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__DTString>.NativeClassPtr, "Value");
			__DTString.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__DTString>.NativeClassPtr, "Index");
			__DTString.NativeFieldInfoPtr_m_current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__DTString>.NativeClassPtr, "m_current");
			__DTString.NativeFieldInfoPtr_m_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__DTString>.NativeClassPtr, "m_info");
			__DTString.NativeFieldInfoPtr_m_checkDigitToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__DTString>.NativeClassPtr, "m_checkDigitToken");
			__DTString.NativeFieldInfoPtr_WhiteSpaceChecks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<__DTString>.NativeClassPtr, "WhiteSpaceChecks");
			__DTString.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665213);
			__DTString.NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_DateTimeFormatInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665214);
			__DTString.NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665215);
			__DTString.NativeMethodInfoPtr_get_CompareInfo_Internal_get_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665216);
			__DTString.NativeMethodInfoPtr_GetNext_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665217);
			__DTString.NativeMethodInfoPtr_AtEnd_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665218);
			__DTString.NativeMethodInfoPtr_Advance_Internal_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665219);
			__DTString.NativeMethodInfoPtr_GetRegularToken_Internal_Void_byref_TokenType_byref_Int32_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665220);
			__DTString.NativeMethodInfoPtr_GetSeparatorToken_Internal_TokenType_DateTimeFormatInfo_byref_Int32_byref_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665221);
			__DTString.NativeMethodInfoPtr_MatchSpecifiedWord_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665222);
			__DTString.NativeMethodInfoPtr_MatchSpecifiedWords_Internal_Boolean_String_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665223);
			__DTString.NativeMethodInfoPtr_Match_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665224);
			__DTString.NativeMethodInfoPtr_Match_Internal_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665225);
			__DTString.NativeMethodInfoPtr_MatchLongestWords_Internal_Int32_Il2CppStringArray_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665226);
			__DTString.NativeMethodInfoPtr_GetRepeatCount_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665227);
			__DTString.NativeMethodInfoPtr_GetNextDigit_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665228);
			__DTString.NativeMethodInfoPtr_GetChar_Internal_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665229);
			__DTString.NativeMethodInfoPtr_GetDigit_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665230);
			__DTString.NativeMethodInfoPtr_SkipWhiteSpaces_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665231);
			__DTString.NativeMethodInfoPtr_SkipWhiteSpaceCurrent_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665232);
			__DTString.NativeMethodInfoPtr_TrimTail_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665233);
			__DTString.NativeMethodInfoPtr_RemoveTrailingInQuoteSpaces_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665234);
			__DTString.NativeMethodInfoPtr_RemoveLeadingInQuoteSpaces_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665235);
			__DTString.NativeMethodInfoPtr_GetSubString_Internal_DTSubString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665236);
			__DTString.NativeMethodInfoPtr_ConsumeSubString_Internal_Void_DTSubString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__DTString>.NativeClassPtr, 100665237);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00007B0B File Offset: 0x00005D0B
		public __DTString(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0004CB94 File Offset: 0x0004AD94
		public __DTString()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<__DTString>.NativeClassPtr))
		{
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x0004CBA8 File Offset: 0x0004ADA8
		// (set) Token: 0x06000CAA RID: 3242 RVA: 0x0004CBDA File Offset: 0x0004ADDA
		public ReadOnlySpan<char> Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__DTString.NativeFieldInfoPtr_Value);
				return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__DTString.NativeFieldInfoPtr_Value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0004CC10 File Offset: 0x0004AE10
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x0004CC38 File Offset: 0x0004AE38
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__DTString.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__DTString.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0004CC5C File Offset: 0x0004AE5C
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x0004CC84 File Offset: 0x0004AE84
		public unsafe char m_current
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__DTString.NativeFieldInfoPtr_m_current);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__DTString.NativeFieldInfoPtr_m_current)) = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x0004CCA8 File Offset: 0x0004AEA8
		// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x0004CCDC File Offset: 0x0004AEDC
		public unsafe CompareInfo m_info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__DTString.NativeFieldInfoPtr_m_info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(__DTString.NativeFieldInfoPtr_m_info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x0004CD04 File Offset: 0x0004AF04
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x0004CD2C File Offset: 0x0004AF2C
		public unsafe bool m_checkDigitToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__DTString.NativeFieldInfoPtr_m_checkDigitToken);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(__DTString.NativeFieldInfoPtr_m_checkDigitToken)) = value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0004CD50 File Offset: 0x0004AF50
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x0004CD7B File Offset: 0x0004AF7B
		public unsafe static Il2CppStructArray<char> WhiteSpaceChecks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(__DTString.NativeFieldInfoPtr_WhiteSpaceChecks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(__DTString.NativeFieldInfoPtr_WhiteSpaceChecks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B79 RID: 2937
		private static readonly IntPtr NativeFieldInfoPtr_Value;

		// Token: 0x04000B7A RID: 2938
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x04000B7B RID: 2939
		private static readonly IntPtr NativeFieldInfoPtr_m_current;

		// Token: 0x04000B7C RID: 2940
		private static readonly IntPtr NativeFieldInfoPtr_m_info;

		// Token: 0x04000B7D RID: 2941
		private static readonly IntPtr NativeFieldInfoPtr_m_checkDigitToken;

		// Token: 0x04000B7E RID: 2942
		private static readonly IntPtr NativeFieldInfoPtr_WhiteSpaceChecks;

		// Token: 0x04000B7F RID: 2943
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Internal_get_Int32_0;

		// Token: 0x04000B80 RID: 2944
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_DateTimeFormatInfo_Boolean_0;

		// Token: 0x04000B81 RID: 2945
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlySpan_1_Char_DateTimeFormatInfo_0;

		// Token: 0x04000B82 RID: 2946
		private static readonly IntPtr NativeMethodInfoPtr_get_CompareInfo_Internal_get_CompareInfo_0;

		// Token: 0x04000B83 RID: 2947
		private static readonly IntPtr NativeMethodInfoPtr_GetNext_Internal_Boolean_0;

		// Token: 0x04000B84 RID: 2948
		private static readonly IntPtr NativeMethodInfoPtr_AtEnd_Internal_Boolean_0;

		// Token: 0x04000B85 RID: 2949
		private static readonly IntPtr NativeMethodInfoPtr_Advance_Internal_Boolean_Int32_0;

		// Token: 0x04000B86 RID: 2950
		private static readonly IntPtr NativeMethodInfoPtr_GetRegularToken_Internal_Void_byref_TokenType_byref_Int32_DateTimeFormatInfo_0;

		// Token: 0x04000B87 RID: 2951
		private static readonly IntPtr NativeMethodInfoPtr_GetSeparatorToken_Internal_TokenType_DateTimeFormatInfo_byref_Int32_byref_Char_0;

		// Token: 0x04000B88 RID: 2952
		private static readonly IntPtr NativeMethodInfoPtr_MatchSpecifiedWord_Internal_Boolean_String_0;

		// Token: 0x04000B89 RID: 2953
		private static readonly IntPtr NativeMethodInfoPtr_MatchSpecifiedWords_Internal_Boolean_String_Boolean_byref_Int32_0;

		// Token: 0x04000B8A RID: 2954
		private static readonly IntPtr NativeMethodInfoPtr_Match_Internal_Boolean_String_0;

		// Token: 0x04000B8B RID: 2955
		private static readonly IntPtr NativeMethodInfoPtr_Match_Internal_Boolean_Char_0;

		// Token: 0x04000B8C RID: 2956
		private static readonly IntPtr NativeMethodInfoPtr_MatchLongestWords_Internal_Int32_Il2CppStringArray_byref_Int32_0;

		// Token: 0x04000B8D RID: 2957
		private static readonly IntPtr NativeMethodInfoPtr_GetRepeatCount_Internal_Int32_0;

		// Token: 0x04000B8E RID: 2958
		private static readonly IntPtr NativeMethodInfoPtr_GetNextDigit_Internal_Boolean_0;

		// Token: 0x04000B8F RID: 2959
		private static readonly IntPtr NativeMethodInfoPtr_GetChar_Internal_Char_0;

		// Token: 0x04000B90 RID: 2960
		private static readonly IntPtr NativeMethodInfoPtr_GetDigit_Internal_Int32_0;

		// Token: 0x04000B91 RID: 2961
		private static readonly IntPtr NativeMethodInfoPtr_SkipWhiteSpaces_Internal_Void_0;

		// Token: 0x04000B92 RID: 2962
		private static readonly IntPtr NativeMethodInfoPtr_SkipWhiteSpaceCurrent_Internal_Boolean_0;

		// Token: 0x04000B93 RID: 2963
		private static readonly IntPtr NativeMethodInfoPtr_TrimTail_Internal_Void_0;

		// Token: 0x04000B94 RID: 2964
		private static readonly IntPtr NativeMethodInfoPtr_RemoveTrailingInQuoteSpaces_Internal_Void_0;

		// Token: 0x04000B95 RID: 2965
		private static readonly IntPtr NativeMethodInfoPtr_RemoveLeadingInQuoteSpaces_Internal_Void_0;

		// Token: 0x04000B96 RID: 2966
		private static readonly IntPtr NativeMethodInfoPtr_GetSubString_Internal_DTSubString_0;

		// Token: 0x04000B97 RID: 2967
		private static readonly IntPtr NativeMethodInfoPtr_ConsumeSubString_Internal_Void_DTSubString_0;
	}
}
