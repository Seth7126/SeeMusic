using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000DA RID: 218
	public class IGooglePurchaseCallback : Il2CppObjectBase
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x000269B8 File Offset: 0x00024BB8
		[CallerCount(0)]
		public unsafe virtual void SetStoreCallback(IStoreCallback storeCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchaseCallback.NativeMethodInfoPtr_SetStoreCallback_Public_Abstract_Virtual_New_Void_IStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00026A1C File Offset: 0x00024C1C
		[CallerCount(0)]
		public unsafe virtual void SetStoreConfiguration(IGooglePlayConfigurationInternal configuration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(configuration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchaseCallback.NativeMethodInfoPtr_SetStoreConfiguration_Public_Abstract_Virtual_New_Void_IGooglePlayConfigurationInternal_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00026A80 File Offset: 0x00024C80
		[CallerCount(0)]
		public unsafe virtual void OnPurchaseSuccessful(IGooglePurchase purchase, string receipt, string purchaseToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchaseCallback.NativeMethodInfoPtr_OnPurchaseSuccessful_Public_Abstract_Virtual_New_Void_IGooglePurchase_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00026B14 File Offset: 0x00024D14
		[CallerCount(0)]
		public unsafe virtual void OnPurchaseFailed(PurchaseFailureDescription purchaseFailureDescription)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchaseFailureDescription);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchaseCallback.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_PurchaseFailureDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00026B78 File Offset: 0x00024D78
		[CallerCount(0)]
		public unsafe virtual void NotifyDeferredPurchase(IGooglePurchase purchase, string receipt, string purchaseToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchaseCallback.NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Abstract_Virtual_New_Void_IGooglePurchase_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00026C0C File Offset: 0x00024E0C
		[CallerCount(0)]
		public unsafe virtual void NotifyDeferredProrationUpgradeDowngradeSubscription(string sku)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchaseCallback.NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00026C70 File Offset: 0x00024E70
		// Note: this type is marked as 'beforefieldinit'.
		static IGooglePurchaseCallback()
		{
			Il2CppClassPointerStore<IGooglePurchaseCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IGooglePurchaseCallback");
			IGooglePurchaseCallback.NativeMethodInfoPtr_SetStoreCallback_Public_Abstract_Virtual_New_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchaseCallback>.NativeClassPtr, 100664091);
			IGooglePurchaseCallback.NativeMethodInfoPtr_SetStoreConfiguration_Public_Abstract_Virtual_New_Void_IGooglePlayConfigurationInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchaseCallback>.NativeClassPtr, 100664092);
			IGooglePurchaseCallback.NativeMethodInfoPtr_OnPurchaseSuccessful_Public_Abstract_Virtual_New_Void_IGooglePurchase_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchaseCallback>.NativeClassPtr, 100664093);
			IGooglePurchaseCallback.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchaseCallback>.NativeClassPtr, 100664094);
			IGooglePurchaseCallback.NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Abstract_Virtual_New_Void_IGooglePurchase_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchaseCallback>.NativeClassPtr, 100664095);
			IGooglePurchaseCallback.NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchaseCallback>.NativeClassPtr, 100664096);
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGooglePurchaseCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000555 RID: 1365
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreCallback_Public_Abstract_Virtual_New_Void_IStoreCallback_0;

		// Token: 0x04000556 RID: 1366
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreConfiguration_Public_Abstract_Virtual_New_Void_IGooglePlayConfigurationInternal_0;

		// Token: 0x04000557 RID: 1367
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseSuccessful_Public_Abstract_Virtual_New_Void_IGooglePurchase_String_String_0;

		// Token: 0x04000558 RID: 1368
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_PurchaseFailureDescription_0;

		// Token: 0x04000559 RID: 1369
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Abstract_Virtual_New_Void_IGooglePurchase_String_String_0;

		// Token: 0x0400055A RID: 1370
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Abstract_Virtual_New_Void_String_0;
	}
}
