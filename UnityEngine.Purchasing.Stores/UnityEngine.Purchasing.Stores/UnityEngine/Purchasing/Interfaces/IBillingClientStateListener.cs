using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000D2 RID: 210
	public class IBillingClientStateListener : Il2CppObjectBase
	{
		// Token: 0x06000809 RID: 2057 RVA: 0x000258A8 File Offset: 0x00023AA8
		[CallerCount(0)]
		public unsafe virtual void RegisterOnConnected(Action onConnected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onConnected);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBillingClientStateListener.NativeMethodInfoPtr_RegisterOnConnected_Public_Abstract_Virtual_New_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0002590C File Offset: 0x00023B0C
		[CallerCount(0)]
		public unsafe virtual void RegisterOnDisconnected(Action<GoogleBillingResponseCode> onDisconnected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onDisconnected);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBillingClientStateListener.NativeMethodInfoPtr_RegisterOnDisconnected_Public_Abstract_Virtual_New_Void_Action_1_GoogleBillingResponseCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00025970 File Offset: 0x00023B70
		// Note: this type is marked as 'beforefieldinit'.
		static IBillingClientStateListener()
		{
			Il2CppClassPointerStore<IBillingClientStateListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IBillingClientStateListener");
			IBillingClientStateListener.NativeMethodInfoPtr_RegisterOnConnected_Public_Abstract_Virtual_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBillingClientStateListener>.NativeClassPtr, 100664059);
			IBillingClientStateListener.NativeMethodInfoPtr_RegisterOnDisconnected_Public_Abstract_Virtual_New_Void_Action_1_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBillingClientStateListener>.NativeClassPtr, 100664060);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x000026D3 File Offset: 0x000008D3
		public IBillingClientStateListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeMethodInfoPtr_RegisterOnConnected_Public_Abstract_Virtual_New_Void_Action_0;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr_RegisterOnDisconnected_Public_Abstract_Virtual_New_Void_Action_1_GoogleBillingResponseCode_0;
	}
}
