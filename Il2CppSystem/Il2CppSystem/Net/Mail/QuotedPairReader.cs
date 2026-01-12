using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Mail
{
	// Token: 0x0200026F RID: 623
	public static class QuotedPairReader : Object
	{
		// Token: 0x060025BE RID: 9662 RVA: 0x000BBF18 File Offset: 0x000BA118
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 605543, RefRangeEnd = 605547, XrefRangeStart = 605528, XrefRangeEnd = 605543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CountQuotedChars(string data, int index, bool permitUnicodeEscaping)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref permitUnicodeEscaping;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuotedPairReader.NativeMethodInfoPtr_CountQuotedChars_Internal_Static_Int32_String_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x000BBF98 File Offset: 0x000BA198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605547, XrefRangeEnd = 605552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CountBackslashes(string data, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuotedPairReader.NativeMethodInfoPtr_CountBackslashes_Private_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x000BC004 File Offset: 0x000BA204
		// Note: this type is marked as 'beforefieldinit'.
		static QuotedPairReader()
		{
			Il2CppClassPointerStore<QuotedPairReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Mail", "QuotedPairReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuotedPairReader>.NativeClassPtr);
			QuotedPairReader.NativeMethodInfoPtr_CountQuotedChars_Internal_Static_Int32_String_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuotedPairReader>.NativeClassPtr, 100667761);
			QuotedPairReader.NativeMethodInfoPtr_CountBackslashes_Private_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuotedPairReader>.NativeClassPtr, 100667762);
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x0000257C File Offset: 0x0000077C
		public QuotedPairReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001E27 RID: 7719
		private static readonly IntPtr NativeMethodInfoPtr_CountQuotedChars_Internal_Static_Int32_String_Int32_Boolean_0;

		// Token: 0x04001E28 RID: 7720
		private static readonly IntPtr NativeMethodInfoPtr_CountBackslashes_Private_Static_Int32_String_Int32_0;
	}
}
