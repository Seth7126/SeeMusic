using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.NetworkInformation
{
	// Token: 0x0200023D RID: 573
	public sealed class Win32_IP_ADDR_STRING : ValueType
	{
		// Token: 0x060022B5 RID: 8885 RVA: 0x000ACC00 File Offset: 0x000AAE00
		// Note: this type is marked as 'beforefieldinit'.
		static Win32_IP_ADDR_STRING()
		{
			Il2CppClassPointerStore<Win32_IP_ADDR_STRING>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.NetworkInformation", "Win32_IP_ADDR_STRING");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Win32_IP_ADDR_STRING>.NativeClassPtr);
			Win32_IP_ADDR_STRING.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_IP_ADDR_STRING>.NativeClassPtr, "Next");
			Win32_IP_ADDR_STRING.NativeFieldInfoPtr_IpAddress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_IP_ADDR_STRING>.NativeClassPtr, "IpAddress");
			Win32_IP_ADDR_STRING.NativeFieldInfoPtr_IpMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_IP_ADDR_STRING>.NativeClassPtr, "IpMask");
			Win32_IP_ADDR_STRING.NativeFieldInfoPtr_Context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32_IP_ADDR_STRING>.NativeClassPtr, "Context");
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000042F3 File Offset: 0x000024F3
		public Win32_IP_ADDR_STRING(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x000ACC80 File Offset: 0x000AAE80
		public Win32_IP_ADDR_STRING()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Win32_IP_ADDR_STRING>.NativeClassPtr))
		{
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x060022B8 RID: 8888 RVA: 0x000ACC94 File Offset: 0x000AAE94
		// (set) Token: 0x060022B9 RID: 8889 RVA: 0x000ACCBC File Offset: 0x000AAEBC
		public unsafe IntPtr Next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_IP_ADDR_STRING.NativeFieldInfoPtr_Next);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_IP_ADDR_STRING.NativeFieldInfoPtr_Next)) = value;
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x060022BA RID: 8890 RVA: 0x000ACCE0 File Offset: 0x000AAEE0
		// (set) Token: 0x060022BB RID: 8891 RVA: 0x000ACD09 File Offset: 0x000AAF09
		public unsafe string IpAddress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_IP_ADDR_STRING.NativeFieldInfoPtr_IpAddress);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_IP_ADDR_STRING.NativeFieldInfoPtr_IpAddress), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x060022BC RID: 8892 RVA: 0x000ACD30 File Offset: 0x000AAF30
		// (set) Token: 0x060022BD RID: 8893 RVA: 0x000ACD59 File Offset: 0x000AAF59
		public unsafe string IpMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_IP_ADDR_STRING.NativeFieldInfoPtr_IpMask);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_IP_ADDR_STRING.NativeFieldInfoPtr_IpMask), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x060022BE RID: 8894 RVA: 0x000ACD80 File Offset: 0x000AAF80
		// (set) Token: 0x060022BF RID: 8895 RVA: 0x000ACDA8 File Offset: 0x000AAFA8
		public unsafe uint Context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_IP_ADDR_STRING.NativeFieldInfoPtr_Context);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32_IP_ADDR_STRING.NativeFieldInfoPtr_Context)) = value;
			}
		}

		// Token: 0x04001B15 RID: 6933
		private static readonly IntPtr NativeFieldInfoPtr_Next;

		// Token: 0x04001B16 RID: 6934
		private static readonly IntPtr NativeFieldInfoPtr_IpAddress;

		// Token: 0x04001B17 RID: 6935
		private static readonly IntPtr NativeFieldInfoPtr_IpMask;

		// Token: 0x04001B18 RID: 6936
		private static readonly IntPtr NativeFieldInfoPtr_Context;
	}
}
