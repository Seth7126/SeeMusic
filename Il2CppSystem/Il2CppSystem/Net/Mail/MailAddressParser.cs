using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Mail
{
	// Token: 0x0200026E RID: 622
	public static class MailAddressParser : Object
	{
		// Token: 0x060025B5 RID: 9653 RVA: 0x000BBB40 File Offset: 0x000B9D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605331, XrefRangeEnd = 605332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MailAddress ParseAddress(string data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddressParser.NativeMethodInfoPtr_ParseAddress_Internal_Static_MailAddress_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MailAddress>(intPtr3) : null;
			}
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x000BBBA0 File Offset: 0x000B9DA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 605368, RefRangeEnd = 605370, XrefRangeStart = 605332, XrefRangeEnd = 605368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MailAddress ParseAddress(string data, bool expectMultipleAddresses, ref int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectMultipleAddresses;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddressParser.NativeMethodInfoPtr_ParseAddress_Private_Static_MailAddress_String_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MailAddress>(intPtr3) : null;
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x000BBC28 File Offset: 0x000B9E28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 605370, XrefRangeEnd = 605371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadCfwsAndThrowIfIncomplete(string data, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddressParser.NativeMethodInfoPtr_ReadCfwsAndThrowIfIncomplete_Private_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025B8 RID: 9656 RVA: 0x000BBC94 File Offset: 0x000B9E94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 605398, RefRangeEnd = 605399, XrefRangeStart = 605371, XrefRangeEnd = 605398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ParseDomain(string data, ref int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddressParser.NativeMethodInfoPtr_ParseDomain_Private_Static_String_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x000BBCFC File Offset: 0x000B9EFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 605461, RefRangeEnd = 605462, XrefRangeStart = 605399, XrefRangeEnd = 605461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ParseLocalPart(string data, ref int index, bool expectAngleBracket, bool expectMultipleAddresses)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectAngleBracket;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectMultipleAddresses;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddressParser.NativeMethodInfoPtr_ParseLocalPart_Private_Static_String_String_byref_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x000BBD8C File Offset: 0x000B9F8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 605522, RefRangeEnd = 605523, XrefRangeStart = 605462, XrefRangeEnd = 605522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ParseDisplayName(string data, ref int index, bool expectMultipleAddresses)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectMultipleAddresses;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddressParser.NativeMethodInfoPtr_ParseDisplayName_Private_Static_String_String_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x000BBE08 File Offset: 0x000BA008
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 605524, RefRangeEnd = 605528, XrefRangeStart = 605523, XrefRangeEnd = 605524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string NormalizeOrThrow(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MailAddressParser.NativeMethodInfoPtr_NormalizeOrThrow_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x000BBE5C File Offset: 0x000BA05C
		// Note: this type is marked as 'beforefieldinit'.
		static MailAddressParser()
		{
			Il2CppClassPointerStore<MailAddressParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Mail", "MailAddressParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MailAddressParser>.NativeClassPtr);
			MailAddressParser.NativeMethodInfoPtr_ParseAddress_Internal_Static_MailAddress_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddressParser>.NativeClassPtr, 100667754);
			MailAddressParser.NativeMethodInfoPtr_ParseAddress_Private_Static_MailAddress_String_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddressParser>.NativeClassPtr, 100667755);
			MailAddressParser.NativeMethodInfoPtr_ReadCfwsAndThrowIfIncomplete_Private_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddressParser>.NativeClassPtr, 100667756);
			MailAddressParser.NativeMethodInfoPtr_ParseDomain_Private_Static_String_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddressParser>.NativeClassPtr, 100667757);
			MailAddressParser.NativeMethodInfoPtr_ParseLocalPart_Private_Static_String_String_byref_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddressParser>.NativeClassPtr, 100667758);
			MailAddressParser.NativeMethodInfoPtr_ParseDisplayName_Private_Static_String_String_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddressParser>.NativeClassPtr, 100667759);
			MailAddressParser.NativeMethodInfoPtr_NormalizeOrThrow_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MailAddressParser>.NativeClassPtr, 100667760);
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x0000257C File Offset: 0x0000077C
		public MailAddressParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001E20 RID: 7712
		private static readonly IntPtr NativeMethodInfoPtr_ParseAddress_Internal_Static_MailAddress_String_0;

		// Token: 0x04001E21 RID: 7713
		private static readonly IntPtr NativeMethodInfoPtr_ParseAddress_Private_Static_MailAddress_String_Boolean_byref_Int32_0;

		// Token: 0x04001E22 RID: 7714
		private static readonly IntPtr NativeMethodInfoPtr_ReadCfwsAndThrowIfIncomplete_Private_Static_Int32_String_Int32_0;

		// Token: 0x04001E23 RID: 7715
		private static readonly IntPtr NativeMethodInfoPtr_ParseDomain_Private_Static_String_String_byref_Int32_0;

		// Token: 0x04001E24 RID: 7716
		private static readonly IntPtr NativeMethodInfoPtr_ParseLocalPart_Private_Static_String_String_byref_Int32_Boolean_Boolean_0;

		// Token: 0x04001E25 RID: 7717
		private static readonly IntPtr NativeMethodInfoPtr_ParseDisplayName_Private_Static_String_String_byref_Int32_Boolean_0;

		// Token: 0x04001E26 RID: 7718
		private static readonly IntPtr NativeMethodInfoPtr_NormalizeOrThrow_Internal_Static_String_String_0;
	}
}
