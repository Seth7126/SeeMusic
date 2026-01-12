using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000138 RID: 312
	public static class ParseNumbers : Object
	{
		// Token: 0x06000FCB RID: 4043 RVA: 0x0005F868 File Offset: 0x0005DA68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1241300, RefRangeEnd = 1241302, XrefRangeStart = 1241299, XrefRangeEnd = 1241300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long StringToLong(ReadOnlySpan<char> s, int radix, int flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_StringToLong_Public_Static_Int64_ReadOnlySpan_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0005F8EC File Offset: 0x0005DAEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1241311, RefRangeEnd = 1241313, XrefRangeStart = 1241302, XrefRangeEnd = 1241311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long StringToLong(ReadOnlySpan<char> s, int radix, int flags, ref int currPos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &currPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_StringToLong_Public_Static_Int64_ReadOnlySpan_1_Char_Int32_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0005F984 File Offset: 0x0005DB84
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1241314, RefRangeEnd = 1241320, XrefRangeStart = 1241313, XrefRangeEnd = 1241314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int StringToInt(ReadOnlySpan<char> s, int radix, int flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_StringToInt_Public_Static_Int32_ReadOnlySpan_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0005FA08 File Offset: 0x0005DC08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1241330, RefRangeEnd = 1241332, XrefRangeStart = 1241320, XrefRangeEnd = 1241330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int StringToInt(ReadOnlySpan<char> s, int radix, int flags, ref int currPos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &currPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_StringToInt_Public_Static_Int32_ReadOnlySpan_1_Char_Int32_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0005FAA0 File Offset: 0x0005DCA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1241349, RefRangeEnd = 1241351, XrefRangeStart = 1241332, XrefRangeEnd = 1241349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string IntToString(int n, int radix, int width, char paddingChar, int flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingChar;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_IntToString_Public_Static_String_Int32_Int32_Int32_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0005FB3C File Offset: 0x0005DD3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1241370, RefRangeEnd = 1241371, XrefRangeStart = 1241351, XrefRangeEnd = 1241370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string LongToString(long n, int radix, int width, char paddingChar, int flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingChar;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_LongToString_Public_Static_String_Int64_Int32_Int32_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0005FBD8 File Offset: 0x0005DDD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241371, XrefRangeEnd = 1241376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EatWhiteSpace(ReadOnlySpan<char> s, ref int i)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_EatWhiteSpace_Private_Static_Void_ReadOnlySpan_1_Char_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0005FC3C File Offset: 0x0005DE3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1241384, RefRangeEnd = 1241385, XrefRangeStart = 1241376, XrefRangeEnd = 1241384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GrabLongs(int radix, ReadOnlySpan<char> s, ref int i, bool isUnsigned)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref radix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &i;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isUnsigned;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_GrabLongs_Private_Static_Int64_Int32_ReadOnlySpan_1_Char_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0005FCD4 File Offset: 0x0005DED4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1241393, RefRangeEnd = 1241394, XrefRangeStart = 1241385, XrefRangeEnd = 1241393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GrabInts(int radix, ReadOnlySpan<char> s, ref int i, bool isUnsigned)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref radix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &i;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isUnsigned;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_GrabInts_Private_Static_Int32_Int32_ReadOnlySpan_1_Char_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0005FD6C File Offset: 0x0005DF6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241394, XrefRangeEnd = 1241401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowOverflowInt32Exception()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_ThrowOverflowInt32Exception_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0005FDA0 File Offset: 0x0005DFA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241401, XrefRangeEnd = 1241408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowOverflowInt64Exception()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_ThrowOverflowInt64Exception_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0005FDD4 File Offset: 0x0005DFD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241408, XrefRangeEnd = 1241415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowOverflowUInt32Exception()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_ThrowOverflowUInt32Exception_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0005FE08 File Offset: 0x0005E008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241415, XrefRangeEnd = 1241422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowOverflowUInt64Exception()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_ThrowOverflowUInt64Exception_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0005FE3C File Offset: 0x0005E03C
		[CallerCount(0)]
		public unsafe static bool IsDigit(char c, int radix, out int result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseNumbers.NativeMethodInfoPtr_IsDigit_Private_Static_Boolean_Char_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0005FEB8 File Offset: 0x0005E0B8
		// Note: this type is marked as 'beforefieldinit'.
		static ParseNumbers()
		{
			Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ParseNumbers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr);
			ParseNumbers.NativeMethodInfoPtr_StringToLong_Public_Static_Int64_ReadOnlySpan_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665732);
			ParseNumbers.NativeMethodInfoPtr_StringToLong_Public_Static_Int64_ReadOnlySpan_1_Char_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665733);
			ParseNumbers.NativeMethodInfoPtr_StringToInt_Public_Static_Int32_ReadOnlySpan_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665734);
			ParseNumbers.NativeMethodInfoPtr_StringToInt_Public_Static_Int32_ReadOnlySpan_1_Char_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665735);
			ParseNumbers.NativeMethodInfoPtr_IntToString_Public_Static_String_Int32_Int32_Int32_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665736);
			ParseNumbers.NativeMethodInfoPtr_LongToString_Public_Static_String_Int64_Int32_Int32_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665737);
			ParseNumbers.NativeMethodInfoPtr_EatWhiteSpace_Private_Static_Void_ReadOnlySpan_1_Char_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665738);
			ParseNumbers.NativeMethodInfoPtr_GrabLongs_Private_Static_Int64_Int32_ReadOnlySpan_1_Char_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665739);
			ParseNumbers.NativeMethodInfoPtr_GrabInts_Private_Static_Int32_Int32_ReadOnlySpan_1_Char_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665740);
			ParseNumbers.NativeMethodInfoPtr_ThrowOverflowInt32Exception_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665741);
			ParseNumbers.NativeMethodInfoPtr_ThrowOverflowInt64Exception_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665742);
			ParseNumbers.NativeMethodInfoPtr_ThrowOverflowUInt32Exception_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665743);
			ParseNumbers.NativeMethodInfoPtr_ThrowOverflowUInt64Exception_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665744);
			ParseNumbers.NativeMethodInfoPtr_IsDigit_Private_Static_Boolean_Char_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseNumbers>.NativeClassPtr, 100665745);
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0000215C File Offset: 0x0000035C
		public ParseNumbers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E87 RID: 3719
		private static readonly IntPtr NativeMethodInfoPtr_StringToLong_Public_Static_Int64_ReadOnlySpan_1_Char_Int32_Int32_0;

		// Token: 0x04000E88 RID: 3720
		private static readonly IntPtr NativeMethodInfoPtr_StringToLong_Public_Static_Int64_ReadOnlySpan_1_Char_Int32_Int32_byref_Int32_0;

		// Token: 0x04000E89 RID: 3721
		private static readonly IntPtr NativeMethodInfoPtr_StringToInt_Public_Static_Int32_ReadOnlySpan_1_Char_Int32_Int32_0;

		// Token: 0x04000E8A RID: 3722
		private static readonly IntPtr NativeMethodInfoPtr_StringToInt_Public_Static_Int32_ReadOnlySpan_1_Char_Int32_Int32_byref_Int32_0;

		// Token: 0x04000E8B RID: 3723
		private static readonly IntPtr NativeMethodInfoPtr_IntToString_Public_Static_String_Int32_Int32_Int32_Char_Int32_0;

		// Token: 0x04000E8C RID: 3724
		private static readonly IntPtr NativeMethodInfoPtr_LongToString_Public_Static_String_Int64_Int32_Int32_Char_Int32_0;

		// Token: 0x04000E8D RID: 3725
		private static readonly IntPtr NativeMethodInfoPtr_EatWhiteSpace_Private_Static_Void_ReadOnlySpan_1_Char_byref_Int32_0;

		// Token: 0x04000E8E RID: 3726
		private static readonly IntPtr NativeMethodInfoPtr_GrabLongs_Private_Static_Int64_Int32_ReadOnlySpan_1_Char_byref_Int32_Boolean_0;

		// Token: 0x04000E8F RID: 3727
		private static readonly IntPtr NativeMethodInfoPtr_GrabInts_Private_Static_Int32_Int32_ReadOnlySpan_1_Char_byref_Int32_Boolean_0;

		// Token: 0x04000E90 RID: 3728
		private static readonly IntPtr NativeMethodInfoPtr_ThrowOverflowInt32Exception_Private_Static_Void_0;

		// Token: 0x04000E91 RID: 3729
		private static readonly IntPtr NativeMethodInfoPtr_ThrowOverflowInt64Exception_Private_Static_Void_0;

		// Token: 0x04000E92 RID: 3730
		private static readonly IntPtr NativeMethodInfoPtr_ThrowOverflowUInt32Exception_Private_Static_Void_0;

		// Token: 0x04000E93 RID: 3731
		private static readonly IntPtr NativeMethodInfoPtr_ThrowOverflowUInt64Exception_Private_Static_Void_0;

		// Token: 0x04000E94 RID: 3732
		private static readonly IntPtr NativeMethodInfoPtr_IsDigit_Private_Static_Boolean_Char_Int32_byref_Int32_0;
	}
}
