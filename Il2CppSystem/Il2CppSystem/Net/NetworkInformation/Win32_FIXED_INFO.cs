using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.NetworkInformation
{
	// Token: 0x0200023C RID: 572
	public sealed class Win32_FIXED_INFO : ValueType
	{
		// Token: 0x060022A0 RID: 8864 RVA: 0x000AC834 File Offset: 0x000AAA34
		// Note: this type is marked as 'beforefieldinit'.
		static Win32_FIXED_INFO()
		{
			Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.NetworkInformation", "Win32_FIXED_INFO");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr);
			Win32_FIXED_INFO.NativeFieldInfoPtr_HostName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, "HostName");
			Win32_FIXED_INFO.NativeFieldInfoPtr_DomainName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, "DomainName");
			Win32_FIXED_INFO.NativeFieldInfoPtr_CurrentDnsServer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, "CurrentDnsServer");
			Win32_FIXED_INFO.NativeFieldInfoPtr_DnsServerList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, "DnsServerList");
			Win32_FIXED_INFO.NativeFieldInfoPtr_NodeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, "NodeType");
			Win32_FIXED_INFO.NativeFieldInfoPtr_ScopeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, "ScopeId");
			Win32_FIXED_INFO.NativeFieldInfoPtr_EnableRouting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, "EnableRouting");
			Win32_FIXED_INFO.NativeFieldInfoPtr_EnableProxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, "EnableProxy");
			Win32_FIXED_INFO.NativeFieldInfoPtr_EnableDns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, "EnableDns");
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x000042F3 File Offset: 0x000024F3
		public Win32_FIXED_INFO(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x000AC918 File Offset: 0x000AAB18
		public Win32_FIXED_INFO()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr))
		{
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060022A3 RID: 8867 RVA: 0x000AC92C File Offset: 0x000AAB2C
		// (set) Token: 0x060022A4 RID: 8868 RVA: 0x000AC955 File Offset: 0x000AAB55
		public unsafe string HostName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_HostName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_HostName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x060022A5 RID: 8869 RVA: 0x000AC97C File Offset: 0x000AAB7C
		// (set) Token: 0x060022A6 RID: 8870 RVA: 0x000AC9A5 File Offset: 0x000AABA5
		public unsafe string DomainName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_DomainName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_DomainName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x060022A7 RID: 8871 RVA: 0x000AC9CC File Offset: 0x000AABCC
		// (set) Token: 0x060022A8 RID: 8872 RVA: 0x000AC9F4 File Offset: 0x000AABF4
		public unsafe IntPtr CurrentDnsServer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_CurrentDnsServer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_CurrentDnsServer)) = value;
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x060022A9 RID: 8873 RVA: 0x000ACA18 File Offset: 0x000AAC18
		// (set) Token: 0x060022AA RID: 8874 RVA: 0x000ACA4A File Offset: 0x000AAC4A
		public Win32_IP_ADDR_STRING DnsServerList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_DnsServerList);
				return new Win32_IP_ADDR_STRING(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Win32_IP_ADDR_STRING>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_DnsServerList), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Win32_IP_ADDR_STRING>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x060022AB RID: 8875 RVA: 0x000ACA80 File Offset: 0x000AAC80
		// (set) Token: 0x060022AC RID: 8876 RVA: 0x000ACAA8 File Offset: 0x000AACA8
		public unsafe NetBiosNodeType NodeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_NodeType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_NodeType)) = value;
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x060022AD RID: 8877 RVA: 0x000ACACC File Offset: 0x000AACCC
		// (set) Token: 0x060022AE RID: 8878 RVA: 0x000ACAF5 File Offset: 0x000AACF5
		public unsafe string ScopeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_ScopeId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_ScopeId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x060022AF RID: 8879 RVA: 0x000ACB1C File Offset: 0x000AAD1C
		// (set) Token: 0x060022B0 RID: 8880 RVA: 0x000ACB44 File Offset: 0x000AAD44
		public unsafe uint EnableRouting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_EnableRouting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_EnableRouting)) = value;
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x060022B1 RID: 8881 RVA: 0x000ACB68 File Offset: 0x000AAD68
		// (set) Token: 0x060022B2 RID: 8882 RVA: 0x000ACB90 File Offset: 0x000AAD90
		public unsafe uint EnableProxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_EnableProxy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_EnableProxy)) = value;
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x060022B3 RID: 8883 RVA: 0x000ACBB4 File Offset: 0x000AADB4
		// (set) Token: 0x060022B4 RID: 8884 RVA: 0x000ACBDC File Offset: 0x000AADDC
		public unsafe uint EnableDns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_EnableDns);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_FIXED_INFO.NativeFieldInfoPtr_EnableDns)) = value;
			}
		}

		// Token: 0x04001B0C RID: 6924
		private static readonly IntPtr NativeFieldInfoPtr_HostName;

		// Token: 0x04001B0D RID: 6925
		private static readonly IntPtr NativeFieldInfoPtr_DomainName;

		// Token: 0x04001B0E RID: 6926
		private static readonly IntPtr NativeFieldInfoPtr_CurrentDnsServer;

		// Token: 0x04001B0F RID: 6927
		private static readonly IntPtr NativeFieldInfoPtr_DnsServerList;

		// Token: 0x04001B10 RID: 6928
		private static readonly IntPtr NativeFieldInfoPtr_NodeType;

		// Token: 0x04001B11 RID: 6929
		private static readonly IntPtr NativeFieldInfoPtr_ScopeId;

		// Token: 0x04001B12 RID: 6930
		private static readonly IntPtr NativeFieldInfoPtr_EnableRouting;

		// Token: 0x04001B13 RID: 6931
		private static readonly IntPtr NativeFieldInfoPtr_EnableProxy;

		// Token: 0x04001B14 RID: 6932
		private static readonly IntPtr NativeFieldInfoPtr_EnableDns;
	}
}
