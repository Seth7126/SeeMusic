using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Namotion.Reflection
{
	// Token: 0x02000034 RID: 52
	public static class StringExtensions : Object
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x00009BAC File Offset: 0x00007DAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144760, XrefRangeEnd = 1144762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FirstToken(this string s, char splitChar)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringExtensions.NativeMethodInfoPtr_FirstToken_Public_Static_String_String_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00009C14 File Offset: 0x00007E14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144762, XrefRangeEnd = 1144764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string LastToken(this string s, char splitChar)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringExtensions.NativeMethodInfoPtr_LastToken_Public_Static_String_String_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00009C7C File Offset: 0x00007E7C
		// Note: this type is marked as 'beforefieldinit'.
		static StringExtensions()
		{
			Il2CppClassPointerStore<StringExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "StringExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringExtensions>.NativeClassPtr);
			StringExtensions.NativeMethodInfoPtr_FirstToken_Public_Static_String_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringExtensions>.NativeClassPtr, 100663469);
			StringExtensions.NativeMethodInfoPtr_LastToken_Public_Static_String_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringExtensions>.NativeClassPtr, 100663470);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00002BBC File Offset: 0x00000DBC
		public StringExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_FirstToken_Public_Static_String_String_Char_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_LastToken_Public_Static_String_String_Char_0;
	}
}
