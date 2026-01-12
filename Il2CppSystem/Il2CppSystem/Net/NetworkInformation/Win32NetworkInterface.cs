using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.NetworkInformation
{
	// Token: 0x0200023B RID: 571
	public class Win32NetworkInterface : Object
	{
		// Token: 0x06002298 RID: 8856 RVA: 0x000AC680 File Offset: 0x000AA880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602186, XrefRangeEnd = 602189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetNetworkParams(IntPtr ptr, ref int size)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32NetworkInterface.NativeMethodInfoPtr_GetNetworkParams_Private_Static_Int32_IntPtr_byref_Int32_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06002299 RID: 8857 RVA: 0x000AC6E8 File Offset: 0x000AA8E8
		public unsafe static Win32_FIXED_INFO FixedInfo
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602189, XrefRangeEnd = 602211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32NetworkInterface.NativeMethodInfoPtr_get_FixedInfo_Public_Static_get_Win32_FIXED_INFO_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Win32_FIXED_INFO(intPtr);
			}
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x000AC724 File Offset: 0x000AA924
		// Note: this type is marked as 'beforefieldinit'.
		static Win32NetworkInterface()
		{
			Il2CppClassPointerStore<Win32NetworkInterface>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.NetworkInformation", "Win32NetworkInterface");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Win32NetworkInterface>.NativeClassPtr);
			Win32NetworkInterface.NativeFieldInfoPtr_fixedInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32NetworkInterface>.NativeClassPtr, "fixedInfo");
			Win32NetworkInterface.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32NetworkInterface>.NativeClassPtr, "initialized");
			Win32NetworkInterface.NativeMethodInfoPtr_GetNetworkParams_Private_Static_Int32_IntPtr_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32NetworkInterface>.NativeClassPtr, 100667403);
			Win32NetworkInterface.NativeMethodInfoPtr_get_FixedInfo_Public_Static_get_Win32_FIXED_INFO_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32NetworkInterface>.NativeClassPtr, 100667404);
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x0000257C File Offset: 0x0000077C
		public Win32NetworkInterface(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x0600229C RID: 8860 RVA: 0x000AC7A4 File Offset: 0x000AA9A4
		// (set) Token: 0x0600229D RID: 8861 RVA: 0x000AC7E7 File Offset: 0x000AA9E7
		public unsafe static Win32_FIXED_INFO fixedInfo
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(Win32NetworkInterface.NativeFieldInfoPtr_fixedInfo, intPtr);
				return new Win32_FIXED_INFO(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Win32_FIXED_INFO>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Win32NetworkInterface.NativeFieldInfoPtr_fixedInfo, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x0600229E RID: 8862 RVA: 0x000AC804 File Offset: 0x000AAA04
		// (set) Token: 0x0600229F RID: 8863 RVA: 0x000AC822 File Offset: 0x000AAA22
		public unsafe static bool initialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Win32NetworkInterface.NativeFieldInfoPtr_initialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Win32NetworkInterface.NativeFieldInfoPtr_initialized, (void*)(&value));
			}
		}

		// Token: 0x04001B08 RID: 6920
		private static readonly IntPtr NativeFieldInfoPtr_fixedInfo;

		// Token: 0x04001B09 RID: 6921
		private static readonly IntPtr NativeFieldInfoPtr_initialized;

		// Token: 0x04001B0A RID: 6922
		private static readonly IntPtr NativeMethodInfoPtr_GetNetworkParams_Private_Static_Int32_IntPtr_byref_Int32_0;

		// Token: 0x04001B0B RID: 6923
		private static readonly IntPtr NativeMethodInfoPtr_get_FixedInfo_Public_Static_get_Win32_FIXED_INFO_0;
	}
}
