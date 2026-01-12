using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200004B RID: 75
	public class Device : Object
	{
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001D138 File Offset: 0x0001B338
		public unsafe DeviceType DeviceType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Device.NativeMethodInfoPtr_get_DeviceType_Public_get_DeviceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0001D188 File Offset: 0x0001B388
		public unsafe virtual int Index
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Device.NativeMethodInfoPtr_get_Index_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0001D1D8 File Offset: 0x0001B3D8
		public unsafe virtual string Name
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Device.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x0001D224 File Offset: 0x0001B424
		public unsafe virtual MediaApi MediaApi
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Device.NativeMethodInfoPtr_get_MediaApi_Public_Virtual_Final_New_get_MediaApi_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001D274 File Offset: 0x0001B474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053769, XrefRangeEnd = 1053771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Device(DeviceType deviceType, int index, string name, MediaApi api)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Device>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref api;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Device.NativeMethodInfoPtr__ctor_Internal_Void_DeviceType_Int32_String_MediaApi_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001D310 File Offset: 0x0001B510
		// Note: this type is marked as 'beforefieldinit'.
		static Device()
		{
			Il2CppClassPointerStore<Device>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "Device");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Device>.NativeClassPtr);
			Device.NativeFieldInfoPtr__deviceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Device>.NativeClassPtr, "_deviceType");
			Device.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Device>.NativeClassPtr, "_index");
			Device.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Device>.NativeClassPtr, "_name");
			Device.NativeFieldInfoPtr__api = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Device>.NativeClassPtr, "_api");
			Device.NativeMethodInfoPtr_get_DeviceType_Public_get_DeviceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Device>.NativeClassPtr, 100663964);
			Device.NativeMethodInfoPtr_get_Index_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Device>.NativeClassPtr, 100663965);
			Device.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Device>.NativeClassPtr, 100663966);
			Device.NativeMethodInfoPtr_get_MediaApi_Public_Virtual_Final_New_get_MediaApi_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Device>.NativeClassPtr, 100663967);
			Device.NativeMethodInfoPtr__ctor_Internal_Void_DeviceType_Int32_String_MediaApi_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Device>.NativeClassPtr, 100663968);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0000714F File Offset: 0x0000534F
		public Device(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x0001D3F4 File Offset: 0x0001B5F4
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x0001D41C File Offset: 0x0001B61C
		public unsafe DeviceType _deviceType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Device.NativeFieldInfoPtr__deviceType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Device.NativeFieldInfoPtr__deviceType)) = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x0001D440 File Offset: 0x0001B640
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x0001D468 File Offset: 0x0001B668
		public unsafe int _index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Device.NativeFieldInfoPtr__index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Device.NativeFieldInfoPtr__index)) = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0001D48C File Offset: 0x0001B68C
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x0001D4B5 File Offset: 0x0001B6B5
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Device.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Device.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0001D4DC File Offset: 0x0001B6DC
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x0001D504 File Offset: 0x0001B704
		public unsafe MediaApi _api
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Device.NativeFieldInfoPtr__api);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Device.NativeFieldInfoPtr__api)) = value;
			}
		}

		// Token: 0x040004C1 RID: 1217
		private static readonly IntPtr NativeFieldInfoPtr__deviceType;

		// Token: 0x040004C2 RID: 1218
		private static readonly IntPtr NativeFieldInfoPtr__index;

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeFieldInfoPtr__api;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceType_Public_get_DeviceType_0;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeMethodInfoPtr_get_Index_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeMethodInfoPtr_get_MediaApi_Public_Virtual_Final_New_get_MediaApi_0;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DeviceType_Int32_String_MediaApi_0;
	}
}
