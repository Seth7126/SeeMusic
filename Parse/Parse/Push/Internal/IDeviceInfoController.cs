using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Push.Internal
{
	// Token: 0x020000C4 RID: 196
	public class IDeviceInfoController : Il2CppObjectBase
	{
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x00025F5C File Offset: 0x0002415C
		public unsafe virtual string DeviceType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDeviceInfoController.NativeMethodInfoPtr_get_DeviceType_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x00025FB4 File Offset: 0x000241B4
		public unsafe virtual string DeviceTimeZone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDeviceInfoController.NativeMethodInfoPtr_get_DeviceTimeZone_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x0002600C File Offset: 0x0002420C
		public unsafe virtual string AppBuildVersion
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDeviceInfoController.NativeMethodInfoPtr_get_AppBuildVersion_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x00026064 File Offset: 0x00024264
		public unsafe virtual string AppIdentifier
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDeviceInfoController.NativeMethodInfoPtr_get_AppIdentifier_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x000260BC File Offset: 0x000242BC
		public unsafe virtual string AppName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDeviceInfoController.NativeMethodInfoPtr_get_AppName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00026114 File Offset: 0x00024314
		[CallerCount(0)]
		public unsafe virtual Task ExecuteParseInstallationSaveHookAsync(ParseInstallation installation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(installation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDeviceInfoController.NativeMethodInfoPtr_ExecuteParseInstallationSaveHookAsync_Public_Abstract_Virtual_New_Task_ParseInstallation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0002618C File Offset: 0x0002438C
		// Note: this type is marked as 'beforefieldinit'.
		static IDeviceInfoController()
		{
			Il2CppClassPointerStore<IDeviceInfoController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "IDeviceInfoController");
			IDeviceInfoController.NativeMethodInfoPtr_get_DeviceType_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDeviceInfoController>.NativeClassPtr, 100664154);
			IDeviceInfoController.NativeMethodInfoPtr_get_DeviceTimeZone_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDeviceInfoController>.NativeClassPtr, 100664155);
			IDeviceInfoController.NativeMethodInfoPtr_get_AppBuildVersion_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDeviceInfoController>.NativeClassPtr, 100664156);
			IDeviceInfoController.NativeMethodInfoPtr_get_AppIdentifier_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDeviceInfoController>.NativeClassPtr, 100664157);
			IDeviceInfoController.NativeMethodInfoPtr_get_AppName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDeviceInfoController>.NativeClassPtr, 100664158);
			IDeviceInfoController.NativeMethodInfoPtr_ExecuteParseInstallationSaveHookAsync_Public_Abstract_Virtual_New_Task_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDeviceInfoController>.NativeClassPtr, 100664159);
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x000072A0 File Offset: 0x000054A0
		public IDeviceInfoController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004F1 RID: 1265
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceType_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceTimeZone_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeMethodInfoPtr_get_AppBuildVersion_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeMethodInfoPtr_get_AppIdentifier_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeMethodInfoPtr_get_AppName_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteParseInstallationSaveHookAsync_Public_Abstract_Virtual_New_Task_ParseInstallation_0;
	}
}
