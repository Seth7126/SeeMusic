using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem
{
	// Token: 0x020000B3 RID: 179
	public static class PasteArguments : Object
	{
		// Token: 0x06000724 RID: 1828 RVA: 0x00025D94 File Offset: 0x00023F94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 567294, RefRangeEnd = 567296, XrefRangeStart = 567285, XrefRangeEnd = 567294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendArgument(StringBuilder stringBuilder, string argument)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stringBuilder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(argument);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PasteArguments.NativeMethodInfoPtr_AppendArgument_Internal_Static_Void_StringBuilder_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00025DF8 File Offset: 0x00023FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567296, XrefRangeEnd = 567302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ContainsNoWhitespaceOrQuotes(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PasteArguments.NativeMethodInfoPtr_ContainsNoWhitespaceOrQuotes_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00025E50 File Offset: 0x00024050
		// Note: this type is marked as 'beforefieldinit'.
		static PasteArguments()
		{
			Il2CppClassPointerStore<PasteArguments>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "PasteArguments");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PasteArguments>.NativeClassPtr);
			PasteArguments.NativeMethodInfoPtr_AppendArgument_Internal_Static_Void_StringBuilder_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasteArguments>.NativeClassPtr, 100664171);
			PasteArguments.NativeMethodInfoPtr_ContainsNoWhitespaceOrQuotes_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasteArguments>.NativeClassPtr, 100664172);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0000257C File Offset: 0x0000077C
		public PasteArguments(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000563 RID: 1379
		private static readonly IntPtr NativeMethodInfoPtr_AppendArgument_Internal_Static_Void_StringBuilder_String_0;

		// Token: 0x04000564 RID: 1380
		private static readonly IntPtr NativeMethodInfoPtr_ContainsNoWhitespaceOrQuotes_Private_Static_Boolean_String_0;
	}
}
