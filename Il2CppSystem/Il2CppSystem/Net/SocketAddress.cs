using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Sockets;

namespace Il2CppSystem.Net
{
	// Token: 0x020001A4 RID: 420
	public class SocketAddress : Object
	{
		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x0007C5F0 File Offset: 0x0007A7F0
		public unsafe AddressFamily Family
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 592087, RefRangeEnd = 592089, XrefRangeStart = 592087, XrefRangeEnd = 592087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAddress.NativeMethodInfoPtr_get_Family_Public_get_AddressFamily_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x0007C640 File Offset: 0x0007A840
		public unsafe int Size
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAddress.NativeMethodInfoPtr_get_Size_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700073E RID: 1854
		public unsafe byte this[int offset]
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 592089, RefRangeEnd = 592091, XrefRangeStart = 592089, XrefRangeEnd = 592089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref offset;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAddress.NativeMethodInfoPtr_get_Item_Public_get_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x0007C6F4 File Offset: 0x0007A8F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592091, XrefRangeEnd = 592098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SocketAddress(AddressFamily family, int size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref family;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAddress.NativeMethodInfoPtr__ctor_Public_Void_AddressFamily_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x0007C764 File Offset: 0x0007A964
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 592114, RefRangeEnd = 592115, XrefRangeStart = 592098, XrefRangeEnd = 592114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SocketAddress(IPAddress ipAddress)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ipAddress);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAddress.NativeMethodInfoPtr__ctor_Internal_Void_IPAddress_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x0007C7C8 File Offset: 0x0007A9C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 592116, RefRangeEnd = 592117, XrefRangeStart = 592115, XrefRangeEnd = 592116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SocketAddress(IPAddress ipaddress, int port)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ipaddress);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAddress.NativeMethodInfoPtr__ctor_Internal_Void_IPAddress_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x0007C840 File Offset: 0x0007AA40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 592122, RefRangeEnd = 592123, XrefRangeStart = 592117, XrefRangeEnd = 592122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPAddress GetIPAddress()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAddress.NativeMethodInfoPtr_GetIPAddress_Internal_IPAddress_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPAddress>(intPtr3) : null;
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x0007C898 File Offset: 0x0007AA98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 592128, RefRangeEnd = 592129, XrefRangeStart = 592123, XrefRangeEnd = 592128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPEndPoint GetIPEndPoint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketAddress.NativeMethodInfoPtr_GetIPEndPoint_Internal_IPEndPoint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPEndPoint>(intPtr3) : null;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x0007C8F0 File Offset: 0x0007AAF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592129, XrefRangeEnd = 592133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object comparand)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(comparand);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SocketAddress.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x0007C964 File Offset: 0x0007AB64
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SocketAddress.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x0007C9C0 File Offset: 0x0007ABC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592133, XrefRangeEnd = 592174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SocketAddress.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x0007CA18 File Offset: 0x0007AC18
		// Note: this type is marked as 'beforefieldinit'.
		static SocketAddress()
		{
			Il2CppClassPointerStore<SocketAddress>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "SocketAddress");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr);
			SocketAddress.NativeFieldInfoPtr_m_Size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, "m_Size");
			SocketAddress.NativeFieldInfoPtr_m_Buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, "m_Buffer");
			SocketAddress.NativeFieldInfoPtr_m_changed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, "m_changed");
			SocketAddress.NativeFieldInfoPtr_m_hash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, "m_hash");
			SocketAddress.NativeMethodInfoPtr_get_Family_Public_get_AddressFamily_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666407);
			SocketAddress.NativeMethodInfoPtr_get_Size_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666408);
			SocketAddress.NativeMethodInfoPtr_get_Item_Public_get_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666409);
			SocketAddress.NativeMethodInfoPtr__ctor_Public_Void_AddressFamily_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666410);
			SocketAddress.NativeMethodInfoPtr__ctor_Internal_Void_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666411);
			SocketAddress.NativeMethodInfoPtr__ctor_Internal_Void_IPAddress_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666412);
			SocketAddress.NativeMethodInfoPtr_GetIPAddress_Internal_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666413);
			SocketAddress.NativeMethodInfoPtr_GetIPEndPoint_Internal_IPEndPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666414);
			SocketAddress.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666415);
			SocketAddress.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666416);
			SocketAddress.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketAddress>.NativeClassPtr, 100666417);
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x0000257C File Offset: 0x0000077C
		public SocketAddress(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x0007CB74 File Offset: 0x0007AD74
		// (set) Token: 0x0600183B RID: 6203 RVA: 0x0007CB9C File Offset: 0x0007AD9C
		public unsafe int m_Size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAddress.NativeFieldInfoPtr_m_Size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAddress.NativeFieldInfoPtr_m_Size)) = value;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x0600183C RID: 6204 RVA: 0x0007CBC0 File Offset: 0x0007ADC0
		// (set) Token: 0x0600183D RID: 6205 RVA: 0x0007CBF4 File Offset: 0x0007ADF4
		public unsafe Il2CppStructArray<byte> m_Buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAddress.NativeFieldInfoPtr_m_Buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAddress.NativeFieldInfoPtr_m_Buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x0007CC1C File Offset: 0x0007AE1C
		// (set) Token: 0x0600183F RID: 6207 RVA: 0x0007CC44 File Offset: 0x0007AE44
		public unsafe bool m_changed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAddress.NativeFieldInfoPtr_m_changed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAddress.NativeFieldInfoPtr_m_changed)) = value;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x0007CC68 File Offset: 0x0007AE68
		// (set) Token: 0x06001841 RID: 6209 RVA: 0x0007CC90 File Offset: 0x0007AE90
		public unsafe int m_hash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAddress.NativeFieldInfoPtr_m_hash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SocketAddress.NativeFieldInfoPtr_m_hash)) = value;
			}
		}

		// Token: 0x04001400 RID: 5120
		private static readonly IntPtr NativeFieldInfoPtr_m_Size;

		// Token: 0x04001401 RID: 5121
		private static readonly IntPtr NativeFieldInfoPtr_m_Buffer;

		// Token: 0x04001402 RID: 5122
		private static readonly IntPtr NativeFieldInfoPtr_m_changed;

		// Token: 0x04001403 RID: 5123
		private static readonly IntPtr NativeFieldInfoPtr_m_hash;

		// Token: 0x04001404 RID: 5124
		private static readonly IntPtr NativeMethodInfoPtr_get_Family_Public_get_AddressFamily_0;

		// Token: 0x04001405 RID: 5125
		private static readonly IntPtr NativeMethodInfoPtr_get_Size_Public_get_Int32_0;

		// Token: 0x04001406 RID: 5126
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Byte_Int32_0;

		// Token: 0x04001407 RID: 5127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AddressFamily_Int32_0;

		// Token: 0x04001408 RID: 5128
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IPAddress_0;

		// Token: 0x04001409 RID: 5129
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IPAddress_Int32_0;

		// Token: 0x0400140A RID: 5130
		private static readonly IntPtr NativeMethodInfoPtr_GetIPAddress_Internal_IPAddress_0;

		// Token: 0x0400140B RID: 5131
		private static readonly IntPtr NativeMethodInfoPtr_GetIPEndPoint_Internal_IPEndPoint_0;

		// Token: 0x0400140C RID: 5132
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400140D RID: 5133
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400140E RID: 5134
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
