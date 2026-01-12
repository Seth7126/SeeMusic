using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200004D RID: 77
	public static class DeviceManager : Object
	{
		// Token: 0x06000615 RID: 1557 RVA: 0x0001D88C File Offset: 0x0001BA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053780, XrefRangeEnd = 1053790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Device FindDevice(DeviceType deviceType, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceManager.NativeMethodInfoPtr_FindDevice_Public_Static_Device_DeviceType_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Device>(intPtr3) : null;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0001D900 File Offset: 0x0001BB00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053790, XrefRangeEnd = 1053798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetDeviceCount(DeviceType deviceType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceManager.NativeMethodInfoPtr_GetDeviceCount_Public_Static_Int32_DeviceType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0001D954 File Offset: 0x0001BB54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1053809, RefRangeEnd = 1053812, XrefRangeStart = 1053798, XrefRangeEnd = 1053809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckInit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceManager.NativeMethodInfoPtr_CheckInit_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0001D988 File Offset: 0x0001BB88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053812, XrefRangeEnd = 1053816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DeviceList GetDevices(DeviceType deviceType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceManager.NativeMethodInfoPtr_GetDevices_Private_Static_DeviceList_DeviceType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DeviceList>(intPtr3) : null;
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001D9E4 File Offset: 0x0001BBE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1053866, RefRangeEnd = 1053867, XrefRangeStart = 1053816, XrefRangeEnd = 1053866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnumerateDevices()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceManager.NativeMethodInfoPtr_EnumerateDevices_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0001DA18 File Offset: 0x0001BC18
		public unsafe static DeviceList AudioInputDevices
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1053872, RefRangeEnd = 1053876, XrefRangeStart = 1053867, XrefRangeEnd = 1053872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceManager.NativeMethodInfoPtr_get_AudioInputDevices_Public_Static_get_DeviceList_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DeviceList>(intPtr3) : null;
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0001DA60 File Offset: 0x0001BC60
		// Note: this type is marked as 'beforefieldinit'.
		static DeviceManager()
		{
			Il2CppClassPointerStore<DeviceManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "DeviceManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeviceManager>.NativeClassPtr);
			DeviceManager.NativeFieldInfoPtr__isEnumerated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceManager>.NativeClassPtr, "_isEnumerated");
			DeviceManager.NativeFieldInfoPtr__audioInputDevices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceManager>.NativeClassPtr, "_audioInputDevices");
			DeviceManager.NativeMethodInfoPtr_FindDevice_Public_Static_Device_DeviceType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceManager>.NativeClassPtr, 100663975);
			DeviceManager.NativeMethodInfoPtr_GetDeviceCount_Public_Static_Int32_DeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceManager>.NativeClassPtr, 100663976);
			DeviceManager.NativeMethodInfoPtr_CheckInit_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceManager>.NativeClassPtr, 100663977);
			DeviceManager.NativeMethodInfoPtr_GetDevices_Private_Static_DeviceList_DeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceManager>.NativeClassPtr, 100663978);
			DeviceManager.NativeMethodInfoPtr_EnumerateDevices_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceManager>.NativeClassPtr, 100663979);
			DeviceManager.NativeMethodInfoPtr_get_AudioInputDevices_Public_Static_get_DeviceList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceManager>.NativeClassPtr, 100663980);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0000714F File Offset: 0x0000534F
		public DeviceManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001DB30 File Offset: 0x0001BD30
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0001DB4E File Offset: 0x0001BD4E
		public unsafe static bool _isEnumerated
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(DeviceManager.NativeFieldInfoPtr__isEnumerated, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeviceManager.NativeFieldInfoPtr__isEnumerated, (void*)(&value));
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0001DB60 File Offset: 0x0001BD60
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x0001DB8B File Offset: 0x0001BD8B
		public unsafe static DeviceList _audioInputDevices
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeviceManager.NativeFieldInfoPtr__audioInputDevices, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeviceList>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeviceManager.NativeFieldInfoPtr__audioInputDevices, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeFieldInfoPtr__isEnumerated;

		// Token: 0x040004D2 RID: 1234
		private static readonly IntPtr NativeFieldInfoPtr__audioInputDevices;

		// Token: 0x040004D3 RID: 1235
		private static readonly IntPtr NativeMethodInfoPtr_FindDevice_Public_Static_Device_DeviceType_String_0;

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceCount_Public_Static_Int32_DeviceType_0;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeMethodInfoPtr_CheckInit_Private_Static_Void_0;

		// Token: 0x040004D6 RID: 1238
		private static readonly IntPtr NativeMethodInfoPtr_GetDevices_Private_Static_DeviceList_DeviceType_0;

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeMethodInfoPtr_EnumerateDevices_Private_Static_Void_0;

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioInputDevices_Public_Static_get_DeviceList_0;
	}
}
