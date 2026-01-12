using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.InteropServices;
using Il2CppSystem.Threading.Tasks;
using VideoKit.Internal;

namespace VideoKit.Devices
{
	// Token: 0x0200005D RID: 93
	public class MediaDevice : Object
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00015704 File Offset: 0x00013904
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x00015750 File Offset: 0x00013950
		public unsafe string uniqueID
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaDevice.NativeMethodInfoPtr_get_uniqueID_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaDevice.NativeMethodInfoPtr_set_uniqueID_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x000157AC File Offset: 0x000139AC
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x000157F8 File Offset: 0x000139F8
		public unsafe string name
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaDevice.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaDevice.NativeMethodInfoPtr_set_name_Protected_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00015854 File Offset: 0x00013A54
		public unsafe virtual MediaDevice.Location location
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111903, XrefRangeEnd = 1111904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaDevice.NativeMethodInfoPtr_get_location_Public_Virtual_New_get_Location_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x000158B0 File Offset: 0x00013AB0
		public unsafe virtual bool defaultForMediaType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111904, XrefRangeEnd = 1111905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaDevice.NativeMethodInfoPtr_get_defaultForMediaType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001590C File Offset: 0x00013B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111905, XrefRangeEnd = 1111909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_onDisconnected(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaDevice.NativeMethodInfoPtr_add_onDisconnected_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00015968 File Offset: 0x00013B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111909, XrefRangeEnd = 1111913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_onDisconnected(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaDevice.NativeMethodInfoPtr_remove_onDisconnected_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x000159C4 File Offset: 0x00013BC4
		public unsafe virtual bool running
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111913, XrefRangeEnd = 1111915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaDevice.NativeMethodInfoPtr_get_running_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00015A20 File Offset: 0x00013C20
		[CallerCount(0)]
		public unsafe virtual void StopRunning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaDevice.NativeMethodInfoPtr_StopRunning_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00015A70 File Offset: 0x00013C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111915, XrefRangeEnd = 1111921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaDevice.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00015AC0 File Offset: 0x00013CC0
		[CallerCount(0)]
		public unsafe static implicit operator IntPtr(MediaDevice device)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaDevice.NativeMethodInfoPtr_op_Implicit_Public_Static_IntPtr_MediaDevice_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00015B18 File Offset: 0x00013D18
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1111946, RefRangeEnd = 1111950, XrefRangeStart = 1111921, XrefRangeEnd = 1111946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MediaDevice.PermissionStatus> CheckPermissions(VideoKit.PermissionType type, bool request)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref request;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaDevice.NativeMethodInfoPtr_CheckPermissions_Protected_Static_Task_1_PermissionStatus_PermissionType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MediaDevice.PermissionStatus>>(intPtr3) : null;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00015B84 File Offset: 0x00013D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111950, XrefRangeEnd = 1111958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnDeviceDisconnect(IntPtr context)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaDevice.NativeMethodInfoPtr_OnDeviceDisconnect_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00015BCC File Offset: 0x00013DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111958, XrefRangeEnd = 1111967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnPermissionResult(IntPtr context, MediaDevice.PermissionStatus status)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref status;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaDevice.NativeMethodInfoPtr_OnPermissionResult_Private_Static_Void_IntPtr_PermissionStatus_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00015C24 File Offset: 0x00013E24
		// Note: this type is marked as 'beforefieldinit'.
		static MediaDevice()
		{
			Il2CppClassPointerStore<MediaDevice>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices", "MediaDevice");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr);
			MediaDevice.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, "<uniqueID>k__BackingField");
			MediaDevice.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, "<name>k__BackingField");
			MediaDevice.NativeFieldInfoPtr_onDisconnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, "onDisconnected");
			MediaDevice.NativeFieldInfoPtr_device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, "device");
			MediaDevice.NativeFieldInfoPtr_weakSelf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, "weakSelf");
			MediaDevice.NativeMethodInfoPtr_get_uniqueID_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663725);
			MediaDevice.NativeMethodInfoPtr_set_uniqueID_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663726);
			MediaDevice.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663727);
			MediaDevice.NativeMethodInfoPtr_set_name_Protected_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663728);
			MediaDevice.NativeMethodInfoPtr_get_location_Public_Virtual_New_get_Location_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663729);
			MediaDevice.NativeMethodInfoPtr_get_defaultForMediaType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663730);
			MediaDevice.NativeMethodInfoPtr_add_onDisconnected_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663731);
			MediaDevice.NativeMethodInfoPtr_remove_onDisconnected_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663732);
			MediaDevice.NativeMethodInfoPtr_get_running_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663733);
			MediaDevice.NativeMethodInfoPtr_StopRunning_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663734);
			MediaDevice.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663736);
			MediaDevice.NativeMethodInfoPtr_op_Implicit_Public_Static_IntPtr_MediaDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663737);
			MediaDevice.NativeMethodInfoPtr_CheckPermissions_Protected_Static_Task_1_PermissionStatus_PermissionType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663738);
			MediaDevice.NativeMethodInfoPtr_OnDeviceDisconnect_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663739);
			MediaDevice.NativeMethodInfoPtr_OnPermissionResult_Private_Static_Void_IntPtr_PermissionStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaDevice>.NativeClassPtr, 100663740);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000030C0 File Offset: 0x000012C0
		public MediaDevice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00015DE4 File Offset: 0x00013FE4
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00015E0D File Offset: 0x0001400D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaDevice.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaDevice.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x00015E34 File Offset: 0x00014034
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x00015E5D File Offset: 0x0001405D
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaDevice.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaDevice.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00015E84 File Offset: 0x00014084
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x00015EB8 File Offset: 0x000140B8
		public unsafe Action onDisconnected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaDevice.NativeFieldInfoPtr_onDisconnected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaDevice.NativeFieldInfoPtr_onDisconnected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00015EE0 File Offset: 0x000140E0
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00015F08 File Offset: 0x00014108
		public unsafe IntPtr device
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaDevice.NativeFieldInfoPtr_device);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaDevice.NativeFieldInfoPtr_device)) = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00015F2C File Offset: 0x0001412C
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00015F54 File Offset: 0x00014154
		public unsafe GCHandle weakSelf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaDevice.NativeFieldInfoPtr_weakSelf);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaDevice.NativeFieldInfoPtr_weakSelf)) = value;
			}
		}

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeFieldInfoPtr_onDisconnected;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeFieldInfoPtr_device;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeFieldInfoPtr_weakSelf;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_get_uniqueID_Public_get_String_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_set_uniqueID_Protected_set_Void_String_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_set_name_Protected_set_Void_String_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr_get_location_Public_Virtual_New_get_Location_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultForMediaType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr_add_onDisconnected_Public_add_Void_Action_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_remove_onDisconnected_Public_rem_Void_Action_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_get_running_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_StopRunning_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_IntPtr_MediaDevice_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_CheckPermissions_Protected_Static_Task_1_PermissionStatus_PermissionType_Boolean_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_OnDeviceDisconnect_Private_Static_Void_IntPtr_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_OnPermissionResult_Private_Static_Void_IntPtr_PermissionStatus_0;

		// Token: 0x0200005E RID: 94
		public enum Location
		{
			// Token: 0x0400035E RID: 862
			Unknown,
			// Token: 0x0400035F RID: 863
			Internal,
			// Token: 0x04000360 RID: 864
			External
		}

		// Token: 0x0200005F RID: 95
		public enum PermissionStatus
		{
			// Token: 0x04000362 RID: 866
			Unknown,
			// Token: 0x04000363 RID: 867
			Denied = 2,
			// Token: 0x04000364 RID: 868
			Authorized
		}
	}
}
