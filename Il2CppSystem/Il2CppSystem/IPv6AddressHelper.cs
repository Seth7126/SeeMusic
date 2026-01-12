using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000B1 RID: 177
	public static class IPv6AddressHelper : Object
	{
		// Token: 0x06000717 RID: 1815 RVA: 0x00025840 File Offset: 0x00023A40
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 567172, RefRangeEnd = 567175, XrefRangeStart = 567166, XrefRangeEnd = 567172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ValueTuple<int, int> FindCompressionRange(ReadOnlySpan<ushort> numbers)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(numbers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPv6AddressHelper.NativeMethodInfoPtr_FindCompressionRange_Internal_Static_ValueTuple_2_Int32_Int32_ReadOnlySpan_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<int, int>(intPtr);
			}
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00025894 File Offset: 0x00023A94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567175, RefRangeEnd = 567176, XrefRangeStart = 567175, XrefRangeEnd = 567175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldHaveIpv4Embedded(ReadOnlySpan<ushort> numbers)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(numbers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPv6AddressHelper.NativeMethodInfoPtr_ShouldHaveIpv4Embedded_Internal_Static_Boolean_ReadOnlySpan_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x000258EC File Offset: 0x00023AEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567193, RefRangeEnd = 567194, XrefRangeStart = 567176, XrefRangeEnd = 567193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidStrict(char* name, int start, ref int end)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPv6AddressHelper.NativeMethodInfoPtr_IsValidStrict_Internal_Static_Boolean_ptr_Char_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0002596C File Offset: 0x00023B6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 567201, RefRangeEnd = 567203, XrefRangeStart = 567194, XrefRangeEnd = 567201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Parse(ReadOnlySpan<char> address, ushort* numbers, int start, ref string scopeId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(numbers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(scopeId);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IPv6AddressHelper.NativeMethodInfoPtr_Parse_Internal_Static_Void_ReadOnlySpan_1_Char_ptr_UInt16_Int32_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			scopeId = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00025A14 File Offset: 0x00023C14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567203, XrefRangeEnd = 567266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ParseCanonicalName(string str, int start, ref bool isLoopback, ref string scopeId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isLoopback;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(scopeId);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IPv6AddressHelper.NativeMethodInfoPtr_ParseCanonicalName_Internal_Static_String_String_Int32_byref_Boolean_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			scopeId = IL2CPP.Il2CppStringToManaged(intPtr);
			return IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00025AC0 File Offset: 0x00023CC0
		[CallerCount(0)]
		public unsafe static bool IsLoopback(ReadOnlySpan<ushort> numbers)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(numbers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPv6AddressHelper.NativeMethodInfoPtr_IsLoopback_Private_Static_Boolean_ReadOnlySpan_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00025B18 File Offset: 0x00023D18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567278, RefRangeEnd = 567279, XrefRangeStart = 567266, XrefRangeEnd = 567278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InternalIsValid(char* name, int start, ref int end, bool validateStrictAddress)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref validateStrictAddress;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPv6AddressHelper.NativeMethodInfoPtr_InternalIsValid_Private_Static_Boolean_ptr_Char_Int32_byref_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00025BAC File Offset: 0x00023DAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567280, RefRangeEnd = 567281, XrefRangeStart = 567279, XrefRangeEnd = 567280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValid(char* name, int start, ref int end)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPv6AddressHelper.NativeMethodInfoPtr_IsValid_Internal_Static_Boolean_ptr_Char_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00025C2C File Offset: 0x00023E2C
		// Note: this type is marked as 'beforefieldinit'.
		static IPv6AddressHelper()
		{
			Il2CppClassPointerStore<IPv6AddressHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "IPv6AddressHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IPv6AddressHelper>.NativeClassPtr);
			IPv6AddressHelper.NativeMethodInfoPtr_FindCompressionRange_Internal_Static_ValueTuple_2_Int32_Int32_ReadOnlySpan_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPv6AddressHelper>.NativeClassPtr, 100664162);
			IPv6AddressHelper.NativeMethodInfoPtr_ShouldHaveIpv4Embedded_Internal_Static_Boolean_ReadOnlySpan_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPv6AddressHelper>.NativeClassPtr, 100664163);
			IPv6AddressHelper.NativeMethodInfoPtr_IsValidStrict_Internal_Static_Boolean_ptr_Char_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPv6AddressHelper>.NativeClassPtr, 100664164);
			IPv6AddressHelper.NativeMethodInfoPtr_Parse_Internal_Static_Void_ReadOnlySpan_1_Char_ptr_UInt16_Int32_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPv6AddressHelper>.NativeClassPtr, 100664165);
			IPv6AddressHelper.NativeMethodInfoPtr_ParseCanonicalName_Internal_Static_String_String_Int32_byref_Boolean_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPv6AddressHelper>.NativeClassPtr, 100664166);
			IPv6AddressHelper.NativeMethodInfoPtr_IsLoopback_Private_Static_Boolean_ReadOnlySpan_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPv6AddressHelper>.NativeClassPtr, 100664167);
			IPv6AddressHelper.NativeMethodInfoPtr_InternalIsValid_Private_Static_Boolean_ptr_Char_Int32_byref_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPv6AddressHelper>.NativeClassPtr, 100664168);
			IPv6AddressHelper.NativeMethodInfoPtr_IsValid_Internal_Static_Boolean_ptr_Char_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPv6AddressHelper>.NativeClassPtr, 100664169);
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0000257C File Offset: 0x0000077C
		public IPv6AddressHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400055A RID: 1370
		private static readonly IntPtr NativeMethodInfoPtr_FindCompressionRange_Internal_Static_ValueTuple_2_Int32_Int32_ReadOnlySpan_1_UInt16_0;

		// Token: 0x0400055B RID: 1371
		private static readonly IntPtr NativeMethodInfoPtr_ShouldHaveIpv4Embedded_Internal_Static_Boolean_ReadOnlySpan_1_UInt16_0;

		// Token: 0x0400055C RID: 1372
		private static readonly IntPtr NativeMethodInfoPtr_IsValidStrict_Internal_Static_Boolean_ptr_Char_Int32_byref_Int32_0;

		// Token: 0x0400055D RID: 1373
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Internal_Static_Void_ReadOnlySpan_1_Char_ptr_UInt16_Int32_byref_String_0;

		// Token: 0x0400055E RID: 1374
		private static readonly IntPtr NativeMethodInfoPtr_ParseCanonicalName_Internal_Static_String_String_Int32_byref_Boolean_byref_String_0;

		// Token: 0x0400055F RID: 1375
		private static readonly IntPtr NativeMethodInfoPtr_IsLoopback_Private_Static_Boolean_ReadOnlySpan_1_UInt16_0;

		// Token: 0x04000560 RID: 1376
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsValid_Private_Static_Boolean_ptr_Char_Int32_byref_Int32_Boolean_0;

		// Token: 0x04000561 RID: 1377
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Internal_Static_Boolean_ptr_Char_Int32_byref_Int32_0;
	}
}
