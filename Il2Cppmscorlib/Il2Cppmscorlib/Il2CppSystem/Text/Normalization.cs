using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Text
{
	// Token: 0x02000371 RID: 881
	public class Normalization : Object
	{
		// Token: 0x06002A95 RID: 10901 RVA: 0x000F4D40 File Offset: 0x000F2F40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1309585, RefRangeEnd = 1309587, XrefRangeStart = 1309577, XrefRangeEnd = 1309585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint PropValue(int cp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_PropValue_Private_Static_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x000F4D94 File Offset: 0x000F2F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309587, XrefRangeEnd = 1309595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CharMapIdx(int cp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_CharMapIdx_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x000F4DE8 File Offset: 0x000F2FE8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1309604, RefRangeEnd = 1309614, XrefRangeStart = 1309595, XrefRangeEnd = 1309604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte GetCombiningClass(int c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_GetCombiningClass_Private_Static_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x000F4E3C File Offset: 0x000F303C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309623, RefRangeEnd = 1309624, XrefRangeStart = 1309614, XrefRangeEnd = 1309623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPrimaryCompositeFromMapIndex(int src)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref src;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_GetPrimaryCompositeFromMapIndex_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x000F4E90 File Offset: 0x000F3090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309624, XrefRangeEnd = 1309633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPrimaryCompositeHelperIndex(int cp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_GetPrimaryCompositeHelperIndex_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x000F4EE4 File Offset: 0x000F30E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309656, RefRangeEnd = 1309657, XrefRangeStart = 1309633, XrefRangeEnd = 1309656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Compose(string source, int checkType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_Compose_Private_Static_String_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002A9B RID: 10907 RVA: 0x000F4F4C File Offset: 0x000F314C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309657, XrefRangeEnd = 1309671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder Combine(string source, int start, int checkType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_Combine_Private_Static_StringBuilder_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x000F4FD0 File Offset: 0x000F31D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1309696, RefRangeEnd = 1309699, XrefRangeStart = 1309671, XrefRangeEnd = 1309696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Combine(StringBuilder sb, int i, int checkType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_Combine_Private_Static_Void_StringBuilder_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x000F5040 File Offset: 0x000F3240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309699, XrefRangeEnd = 1309718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CombineHangul(StringBuilder sb, string s, int current)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref current;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_CombineHangul_Private_Static_Int32_StringBuilder_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x000F50C4 File Offset: 0x000F32C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309718, XrefRangeEnd = 1309719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Fetch(StringBuilder sb, string s, int i)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_Fetch_Private_Static_Int32_StringBuilder_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x000F5148 File Offset: 0x000F3348
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309732, RefRangeEnd = 1309733, XrefRangeStart = 1309719, XrefRangeEnd = 1309732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int TryComposeWithPreviousStarter(StringBuilder sb, string s, int current)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref current;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_TryComposeWithPreviousStarter_Private_Static_Int32_StringBuilder_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x000F51CC File Offset: 0x000F33CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309733, XrefRangeEnd = 1309750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int TryCompose(int i, int starter, int candidate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref starter;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref candidate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_TryCompose_Private_Static_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x000F5248 File Offset: 0x000F3448
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309816, RefRangeEnd = 1309817, XrefRangeStart = 1309750, XrefRangeEnd = 1309816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Decompose(string source, int checkType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_Decompose_Private_Static_String_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x000F52B0 File Offset: 0x000F34B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309847, RefRangeEnd = 1309848, XrefRangeStart = 1309817, XrefRangeEnd = 1309847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Decompose(string source, ref StringBuilder sb, int checkType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkType;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_Decompose_Private_Static_Void_String_byref_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			sb = ((intPtr4 == 0) ? null : new StringBuilder(intPtr4));
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x000F5348 File Offset: 0x000F3548
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1309882, RefRangeEnd = 1309884, XrefRangeStart = 1309848, XrefRangeEnd = 1309882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReorderCanonical(string src, ref StringBuilder sb, int start)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(src);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_ReorderCanonical_Private_Static_Void_String_byref_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			sb = ((intPtr4 == 0) ? null : new StringBuilder(intPtr4));
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x000F53E0 File Offset: 0x000F35E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309884, XrefRangeEnd = 1309902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DecomposeChar(ref StringBuilder sb, ref Il2CppStructArray<int> buf, string s, int i, int checkType, ref int start)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(buf);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkType;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &start;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_DecomposeChar_Private_Static_Void_byref_StringBuilder_byref_Il2CppStructArray_1_Int32_String_Int32_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			sb = ((intPtr4 == 0) ? null : new StringBuilder(intPtr4));
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x000F54B8 File Offset: 0x000F36B8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1309906, RefRangeEnd = 1309911, XrefRangeStart = 1309902, XrefRangeEnd = 1309906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NormalizationCheck QuickCheck(char c, int type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_QuickCheck_Public_Static_NormalizationCheck_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000F5520 File Offset: 0x000F3720
		[CallerCount(0)]
		public unsafe static int GetCanonicalHangul(int s, Il2CppStructArray<int> buf, int bufIdx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buf);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_GetCanonicalHangul_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x000F55A0 File Offset: 0x000F37A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1309914, RefRangeEnd = 1309917, XrefRangeStart = 1309911, XrefRangeEnd = 1309914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCanonical(int c, Il2CppStructArray<int> buf, int bufIdx, int checkType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buf);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufIdx;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_GetCanonical_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x000F5634 File Offset: 0x000F3834
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309930, RefRangeEnd = 1309931, XrefRangeStart = 1309917, XrefRangeEnd = 1309930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Normalize(string source, NormalizationForm normalizationForm)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref normalizationForm;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_Normalize_Public_Static_String_String_NormalizationForm_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x000F569C File Offset: 0x000F389C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1309938, RefRangeEnd = 1309939, XrefRangeStart = 1309931, XrefRangeEnd = 1309938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Normalize(string source, int type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_Normalize_Public_Static_String_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x000F5704 File Offset: 0x000F3904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1309939, XrefRangeEnd = 1309940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void load_normalization_resource(out IntPtr props, out IntPtr mappedChars, out IntPtr charMapIndex, out IntPtr helperIndex, out IntPtr mapIdxToComposite, out IntPtr combiningClass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &props;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &mappedChars;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charMapIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &helperIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &mapIdxToComposite;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &combiningClass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr_load_normalization_resource_Private_Static_Void_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x000F57B0 File Offset: 0x000F39B0
		// Note: this type is marked as 'beforefieldinit'.
		static Normalization()
		{
			Il2CppClassPointerStore<Normalization>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Text", "Normalization");
			Normalization.NativeFieldInfoPtr_props = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Normalization>.NativeClassPtr, "props");
			Normalization.NativeFieldInfoPtr_mappedChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Normalization>.NativeClassPtr, "mappedChars");
			Normalization.NativeFieldInfoPtr_charMapIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Normalization>.NativeClassPtr, "charMapIndex");
			Normalization.NativeFieldInfoPtr_helperIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Normalization>.NativeClassPtr, "helperIndex");
			Normalization.NativeFieldInfoPtr_mapIdxToComposite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Normalization>.NativeClassPtr, "mapIdxToComposite");
			Normalization.NativeFieldInfoPtr_combiningClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Normalization>.NativeClassPtr, "combiningClass");
			Normalization.NativeFieldInfoPtr_forLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Normalization>.NativeClassPtr, "forLock");
			Normalization.NativeFieldInfoPtr_isReady = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Normalization>.NativeClassPtr, "isReady");
			Normalization.NativeMethodInfoPtr_PropValue_Private_Static_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669463);
			Normalization.NativeMethodInfoPtr_CharMapIdx_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669464);
			Normalization.NativeMethodInfoPtr_GetCombiningClass_Private_Static_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669465);
			Normalization.NativeMethodInfoPtr_GetPrimaryCompositeFromMapIndex_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669466);
			Normalization.NativeMethodInfoPtr_GetPrimaryCompositeHelperIndex_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669467);
			Normalization.NativeMethodInfoPtr_Compose_Private_Static_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669468);
			Normalization.NativeMethodInfoPtr_Combine_Private_Static_StringBuilder_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669469);
			Normalization.NativeMethodInfoPtr_Combine_Private_Static_Void_StringBuilder_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669470);
			Normalization.NativeMethodInfoPtr_CombineHangul_Private_Static_Int32_StringBuilder_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669471);
			Normalization.NativeMethodInfoPtr_Fetch_Private_Static_Int32_StringBuilder_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669472);
			Normalization.NativeMethodInfoPtr_TryComposeWithPreviousStarter_Private_Static_Int32_StringBuilder_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669473);
			Normalization.NativeMethodInfoPtr_TryCompose_Private_Static_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669474);
			Normalization.NativeMethodInfoPtr_Decompose_Private_Static_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669475);
			Normalization.NativeMethodInfoPtr_Decompose_Private_Static_Void_String_byref_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669476);
			Normalization.NativeMethodInfoPtr_ReorderCanonical_Private_Static_Void_String_byref_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669477);
			Normalization.NativeMethodInfoPtr_DecomposeChar_Private_Static_Void_byref_StringBuilder_byref_Il2CppStructArray_1_Int32_String_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669478);
			Normalization.NativeMethodInfoPtr_QuickCheck_Public_Static_NormalizationCheck_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669479);
			Normalization.NativeMethodInfoPtr_GetCanonicalHangul_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669480);
			Normalization.NativeMethodInfoPtr_GetCanonical_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669481);
			Normalization.NativeMethodInfoPtr_Normalize_Public_Static_String_String_NormalizationForm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669482);
			Normalization.NativeMethodInfoPtr_Normalize_Public_Static_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669483);
			Normalization.NativeMethodInfoPtr_load_normalization_resource_Private_Static_Void_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100669484);
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x0000215C File Offset: 0x0000035C
		public Normalization(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06002AAD RID: 10925 RVA: 0x000F5A30 File Offset: 0x000F3C30
		// (set) Token: 0x06002AAE RID: 10926 RVA: 0x000F5A5B File Offset: 0x000F3C5B
		public unsafe static byte* props
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Normalization.NativeFieldInfoPtr_props, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Normalization.NativeFieldInfoPtr_props, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06002AAF RID: 10927 RVA: 0x000F5A70 File Offset: 0x000F3C70
		// (set) Token: 0x06002AB0 RID: 10928 RVA: 0x000F5A9B File Offset: 0x000F3C9B
		public unsafe static int* mappedChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Normalization.NativeFieldInfoPtr_mappedChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<int*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Normalization.NativeFieldInfoPtr_mappedChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06002AB1 RID: 10929 RVA: 0x000F5AB0 File Offset: 0x000F3CB0
		// (set) Token: 0x06002AB2 RID: 10930 RVA: 0x000F5ADB File Offset: 0x000F3CDB
		public unsafe static short* charMapIndex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Normalization.NativeFieldInfoPtr_charMapIndex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<short*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Normalization.NativeFieldInfoPtr_charMapIndex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06002AB3 RID: 10931 RVA: 0x000F5AF0 File Offset: 0x000F3CF0
		// (set) Token: 0x06002AB4 RID: 10932 RVA: 0x000F5B1B File Offset: 0x000F3D1B
		public unsafe static short* helperIndex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Normalization.NativeFieldInfoPtr_helperIndex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<short*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Normalization.NativeFieldInfoPtr_helperIndex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06002AB5 RID: 10933 RVA: 0x000F5B30 File Offset: 0x000F3D30
		// (set) Token: 0x06002AB6 RID: 10934 RVA: 0x000F5B5B File Offset: 0x000F3D5B
		public unsafe static ushort* mapIdxToComposite
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Normalization.NativeFieldInfoPtr_mapIdxToComposite, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ushort*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Normalization.NativeFieldInfoPtr_mapIdxToComposite, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06002AB7 RID: 10935 RVA: 0x000F5B70 File Offset: 0x000F3D70
		// (set) Token: 0x06002AB8 RID: 10936 RVA: 0x000F5B9B File Offset: 0x000F3D9B
		public unsafe static byte* combiningClass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Normalization.NativeFieldInfoPtr_combiningClass, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Normalization.NativeFieldInfoPtr_combiningClass, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06002AB9 RID: 10937 RVA: 0x000F5BB0 File Offset: 0x000F3DB0
		// (set) Token: 0x06002ABA RID: 10938 RVA: 0x000F5BDB File Offset: 0x000F3DDB
		public unsafe static Object forLock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Normalization.NativeFieldInfoPtr_forLock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Normalization.NativeFieldInfoPtr_forLock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06002ABB RID: 10939 RVA: 0x000F5BF0 File Offset: 0x000F3DF0
		// (set) Token: 0x06002ABC RID: 10940 RVA: 0x000F5C0E File Offset: 0x000F3E0E
		public unsafe static bool isReady
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Normalization.NativeFieldInfoPtr_isReady, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Normalization.NativeFieldInfoPtr_isReady, (void*)(&value));
			}
		}

		// Token: 0x04002629 RID: 9769
		private static readonly IntPtr NativeFieldInfoPtr_props;

		// Token: 0x0400262A RID: 9770
		private static readonly IntPtr NativeFieldInfoPtr_mappedChars;

		// Token: 0x0400262B RID: 9771
		private static readonly IntPtr NativeFieldInfoPtr_charMapIndex;

		// Token: 0x0400262C RID: 9772
		private static readonly IntPtr NativeFieldInfoPtr_helperIndex;

		// Token: 0x0400262D RID: 9773
		private static readonly IntPtr NativeFieldInfoPtr_mapIdxToComposite;

		// Token: 0x0400262E RID: 9774
		private static readonly IntPtr NativeFieldInfoPtr_combiningClass;

		// Token: 0x0400262F RID: 9775
		private static readonly IntPtr NativeFieldInfoPtr_forLock;

		// Token: 0x04002630 RID: 9776
		private static readonly IntPtr NativeFieldInfoPtr_isReady;

		// Token: 0x04002631 RID: 9777
		private static readonly IntPtr NativeMethodInfoPtr_PropValue_Private_Static_UInt32_Int32_0;

		// Token: 0x04002632 RID: 9778
		private static readonly IntPtr NativeMethodInfoPtr_CharMapIdx_Private_Static_Int32_Int32_0;

		// Token: 0x04002633 RID: 9779
		private static readonly IntPtr NativeMethodInfoPtr_GetCombiningClass_Private_Static_Byte_Int32_0;

		// Token: 0x04002634 RID: 9780
		private static readonly IntPtr NativeMethodInfoPtr_GetPrimaryCompositeFromMapIndex_Private_Static_Int32_Int32_0;

		// Token: 0x04002635 RID: 9781
		private static readonly IntPtr NativeMethodInfoPtr_GetPrimaryCompositeHelperIndex_Private_Static_Int32_Int32_0;

		// Token: 0x04002636 RID: 9782
		private static readonly IntPtr NativeMethodInfoPtr_Compose_Private_Static_String_String_Int32_0;

		// Token: 0x04002637 RID: 9783
		private static readonly IntPtr NativeMethodInfoPtr_Combine_Private_Static_StringBuilder_String_Int32_Int32_0;

		// Token: 0x04002638 RID: 9784
		private static readonly IntPtr NativeMethodInfoPtr_Combine_Private_Static_Void_StringBuilder_Int32_Int32_0;

		// Token: 0x04002639 RID: 9785
		private static readonly IntPtr NativeMethodInfoPtr_CombineHangul_Private_Static_Int32_StringBuilder_String_Int32_0;

		// Token: 0x0400263A RID: 9786
		private static readonly IntPtr NativeMethodInfoPtr_Fetch_Private_Static_Int32_StringBuilder_String_Int32_0;

		// Token: 0x0400263B RID: 9787
		private static readonly IntPtr NativeMethodInfoPtr_TryComposeWithPreviousStarter_Private_Static_Int32_StringBuilder_String_Int32_0;

		// Token: 0x0400263C RID: 9788
		private static readonly IntPtr NativeMethodInfoPtr_TryCompose_Private_Static_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400263D RID: 9789
		private static readonly IntPtr NativeMethodInfoPtr_Decompose_Private_Static_String_String_Int32_0;

		// Token: 0x0400263E RID: 9790
		private static readonly IntPtr NativeMethodInfoPtr_Decompose_Private_Static_Void_String_byref_StringBuilder_Int32_0;

		// Token: 0x0400263F RID: 9791
		private static readonly IntPtr NativeMethodInfoPtr_ReorderCanonical_Private_Static_Void_String_byref_StringBuilder_Int32_0;

		// Token: 0x04002640 RID: 9792
		private static readonly IntPtr NativeMethodInfoPtr_DecomposeChar_Private_Static_Void_byref_StringBuilder_byref_Il2CppStructArray_1_Int32_String_Int32_Int32_byref_Int32_0;

		// Token: 0x04002641 RID: 9793
		private static readonly IntPtr NativeMethodInfoPtr_QuickCheck_Public_Static_NormalizationCheck_Char_Int32_0;

		// Token: 0x04002642 RID: 9794
		private static readonly IntPtr NativeMethodInfoPtr_GetCanonicalHangul_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04002643 RID: 9795
		private static readonly IntPtr NativeMethodInfoPtr_GetCanonical_Private_Static_Int32_Int32_Il2CppStructArray_1_Int32_Int32_Int32_0;

		// Token: 0x04002644 RID: 9796
		private static readonly IntPtr NativeMethodInfoPtr_Normalize_Public_Static_String_String_NormalizationForm_0;

		// Token: 0x04002645 RID: 9797
		private static readonly IntPtr NativeMethodInfoPtr_Normalize_Public_Static_String_String_Int32_0;

		// Token: 0x04002646 RID: 9798
		private static readonly IntPtr NativeMethodInfoPtr_load_normalization_resource_Private_Static_Void_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0;
	}
}
