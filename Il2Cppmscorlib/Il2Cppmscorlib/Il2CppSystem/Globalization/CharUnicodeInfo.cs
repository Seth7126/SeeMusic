using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200065B RID: 1627
	public static class CharUnicodeInfo : Object
	{
		// Token: 0x06004C3D RID: 19517 RVA: 0x0019E17C File Offset: 0x0019C37C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347545, XrefRangeEnd = 1347547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int InternalConvertToUtf32(string s, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_InternalConvertToUtf32_Internal_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C3E RID: 19518 RVA: 0x0019E1E8 File Offset: 0x0019C3E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347547, XrefRangeEnd = 1347549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int InternalConvertToUtf32(string s, int index, out int charLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_InternalConvertToUtf32_Internal_Static_Int32_String_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C3F RID: 19519 RVA: 0x0019E268 File Offset: 0x0019C468
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1347550, RefRangeEnd = 1347565, XrefRangeStart = 1347549, XrefRangeEnd = 1347550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnicodeCategory GetUnicodeCategory(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_GetUnicodeCategory_Public_Static_UnicodeCategory_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004C40 RID: 19520 RVA: 0x0019E2BC File Offset: 0x0019C4BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1347570, RefRangeEnd = 1347572, XrefRangeStart = 1347565, XrefRangeEnd = 1347570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnicodeCategory GetUnicodeCategory(string s, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_GetUnicodeCategory_Public_Static_UnicodeCategory_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C41 RID: 19521 RVA: 0x0019E328 File Offset: 0x0019C528
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1347573, RefRangeEnd = 1347574, XrefRangeStart = 1347572, XrefRangeEnd = 1347573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnicodeCategory GetUnicodeCategory(int codePoint)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codePoint;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_GetUnicodeCategory_Public_Static_UnicodeCategory_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004C42 RID: 19522 RVA: 0x0019E37C File Offset: 0x0019C57C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1347597, RefRangeEnd = 1347604, XrefRangeStart = 1347574, XrefRangeEnd = 1347597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte InternalGetCategoryValue(int ch, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_InternalGetCategoryValue_Internal_Static_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C43 RID: 19523 RVA: 0x0019E3E4 File Offset: 0x0019C5E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1347609, RefRangeEnd = 1347610, XrefRangeStart = 1347604, XrefRangeEnd = 1347609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnicodeCategory InternalGetUnicodeCategory(string value, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_InternalGetUnicodeCategory_Internal_Static_UnicodeCategory_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C44 RID: 19524 RVA: 0x0019E450 File Offset: 0x0019C650
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1347615, RefRangeEnd = 1347617, XrefRangeStart = 1347610, XrefRangeEnd = 1347615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnicodeCategory InternalGetUnicodeCategory(string str, int index, out int charLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_InternalGetUnicodeCategory_Internal_Static_UnicodeCategory_String_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C45 RID: 19525 RVA: 0x0019E4D0 File Offset: 0x0019C6D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1347622, RefRangeEnd = 1347623, XrefRangeStart = 1347617, XrefRangeEnd = 1347622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsWhiteSpace(string s, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_IsWhiteSpace_Internal_Static_Boolean_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C46 RID: 19526 RVA: 0x0019E53C File Offset: 0x0019C73C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1347624, RefRangeEnd = 1347625, XrefRangeStart = 1347623, XrefRangeEnd = 1347624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsWhiteSpace(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_IsWhiteSpace_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x06004C47 RID: 19527 RVA: 0x0019E590 File Offset: 0x0019C790
		public unsafe static ReadOnlySpan<byte> CategoryLevel1Index
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347625, XrefRangeEnd = 1347629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_get_CategoryLevel1Index_Private_Static_get_ReadOnlySpan_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<byte>(intPtr);
			}
		}

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x06004C48 RID: 19528 RVA: 0x0019E5CC File Offset: 0x0019C7CC
		public unsafe static ReadOnlySpan<byte> CategoryLevel2Index
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347629, XrefRangeEnd = 1347633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_get_CategoryLevel2Index_Private_Static_get_ReadOnlySpan_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<byte>(intPtr);
			}
		}

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x06004C49 RID: 19529 RVA: 0x0019E608 File Offset: 0x0019C808
		public unsafe static ReadOnlySpan<byte> CategoryLevel3Index
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347633, XrefRangeEnd = 1347637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_get_CategoryLevel3Index_Private_Static_get_ReadOnlySpan_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<byte>(intPtr);
			}
		}

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x06004C4A RID: 19530 RVA: 0x0019E644 File Offset: 0x0019C844
		public unsafe static ReadOnlySpan<byte> CategoriesValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347637, XrefRangeEnd = 1347641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CharUnicodeInfo.NativeMethodInfoPtr_get_CategoriesValue_Private_Static_get_ReadOnlySpan_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<byte>(intPtr);
			}
		}

		// Token: 0x06004C4B RID: 19531 RVA: 0x0019E680 File Offset: 0x0019C880
		// Note: this type is marked as 'beforefieldinit'.
		static CharUnicodeInfo()
		{
			Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "CharUnicodeInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr);
			CharUnicodeInfo.NativeMethodInfoPtr_InternalConvertToUtf32_Internal_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673566);
			CharUnicodeInfo.NativeMethodInfoPtr_InternalConvertToUtf32_Internal_Static_Int32_String_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673567);
			CharUnicodeInfo.NativeMethodInfoPtr_GetUnicodeCategory_Public_Static_UnicodeCategory_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673568);
			CharUnicodeInfo.NativeMethodInfoPtr_GetUnicodeCategory_Public_Static_UnicodeCategory_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673569);
			CharUnicodeInfo.NativeMethodInfoPtr_GetUnicodeCategory_Public_Static_UnicodeCategory_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673570);
			CharUnicodeInfo.NativeMethodInfoPtr_InternalGetCategoryValue_Internal_Static_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673571);
			CharUnicodeInfo.NativeMethodInfoPtr_InternalGetUnicodeCategory_Internal_Static_UnicodeCategory_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673572);
			CharUnicodeInfo.NativeMethodInfoPtr_InternalGetUnicodeCategory_Internal_Static_UnicodeCategory_String_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673573);
			CharUnicodeInfo.NativeMethodInfoPtr_IsWhiteSpace_Internal_Static_Boolean_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673574);
			CharUnicodeInfo.NativeMethodInfoPtr_IsWhiteSpace_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673575);
			CharUnicodeInfo.NativeMethodInfoPtr_get_CategoryLevel1Index_Private_Static_get_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673576);
			CharUnicodeInfo.NativeMethodInfoPtr_get_CategoryLevel2Index_Private_Static_get_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673577);
			CharUnicodeInfo.NativeMethodInfoPtr_get_CategoryLevel3Index_Private_Static_get_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673578);
			CharUnicodeInfo.NativeMethodInfoPtr_get_CategoriesValue_Private_Static_get_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CharUnicodeInfo>.NativeClassPtr, 100673579);
		}

		// Token: 0x06004C4C RID: 19532 RVA: 0x0000215C File Offset: 0x0000035C
		public CharUnicodeInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004077 RID: 16503
		private static readonly IntPtr NativeMethodInfoPtr_InternalConvertToUtf32_Internal_Static_Int32_String_Int32_0;

		// Token: 0x04004078 RID: 16504
		private static readonly IntPtr NativeMethodInfoPtr_InternalConvertToUtf32_Internal_Static_Int32_String_Int32_byref_Int32_0;

		// Token: 0x04004079 RID: 16505
		private static readonly IntPtr NativeMethodInfoPtr_GetUnicodeCategory_Public_Static_UnicodeCategory_Char_0;

		// Token: 0x0400407A RID: 16506
		private static readonly IntPtr NativeMethodInfoPtr_GetUnicodeCategory_Public_Static_UnicodeCategory_String_Int32_0;

		// Token: 0x0400407B RID: 16507
		private static readonly IntPtr NativeMethodInfoPtr_GetUnicodeCategory_Public_Static_UnicodeCategory_Int32_0;

		// Token: 0x0400407C RID: 16508
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetCategoryValue_Internal_Static_Byte_Int32_Int32_0;

		// Token: 0x0400407D RID: 16509
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetUnicodeCategory_Internal_Static_UnicodeCategory_String_Int32_0;

		// Token: 0x0400407E RID: 16510
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetUnicodeCategory_Internal_Static_UnicodeCategory_String_Int32_byref_Int32_0;

		// Token: 0x0400407F RID: 16511
		private static readonly IntPtr NativeMethodInfoPtr_IsWhiteSpace_Internal_Static_Boolean_String_Int32_0;

		// Token: 0x04004080 RID: 16512
		private static readonly IntPtr NativeMethodInfoPtr_IsWhiteSpace_Internal_Static_Boolean_Char_0;

		// Token: 0x04004081 RID: 16513
		private static readonly IntPtr NativeMethodInfoPtr_get_CategoryLevel1Index_Private_Static_get_ReadOnlySpan_1_Byte_0;

		// Token: 0x04004082 RID: 16514
		private static readonly IntPtr NativeMethodInfoPtr_get_CategoryLevel2Index_Private_Static_get_ReadOnlySpan_1_Byte_0;

		// Token: 0x04004083 RID: 16515
		private static readonly IntPtr NativeMethodInfoPtr_get_CategoryLevel3Index_Private_Static_get_ReadOnlySpan_1_Byte_0;

		// Token: 0x04004084 RID: 16516
		private static readonly IntPtr NativeMethodInfoPtr_get_CategoriesValue_Private_Static_get_ReadOnlySpan_1_Byte_0;
	}
}
