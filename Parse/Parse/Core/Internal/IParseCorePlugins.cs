using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Parse.Common.Internal;

namespace Parse.Core.Internal
{
	// Token: 0x0200012A RID: 298
	public class IParseCorePlugins : Il2CppObjectBase
	{
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x00038918 File Offset: 0x00036B18
		public unsafe virtual IParseCommandRunner CommandRunner
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_CommandRunner_Public_Abstract_Virtual_New_get_IParseCommandRunner_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr3) : null;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0003897C File Offset: 0x00036B7C
		public unsafe virtual IStorageController StorageController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_StorageController_Public_Abstract_Virtual_New_get_IStorageController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStorageController>(intPtr3) : null;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x000389E0 File Offset: 0x00036BE0
		public unsafe virtual IParseCloudCodeController CloudCodeController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_CloudCodeController_Public_Abstract_Virtual_New_get_IParseCloudCodeController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCloudCodeController>(intPtr3) : null;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00038A44 File Offset: 0x00036C44
		public unsafe virtual IParseConfigController ConfigController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_ConfigController_Public_Abstract_Virtual_New_get_IParseConfigController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseConfigController>(intPtr3) : null;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00038AA8 File Offset: 0x00036CA8
		public unsafe virtual IParseFileController FileController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_FileController_Public_Abstract_Virtual_New_get_IParseFileController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseFileController>(intPtr3) : null;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x00038B0C File Offset: 0x00036D0C
		public unsafe virtual IParseObjectController ObjectController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_ObjectController_Public_Abstract_Virtual_New_get_IParseObjectController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseObjectController>(intPtr3) : null;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00038B70 File Offset: 0x00036D70
		public unsafe virtual IParseQueryController QueryController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_QueryController_Public_Abstract_Virtual_New_get_IParseQueryController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseQueryController>(intPtr3) : null;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00038BD4 File Offset: 0x00036DD4
		public unsafe virtual IParseSessionController SessionController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_SessionController_Public_Abstract_Virtual_New_get_IParseSessionController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseSessionController>(intPtr3) : null;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x00038C38 File Offset: 0x00036E38
		public unsafe virtual IParseUserController UserController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_UserController_Public_Abstract_Virtual_New_get_IParseUserController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseUserController>(intPtr3) : null;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x00038C9C File Offset: 0x00036E9C
		public unsafe virtual IObjectSubclassingController SubclassingController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_SubclassingController_Public_Abstract_Virtual_New_get_IObjectSubclassingController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectSubclassingController>(intPtr3) : null;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x00038D00 File Offset: 0x00036F00
		public unsafe virtual IParseCurrentUserController CurrentUserController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_CurrentUserController_Public_Abstract_Virtual_New_get_IParseCurrentUserController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCurrentUserController>(intPtr3) : null;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00038D64 File Offset: 0x00036F64
		public unsafe virtual IInstallationIdController InstallationIdController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseCorePlugins.NativeMethodInfoPtr_get_InstallationIdController_Public_Abstract_Virtual_New_get_IInstallationIdController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInstallationIdController>(intPtr3) : null;
			}
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00038DC8 File Offset: 0x00036FC8
		// Note: this type is marked as 'beforefieldinit'.
		static IParseCorePlugins()
		{
			Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "IParseCorePlugins");
			IParseCorePlugins.NativeMethodInfoPtr_get_CommandRunner_Public_Abstract_Virtual_New_get_IParseCommandRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664586);
			IParseCorePlugins.NativeMethodInfoPtr_get_StorageController_Public_Abstract_Virtual_New_get_IStorageController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664587);
			IParseCorePlugins.NativeMethodInfoPtr_get_CloudCodeController_Public_Abstract_Virtual_New_get_IParseCloudCodeController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664588);
			IParseCorePlugins.NativeMethodInfoPtr_get_ConfigController_Public_Abstract_Virtual_New_get_IParseConfigController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664589);
			IParseCorePlugins.NativeMethodInfoPtr_get_FileController_Public_Abstract_Virtual_New_get_IParseFileController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664590);
			IParseCorePlugins.NativeMethodInfoPtr_get_ObjectController_Public_Abstract_Virtual_New_get_IParseObjectController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664591);
			IParseCorePlugins.NativeMethodInfoPtr_get_QueryController_Public_Abstract_Virtual_New_get_IParseQueryController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664592);
			IParseCorePlugins.NativeMethodInfoPtr_get_SessionController_Public_Abstract_Virtual_New_get_IParseSessionController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664593);
			IParseCorePlugins.NativeMethodInfoPtr_get_UserController_Public_Abstract_Virtual_New_get_IParseUserController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664594);
			IParseCorePlugins.NativeMethodInfoPtr_get_SubclassingController_Public_Abstract_Virtual_New_get_IObjectSubclassingController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664595);
			IParseCorePlugins.NativeMethodInfoPtr_get_CurrentUserController_Public_Abstract_Virtual_New_get_IParseCurrentUserController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664596);
			IParseCorePlugins.NativeMethodInfoPtr_get_InstallationIdController_Public_Abstract_Virtual_New_get_IInstallationIdController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseCorePlugins>.NativeClassPtr, 100664597);
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseCorePlugins(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000753 RID: 1875
		private static readonly IntPtr NativeMethodInfoPtr_get_CommandRunner_Public_Abstract_Virtual_New_get_IParseCommandRunner_0;

		// Token: 0x04000754 RID: 1876
		private static readonly IntPtr NativeMethodInfoPtr_get_StorageController_Public_Abstract_Virtual_New_get_IStorageController_0;

		// Token: 0x04000755 RID: 1877
		private static readonly IntPtr NativeMethodInfoPtr_get_CloudCodeController_Public_Abstract_Virtual_New_get_IParseCloudCodeController_0;

		// Token: 0x04000756 RID: 1878
		private static readonly IntPtr NativeMethodInfoPtr_get_ConfigController_Public_Abstract_Virtual_New_get_IParseConfigController_0;

		// Token: 0x04000757 RID: 1879
		private static readonly IntPtr NativeMethodInfoPtr_get_FileController_Public_Abstract_Virtual_New_get_IParseFileController_0;

		// Token: 0x04000758 RID: 1880
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectController_Public_Abstract_Virtual_New_get_IParseObjectController_0;

		// Token: 0x04000759 RID: 1881
		private static readonly IntPtr NativeMethodInfoPtr_get_QueryController_Public_Abstract_Virtual_New_get_IParseQueryController_0;

		// Token: 0x0400075A RID: 1882
		private static readonly IntPtr NativeMethodInfoPtr_get_SessionController_Public_Abstract_Virtual_New_get_IParseSessionController_0;

		// Token: 0x0400075B RID: 1883
		private static readonly IntPtr NativeMethodInfoPtr_get_UserController_Public_Abstract_Virtual_New_get_IParseUserController_0;

		// Token: 0x0400075C RID: 1884
		private static readonly IntPtr NativeMethodInfoPtr_get_SubclassingController_Public_Abstract_Virtual_New_get_IObjectSubclassingController_0;

		// Token: 0x0400075D RID: 1885
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUserController_Public_Abstract_Virtual_New_get_IParseCurrentUserController_0;

		// Token: 0x0400075E RID: 1886
		private static readonly IntPtr NativeMethodInfoPtr_get_InstallationIdController_Public_Abstract_Virtual_New_get_IInstallationIdController_0;
	}
}
