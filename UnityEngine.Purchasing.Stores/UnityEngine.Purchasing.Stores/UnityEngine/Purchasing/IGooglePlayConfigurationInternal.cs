using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000044 RID: 68
	public class IGooglePlayConfigurationInternal : Il2CppObjectBase
	{
		// Token: 0x060002C1 RID: 705 RVA: 0x0000E2EC File Offset: 0x0000C4EC
		[CallerCount(0)]
		public unsafe virtual void NotifyInitializationConnectionFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayConfigurationInternal.NativeMethodInfoPtr_NotifyInitializationConnectionFailed_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000E33C File Offset: 0x0000C53C
		[CallerCount(0)]
		public unsafe virtual void NotifyDeferredPurchase(IStoreCallback storeCallback, IGooglePurchase purchase, string receipt, string transactionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchase);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayConfigurationInternal.NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Abstract_Virtual_New_Void_IStoreCallback_IGooglePurchase_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000E3E8 File Offset: 0x0000C5E8
		[CallerCount(0)]
		public unsafe virtual void NotifyDeferredProrationUpgradeDowngradeSubscription(IStoreCallback storeCallback, string productId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(productId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayConfigurationInternal.NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Abstract_Virtual_New_Void_IStoreCallback_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000E464 File Offset: 0x0000C664
		[CallerCount(0)]
		public unsafe virtual bool IsFetchPurchasesAtInitializeSkipped()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayConfigurationInternal.NativeMethodInfoPtr_IsFetchPurchasesAtInitializeSkipped_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000E4C0 File Offset: 0x0000C6C0
		[CallerCount(0)]
		public unsafe virtual bool DoesRetrievePurchasesExcludeDeferred()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayConfigurationInternal.NativeMethodInfoPtr_DoesRetrievePurchasesExcludeDeferred_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000E51C File Offset: 0x0000C71C
		[CallerCount(0)]
		public unsafe virtual void NotifyQueryProductDetailsFailed(int retryCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref retryCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayConfigurationInternal.NativeMethodInfoPtr_NotifyQueryProductDetailsFailed_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000E57C File Offset: 0x0000C77C
		// Note: this type is marked as 'beforefieldinit'.
		static IGooglePlayConfigurationInternal()
		{
			Il2CppClassPointerStore<IGooglePlayConfigurationInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "IGooglePlayConfigurationInternal");
			IGooglePlayConfigurationInternal.NativeMethodInfoPtr_NotifyInitializationConnectionFailed_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayConfigurationInternal>.NativeClassPtr, 100663531);
			IGooglePlayConfigurationInternal.NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Abstract_Virtual_New_Void_IStoreCallback_IGooglePurchase_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayConfigurationInternal>.NativeClassPtr, 100663532);
			IGooglePlayConfigurationInternal.NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Abstract_Virtual_New_Void_IStoreCallback_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayConfigurationInternal>.NativeClassPtr, 100663533);
			IGooglePlayConfigurationInternal.NativeMethodInfoPtr_IsFetchPurchasesAtInitializeSkipped_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayConfigurationInternal>.NativeClassPtr, 100663534);
			IGooglePlayConfigurationInternal.NativeMethodInfoPtr_DoesRetrievePurchasesExcludeDeferred_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayConfigurationInternal>.NativeClassPtr, 100663535);
			IGooglePlayConfigurationInternal.NativeMethodInfoPtr_NotifyQueryProductDetailsFailed_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayConfigurationInternal>.NativeClassPtr, 100663536);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGooglePlayConfigurationInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_NotifyInitializationConnectionFailed_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Abstract_Virtual_New_Void_IStoreCallback_IGooglePurchase_String_String_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Abstract_Virtual_New_Void_IStoreCallback_String_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_IsFetchPurchasesAtInitializeSkipped_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_DoesRetrievePurchasesExcludeDeferred_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_NotifyQueryProductDetailsFailed_Public_Abstract_Virtual_New_Void_Int32_0;
	}
}
