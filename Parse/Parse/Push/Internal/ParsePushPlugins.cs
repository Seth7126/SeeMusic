using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Parse.Core.Internal;

namespace Parse.Push.Internal
{
	// Token: 0x020000CD RID: 205
	public class ParsePushPlugins : Object
	{
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00027808 File Offset: 0x00025A08
		public unsafe static IParsePushPlugins Instance
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1019800, RefRangeEnd = 1019806, XrefRangeStart = 1019783, XrefRangeEnd = 1019800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushPlugins.NativeMethodInfoPtr_get_Instance_Public_Static_get_IParsePushPlugins_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParsePushPlugins>(intPtr3) : null;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x00027850 File Offset: 0x00025A50
		public unsafe virtual IParseCorePlugins CorePlugins
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1019815, RefRangeEnd = 1019819, XrefRangeStart = 1019806, XrefRangeEnd = 1019815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushPlugins.NativeMethodInfoPtr_get_CorePlugins_Public_Virtual_Final_New_get_IParseCorePlugins_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCorePlugins>(intPtr3) : null;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x000278A8 File Offset: 0x00025AA8
		public unsafe virtual IParsePushChannelsController PushChannelsController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019819, XrefRangeEnd = 1019828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushPlugins.NativeMethodInfoPtr_get_PushChannelsController_Public_Virtual_Final_New_get_IParsePushChannelsController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParsePushChannelsController>(intPtr3) : null;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x00027900 File Offset: 0x00025B00
		public unsafe virtual IParsePushController PushController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019828, XrefRangeEnd = 1019846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushPlugins.NativeMethodInfoPtr_get_PushController_Public_Virtual_Final_New_get_IParsePushController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParsePushController>(intPtr3) : null;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00027958 File Offset: 0x00025B58
		public unsafe virtual IParseCurrentInstallationController CurrentInstallationController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019846, XrefRangeEnd = 1019882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushPlugins.NativeMethodInfoPtr_get_CurrentInstallationController_Public_Virtual_Final_New_get_IParseCurrentInstallationController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCurrentInstallationController>(intPtr3) : null;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x000279B0 File Offset: 0x00025BB0
		public unsafe virtual IDeviceInfoController DeviceInfoController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019882, XrefRangeEnd = 1019897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushPlugins.NativeMethodInfoPtr_get_DeviceInfoController_Public_Virtual_Final_New_get_IDeviceInfoController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDeviceInfoController>(intPtr3) : null;
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00027A08 File Offset: 0x00025C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1019897, XrefRangeEnd = 1019904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParsePushPlugins()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParsePushPlugins.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00027A54 File Offset: 0x00025C54
		// Note: this type is marked as 'beforefieldinit'.
		static ParsePushPlugins()
		{
			Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "ParsePushPlugins");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr);
			ParsePushPlugins.NativeFieldInfoPtr_instanceMutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, "instanceMutex");
			ParsePushPlugins.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, "instance");
			ParsePushPlugins.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, "mutex");
			ParsePushPlugins.NativeFieldInfoPtr_corePlugins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, "corePlugins");
			ParsePushPlugins.NativeFieldInfoPtr_pushChannelsController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, "pushChannelsController");
			ParsePushPlugins.NativeFieldInfoPtr_pushController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, "pushController");
			ParsePushPlugins.NativeFieldInfoPtr_currentInstallationController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, "currentInstallationController");
			ParsePushPlugins.NativeFieldInfoPtr_deviceInfoController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, "deviceInfoController");
			ParsePushPlugins.NativeMethodInfoPtr_get_Instance_Public_Static_get_IParsePushPlugins_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, 100664192);
			ParsePushPlugins.NativeMethodInfoPtr_get_CorePlugins_Public_Virtual_Final_New_get_IParseCorePlugins_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, 100664193);
			ParsePushPlugins.NativeMethodInfoPtr_get_PushChannelsController_Public_Virtual_Final_New_get_IParsePushChannelsController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, 100664194);
			ParsePushPlugins.NativeMethodInfoPtr_get_PushController_Public_Virtual_Final_New_get_IParsePushController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, 100664195);
			ParsePushPlugins.NativeMethodInfoPtr_get_CurrentInstallationController_Public_Virtual_Final_New_get_IParseCurrentInstallationController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, 100664196);
			ParsePushPlugins.NativeMethodInfoPtr_get_DeviceInfoController_Public_Virtual_Final_New_get_IDeviceInfoController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, 100664197);
			ParsePushPlugins.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParsePushPlugins>.NativeClassPtr, 100664198);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00002409 File Offset: 0x00000609
		public ParsePushPlugins(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00027BB0 File Offset: 0x00025DB0
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x00027BDB File Offset: 0x00025DDB
		public unsafe static Object instanceMutex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParsePushPlugins.NativeFieldInfoPtr_instanceMutex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParsePushPlugins.NativeFieldInfoPtr_instanceMutex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00027BF0 File Offset: 0x00025DF0
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x00027C1B File Offset: 0x00025E1B
		public unsafe static IParsePushPlugins instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParsePushPlugins.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParsePushPlugins>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParsePushPlugins.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x00027C30 File Offset: 0x00025E30
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x00027C64 File Offset: 0x00025E64
		public unsafe Object mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00027C8C File Offset: 0x00025E8C
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x00027CC0 File Offset: 0x00025EC0
		public unsafe IParseCorePlugins corePlugins
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_corePlugins);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCorePlugins>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_corePlugins), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00027CE8 File Offset: 0x00025EE8
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x00027D1C File Offset: 0x00025F1C
		public unsafe IParsePushChannelsController pushChannelsController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_pushChannelsController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParsePushChannelsController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_pushChannelsController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x00027D44 File Offset: 0x00025F44
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x00027D78 File Offset: 0x00025F78
		public unsafe IParsePushController pushController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_pushController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParsePushController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_pushController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x00027DA0 File Offset: 0x00025FA0
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x00027DD4 File Offset: 0x00025FD4
		public unsafe IParseCurrentInstallationController currentInstallationController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_currentInstallationController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCurrentInstallationController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_currentInstallationController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00027DFC File Offset: 0x00025FFC
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x00027E30 File Offset: 0x00026030
		public unsafe IDeviceInfoController deviceInfoController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_deviceInfoController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDeviceInfoController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParsePushPlugins.NativeFieldInfoPtr_deviceInfoController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeFieldInfoPtr_instanceMutex;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeFieldInfoPtr_corePlugins;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeFieldInfoPtr_pushChannelsController;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeFieldInfoPtr_pushController;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeFieldInfoPtr_currentInstallationController;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeFieldInfoPtr_deviceInfoController;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_IParsePushPlugins_0;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_get_CorePlugins_Public_Virtual_Final_New_get_IParseCorePlugins_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_get_PushChannelsController_Public_Virtual_Final_New_get_IParsePushChannelsController_0;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeMethodInfoPtr_get_PushController_Public_Virtual_Final_New_get_IParsePushController_0;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentInstallationController_Public_Virtual_Final_New_get_IParseCurrentInstallationController_0;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceInfoController_Public_Virtual_Final_New_get_IDeviceInfoController_0;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
