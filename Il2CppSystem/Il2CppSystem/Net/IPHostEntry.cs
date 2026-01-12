using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x02000198 RID: 408
	public class IPHostEntry : Object
	{
		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x0007A59C File Offset: 0x0007879C
		// (set) Token: 0x060017B0 RID: 6064 RVA: 0x0007A5E8 File Offset: 0x000787E8
		public unsafe string HostName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPHostEntry.NativeMethodInfoPtr_get_HostName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPHostEntry.NativeMethodInfoPtr_set_HostName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000713 RID: 1811
		// (set) Token: 0x060017B1 RID: 6065 RVA: 0x0007A644 File Offset: 0x00078844
		public unsafe Il2CppStringArray Aliases
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPHostEntry.NativeMethodInfoPtr_set_Aliases_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060017B2 RID: 6066 RVA: 0x0007A6A0 File Offset: 0x000788A0
		// (set) Token: 0x060017B3 RID: 6067 RVA: 0x0007A6F8 File Offset: 0x000788F8
		public unsafe Il2CppReferenceArray<IPAddress> AddressList
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPHostEntry.NativeMethodInfoPtr_get_AddressList_Public_get_Il2CppReferenceArray_1_IPAddress_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPAddress>>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPHostEntry.NativeMethodInfoPtr_set_AddressList_Public_set_Void_Il2CppReferenceArray_1_IPAddress_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x0007A754 File Offset: 0x00078954
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 591794, RefRangeEnd = 591796, XrefRangeStart = 591793, XrefRangeEnd = 591794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IPHostEntry()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IPHostEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x0007A7A0 File Offset: 0x000789A0
		// Note: this type is marked as 'beforefieldinit'.
		static IPHostEntry()
		{
			Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "IPHostEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr);
			IPHostEntry.NativeFieldInfoPtr_hostName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr, "hostName");
			IPHostEntry.NativeFieldInfoPtr_aliases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr, "aliases");
			IPHostEntry.NativeFieldInfoPtr_addressList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr, "addressList");
			IPHostEntry.NativeFieldInfoPtr_isTrustedHost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr, "isTrustedHost");
			IPHostEntry.NativeMethodInfoPtr_get_HostName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr, 100666360);
			IPHostEntry.NativeMethodInfoPtr_set_HostName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr, 100666361);
			IPHostEntry.NativeMethodInfoPtr_set_Aliases_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr, 100666362);
			IPHostEntry.NativeMethodInfoPtr_get_AddressList_Public_get_Il2CppReferenceArray_1_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr, 100666363);
			IPHostEntry.NativeMethodInfoPtr_set_AddressList_Public_set_Void_Il2CppReferenceArray_1_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr, 100666364);
			IPHostEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPHostEntry>.NativeClassPtr, 100666365);
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x0000257C File Offset: 0x0000077C
		public IPHostEntry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x0007A898 File Offset: 0x00078A98
		// (set) Token: 0x060017B8 RID: 6072 RVA: 0x0007A8C1 File Offset: 0x00078AC1
		public unsafe string hostName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPHostEntry.NativeFieldInfoPtr_hostName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPHostEntry.NativeFieldInfoPtr_hostName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060017B9 RID: 6073 RVA: 0x0007A8E8 File Offset: 0x00078AE8
		// (set) Token: 0x060017BA RID: 6074 RVA: 0x0007A91C File Offset: 0x00078B1C
		public unsafe Il2CppStringArray aliases
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPHostEntry.NativeFieldInfoPtr_aliases);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPHostEntry.NativeFieldInfoPtr_aliases), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x0007A944 File Offset: 0x00078B44
		// (set) Token: 0x060017BC RID: 6076 RVA: 0x0007A978 File Offset: 0x00078B78
		public unsafe Il2CppReferenceArray<IPAddress> addressList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPHostEntry.NativeFieldInfoPtr_addressList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPAddress>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPHostEntry.NativeFieldInfoPtr_addressList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060017BD RID: 6077 RVA: 0x0007A9A0 File Offset: 0x00078BA0
		// (set) Token: 0x060017BE RID: 6078 RVA: 0x0007A9C8 File Offset: 0x00078BC8
		public unsafe bool isTrustedHost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPHostEntry.NativeFieldInfoPtr_isTrustedHost);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IPHostEntry.NativeFieldInfoPtr_isTrustedHost)) = value;
			}
		}

		// Token: 0x040013B3 RID: 5043
		private static readonly IntPtr NativeFieldInfoPtr_hostName;

		// Token: 0x040013B4 RID: 5044
		private static readonly IntPtr NativeFieldInfoPtr_aliases;

		// Token: 0x040013B5 RID: 5045
		private static readonly IntPtr NativeFieldInfoPtr_addressList;

		// Token: 0x040013B6 RID: 5046
		private static readonly IntPtr NativeFieldInfoPtr_isTrustedHost;

		// Token: 0x040013B7 RID: 5047
		private static readonly IntPtr NativeMethodInfoPtr_get_HostName_Public_get_String_0;

		// Token: 0x040013B8 RID: 5048
		private static readonly IntPtr NativeMethodInfoPtr_set_HostName_Public_set_Void_String_0;

		// Token: 0x040013B9 RID: 5049
		private static readonly IntPtr NativeMethodInfoPtr_set_Aliases_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x040013BA RID: 5050
		private static readonly IntPtr NativeMethodInfoPtr_get_AddressList_Public_get_Il2CppReferenceArray_1_IPAddress_0;

		// Token: 0x040013BB RID: 5051
		private static readonly IntPtr NativeMethodInfoPtr_set_AddressList_Public_set_Void_Il2CppReferenceArray_1_IPAddress_0;

		// Token: 0x040013BC RID: 5052
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
