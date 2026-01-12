using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Mail
{
	// Token: 0x02000270 RID: 624
	public static class QuotedStringFormatReader : Object
	{
		// Token: 0x060025C2 RID: 9666 RVA: 0x000BC05C File Offset: 0x000BA25C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 605563, RefRangeEnd = 605565, XrefRangeStart = 605552, XrefRangeEnd = 605563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadReverseQuoted(string data, int index, bool permitUnicode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref permitUnicode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuotedStringFormatReader.NativeMethodInfoPtr_ReadReverseQuoted_Internal_Static_Int32_String_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x000BC0DC File Offset: 0x000BA2DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605565, XrefRangeEnd = 605575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadReverseUnQuoted(string data, int index, bool permitUnicode, bool expectCommaDelimiter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref permitUnicode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectCommaDelimiter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuotedStringFormatReader.NativeMethodInfoPtr_ReadReverseUnQuoted_Internal_Static_Int32_String_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x000BC170 File Offset: 0x000BA370
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 605581, RefRangeEnd = 605584, XrefRangeStart = 605575, XrefRangeEnd = 605581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidQtext(bool allowUnicode, char ch)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allowUnicode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuotedStringFormatReader.NativeMethodInfoPtr_IsValidQtext_Private_Static_Boolean_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x000BC1D8 File Offset: 0x000BA3D8
		// Note: this type is marked as 'beforefieldinit'.
		static QuotedStringFormatReader()
		{
			Il2CppClassPointerStore<QuotedStringFormatReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Mail", "QuotedStringFormatReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuotedStringFormatReader>.NativeClassPtr);
			QuotedStringFormatReader.NativeMethodInfoPtr_ReadReverseQuoted_Internal_Static_Int32_String_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuotedStringFormatReader>.NativeClassPtr, 100667763);
			QuotedStringFormatReader.NativeMethodInfoPtr_ReadReverseUnQuoted_Internal_Static_Int32_String_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuotedStringFormatReader>.NativeClassPtr, 100667764);
			QuotedStringFormatReader.NativeMethodInfoPtr_IsValidQtext_Private_Static_Boolean_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuotedStringFormatReader>.NativeClassPtr, 100667765);
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x0000257C File Offset: 0x0000077C
		public QuotedStringFormatReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001E29 RID: 7721
		private static readonly IntPtr NativeMethodInfoPtr_ReadReverseQuoted_Internal_Static_Int32_String_Int32_Boolean_0;

		// Token: 0x04001E2A RID: 7722
		private static readonly IntPtr NativeMethodInfoPtr_ReadReverseUnQuoted_Internal_Static_Int32_String_Int32_Boolean_Boolean_0;

		// Token: 0x04001E2B RID: 7723
		private static readonly IntPtr NativeMethodInfoPtr_IsValidQtext_Private_Static_Boolean_Boolean_Char_0;
	}
}
