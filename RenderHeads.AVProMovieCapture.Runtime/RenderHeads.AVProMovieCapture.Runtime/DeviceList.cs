using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200004C RID: 76
	public class DeviceList : Object
	{
		// Token: 0x0600060B RID: 1547 RVA: 0x0001D528 File Offset: 0x0001B728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053771, XrefRangeEnd = 1053777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeviceList(Il2CppReferenceArray<Device> devices)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeviceList>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(devices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceList.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Device_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001D58C File Offset: 0x0001B78C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053777, XrefRangeEnd = 1053779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Device FindDevice(string name, MediaApi mediaApi = MediaApi.Unknown)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaApi;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceList.NativeMethodInfoPtr_FindDevice_Public_Device_String_MediaApi_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Device>(intPtr3) : null;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001D60C File Offset: 0x0001B80C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053779, XrefRangeEnd = 1053780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Device GetFirstWithMediaApi(MediaApi api)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref api;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceList.NativeMethodInfoPtr_GetFirstWithMediaApi_Public_Device_MediaApi_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Device>(intPtr3) : null;
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0001D674 File Offset: 0x0001B874
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1053595, RefRangeEnd = 1053597, XrefRangeStart = 1053595, XrefRangeEnd = 1053597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceList.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0001D6CC File Offset: 0x0001B8CC
		public unsafe Il2CppReferenceArray<Device> Devices
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceList.NativeMethodInfoPtr_get_Devices_Public_get_Il2CppReferenceArray_1_Device_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Device>>(intPtr3) : null;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001D724 File Offset: 0x0001B924
		public unsafe int Count
		{
			[CallerCount(167)]
			[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceList.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0001D774 File Offset: 0x0001B974
		// Note: this type is marked as 'beforefieldinit'.
		static DeviceList()
		{
			Il2CppClassPointerStore<DeviceList>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "DeviceList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeviceList>.NativeClassPtr);
			DeviceList.NativeFieldInfoPtr__devices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceList>.NativeClassPtr, "_devices");
			DeviceList.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Device_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceList>.NativeClassPtr, 100663969);
			DeviceList.NativeMethodInfoPtr_FindDevice_Public_Device_String_MediaApi_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceList>.NativeClassPtr, 100663970);
			DeviceList.NativeMethodInfoPtr_GetFirstWithMediaApi_Public_Device_MediaApi_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceList>.NativeClassPtr, 100663971);
			DeviceList.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceList>.NativeClassPtr, 100663972);
			DeviceList.NativeMethodInfoPtr_get_Devices_Public_get_Il2CppReferenceArray_1_Device_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceList>.NativeClassPtr, 100663973);
			DeviceList.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceList>.NativeClassPtr, 100663974);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0000714F File Offset: 0x0000534F
		public DeviceList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001D830 File Offset: 0x0001BA30
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0001D864 File Offset: 0x0001BA64
		public unsafe Il2CppReferenceArray<Device> _devices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceList.NativeFieldInfoPtr__devices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Device>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceList.NativeFieldInfoPtr__devices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeFieldInfoPtr__devices;

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Device_0;

		// Token: 0x040004CC RID: 1228
		private static readonly IntPtr NativeMethodInfoPtr_FindDevice_Public_Device_String_MediaApi_0;

		// Token: 0x040004CD RID: 1229
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstWithMediaApi_Public_Device_MediaApi_0;

		// Token: 0x040004CE RID: 1230
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeMethodInfoPtr_get_Devices_Public_get_Il2CppReferenceArray_1_Device_0;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;
	}
}
