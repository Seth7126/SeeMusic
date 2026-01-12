using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Parse.Push.Internal
{
	// Token: 0x020000CC RID: 204
	public class IParsePushPlugins : Il2CppObjectBase
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00027600 File Offset: 0x00025800
		public unsafe virtual IParsePushChannelsController PushChannelsController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParsePushPlugins.NativeMethodInfoPtr_get_PushChannelsController_Public_Abstract_Virtual_New_get_IParsePushChannelsController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParsePushChannelsController>(intPtr3) : null;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00027664 File Offset: 0x00025864
		public unsafe virtual IParsePushController PushController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParsePushPlugins.NativeMethodInfoPtr_get_PushController_Public_Abstract_Virtual_New_get_IParsePushController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParsePushController>(intPtr3) : null;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x000276C8 File Offset: 0x000258C8
		public unsafe virtual IParseCurrentInstallationController CurrentInstallationController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParsePushPlugins.NativeMethodInfoPtr_get_CurrentInstallationController_Public_Abstract_Virtual_New_get_IParseCurrentInstallationController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCurrentInstallationController>(intPtr3) : null;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0002772C File Offset: 0x0002592C
		public unsafe virtual IDeviceInfoController DeviceInfoController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParsePushPlugins.NativeMethodInfoPtr_get_DeviceInfoController_Public_Abstract_Virtual_New_get_IDeviceInfoController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDeviceInfoController>(intPtr3) : null;
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00027790 File Offset: 0x00025990
		// Note: this type is marked as 'beforefieldinit'.
		static IParsePushPlugins()
		{
			Il2CppClassPointerStore<IParsePushPlugins>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "IParsePushPlugins");
			IParsePushPlugins.NativeMethodInfoPtr_get_PushChannelsController_Public_Abstract_Virtual_New_get_IParsePushChannelsController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParsePushPlugins>.NativeClassPtr, 100664188);
			IParsePushPlugins.NativeMethodInfoPtr_get_PushController_Public_Abstract_Virtual_New_get_IParsePushController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParsePushPlugins>.NativeClassPtr, 100664189);
			IParsePushPlugins.NativeMethodInfoPtr_get_CurrentInstallationController_Public_Abstract_Virtual_New_get_IParseCurrentInstallationController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParsePushPlugins>.NativeClassPtr, 100664190);
			IParsePushPlugins.NativeMethodInfoPtr_get_DeviceInfoController_Public_Abstract_Virtual_New_get_IDeviceInfoController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParsePushPlugins>.NativeClassPtr, 100664191);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParsePushPlugins(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeMethodInfoPtr_get_PushChannelsController_Public_Abstract_Virtual_New_get_IParsePushChannelsController_0;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeMethodInfoPtr_get_PushController_Public_Abstract_Virtual_New_get_IParsePushController_0;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentInstallationController_Public_Abstract_Virtual_New_get_IParseCurrentInstallationController_0;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceInfoController_Public_Abstract_Virtual_New_get_IDeviceInfoController_0;
	}
}
