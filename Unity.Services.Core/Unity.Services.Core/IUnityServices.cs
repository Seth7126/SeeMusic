using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Unity.Services.Core
{
	// Token: 0x02000007 RID: 7
	public class IUnityServices : Il2CppObjectBase
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002734 File Offset: 0x00000934
		public unsafe virtual ServicesInitializationState State
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUnityServices.NativeMethodInfoPtr_get_State_Public_Abstract_Virtual_New_get_ServicesInitializationState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002790 File Offset: 0x00000990
		public unsafe virtual InitializationOptions Options
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUnityServices.NativeMethodInfoPtr_get_Options_Public_Abstract_Virtual_New_get_InitializationOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InitializationOptions>(intPtr3) : null;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000027F4 File Offset: 0x000009F4
		[CallerCount(0)]
		public unsafe virtual Task InitializeAsync(InitializationOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUnityServices.NativeMethodInfoPtr_InitializeAsync_Public_Abstract_Virtual_New_Task_InitializationOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000286C File Offset: 0x00000A6C
		// Note: this type is marked as 'beforefieldinit'.
		static IUnityServices()
		{
			Il2CppClassPointerStore<IUnityServices>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.dll", "Unity.Services.Core", "IUnityServices");
			IUnityServices.NativeMethodInfoPtr_get_State_Public_Abstract_Virtual_New_get_ServicesInitializationState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUnityServices>.NativeClassPtr, 100663308);
			IUnityServices.NativeMethodInfoPtr_get_Options_Public_Abstract_Virtual_New_get_InitializationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUnityServices>.NativeClassPtr, 100663309);
			IUnityServices.NativeMethodInfoPtr_InitializeAsync_Public_Abstract_Virtual_New_Task_InitializationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUnityServices>.NativeClassPtr, 100663310);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000028CE File Offset: 0x00000ACE
		public IUnityServices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_Abstract_Virtual_New_get_ServicesInitializationState_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_get_Options_Public_Abstract_Virtual_New_get_InitializationOptions_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAsync_Public_Abstract_Virtual_New_Task_InitializationOptions_0;
	}
}
