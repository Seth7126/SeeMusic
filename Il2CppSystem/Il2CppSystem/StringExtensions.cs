using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000B4 RID: 180
	public static class StringExtensions : Object
	{
		// Token: 0x06000728 RID: 1832 RVA: 0x00025EA8 File Offset: 0x000240A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567314, RefRangeEnd = 567315, XrefRangeStart = 567302, XrefRangeEnd = 567314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SubstringTrim(this string value, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringExtensions.NativeMethodInfoPtr_SubstringTrim_Internal_Static_String_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00025F21 File Offset: 0x00024121
		// Note: this type is marked as 'beforefieldinit'.
		static StringExtensions()
		{
			Il2CppClassPointerStore<StringExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "StringExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringExtensions>.NativeClassPtr);
			StringExtensions.NativeMethodInfoPtr_SubstringTrim_Internal_Static_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringExtensions>.NativeClassPtr, 100664173);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0000257C File Offset: 0x0000077C
		public StringExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000565 RID: 1381
		private static readonly IntPtr NativeMethodInfoPtr_SubstringTrim_Internal_Static_String_String_Int32_Int32_0;
	}
}
