using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000E6 RID: 230
	public class Regex : Object
	{
		// Token: 0x06000A5E RID: 2654 RVA: 0x00036880 File Offset: 0x00034A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571190, XrefRangeEnd = 571202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Regex.CachedCodeEntry GetCachedCode(Regex.CachedCodeEntryKey key, bool isToAdd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isToAdd;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_GetCachedCode_Private_CachedCodeEntry_CachedCodeEntryKey_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex.CachedCodeEntry>(intPtr3) : null;
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00036908 File Offset: 0x00034B08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 571290, RefRangeEnd = 571291, XrefRangeStart = 571202, XrefRangeEnd = 571290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Regex.CachedCodeEntry GetCachedCodeEntryInternal(Regex.CachedCodeEntryKey key, bool isToAdd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isToAdd;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_GetCachedCodeEntryInternal_Private_CachedCodeEntry_CachedCodeEntryKey_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex.CachedCodeEntry>(intPtr3) : null;
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00036990 File Offset: 0x00034B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571291, XrefRangeEnd = 571306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FillCacheDictionary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_FillCacheDictionary_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x000369D4 File Offset: 0x00034BD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571306, XrefRangeEnd = 571313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetCacheValue(Regex.CachedCodeEntryKey key, out Regex.CachedCodeEntry entry)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_TryGetCacheValue_Private_Static_Boolean_CachedCodeEntryKey_byref_CachedCodeEntry_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			entry = ((intPtr4 == 0) ? null : new Regex.CachedCodeEntry(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00036A60 File Offset: 0x00034C60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 571321, RefRangeEnd = 571322, XrefRangeStart = 571313, XrefRangeEnd = 571321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetCacheValueSmall(Regex.CachedCodeEntryKey key, out Regex.CachedCodeEntry entry)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_TryGetCacheValueSmall_Private_Static_Boolean_CachedCodeEntryKey_byref_CachedCodeEntry_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			entry = ((intPtr4 == 0) ? null : new Regex.CachedCodeEntry(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00036AEC File Offset: 0x00034CEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 571332, RefRangeEnd = 571333, XrefRangeStart = 571322, XrefRangeEnd = 571332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Regex.CachedCodeEntry LookupCachedAndPromote(Regex.CachedCodeEntryKey key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_LookupCachedAndPromote_Private_Static_CachedCodeEntry_CachedCodeEntryKey_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex.CachedCodeEntry>(intPtr3) : null;
			}
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00036B50 File Offset: 0x00034D50
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 571343, RefRangeEnd = 571351, XrefRangeStart = 571333, XrefRangeEnd = 571343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMatch(string input, string pattern)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_IsMatch_Public_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00036BC0 File Offset: 0x00034DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571351, XrefRangeEnd = 571357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMatch(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matchTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_IsMatch_Public_Static_Boolean_String_String_RegexOptions_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00036C58 File Offset: 0x00034E58
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 571359, RefRangeEnd = 571368, XrefRangeStart = 571357, XrefRangeEnd = 571359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsMatch(string input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_IsMatch_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00036CC0 File Offset: 0x00034EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571368, XrefRangeEnd = 571369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsMatch(string input, int startat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_IsMatch_Public_Boolean_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00036D3C File Offset: 0x00034F3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 571379, RefRangeEnd = 571381, XrefRangeStart = 571369, XrefRangeEnd = 571379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Match Match(string input, string pattern)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Match_Public_Static_Match_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Match>(intPtr3) : null;
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00036DB4 File Offset: 0x00034FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571381, XrefRangeEnd = 571387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Match Match(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matchTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Match_Public_Static_Match_String_String_RegexOptions_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Match>(intPtr3) : null;
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00036E50 File Offset: 0x00035050
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 571389, RefRangeEnd = 571391, XrefRangeStart = 571387, XrefRangeEnd = 571389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Match Match(string input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Match_Public_Match_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Match>(intPtr3) : null;
			}
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00036EC0 File Offset: 0x000350C0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 571392, RefRangeEnd = 571396, XrefRangeStart = 571391, XrefRangeEnd = 571392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Match Match(string input, int startat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Match_Public_Match_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Match>(intPtr3) : null;
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00036F40 File Offset: 0x00035140
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 571413, RefRangeEnd = 571414, XrefRangeStart = 571396, XrefRangeEnd = 571413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MatchCollection Matches(string input, string pattern, RegexOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Matches_Public_Static_MatchCollection_String_String_RegexOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MatchCollection>(intPtr3) : null;
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00036FCC File Offset: 0x000351CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571414, XrefRangeEnd = 571427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MatchCollection Matches(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matchTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Matches_Public_Static_MatchCollection_String_String_RegexOptions_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MatchCollection>(intPtr3) : null;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x00037068 File Offset: 0x00035268
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 571436, RefRangeEnd = 571440, XrefRangeStart = 571427, XrefRangeEnd = 571436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MatchCollection Matches(string input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Matches_Public_MatchCollection_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MatchCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x000370D8 File Offset: 0x000352D8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 571453, RefRangeEnd = 571459, XrefRangeStart = 571440, XrefRangeEnd = 571453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MatchCollection Matches(string input, int startat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Matches_Public_MatchCollection_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MatchCollection>(intPtr3) : null;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00037158 File Offset: 0x00035358
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 571470, RefRangeEnd = 571491, XrefRangeStart = 571459, XrefRangeEnd = 571470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Replace(string input, string pattern, string replacement)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(replacement);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Replace_Public_Static_String_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x000371DC File Offset: 0x000353DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571491, XrefRangeEnd = 571513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Replace(string input, string pattern, string replacement, RegexOptions options, TimeSpan matchTimeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(replacement);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matchTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Replace_Public_Static_String_String_String_String_RegexOptions_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00037288 File Offset: 0x00035488
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 571516, RefRangeEnd = 571534, XrefRangeStart = 571513, XrefRangeEnd = 571516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Replace(string input, string replacement)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(replacement);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Replace_Public_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00037304 File Offset: 0x00035504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571534, XrefRangeEnd = 571551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Replace(string input, string replacement, int count, int startat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(replacement);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Replace_Public_String_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x000373A4 File Offset: 0x000355A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 571564, RefRangeEnd = 571565, XrefRangeStart = 571551, XrefRangeEnd = 571564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Replace(string input, string pattern, MatchEvaluator evaluator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evaluator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Replace_Public_Static_String_String_String_MatchEvaluator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00037428 File Offset: 0x00035628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571565, XrefRangeEnd = 571582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options, TimeSpan matchTimeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evaluator);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matchTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Replace_Public_Static_String_String_String_MatchEvaluator_RegexOptions_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x000374D4 File Offset: 0x000356D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571582, XrefRangeEnd = 571587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Replace(string input, MatchEvaluator evaluator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evaluator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Replace_Public_String_String_MatchEvaluator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00037550 File Offset: 0x00035750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571587, XrefRangeEnd = 571598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Replace(string input, MatchEvaluator evaluator, int count, int startat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evaluator);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Replace_Public_String_String_MatchEvaluator_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x000375F0 File Offset: 0x000357F0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 571627, RefRangeEnd = 571631, XrefRangeStart = 571598, XrefRangeEnd = 571627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Replace(MatchEvaluator evaluator, Regex regex, string input, int count, int startat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evaluator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(regex);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(input);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Replace_Private_Static_String_MatchEvaluator_Regex_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0003769C File Offset: 0x0003589C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 571644, RefRangeEnd = 571645, XrefRangeStart = 571631, XrefRangeEnd = 571644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray Split(string input, string pattern)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Split_Public_Static_Il2CppStringArray_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00037714 File Offset: 0x00035914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571645, XrefRangeEnd = 571662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray Split(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matchTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Split_Public_Static_Il2CppStringArray_String_String_RegexOptions_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x000377B0 File Offset: 0x000359B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 571667, RefRangeEnd = 571669, XrefRangeStart = 571662, XrefRangeEnd = 571667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray Split(string input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00037820 File Offset: 0x00035A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571669, XrefRangeEnd = 571680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray Split(string input, int count, int startat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x000378B4 File Offset: 0x00035AB4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 571721, RefRangeEnd = 571725, XrefRangeStart = 571680, XrefRangeEnd = 571721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray Split(Regex regex, string input, int count, int startat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(regex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(input);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Split_Private_Static_Il2CppStringArray_Regex_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00037950 File Offset: 0x00035B50
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 571743, RefRangeEnd = 571746, XrefRangeStart = 571725, XrefRangeEnd = 571743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateMatchTimeout(TimeSpan matchTimeout)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref matchTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_ValidateMatchTimeout_FamOrAssem_Static_Void_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00037998 File Offset: 0x00035B98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571746, XrefRangeEnd = 571757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan InitDefaultMatchTimeout()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_InitDefaultMatchTimeout_Private_Static_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x000379DC File Offset: 0x00035BDC
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 571762, RefRangeEnd = 571784, XrefRangeStart = 571757, XrefRangeEnd = 571762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Regex(string pattern)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Regex>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00037A40 File Offset: 0x00035C40
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 571789, RefRangeEnd = 571799, XrefRangeStart = 571784, XrefRangeEnd = 571789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Regex(string pattern, RegexOptions options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Regex>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr__ctor_Public_Void_String_RegexOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00037AB8 File Offset: 0x00035CB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571799, XrefRangeEnd = 571805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo si, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(si);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00037B30 File Offset: 0x00035D30
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 571828, RefRangeEnd = 571842, XrefRangeStart = 571805, XrefRangeEnd = 571828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Regex(string pattern, RegexOptions options, TimeSpan matchTimeout, bool addToCache)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Regex>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matchTimeout;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addToCache;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr__ctor_Private_Void_String_RegexOptions_TimeSpan_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00037BCC File Offset: 0x00035DCC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 571853, RefRangeEnd = 571863, XrefRangeStart = 571842, XrefRangeEnd = 571853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Escape(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Escape_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00037C20 File Offset: 0x00035E20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571863, XrefRangeEnd = 571874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Unescape(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Unescape_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00037C74 File Offset: 0x00035E74
		public unsafe RegexOptions Options
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_get_Options_Public_get_RegexOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x00037CC4 File Offset: 0x00035EC4
		public unsafe bool RightToLeft
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 571874, RefRangeEnd = 571877, XrefRangeStart = 571874, XrefRangeEnd = 571874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_get_RightToLeft_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00037D14 File Offset: 0x00035F14
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Regex.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00037D6C File Offset: 0x00035F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571877, XrefRangeEnd = 571885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GroupNameFromNumber(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_GroupNameFromNumber_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00037DCC File Offset: 0x00035FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571885, XrefRangeEnd = 571888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GroupNumberFromName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_GroupNumberFromName_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00037E34 File Offset: 0x00036034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571888, XrefRangeEnd = 571908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeReferences()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_InitializeReferences_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00037E78 File Offset: 0x00036078
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 571931, RefRangeEnd = 571947, XrefRangeStart = 571908, XrefRangeEnd = 571931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Match Run(bool quick, int prevlen, string input, int beginning, int length, int startat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref quick;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prevlen;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(input);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref beginning;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_Run_Internal_Match_Boolean_Int32_String_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Match>(intPtr3) : null;
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00037F44 File Offset: 0x00036144
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 571874, RefRangeEnd = 571877, XrefRangeStart = 571874, XrefRangeEnd = 571877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UseOptionR()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_UseOptionR_FamOrAssem_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00037F94 File Offset: 0x00036194
		[CallerCount(0)]
		public unsafe bool UseOptionInvariant()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.NativeMethodInfoPtr_UseOptionInvariant_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00037FE4 File Offset: 0x000361E4
		// Note: this type is marked as 'beforefieldinit'.
		static Regex()
		{
			Il2CppClassPointerStore<Regex>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "Regex");
			Regex.NativeFieldInfoPtr_CacheDictionarySwitchLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "CacheDictionarySwitchLimit");
			Regex.NativeFieldInfoPtr_s_cacheSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "s_cacheSize");
			Regex.NativeFieldInfoPtr_s_cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "s_cache");
			Regex.NativeFieldInfoPtr_s_cacheCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "s_cacheCount");
			Regex.NativeFieldInfoPtr_s_cacheFirst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "s_cacheFirst");
			Regex.NativeFieldInfoPtr_s_cacheLast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "s_cacheLast");
			Regex.NativeFieldInfoPtr_s_maximumMatchTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "s_maximumMatchTimeout");
			Regex.NativeFieldInfoPtr_DefaultMatchTimeout_ConfigKeyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "DefaultMatchTimeout_ConfigKeyName");
			Regex.NativeFieldInfoPtr_s_defaultMatchTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "s_defaultMatchTimeout");
			Regex.NativeFieldInfoPtr_InfiniteMatchTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "InfiniteMatchTimeout");
			Regex.NativeFieldInfoPtr_internalMatchTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "internalMatchTimeout");
			Regex.NativeFieldInfoPtr_MaxOptionShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "MaxOptionShift");
			Regex.NativeFieldInfoPtr_pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "pattern");
			Regex.NativeFieldInfoPtr_roptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "roptions");
			Regex.NativeFieldInfoPtr_factory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "factory");
			Regex.NativeFieldInfoPtr_caps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "caps");
			Regex.NativeFieldInfoPtr_capnames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "capnames");
			Regex.NativeFieldInfoPtr_capslist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "capslist");
			Regex.NativeFieldInfoPtr_capsize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "capsize");
			Regex.NativeFieldInfoPtr__runnerref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "_runnerref");
			Regex.NativeFieldInfoPtr__replref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "_replref");
			Regex.NativeFieldInfoPtr__code = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "_code");
			Regex.NativeFieldInfoPtr__refsInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex>.NativeClassPtr, "_refsInitialized");
			Regex.NativeMethodInfoPtr_GetCachedCode_Private_CachedCodeEntry_CachedCodeEntryKey_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664583);
			Regex.NativeMethodInfoPtr_GetCachedCodeEntryInternal_Private_CachedCodeEntry_CachedCodeEntryKey_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664584);
			Regex.NativeMethodInfoPtr_FillCacheDictionary_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664585);
			Regex.NativeMethodInfoPtr_TryGetCacheValue_Private_Static_Boolean_CachedCodeEntryKey_byref_CachedCodeEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664586);
			Regex.NativeMethodInfoPtr_TryGetCacheValueSmall_Private_Static_Boolean_CachedCodeEntryKey_byref_CachedCodeEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664587);
			Regex.NativeMethodInfoPtr_LookupCachedAndPromote_Private_Static_CachedCodeEntry_CachedCodeEntryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664588);
			Regex.NativeMethodInfoPtr_IsMatch_Public_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664589);
			Regex.NativeMethodInfoPtr_IsMatch_Public_Static_Boolean_String_String_RegexOptions_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664590);
			Regex.NativeMethodInfoPtr_IsMatch_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664591);
			Regex.NativeMethodInfoPtr_IsMatch_Public_Boolean_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664592);
			Regex.NativeMethodInfoPtr_Match_Public_Static_Match_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664593);
			Regex.NativeMethodInfoPtr_Match_Public_Static_Match_String_String_RegexOptions_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664594);
			Regex.NativeMethodInfoPtr_Match_Public_Match_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664595);
			Regex.NativeMethodInfoPtr_Match_Public_Match_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664596);
			Regex.NativeMethodInfoPtr_Matches_Public_Static_MatchCollection_String_String_RegexOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664597);
			Regex.NativeMethodInfoPtr_Matches_Public_Static_MatchCollection_String_String_RegexOptions_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664598);
			Regex.NativeMethodInfoPtr_Matches_Public_MatchCollection_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664599);
			Regex.NativeMethodInfoPtr_Matches_Public_MatchCollection_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664600);
			Regex.NativeMethodInfoPtr_Replace_Public_Static_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664601);
			Regex.NativeMethodInfoPtr_Replace_Public_Static_String_String_String_String_RegexOptions_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664602);
			Regex.NativeMethodInfoPtr_Replace_Public_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664603);
			Regex.NativeMethodInfoPtr_Replace_Public_String_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664604);
			Regex.NativeMethodInfoPtr_Replace_Public_Static_String_String_String_MatchEvaluator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664605);
			Regex.NativeMethodInfoPtr_Replace_Public_Static_String_String_String_MatchEvaluator_RegexOptions_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664606);
			Regex.NativeMethodInfoPtr_Replace_Public_String_String_MatchEvaluator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664607);
			Regex.NativeMethodInfoPtr_Replace_Public_String_String_MatchEvaluator_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664608);
			Regex.NativeMethodInfoPtr_Replace_Private_Static_String_MatchEvaluator_Regex_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664609);
			Regex.NativeMethodInfoPtr_Split_Public_Static_Il2CppStringArray_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664610);
			Regex.NativeMethodInfoPtr_Split_Public_Static_Il2CppStringArray_String_String_RegexOptions_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664611);
			Regex.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664612);
			Regex.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664613);
			Regex.NativeMethodInfoPtr_Split_Private_Static_Il2CppStringArray_Regex_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664614);
			Regex.NativeMethodInfoPtr_ValidateMatchTimeout_FamOrAssem_Static_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664616);
			Regex.NativeMethodInfoPtr_InitDefaultMatchTimeout_Private_Static_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664617);
			Regex.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664618);
			Regex.NativeMethodInfoPtr__ctor_Public_Void_String_RegexOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664619);
			Regex.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664620);
			Regex.NativeMethodInfoPtr__ctor_Private_Void_String_RegexOptions_TimeSpan_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664621);
			Regex.NativeMethodInfoPtr_Escape_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664622);
			Regex.NativeMethodInfoPtr_Unescape_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664623);
			Regex.NativeMethodInfoPtr_get_Options_Public_get_RegexOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664624);
			Regex.NativeMethodInfoPtr_get_RightToLeft_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664625);
			Regex.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664626);
			Regex.NativeMethodInfoPtr_GroupNameFromNumber_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664627);
			Regex.NativeMethodInfoPtr_GroupNumberFromName_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664628);
			Regex.NativeMethodInfoPtr_InitializeReferences_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664629);
			Regex.NativeMethodInfoPtr_Run_Internal_Match_Boolean_Int32_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664630);
			Regex.NativeMethodInfoPtr_UseOptionR_FamOrAssem_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664631);
			Regex.NativeMethodInfoPtr_UseOptionInvariant_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex>.NativeClassPtr, 100664632);
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0000257C File Offset: 0x0000077C
		public Regex(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x000385AC File Offset: 0x000367AC
		// (set) Token: 0x06000A92 RID: 2706 RVA: 0x000385CA File Offset: 0x000367CA
		public unsafe static int CacheDictionarySwitchLimit
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_CacheDictionarySwitchLimit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_CacheDictionarySwitchLimit, (void*)(&value));
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x000385DC File Offset: 0x000367DC
		// (set) Token: 0x06000A94 RID: 2708 RVA: 0x000385FA File Offset: 0x000367FA
		public unsafe static int s_cacheSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_s_cacheSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_s_cacheSize, (void*)(&value));
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x0003860C File Offset: 0x0003680C
		// (set) Token: 0x06000A96 RID: 2710 RVA: 0x00038637 File Offset: 0x00036837
		public unsafe static Dictionary<Regex.CachedCodeEntryKey, Regex.CachedCodeEntry> s_cache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_s_cache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Regex.CachedCodeEntryKey, Regex.CachedCodeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_s_cache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x0003864C File Offset: 0x0003684C
		// (set) Token: 0x06000A98 RID: 2712 RVA: 0x0003866A File Offset: 0x0003686A
		public unsafe static int s_cacheCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_s_cacheCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_s_cacheCount, (void*)(&value));
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x0003867C File Offset: 0x0003687C
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x000386A7 File Offset: 0x000368A7
		public unsafe static Regex.CachedCodeEntry s_cacheFirst
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_s_cacheFirst, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex.CachedCodeEntry>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_s_cacheFirst, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x000386BC File Offset: 0x000368BC
		// (set) Token: 0x06000A9C RID: 2716 RVA: 0x000386E7 File Offset: 0x000368E7
		public unsafe static Regex.CachedCodeEntry s_cacheLast
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_s_cacheLast, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex.CachedCodeEntry>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_s_cacheLast, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000A9D RID: 2717 RVA: 0x000386FC File Offset: 0x000368FC
		// (set) Token: 0x06000A9E RID: 2718 RVA: 0x0003871A File Offset: 0x0003691A
		public unsafe static TimeSpan s_maximumMatchTimeout
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_s_maximumMatchTimeout, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_s_maximumMatchTimeout, (void*)(&value));
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x0003872C File Offset: 0x0003692C
		// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x0003874C File Offset: 0x0003694C
		public unsafe static string DefaultMatchTimeout_ConfigKeyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_DefaultMatchTimeout_ConfigKeyName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_DefaultMatchTimeout_ConfigKeyName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x00038764 File Offset: 0x00036964
		// (set) Token: 0x06000AA2 RID: 2722 RVA: 0x00038782 File Offset: 0x00036982
		public unsafe static TimeSpan s_defaultMatchTimeout
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_s_defaultMatchTimeout, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_s_defaultMatchTimeout, (void*)(&value));
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x00038794 File Offset: 0x00036994
		// (set) Token: 0x06000AA4 RID: 2724 RVA: 0x000387B2 File Offset: 0x000369B2
		public unsafe static TimeSpan InfiniteMatchTimeout
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_InfiniteMatchTimeout, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_InfiniteMatchTimeout, (void*)(&value));
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x000387C4 File Offset: 0x000369C4
		// (set) Token: 0x06000AA6 RID: 2726 RVA: 0x000387EC File Offset: 0x000369EC
		public unsafe TimeSpan internalMatchTimeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_internalMatchTimeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_internalMatchTimeout)) = value;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x00038810 File Offset: 0x00036A10
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x0003882E File Offset: 0x00036A2E
		public unsafe static int MaxOptionShift
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Regex.NativeFieldInfoPtr_MaxOptionShift, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Regex.NativeFieldInfoPtr_MaxOptionShift, (void*)(&value));
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00038840 File Offset: 0x00036A40
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x00038869 File Offset: 0x00036A69
		public unsafe string pattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_pattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_pattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x00038890 File Offset: 0x00036A90
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x000388B8 File Offset: 0x00036AB8
		public unsafe RegexOptions roptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_roptions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_roptions)) = value;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x000388DC File Offset: 0x00036ADC
		// (set) Token: 0x06000AAE RID: 2734 RVA: 0x00038910 File Offset: 0x00036B10
		public unsafe RegexRunnerFactory factory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_factory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexRunnerFactory>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_factory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x00038938 File Offset: 0x00036B38
		// (set) Token: 0x06000AB0 RID: 2736 RVA: 0x0003896C File Offset: 0x00036B6C
		public unsafe Hashtable caps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_caps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_caps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000AB1 RID: 2737 RVA: 0x00038994 File Offset: 0x00036B94
		// (set) Token: 0x06000AB2 RID: 2738 RVA: 0x000389C8 File Offset: 0x00036BC8
		public unsafe Hashtable capnames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_capnames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_capnames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x000389F0 File Offset: 0x00036BF0
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x00038A24 File Offset: 0x00036C24
		public unsafe Il2CppStringArray capslist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_capslist);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_capslist), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x00038A4C File Offset: 0x00036C4C
		// (set) Token: 0x06000AB6 RID: 2742 RVA: 0x00038A74 File Offset: 0x00036C74
		public unsafe int capsize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_capsize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr_capsize)) = value;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x00038A98 File Offset: 0x00036C98
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x00038ACC File Offset: 0x00036CCC
		public unsafe ExclusiveReference _runnerref
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr__runnerref);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExclusiveReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr__runnerref), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x00038AF4 File Offset: 0x00036CF4
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x00038B28 File Offset: 0x00036D28
		public unsafe WeakReference<RegexReplacement> _replref
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr__replref);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference<RegexReplacement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr__replref), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x00038B50 File Offset: 0x00036D50
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x00038B84 File Offset: 0x00036D84
		public unsafe RegexCode _code
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr__code);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexCode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr__code), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00038BAC File Offset: 0x00036DAC
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x00038BD4 File Offset: 0x00036DD4
		public unsafe bool _refsInitialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr__refsInitialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.NativeFieldInfoPtr__refsInitialized)) = value;
			}
		}

		// Token: 0x04000852 RID: 2130
		private static readonly IntPtr NativeFieldInfoPtr_CacheDictionarySwitchLimit;

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeFieldInfoPtr_s_cacheSize;

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeFieldInfoPtr_s_cache;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeFieldInfoPtr_s_cacheCount;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeFieldInfoPtr_s_cacheFirst;

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeFieldInfoPtr_s_cacheLast;

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeFieldInfoPtr_s_maximumMatchTimeout;

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeFieldInfoPtr_DefaultMatchTimeout_ConfigKeyName;

		// Token: 0x0400085A RID: 2138
		private static readonly IntPtr NativeFieldInfoPtr_s_defaultMatchTimeout;

		// Token: 0x0400085B RID: 2139
		private static readonly IntPtr NativeFieldInfoPtr_InfiniteMatchTimeout;

		// Token: 0x0400085C RID: 2140
		private static readonly IntPtr NativeFieldInfoPtr_internalMatchTimeout;

		// Token: 0x0400085D RID: 2141
		private static readonly IntPtr NativeFieldInfoPtr_MaxOptionShift;

		// Token: 0x0400085E RID: 2142
		private static readonly IntPtr NativeFieldInfoPtr_pattern;

		// Token: 0x0400085F RID: 2143
		private static readonly IntPtr NativeFieldInfoPtr_roptions;

		// Token: 0x04000860 RID: 2144
		private static readonly IntPtr NativeFieldInfoPtr_factory;

		// Token: 0x04000861 RID: 2145
		private static readonly IntPtr NativeFieldInfoPtr_caps;

		// Token: 0x04000862 RID: 2146
		private static readonly IntPtr NativeFieldInfoPtr_capnames;

		// Token: 0x04000863 RID: 2147
		private static readonly IntPtr NativeFieldInfoPtr_capslist;

		// Token: 0x04000864 RID: 2148
		private static readonly IntPtr NativeFieldInfoPtr_capsize;

		// Token: 0x04000865 RID: 2149
		private static readonly IntPtr NativeFieldInfoPtr__runnerref;

		// Token: 0x04000866 RID: 2150
		private static readonly IntPtr NativeFieldInfoPtr__replref;

		// Token: 0x04000867 RID: 2151
		private static readonly IntPtr NativeFieldInfoPtr__code;

		// Token: 0x04000868 RID: 2152
		private static readonly IntPtr NativeFieldInfoPtr__refsInitialized;

		// Token: 0x04000869 RID: 2153
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedCode_Private_CachedCodeEntry_CachedCodeEntryKey_Boolean_0;

		// Token: 0x0400086A RID: 2154
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedCodeEntryInternal_Private_CachedCodeEntry_CachedCodeEntryKey_Boolean_0;

		// Token: 0x0400086B RID: 2155
		private static readonly IntPtr NativeMethodInfoPtr_FillCacheDictionary_Private_Void_0;

		// Token: 0x0400086C RID: 2156
		private static readonly IntPtr NativeMethodInfoPtr_TryGetCacheValue_Private_Static_Boolean_CachedCodeEntryKey_byref_CachedCodeEntry_0;

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeMethodInfoPtr_TryGetCacheValueSmall_Private_Static_Boolean_CachedCodeEntryKey_byref_CachedCodeEntry_0;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeMethodInfoPtr_LookupCachedAndPromote_Private_Static_CachedCodeEntry_CachedCodeEntryKey_0;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeMethodInfoPtr_IsMatch_Public_Static_Boolean_String_String_0;

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeMethodInfoPtr_IsMatch_Public_Static_Boolean_String_String_RegexOptions_TimeSpan_0;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeMethodInfoPtr_IsMatch_Public_Boolean_String_0;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeMethodInfoPtr_IsMatch_Public_Boolean_String_Int32_0;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeMethodInfoPtr_Match_Public_Static_Match_String_String_0;

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeMethodInfoPtr_Match_Public_Static_Match_String_String_RegexOptions_TimeSpan_0;

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeMethodInfoPtr_Match_Public_Match_String_0;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeMethodInfoPtr_Match_Public_Match_String_Int32_0;

		// Token: 0x04000877 RID: 2167
		private static readonly IntPtr NativeMethodInfoPtr_Matches_Public_Static_MatchCollection_String_String_RegexOptions_0;

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeMethodInfoPtr_Matches_Public_Static_MatchCollection_String_String_RegexOptions_TimeSpan_0;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeMethodInfoPtr_Matches_Public_MatchCollection_String_0;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeMethodInfoPtr_Matches_Public_MatchCollection_String_Int32_0;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_Static_String_String_String_String_0;

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_Static_String_String_String_String_RegexOptions_TimeSpan_0;

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_String_String_String_0;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_String_String_String_Int32_Int32_0;

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_Static_String_String_String_MatchEvaluator_0;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_Static_String_String_String_MatchEvaluator_RegexOptions_TimeSpan_0;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_String_String_MatchEvaluator_0;

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_String_String_MatchEvaluator_Int32_Int32_0;

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Private_Static_String_MatchEvaluator_Regex_String_Int32_Int32_0;

		// Token: 0x04000884 RID: 2180
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Static_Il2CppStringArray_String_String_0;

		// Token: 0x04000885 RID: 2181
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Static_Il2CppStringArray_String_String_RegexOptions_TimeSpan_0;

		// Token: 0x04000886 RID: 2182
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Il2CppStringArray_String_0;

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Il2CppStringArray_String_Int32_Int32_0;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeMethodInfoPtr_Split_Private_Static_Il2CppStringArray_Regex_String_Int32_Int32_0;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeMethodInfoPtr_ValidateMatchTimeout_FamOrAssem_Static_Void_TimeSpan_0;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeMethodInfoPtr_InitDefaultMatchTimeout_Private_Static_TimeSpan_0;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_RegexOptions_0;

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_RegexOptions_TimeSpan_Boolean_0;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeMethodInfoPtr_Escape_Public_Static_String_String_0;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeMethodInfoPtr_Unescape_Public_Static_String_String_0;

		// Token: 0x04000891 RID: 2193
		private static readonly IntPtr NativeMethodInfoPtr_get_Options_Public_get_RegexOptions_0;

		// Token: 0x04000892 RID: 2194
		private static readonly IntPtr NativeMethodInfoPtr_get_RightToLeft_Public_get_Boolean_0;

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeMethodInfoPtr_GroupNameFromNumber_Public_String_Int32_0;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeMethodInfoPtr_GroupNumberFromName_Public_Int32_String_0;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeMethodInfoPtr_InitializeReferences_Protected_Void_0;

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeMethodInfoPtr_Run_Internal_Match_Boolean_Int32_String_Int32_Int32_Int32_0;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeMethodInfoPtr_UseOptionR_FamOrAssem_Boolean_0;

		// Token: 0x04000899 RID: 2201
		private static readonly IntPtr NativeMethodInfoPtr_UseOptionInvariant_Internal_Boolean_0;

		// Token: 0x020000E7 RID: 231
		public sealed class CachedCodeEntryKey : ValueType
		{
			// Token: 0x06000ABF RID: 2751 RVA: 0x00038BF8 File Offset: 0x00036DF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CachedCodeEntryKey(RegexOptions options, string cultureKey, string pattern)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref options;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(cultureKey);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.CachedCodeEntryKey.NativeMethodInfoPtr__ctor_Public_Void_RegexOptions_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AC0 RID: 2752 RVA: 0x00038C8C File Offset: 0x00036E8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571173, XrefRangeEnd = 571178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.CachedCodeEntryKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000AC1 RID: 2753 RVA: 0x00038CF8 File Offset: 0x00036EF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571178, XrefRangeEnd = 571180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Equals(Regex.CachedCodeEntryKey other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.CachedCodeEntryKey.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CachedCodeEntryKey_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000AC2 RID: 2754 RVA: 0x00038D6C File Offset: 0x00036F6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571180, XrefRangeEnd = 571182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool operator ==(Regex.CachedCodeEntryKey left, Regex.CachedCodeEntryKey right)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.CachedCodeEntryKey.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CachedCodeEntryKey_CachedCodeEntryKey_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000AC3 RID: 2755 RVA: 0x00038DE8 File Offset: 0x00036FE8
			[CallerCount(0)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.CachedCodeEntryKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000AC4 RID: 2756 RVA: 0x00038E40 File Offset: 0x00037040
			// Note: this type is marked as 'beforefieldinit'.
			static CachedCodeEntryKey()
			{
				Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Regex>.NativeClassPtr, "CachedCodeEntryKey");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr);
				Regex.CachedCodeEntryKey.NativeFieldInfoPtr__options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr, "_options");
				Regex.CachedCodeEntryKey.NativeFieldInfoPtr__cultureKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr, "_cultureKey");
				Regex.CachedCodeEntryKey.NativeFieldInfoPtr__pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr, "_pattern");
				Regex.CachedCodeEntryKey.NativeMethodInfoPtr__ctor_Public_Void_RegexOptions_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr, 100664633);
				Regex.CachedCodeEntryKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr, 100664634);
				Regex.CachedCodeEntryKey.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CachedCodeEntryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr, 100664635);
				Regex.CachedCodeEntryKey.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CachedCodeEntryKey_CachedCodeEntryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr, 100664636);
				Regex.CachedCodeEntryKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr, 100664637);
			}

			// Token: 0x06000AC5 RID: 2757 RVA: 0x000042F3 File Offset: 0x000024F3
			public CachedCodeEntryKey(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000AC6 RID: 2758 RVA: 0x00038F0B File Offset: 0x0003710B
			public CachedCodeEntryKey()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr))
			{
			}

			// Token: 0x170002DA RID: 730
			// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00038F20 File Offset: 0x00037120
			// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x00038F48 File Offset: 0x00037148
			public unsafe RegexOptions _options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntryKey.NativeFieldInfoPtr__options);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntryKey.NativeFieldInfoPtr__options)) = value;
				}
			}

			// Token: 0x170002DB RID: 731
			// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00038F6C File Offset: 0x0003716C
			// (set) Token: 0x06000ACA RID: 2762 RVA: 0x00038F95 File Offset: 0x00037195
			public unsafe string _cultureKey
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntryKey.NativeFieldInfoPtr__cultureKey);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntryKey.NativeFieldInfoPtr__cultureKey), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002DC RID: 732
			// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00038FBC File Offset: 0x000371BC
			// (set) Token: 0x06000ACC RID: 2764 RVA: 0x00038FE5 File Offset: 0x000371E5
			public unsafe string _pattern
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntryKey.NativeFieldInfoPtr__pattern);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntryKey.NativeFieldInfoPtr__pattern), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400089A RID: 2202
			private static readonly IntPtr NativeFieldInfoPtr__options;

			// Token: 0x0400089B RID: 2203
			private static readonly IntPtr NativeFieldInfoPtr__cultureKey;

			// Token: 0x0400089C RID: 2204
			private static readonly IntPtr NativeFieldInfoPtr__pattern;

			// Token: 0x0400089D RID: 2205
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RegexOptions_String_String_0;

			// Token: 0x0400089E RID: 2206
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x0400089F RID: 2207
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CachedCodeEntryKey_0;

			// Token: 0x040008A0 RID: 2208
			private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CachedCodeEntryKey_CachedCodeEntryKey_0;

			// Token: 0x040008A1 RID: 2209
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
		}

		// Token: 0x020000E8 RID: 232
		public sealed class CachedCodeEntry : Object
		{
			// Token: 0x06000ACD RID: 2765 RVA: 0x0003900C File Offset: 0x0003720C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 571182, XrefRangeEnd = 571190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CachedCodeEntry(Regex.CachedCodeEntryKey key, Hashtable capnames, Il2CppStringArray capslist, RegexCode code, Hashtable caps, int capsize, ExclusiveReference runner, WeakReference<RegexReplacement> replref)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(capnames);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(capslist);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(code);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(caps);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capsize;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(runner);
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(replref);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Regex.CachedCodeEntry.NativeMethodInfoPtr__ctor_Public_Void_CachedCodeEntryKey_Hashtable_Il2CppStringArray_RegexCode_Hashtable_Int32_ExclusiveReference_WeakReference_1_RegexReplacement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ACE RID: 2766 RVA: 0x00039118 File Offset: 0x00037318
			// Note: this type is marked as 'beforefieldinit'.
			static CachedCodeEntry()
			{
				Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Regex>.NativeClassPtr, "CachedCodeEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr);
				Regex.CachedCodeEntry.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, "Next");
				Regex.CachedCodeEntry.NativeFieldInfoPtr_Previous = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, "Previous");
				Regex.CachedCodeEntry.NativeFieldInfoPtr_Key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, "Key");
				Regex.CachedCodeEntry.NativeFieldInfoPtr_Code = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, "Code");
				Regex.CachedCodeEntry.NativeFieldInfoPtr_Caps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, "Caps");
				Regex.CachedCodeEntry.NativeFieldInfoPtr_Capnames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, "Capnames");
				Regex.CachedCodeEntry.NativeFieldInfoPtr_Capslist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, "Capslist");
				Regex.CachedCodeEntry.NativeFieldInfoPtr_Capsize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, "Capsize");
				Regex.CachedCodeEntry.NativeFieldInfoPtr_Runnerref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, "Runnerref");
				Regex.CachedCodeEntry.NativeFieldInfoPtr_ReplRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, "ReplRef");
				Regex.CachedCodeEntry.NativeMethodInfoPtr__ctor_Public_Void_CachedCodeEntryKey_Hashtable_Il2CppStringArray_RegexCode_Hashtable_Int32_ExclusiveReference_WeakReference_1_RegexReplacement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Regex.CachedCodeEntry>.NativeClassPtr, 100664638);
			}

			// Token: 0x06000ACF RID: 2767 RVA: 0x0000257C File Offset: 0x0000077C
			public CachedCodeEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002DD RID: 733
			// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x00039220 File Offset: 0x00037420
			// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x00039254 File Offset: 0x00037454
			public unsafe Regex.CachedCodeEntry Next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex.CachedCodeEntry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002DE RID: 734
			// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x0003927C File Offset: 0x0003747C
			// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x000392B0 File Offset: 0x000374B0
			public unsafe Regex.CachedCodeEntry Previous
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Previous);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex.CachedCodeEntry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Previous), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002DF RID: 735
			// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x000392D8 File Offset: 0x000374D8
			// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x0003930A File Offset: 0x0003750A
			public Regex.CachedCodeEntryKey Key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Key);
					return new Regex.CachedCodeEntryKey(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Key), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Regex.CachedCodeEntryKey>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170002E0 RID: 736
			// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x00039340 File Offset: 0x00037540
			// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x00039374 File Offset: 0x00037574
			public unsafe RegexCode Code
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Code);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexCode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Code), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002E1 RID: 737
			// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x0003939C File Offset: 0x0003759C
			// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x000393D0 File Offset: 0x000375D0
			public unsafe Hashtable Caps
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Caps);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Caps), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002E2 RID: 738
			// (get) Token: 0x06000ADA RID: 2778 RVA: 0x000393F8 File Offset: 0x000375F8
			// (set) Token: 0x06000ADB RID: 2779 RVA: 0x0003942C File Offset: 0x0003762C
			public unsafe Hashtable Capnames
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Capnames);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Capnames), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002E3 RID: 739
			// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00039454 File Offset: 0x00037654
			// (set) Token: 0x06000ADD RID: 2781 RVA: 0x00039488 File Offset: 0x00037688
			public unsafe Il2CppStringArray Capslist
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Capslist);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Capslist), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002E4 RID: 740
			// (get) Token: 0x06000ADE RID: 2782 RVA: 0x000394B0 File Offset: 0x000376B0
			// (set) Token: 0x06000ADF RID: 2783 RVA: 0x000394D8 File Offset: 0x000376D8
			public unsafe int Capsize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Capsize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Capsize)) = value;
				}
			}

			// Token: 0x170002E5 RID: 741
			// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x000394FC File Offset: 0x000376FC
			// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x00039530 File Offset: 0x00037730
			public unsafe ExclusiveReference Runnerref
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Runnerref);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExclusiveReference>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_Runnerref), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002E6 RID: 742
			// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x00039558 File Offset: 0x00037758
			// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x0003958C File Offset: 0x0003778C
			public unsafe WeakReference<RegexReplacement> ReplRef
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_ReplRef);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference<RegexReplacement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Regex.CachedCodeEntry.NativeFieldInfoPtr_ReplRef), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008A2 RID: 2210
			private static readonly IntPtr NativeFieldInfoPtr_Next;

			// Token: 0x040008A3 RID: 2211
			private static readonly IntPtr NativeFieldInfoPtr_Previous;

			// Token: 0x040008A4 RID: 2212
			private static readonly IntPtr NativeFieldInfoPtr_Key;

			// Token: 0x040008A5 RID: 2213
			private static readonly IntPtr NativeFieldInfoPtr_Code;

			// Token: 0x040008A6 RID: 2214
			private static readonly IntPtr NativeFieldInfoPtr_Caps;

			// Token: 0x040008A7 RID: 2215
			private static readonly IntPtr NativeFieldInfoPtr_Capnames;

			// Token: 0x040008A8 RID: 2216
			private static readonly IntPtr NativeFieldInfoPtr_Capslist;

			// Token: 0x040008A9 RID: 2217
			private static readonly IntPtr NativeFieldInfoPtr_Capsize;

			// Token: 0x040008AA RID: 2218
			private static readonly IntPtr NativeFieldInfoPtr_Runnerref;

			// Token: 0x040008AB RID: 2219
			private static readonly IntPtr NativeFieldInfoPtr_ReplRef;

			// Token: 0x040008AC RID: 2220
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CachedCodeEntryKey_Hashtable_Il2CppStringArray_RegexCode_Hashtable_Int32_ExclusiveReference_WeakReference_1_RegexReplacement_0;
		}
	}
}
