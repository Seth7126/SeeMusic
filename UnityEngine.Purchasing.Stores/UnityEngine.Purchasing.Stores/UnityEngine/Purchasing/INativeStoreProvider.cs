using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000087 RID: 135
	public class INativeStoreProvider : Il2CppObjectBase
	{
		// Token: 0x0600051D RID: 1309 RVA: 0x00018AE8 File Offset: 0x00016CE8
		[CallerCount(0)]
		public unsafe virtual INativeStore GetAndroidStore(IUnityCallback callback, AppStore store, IPurchasingBinder binder, IUtil util)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref store;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), INativeStoreProvider.NativeMethodInfoPtr_GetAndroidStore_Public_Abstract_Virtual_New_INativeStore_IUnityCallback_AppStore_IPurchasingBinder_IUtil_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<INativeStore>(intPtr3) : null;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00018BA4 File Offset: 0x00016DA4
		[CallerCount(0)]
		public unsafe virtual INativeAppleStore GetStorekit(IUnityCallback callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), INativeStoreProvider.NativeMethodInfoPtr_GetStorekit_Public_Abstract_Virtual_New_INativeAppleStore_IUnityCallback_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<INativeAppleStore>(intPtr3) : null;
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00018C1C File Offset: 0x00016E1C
		// Note: this type is marked as 'beforefieldinit'.
		static INativeStoreProvider()
		{
			Il2CppClassPointerStore<INativeStoreProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "INativeStoreProvider");
			INativeStoreProvider.NativeMethodInfoPtr_GetAndroidStore_Public_Abstract_Virtual_New_INativeStore_IUnityCallback_AppStore_IPurchasingBinder_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INativeStoreProvider>.NativeClassPtr, 100663772);
			INativeStoreProvider.NativeMethodInfoPtr_GetStorekit_Public_Abstract_Virtual_New_INativeAppleStore_IUnityCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INativeStoreProvider>.NativeClassPtr, 100663773);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x000026D3 File Offset: 0x000008D3
		public INativeStoreProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_GetAndroidStore_Public_Abstract_Virtual_New_INativeStore_IUnityCallback_AppStore_IPurchasingBinder_IUtil_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_GetStorekit_Public_Abstract_Virtual_New_INativeAppleStore_IUnityCallback_0;
	}
}
