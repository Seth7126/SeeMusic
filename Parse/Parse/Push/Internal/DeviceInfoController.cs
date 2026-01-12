using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Push.Internal
{
	// Token: 0x020000C3 RID: 195
	public class DeviceInfoController : Object
	{
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x00025B3C File Offset: 0x00023D3C
		public unsafe virtual string DeviceType
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceInfoController.NativeMethodInfoPtr_get_DeviceType_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00025B88 File Offset: 0x00023D88
		public unsafe virtual string DeviceTimeZone
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019432, XrefRangeEnd = 1019438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceInfoController.NativeMethodInfoPtr_get_DeviceTimeZone_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x00025BD4 File Offset: 0x00023DD4
		public unsafe virtual string AppBuildVersion
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceInfoController.NativeMethodInfoPtr_get_AppBuildVersion_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00025C20 File Offset: 0x00023E20
		public unsafe virtual string AppIdentifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019438, XrefRangeEnd = 1019439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceInfoController.NativeMethodInfoPtr_get_AppIdentifier_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x00025C6C File Offset: 0x00023E6C
		public unsafe virtual string AppName
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceInfoController.NativeMethodInfoPtr_get_AppName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00025CB8 File Offset: 0x00023EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019439, XrefRangeEnd = 1019445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task ExecuteParseInstallationSaveHookAsync(ParseInstallation installation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(installation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceInfoController.NativeMethodInfoPtr_ExecuteParseInstallationSaveHookAsync_Public_Virtual_Final_New_Task_ParseInstallation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00025D28 File Offset: 0x00023F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019445, XrefRangeEnd = 1019453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeviceInfoController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceInfoController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00025D74 File Offset: 0x00023F74
		// Note: this type is marked as 'beforefieldinit'.
		static DeviceInfoController()
		{
			Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "DeviceInfoController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr);
			DeviceInfoController.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr, "<DeviceType>k__BackingField");
			DeviceInfoController.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr, "<AppBuildVersion>k__BackingField");
			DeviceInfoController.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr, "<AppName>k__BackingField");
			DeviceInfoController.NativeMethodInfoPtr_get_DeviceType_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr, 100664147);
			DeviceInfoController.NativeMethodInfoPtr_get_DeviceTimeZone_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr, 100664148);
			DeviceInfoController.NativeMethodInfoPtr_get_AppBuildVersion_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr, 100664149);
			DeviceInfoController.NativeMethodInfoPtr_get_AppIdentifier_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr, 100664150);
			DeviceInfoController.NativeMethodInfoPtr_get_AppName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr, 100664151);
			DeviceInfoController.NativeMethodInfoPtr_ExecuteParseInstallationSaveHookAsync_Public_Virtual_Final_New_Task_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr, 100664152);
			DeviceInfoController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceInfoController>.NativeClassPtr, 100664153);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00002409 File Offset: 0x00000609
		public DeviceInfoController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x00025E6C File Offset: 0x0002406C
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x00025E95 File Offset: 0x00024095
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceInfoController.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceInfoController.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x00025EBC File Offset: 0x000240BC
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x00025EE5 File Offset: 0x000240E5
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceInfoController.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceInfoController.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x00025F0C File Offset: 0x0002410C
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x00025F35 File Offset: 0x00024135
		public unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceInfoController.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceInfoController.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x040004E9 RID: 1257
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x040004EA RID: 1258
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceType_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040004EB RID: 1259
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceTimeZone_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040004EC RID: 1260
		private static readonly IntPtr NativeMethodInfoPtr_get_AppBuildVersion_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040004ED RID: 1261
		private static readonly IntPtr NativeMethodInfoPtr_get_AppIdentifier_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040004EE RID: 1262
		private static readonly IntPtr NativeMethodInfoPtr_get_AppName_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040004EF RID: 1263
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteParseInstallationSaveHookAsync_Public_Virtual_Final_New_Task_ParseInstallation_0;

		// Token: 0x040004F0 RID: 1264
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
