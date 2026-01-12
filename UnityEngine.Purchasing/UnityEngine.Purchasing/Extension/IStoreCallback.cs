using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing.Extension
{
	// Token: 0x02000053 RID: 83
	public class IStoreCallback : Il2CppObjectBase
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000DA10 File Offset: 0x0000BC10
		public unsafe virtual ProductCollection products
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreCallback.NativeMethodInfoPtr_get_products_Public_Abstract_Virtual_New_get_ProductCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000DA74 File Offset: 0x0000BC74
		[CallerCount(0)]
		public unsafe virtual void OnSetupFailed(InitializationFailureReason reason, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref reason;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreCallback.NativeMethodInfoPtr_OnSetupFailed_Public_Abstract_Virtual_New_Void_InitializationFailureReason_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000DAEC File Offset: 0x0000BCEC
		[CallerCount(0)]
		public unsafe virtual void OnProductsRetrieved(List<ProductDescription> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreCallback.NativeMethodInfoPtr_OnProductsRetrieved_Public_Abstract_Virtual_New_Void_List_1_ProductDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000DB50 File Offset: 0x0000BD50
		[CallerCount(0)]
		public unsafe virtual void OnPurchaseSucceeded(string storeSpecificId, string receipt, string transactionIdentifier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(storeSpecificId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionIdentifier);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreCallback.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Abstract_Virtual_New_Void_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000DBE4 File Offset: 0x0000BDE4
		[CallerCount(0)]
		public unsafe virtual void OnAllPurchasesRetrieved(List<Product> purchasedProducts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchasedProducts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreCallback.NativeMethodInfoPtr_OnAllPurchasesRetrieved_Public_Abstract_Virtual_New_Void_List_1_Product_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000DC48 File Offset: 0x0000BE48
		[CallerCount(0)]
		public unsafe virtual void OnPurchaseFailed(PurchaseFailureDescription desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IStoreCallback.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_PurchaseFailureDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000DCAC File Offset: 0x0000BEAC
		// Note: this type is marked as 'beforefieldinit'.
		static IStoreCallback()
		{
			Il2CppClassPointerStore<IStoreCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Extension", "IStoreCallback");
			IStoreCallback.NativeMethodInfoPtr_get_products_Public_Abstract_Virtual_New_get_ProductCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreCallback>.NativeClassPtr, 100663552);
			IStoreCallback.NativeMethodInfoPtr_OnSetupFailed_Public_Abstract_Virtual_New_Void_InitializationFailureReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreCallback>.NativeClassPtr, 100663553);
			IStoreCallback.NativeMethodInfoPtr_OnProductsRetrieved_Public_Abstract_Virtual_New_Void_List_1_ProductDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreCallback>.NativeClassPtr, 100663554);
			IStoreCallback.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Abstract_Virtual_New_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreCallback>.NativeClassPtr, 100663555);
			IStoreCallback.NativeMethodInfoPtr_OnAllPurchasesRetrieved_Public_Abstract_Virtual_New_Void_List_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreCallback>.NativeClassPtr, 100663556);
			IStoreCallback.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IStoreCallback>.NativeClassPtr, 100663557);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x000025C6 File Offset: 0x000007C6
		public IStoreCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_get_products_Public_Abstract_Virtual_New_get_ProductCollection_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_OnSetupFailed_Public_Abstract_Virtual_New_Void_InitializationFailureReason_String_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_OnProductsRetrieved_Public_Abstract_Virtual_New_Void_List_1_ProductDescription_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Abstract_Virtual_New_Void_String_String_String_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_OnAllPurchasesRetrieved_Public_Abstract_Virtual_New_Void_List_1_Product_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_PurchaseFailureDescription_0;
	}
}
