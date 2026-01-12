using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text.RegularExpressions;

namespace Better.StreamingAssets
{
	// Token: 0x0200009B RID: 155
	public static class PathUtil : Object
	{
		// Token: 0x06000A68 RID: 2664 RVA: 0x00031368 File Offset: 0x0002F568
		[CallerCount(0)]
		public unsafe static bool IsDirectorySeparator(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathUtil.NativeMethodInfoPtr_IsDirectorySeparator_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x000313BC File Offset: 0x0002F5BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039894, XrefRangeEnd = 1039905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FixTrailingDirectorySeparators(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathUtil.NativeMethodInfoPtr_FixTrailingDirectorySeparators_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x00031410 File Offset: 0x0002F610
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039905, XrefRangeEnd = 1039913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CombineSlash(string a, string b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathUtil.NativeMethodInfoPtr_CombineSlash_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x0003147C File Offset: 0x0002F67C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1039978, RefRangeEnd = 1039982, XrefRangeStart = 1039913, XrefRangeEnd = 1039978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string NormalizeRelativePath(string relative, bool forceTrailingSlash = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relative);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceTrailingSlash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathUtil.NativeMethodInfoPtr_NormalizeRelativePath_Public_Static_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x000314E4 File Offset: 0x0002F6E4
		[CallerCount(0)]
		public unsafe static bool IsValidCharacter(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathUtil.NativeMethodInfoPtr_IsValidCharacter_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00031538 File Offset: 0x0002F738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039982, XrefRangeEnd = 1040004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Regex WildcardToRegex(string pattern)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathUtil.NativeMethodInfoPtr_WildcardToRegex_Public_Static_Regex_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr3) : null;
			}
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x00031598 File Offset: 0x0002F798
		// Note: this type is marked as 'beforefieldinit'.
		static PathUtil()
		{
			Il2CppClassPointerStore<PathUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets", "PathUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PathUtil>.NativeClassPtr);
			PathUtil.NativeMethodInfoPtr_IsDirectorySeparator_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathUtil>.NativeClassPtr, 100664410);
			PathUtil.NativeMethodInfoPtr_FixTrailingDirectorySeparators_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathUtil>.NativeClassPtr, 100664411);
			PathUtil.NativeMethodInfoPtr_CombineSlash_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathUtil>.NativeClassPtr, 100664412);
			PathUtil.NativeMethodInfoPtr_NormalizeRelativePath_Public_Static_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathUtil>.NativeClassPtr, 100664413);
			PathUtil.NativeMethodInfoPtr_IsValidCharacter_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathUtil>.NativeClassPtr, 100664414);
			PathUtil.NativeMethodInfoPtr_WildcardToRegex_Public_Static_Regex_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathUtil>.NativeClassPtr, 100664415);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x000027A0 File Offset: 0x000009A0
		public PathUtil(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000758 RID: 1880
		private static readonly IntPtr NativeMethodInfoPtr_IsDirectorySeparator_Public_Static_Boolean_Char_0;

		// Token: 0x04000759 RID: 1881
		private static readonly IntPtr NativeMethodInfoPtr_FixTrailingDirectorySeparators_Public_Static_String_String_0;

		// Token: 0x0400075A RID: 1882
		private static readonly IntPtr NativeMethodInfoPtr_CombineSlash_Public_Static_String_String_String_0;

		// Token: 0x0400075B RID: 1883
		private static readonly IntPtr NativeMethodInfoPtr_NormalizeRelativePath_Public_Static_String_String_Boolean_0;

		// Token: 0x0400075C RID: 1884
		private static readonly IntPtr NativeMethodInfoPtr_IsValidCharacter_Public_Static_Boolean_Char_0;

		// Token: 0x0400075D RID: 1885
		private static readonly IntPtr NativeMethodInfoPtr_WildcardToRegex_Public_Static_Regex_String_0;

		// Token: 0x0200009C RID: 156
		public enum NormalizeState
		{
			// Token: 0x0400075F RID: 1887
			PrevSlash,
			// Token: 0x04000760 RID: 1888
			PrevDot,
			// Token: 0x04000761 RID: 1889
			PrevDoubleDot,
			// Token: 0x04000762 RID: 1890
			NothingSpecial
		}
	}
}
