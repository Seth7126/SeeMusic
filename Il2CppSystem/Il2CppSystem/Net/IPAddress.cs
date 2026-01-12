using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Sockets;

namespace Il2CppSystem.Net
{
	// Token: 0x02000173 RID: 371
	[Serializable]
	public class IPAddress : Object
	{
		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001545 RID: 5445 RVA: 0x0006E554 File Offset: 0x0006C754
		public unsafe bool IsIPv4
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 588952, RefRangeEnd = 588955, XrefRangeStart = 588952, XrefRangeEnd = 588952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_get_IsIPv4_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001546 RID: 5446 RVA: 0x0006E5A4 File Offset: 0x0006C7A4
		public unsafe bool IsIPv6
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 588955, RefRangeEnd = 588962, XrefRangeStart = 588955, XrefRangeEnd = 588955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_get_IsIPv6_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x0006E5F4 File Offset: 0x0006C7F4
		// (set) Token: 0x06001548 RID: 5448 RVA: 0x0006E644 File Offset: 0x0006C844
		public unsafe uint PrivateAddress
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_get_PrivateAddress_Private_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588962, XrefRangeEnd = 588963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_set_PrivateAddress_Private_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x0006E698 File Offset: 0x0006C898
		// (set) Token: 0x0600154A RID: 5450 RVA: 0x0006E6E8 File Offset: 0x0006C8E8
		public unsafe uint PrivateScopeId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_get_PrivateScopeId_Private_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_set_PrivateScopeId_Private_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0006E73C File Offset: 0x0006C93C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 588965, RefRangeEnd = 588967, XrefRangeStart = 588963, XrefRangeEnd = 588965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPAddress(long newAddress)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IPAddress>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newAddress;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x0006E79C File Offset: 0x0006C99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588967, XrefRangeEnd = 588970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPAddress(Il2CppStructArray<byte> address, long scopeid)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IPAddress>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scopeid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x0006E814 File Offset: 0x0006CA14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588977, RefRangeEnd = 588978, XrefRangeStart = 588970, XrefRangeEnd = 588977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPAddress(ReadOnlySpan<byte> address, long scopeid)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IPAddress>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(address));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scopeid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr__ctor_Public_Void_ReadOnlySpan_1_Byte_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x0006E890 File Offset: 0x0006CA90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588978, XrefRangeEnd = 588985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPAddress(ushort* numbers, int numbersLength, uint scopeid)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IPAddress>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(numbers);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numbersLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scopeid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr__ctor_Internal_Void_ptr_UInt16_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x0006E918 File Offset: 0x0006CB18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588985, XrefRangeEnd = 588988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPAddress(Il2CppStructArray<ushort> numbers, uint scopeid)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IPAddress>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(numbers);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scopeid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_UInt16_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x0006E990 File Offset: 0x0006CB90
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 588992, RefRangeEnd = 588996, XrefRangeStart = 588988, XrefRangeEnd = 588992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string ipString, out IPAddress address)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ipString);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_IPAddress_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			address = ((intPtr4 == 0) ? null : new IPAddress(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x0006EA18 File Offset: 0x0006CC18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 588999, RefRangeEnd = 589002, XrefRangeStart = 588996, XrefRangeEnd = 588999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPAddress Parse(string ipString)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ipString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_Parse_Public_Static_IPAddress_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr3) : null;
			}
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x0006EA78 File Offset: 0x0006CC78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589003, RefRangeEnd = 589004, XrefRangeStart = 589002, XrefRangeEnd = 589003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryWriteBytes(Span<byte> destination, out int bytesWritten)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bytesWritten;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_TryWriteBytes_Public_Boolean_Span_1_Byte_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x0006EAF4 File Offset: 0x0006CCF4
		[CallerCount(0)]
		public unsafe void WriteIPv6Bytes(Span<byte> destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_WriteIPv6Bytes_Private_Void_Span_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x0006EB50 File Offset: 0x0006CD50
		[CallerCount(0)]
		public unsafe void WriteIPv4Bytes(Span<byte> destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_WriteIPv4Bytes_Private_Void_Span_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x0006EBAC File Offset: 0x0006CDAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589004, XrefRangeEnd = 589010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetAddressBytes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_GetAddressBytes_Public_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x0006EC04 File Offset: 0x0006CE04
		public unsafe AddressFamily AddressFamily
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 589010, RefRangeEnd = 589018, XrefRangeStart = 589010, XrefRangeEnd = 589010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_get_AddressFamily_Public_get_AddressFamily_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001557 RID: 5463 RVA: 0x0006EC54 File Offset: 0x0006CE54
		public unsafe long ScopeId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_get_ScopeId_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x0006ECA4 File Offset: 0x0006CEA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589018, XrefRangeEnd = 589023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPAddress.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x0006ECFC File Offset: 0x0006CEFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589027, RefRangeEnd = 589028, XrefRangeStart = 589023, XrefRangeEnd = 589027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLoopback(IPAddress address)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(address);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_IsLoopback_Public_Static_Boolean_IPAddress_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x0006ED54 File Offset: 0x0006CF54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 589030, RefRangeEnd = 589031, XrefRangeStart = 589028, XrefRangeEnd = 589030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(Object comparandObj, bool compareScopeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparandObj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compareScopeId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_Equals_Internal_Boolean_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x0006EDD0 File Offset: 0x0006CFD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589031, XrefRangeEnd = 589033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object comparand)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparand);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPAddress.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x0006EE44 File Offset: 0x0006D044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589033, XrefRangeEnd = 589090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPAddress.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x0006EEA0 File Offset: 0x0006D0A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 589099, RefRangeEnd = 589103, XrefRangeStart = 589090, XrefRangeEnd = 589099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPAddress MapToIPv6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_MapToIPv6_Public_IPAddress_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr3) : null;
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x0006EEF8 File Offset: 0x0006D0F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 589103, XrefRangeEnd = 589110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ThrowAddressNullException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.NativeMethodInfoPtr_ThrowAddressNullException_Private_Static_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x0006EF40 File Offset: 0x0006D140
		// Note: this type is marked as 'beforefieldinit'.
		static IPAddress()
		{
			Il2CppClassPointerStore<IPAddress>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "IPAddress");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IPAddress>.NativeClassPtr);
			IPAddress.NativeFieldInfoPtr_Any = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "Any");
			IPAddress.NativeFieldInfoPtr_Loopback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "Loopback");
			IPAddress.NativeFieldInfoPtr_Broadcast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "Broadcast");
			IPAddress.NativeFieldInfoPtr_None = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "None");
			IPAddress.NativeFieldInfoPtr_LoopbackMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "LoopbackMask");
			IPAddress.NativeFieldInfoPtr_IPv6Any = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "IPv6Any");
			IPAddress.NativeFieldInfoPtr_IPv6Loopback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "IPv6Loopback");
			IPAddress.NativeFieldInfoPtr_IPv6None = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "IPv6None");
			IPAddress.NativeFieldInfoPtr__addressOrScopeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "_addressOrScopeId");
			IPAddress.NativeFieldInfoPtr__numbers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "_numbers");
			IPAddress.NativeFieldInfoPtr__toString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "_toString");
			IPAddress.NativeFieldInfoPtr__hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "_hashCode");
			IPAddress.NativeFieldInfoPtr_NumberOfLabels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "NumberOfLabels");
			IPAddress.NativeMethodInfoPtr_get_IsIPv4_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666078);
			IPAddress.NativeMethodInfoPtr_get_IsIPv6_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666079);
			IPAddress.NativeMethodInfoPtr_get_PrivateAddress_Private_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666080);
			IPAddress.NativeMethodInfoPtr_set_PrivateAddress_Private_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666081);
			IPAddress.NativeMethodInfoPtr_get_PrivateScopeId_Private_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666082);
			IPAddress.NativeMethodInfoPtr_set_PrivateScopeId_Private_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666083);
			IPAddress.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666084);
			IPAddress.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666085);
			IPAddress.NativeMethodInfoPtr__ctor_Public_Void_ReadOnlySpan_1_Byte_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666086);
			IPAddress.NativeMethodInfoPtr__ctor_Internal_Void_ptr_UInt16_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666087);
			IPAddress.NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_UInt16_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666088);
			IPAddress.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666089);
			IPAddress.NativeMethodInfoPtr_Parse_Public_Static_IPAddress_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666090);
			IPAddress.NativeMethodInfoPtr_TryWriteBytes_Public_Boolean_Span_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666091);
			IPAddress.NativeMethodInfoPtr_WriteIPv6Bytes_Private_Void_Span_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666092);
			IPAddress.NativeMethodInfoPtr_WriteIPv4Bytes_Private_Void_Span_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666093);
			IPAddress.NativeMethodInfoPtr_GetAddressBytes_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666094);
			IPAddress.NativeMethodInfoPtr_get_AddressFamily_Public_get_AddressFamily_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666095);
			IPAddress.NativeMethodInfoPtr_get_ScopeId_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666096);
			IPAddress.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666097);
			IPAddress.NativeMethodInfoPtr_IsLoopback_Public_Static_Boolean_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666098);
			IPAddress.NativeMethodInfoPtr_Equals_Internal_Boolean_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666099);
			IPAddress.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666100);
			IPAddress.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666101);
			IPAddress.NativeMethodInfoPtr_MapToIPv6_Public_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666102);
			IPAddress.NativeMethodInfoPtr_ThrowAddressNullException_Private_Static_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, 100666103);
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x0000257C File Offset: 0x0000077C
		public IPAddress(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x0006F27C File Offset: 0x0006D47C
		// (set) Token: 0x06001562 RID: 5474 RVA: 0x0006F2A7 File Offset: 0x0006D4A7
		public unsafe static IPAddress Any
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IPAddress.NativeFieldInfoPtr_Any, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IPAddress.NativeFieldInfoPtr_Any, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001563 RID: 5475 RVA: 0x0006F2BC File Offset: 0x0006D4BC
		// (set) Token: 0x06001564 RID: 5476 RVA: 0x0006F2E7 File Offset: 0x0006D4E7
		public unsafe static IPAddress Loopback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IPAddress.NativeFieldInfoPtr_Loopback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IPAddress.NativeFieldInfoPtr_Loopback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001565 RID: 5477 RVA: 0x0006F2FC File Offset: 0x0006D4FC
		// (set) Token: 0x06001566 RID: 5478 RVA: 0x0006F327 File Offset: 0x0006D527
		public unsafe static IPAddress Broadcast
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IPAddress.NativeFieldInfoPtr_Broadcast, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IPAddress.NativeFieldInfoPtr_Broadcast, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001567 RID: 5479 RVA: 0x0006F33C File Offset: 0x0006D53C
		// (set) Token: 0x06001568 RID: 5480 RVA: 0x0006F367 File Offset: 0x0006D567
		public unsafe static IPAddress None
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IPAddress.NativeFieldInfoPtr_None, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IPAddress.NativeFieldInfoPtr_None, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001569 RID: 5481 RVA: 0x0006F37C File Offset: 0x0006D57C
		// (set) Token: 0x0600156A RID: 5482 RVA: 0x0006F39A File Offset: 0x0006D59A
		public unsafe static long LoopbackMask
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(IPAddress.NativeFieldInfoPtr_LoopbackMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IPAddress.NativeFieldInfoPtr_LoopbackMask, (void*)(&value));
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x0600156B RID: 5483 RVA: 0x0006F3AC File Offset: 0x0006D5AC
		// (set) Token: 0x0600156C RID: 5484 RVA: 0x0006F3D7 File Offset: 0x0006D5D7
		public unsafe static IPAddress IPv6Any
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IPAddress.NativeFieldInfoPtr_IPv6Any, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IPAddress.NativeFieldInfoPtr_IPv6Any, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x0600156D RID: 5485 RVA: 0x0006F3EC File Offset: 0x0006D5EC
		// (set) Token: 0x0600156E RID: 5486 RVA: 0x0006F417 File Offset: 0x0006D617
		public unsafe static IPAddress IPv6Loopback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IPAddress.NativeFieldInfoPtr_IPv6Loopback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IPAddress.NativeFieldInfoPtr_IPv6Loopback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x0600156F RID: 5487 RVA: 0x0006F42C File Offset: 0x0006D62C
		// (set) Token: 0x06001570 RID: 5488 RVA: 0x0006F457 File Offset: 0x0006D657
		public unsafe static IPAddress IPv6None
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IPAddress.NativeFieldInfoPtr_IPv6None, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IPAddress.NativeFieldInfoPtr_IPv6None, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001571 RID: 5489 RVA: 0x0006F46C File Offset: 0x0006D66C
		// (set) Token: 0x06001572 RID: 5490 RVA: 0x0006F494 File Offset: 0x0006D694
		public unsafe uint _addressOrScopeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPAddress.NativeFieldInfoPtr__addressOrScopeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPAddress.NativeFieldInfoPtr__addressOrScopeId)) = value;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x0006F4B8 File Offset: 0x0006D6B8
		// (set) Token: 0x06001574 RID: 5492 RVA: 0x0006F4EC File Offset: 0x0006D6EC
		public unsafe Il2CppStructArray<ushort> _numbers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPAddress.NativeFieldInfoPtr__numbers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ushort>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPAddress.NativeFieldInfoPtr__numbers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001575 RID: 5493 RVA: 0x0006F514 File Offset: 0x0006D714
		// (set) Token: 0x06001576 RID: 5494 RVA: 0x0006F53D File Offset: 0x0006D73D
		public unsafe string _toString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPAddress.NativeFieldInfoPtr__toString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPAddress.NativeFieldInfoPtr__toString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001577 RID: 5495 RVA: 0x0006F564 File Offset: 0x0006D764
		// (set) Token: 0x06001578 RID: 5496 RVA: 0x0006F58C File Offset: 0x0006D78C
		public unsafe int _hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPAddress.NativeFieldInfoPtr__hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPAddress.NativeFieldInfoPtr__hashCode)) = value;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x0006F5B0 File Offset: 0x0006D7B0
		// (set) Token: 0x0600157A RID: 5498 RVA: 0x0006F5CE File Offset: 0x0006D7CE
		public unsafe static int NumberOfLabels
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(IPAddress.NativeFieldInfoPtr_NumberOfLabels, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IPAddress.NativeFieldInfoPtr_NumberOfLabels, (void*)(&value));
			}
		}

		// Token: 0x04001186 RID: 4486
		private static readonly IntPtr NativeFieldInfoPtr_Any;

		// Token: 0x04001187 RID: 4487
		private static readonly IntPtr NativeFieldInfoPtr_Loopback;

		// Token: 0x04001188 RID: 4488
		private static readonly IntPtr NativeFieldInfoPtr_Broadcast;

		// Token: 0x04001189 RID: 4489
		private static readonly IntPtr NativeFieldInfoPtr_None;

		// Token: 0x0400118A RID: 4490
		private static readonly IntPtr NativeFieldInfoPtr_LoopbackMask;

		// Token: 0x0400118B RID: 4491
		private static readonly IntPtr NativeFieldInfoPtr_IPv6Any;

		// Token: 0x0400118C RID: 4492
		private static readonly IntPtr NativeFieldInfoPtr_IPv6Loopback;

		// Token: 0x0400118D RID: 4493
		private static readonly IntPtr NativeFieldInfoPtr_IPv6None;

		// Token: 0x0400118E RID: 4494
		private static readonly IntPtr NativeFieldInfoPtr__addressOrScopeId;

		// Token: 0x0400118F RID: 4495
		private static readonly IntPtr NativeFieldInfoPtr__numbers;

		// Token: 0x04001190 RID: 4496
		private static readonly IntPtr NativeFieldInfoPtr__toString;

		// Token: 0x04001191 RID: 4497
		private static readonly IntPtr NativeFieldInfoPtr__hashCode;

		// Token: 0x04001192 RID: 4498
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfLabels;

		// Token: 0x04001193 RID: 4499
		private static readonly IntPtr NativeMethodInfoPtr_get_IsIPv4_Private_get_Boolean_0;

		// Token: 0x04001194 RID: 4500
		private static readonly IntPtr NativeMethodInfoPtr_get_IsIPv6_Private_get_Boolean_0;

		// Token: 0x04001195 RID: 4501
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivateAddress_Private_get_UInt32_0;

		// Token: 0x04001196 RID: 4502
		private static readonly IntPtr NativeMethodInfoPtr_set_PrivateAddress_Private_set_Void_UInt32_0;

		// Token: 0x04001197 RID: 4503
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivateScopeId_Private_get_UInt32_0;

		// Token: 0x04001198 RID: 4504
		private static readonly IntPtr NativeMethodInfoPtr_set_PrivateScopeId_Private_set_Void_UInt32_0;

		// Token: 0x04001199 RID: 4505
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x0400119A RID: 4506
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int64_0;

		// Token: 0x0400119B RID: 4507
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ReadOnlySpan_1_Byte_Int64_0;

		// Token: 0x0400119C RID: 4508
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ptr_UInt16_Int32_UInt32_0;

		// Token: 0x0400119D RID: 4509
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_UInt16_UInt32_0;

		// Token: 0x0400119E RID: 4510
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_IPAddress_0;

		// Token: 0x0400119F RID: 4511
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_IPAddress_String_0;

		// Token: 0x040011A0 RID: 4512
		private static readonly IntPtr NativeMethodInfoPtr_TryWriteBytes_Public_Boolean_Span_1_Byte_byref_Int32_0;

		// Token: 0x040011A1 RID: 4513
		private static readonly IntPtr NativeMethodInfoPtr_WriteIPv6Bytes_Private_Void_Span_1_Byte_0;

		// Token: 0x040011A2 RID: 4514
		private static readonly IntPtr NativeMethodInfoPtr_WriteIPv4Bytes_Private_Void_Span_1_Byte_0;

		// Token: 0x040011A3 RID: 4515
		private static readonly IntPtr NativeMethodInfoPtr_GetAddressBytes_Public_Il2CppStructArray_1_Byte_0;

		// Token: 0x040011A4 RID: 4516
		private static readonly IntPtr NativeMethodInfoPtr_get_AddressFamily_Public_get_AddressFamily_0;

		// Token: 0x040011A5 RID: 4517
		private static readonly IntPtr NativeMethodInfoPtr_get_ScopeId_Public_get_Int64_0;

		// Token: 0x040011A6 RID: 4518
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040011A7 RID: 4519
		private static readonly IntPtr NativeMethodInfoPtr_IsLoopback_Public_Static_Boolean_IPAddress_0;

		// Token: 0x040011A8 RID: 4520
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Internal_Boolean_Object_Boolean_0;

		// Token: 0x040011A9 RID: 4521
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040011AA RID: 4522
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040011AB RID: 4523
		private static readonly IntPtr NativeMethodInfoPtr_MapToIPv6_Public_IPAddress_0;

		// Token: 0x040011AC RID: 4524
		private static readonly IntPtr NativeMethodInfoPtr_ThrowAddressNullException_Private_Static_Il2CppStructArray_1_Byte_0;

		// Token: 0x02000174 RID: 372
		public sealed class ReadOnlyIPAddress : IPAddress
		{
			// Token: 0x0600157B RID: 5499 RVA: 0x0006F5E0 File Offset: 0x0006D7E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588948, XrefRangeEnd = 588952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ReadOnlyIPAddress(long newAddress)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IPAddress.ReadOnlyIPAddress>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref newAddress;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPAddress.ReadOnlyIPAddress.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600157C RID: 5500 RVA: 0x0006F63D File Offset: 0x0006D83D
			// Note: this type is marked as 'beforefieldinit'.
			static ReadOnlyIPAddress()
			{
				Il2CppClassPointerStore<IPAddress.ReadOnlyIPAddress>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IPAddress>.NativeClassPtr, "ReadOnlyIPAddress");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IPAddress.ReadOnlyIPAddress>.NativeClassPtr);
				IPAddress.ReadOnlyIPAddress.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPAddress.ReadOnlyIPAddress>.NativeClassPtr, 100666105);
			}

			// Token: 0x0600157D RID: 5501 RVA: 0x0006F671 File Offset: 0x0006D871
			public ReadOnlyIPAddress(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040011AD RID: 4525
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;
		}
	}
}
