using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Net
{
	// Token: 0x02000175 RID: 373
	public class IPAddressParser : Object
	{
		// Token: 0x0600157E RID: 5502 RVA: 0x0006F67C File Offset: 0x0006D87C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 589123, RefRangeEnd = 589125, XrefRangeStart = 589110, XrefRangeEnd = 589123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPAddress Parse(ReadOnlySpan<char> ipSpan, bool tryParse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ipSpan));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tryParse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_Parse_Internal_Static_IPAddress_ReadOnlySpan_1_Char_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr3) : null;
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x0006F6F4 File Offset: 0x0006D8F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589127, RefRangeEnd = 589128, XrefRangeStart = 589125, XrefRangeEnd = 589127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string IPv4AddressToString(uint address)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref address;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_IPv4AddressToString_Internal_Static_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0006F744 File Offset: 0x0006D944
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589130, RefRangeEnd = 589131, XrefRangeStart = 589128, XrefRangeEnd = 589130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IPv4AddressToString(uint address, StringBuilder destination)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref address;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_IPv4AddressToString_Internal_Static_Void_UInt32_StringBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x0006F7A4 File Offset: 0x0006D9A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 589150, RefRangeEnd = 589152, XrefRangeStart = 589131, XrefRangeEnd = 589150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IPv4AddressToStringHelper(uint address, char* addressString)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref address;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(addressString);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_IPv4AddressToStringHelper_Private_Static_Int32_UInt32_ptr_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x0006F810 File Offset: 0x0006DA10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589152, XrefRangeEnd = 589154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string IPv6AddressToString(Il2CppStructArray<ushort> address, uint scopeId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scopeId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_IPv6AddressToString_Internal_Static_String_Il2CppStructArray_1_UInt16_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x0006F878 File Offset: 0x0006DA78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 589190, RefRangeEnd = 589192, XrefRangeStart = 589154, XrefRangeEnd = 589190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringBuilder IPv6AddressToStringHelper(Il2CppStructArray<ushort> address, uint scopeId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scopeId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_IPv6AddressToStringHelper_Internal_Static_StringBuilder_Il2CppStructArray_1_UInt16_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x0006F8EC File Offset: 0x0006DAEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589192, XrefRangeEnd = 589197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FormatIPv4AddressNumber(int number, char* addressString, ref int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref number;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(addressString);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_FormatIPv4AddressNumber_Private_Static_Void_Int32_ptr_Char_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x0006F960 File Offset: 0x0006DB60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589197, XrefRangeEnd = 589202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Ipv4StringToAddress(ReadOnlySpan<char> ipSpan, out long address)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ipSpan));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &address;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_Ipv4StringToAddress_Public_Static_Boolean_ReadOnlySpan_1_Char_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x0006F9D4 File Offset: 0x0006DBD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589202, XrefRangeEnd = 589213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Ipv6StringToAddress(ReadOnlySpan<char> ipSpan, ushort* numbers, int numbersLength, out uint scope)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ipSpan));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(numbers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numbersLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scope;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_Ipv6StringToAddress_Public_Static_Boolean_ReadOnlySpan_1_Char_ptr_UInt16_Int32_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x0006FA70 File Offset: 0x0006DC70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589213, XrefRangeEnd = 589225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendSections(Il2CppStructArray<ushort> address, int fromInclusive, int toExclusive, StringBuilder buffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toExclusive;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_AppendSections_Private_Static_Void_Il2CppStructArray_1_UInt16_Int32_Int32_StringBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x0006FAF8 File Offset: 0x0006DCF8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 589226, RefRangeEnd = 589232, XrefRangeStart = 589225, XrefRangeEnd = 589226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendHex(ushort value, StringBuilder buffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_AppendHex_Private_Static_Void_UInt16_StringBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x0006FB58 File Offset: 0x0006DD58
		[CallerCount(0)]
		public unsafe static uint ExtractIPv4Address(Il2CppStructArray<ushort> address)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_ExtractIPv4Address_Private_Static_UInt32_Il2CppStructArray_1_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x0006FBB0 File Offset: 0x0006DDB0
		[CallerCount(0)]
		public unsafe static ushort Reverse(ushort number)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref number;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddressParser.NativeMethodInfoPtr_Reverse_Private_Static_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x0006FC04 File Offset: 0x0006DE04
		// Note: this type is marked as 'beforefieldinit'.
		static IPAddressParser()
		{
			Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "IPAddressParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr);
			IPAddressParser.NativeMethodInfoPtr_Parse_Internal_Static_IPAddress_ReadOnlySpan_1_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666106);
			IPAddressParser.NativeMethodInfoPtr_IPv4AddressToString_Internal_Static_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666107);
			IPAddressParser.NativeMethodInfoPtr_IPv4AddressToString_Internal_Static_Void_UInt32_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666108);
			IPAddressParser.NativeMethodInfoPtr_IPv4AddressToStringHelper_Private_Static_Int32_UInt32_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666109);
			IPAddressParser.NativeMethodInfoPtr_IPv6AddressToString_Internal_Static_String_Il2CppStructArray_1_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666110);
			IPAddressParser.NativeMethodInfoPtr_IPv6AddressToStringHelper_Internal_Static_StringBuilder_Il2CppStructArray_1_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666111);
			IPAddressParser.NativeMethodInfoPtr_FormatIPv4AddressNumber_Private_Static_Void_Int32_ptr_Char_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666112);
			IPAddressParser.NativeMethodInfoPtr_Ipv4StringToAddress_Public_Static_Boolean_ReadOnlySpan_1_Char_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666113);
			IPAddressParser.NativeMethodInfoPtr_Ipv6StringToAddress_Public_Static_Boolean_ReadOnlySpan_1_Char_ptr_UInt16_Int32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666114);
			IPAddressParser.NativeMethodInfoPtr_AppendSections_Private_Static_Void_Il2CppStructArray_1_UInt16_Int32_Int32_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666115);
			IPAddressParser.NativeMethodInfoPtr_AppendHex_Private_Static_Void_UInt16_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666116);
			IPAddressParser.NativeMethodInfoPtr_ExtractIPv4Address_Private_Static_UInt32_Il2CppStructArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666117);
			IPAddressParser.NativeMethodInfoPtr_Reverse_Private_Static_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddressParser>.NativeClassPtr, 100666118);
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0000257C File Offset: 0x0000077C
		public IPAddressParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011AE RID: 4526
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Internal_Static_IPAddress_ReadOnlySpan_1_Char_Boolean_0;

		// Token: 0x040011AF RID: 4527
		private static readonly IntPtr NativeMethodInfoPtr_IPv4AddressToString_Internal_Static_String_UInt32_0;

		// Token: 0x040011B0 RID: 4528
		private static readonly IntPtr NativeMethodInfoPtr_IPv4AddressToString_Internal_Static_Void_UInt32_StringBuilder_0;

		// Token: 0x040011B1 RID: 4529
		private static readonly IntPtr NativeMethodInfoPtr_IPv4AddressToStringHelper_Private_Static_Int32_UInt32_ptr_Char_0;

		// Token: 0x040011B2 RID: 4530
		private static readonly IntPtr NativeMethodInfoPtr_IPv6AddressToString_Internal_Static_String_Il2CppStructArray_1_UInt16_UInt32_0;

		// Token: 0x040011B3 RID: 4531
		private static readonly IntPtr NativeMethodInfoPtr_IPv6AddressToStringHelper_Internal_Static_StringBuilder_Il2CppStructArray_1_UInt16_UInt32_0;

		// Token: 0x040011B4 RID: 4532
		private static readonly IntPtr NativeMethodInfoPtr_FormatIPv4AddressNumber_Private_Static_Void_Int32_ptr_Char_byref_Int32_0;

		// Token: 0x040011B5 RID: 4533
		private static readonly IntPtr NativeMethodInfoPtr_Ipv4StringToAddress_Public_Static_Boolean_ReadOnlySpan_1_Char_byref_Int64_0;

		// Token: 0x040011B6 RID: 4534
		private static readonly IntPtr NativeMethodInfoPtr_Ipv6StringToAddress_Public_Static_Boolean_ReadOnlySpan_1_Char_ptr_UInt16_Int32_byref_UInt32_0;

		// Token: 0x040011B7 RID: 4535
		private static readonly IntPtr NativeMethodInfoPtr_AppendSections_Private_Static_Void_Il2CppStructArray_1_UInt16_Int32_Int32_StringBuilder_0;

		// Token: 0x040011B8 RID: 4536
		private static readonly IntPtr NativeMethodInfoPtr_AppendHex_Private_Static_Void_UInt16_StringBuilder_0;

		// Token: 0x040011B9 RID: 4537
		private static readonly IntPtr NativeMethodInfoPtr_ExtractIPv4Address_Private_Static_UInt32_Il2CppStructArray_1_UInt16_0;

		// Token: 0x040011BA RID: 4538
		private static readonly IntPtr NativeMethodInfoPtr_Reverse_Private_Static_UInt16_UInt16_0;
	}
}
