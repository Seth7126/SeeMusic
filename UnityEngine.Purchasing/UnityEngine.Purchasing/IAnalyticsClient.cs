using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000009 RID: 9
	public class IAnalyticsClient : Il2CppObjectBase
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00002B2C File Offset: 0x00000D2C
		[CallerCount(0)]
		public unsafe virtual void OnPurchaseSucceeded(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAnalyticsClient.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Abstract_Virtual_New_Void_Product_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002B90 File Offset: 0x00000D90
		[CallerCount(0)]
		public unsafe virtual void OnPurchaseFailed(Product product, PurchaseFailureDescription purchaseFailureDescription)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchaseFailureDescription);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAnalyticsClient.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002C0C File Offset: 0x00000E0C
		// Note: this type is marked as 'beforefieldinit'.
		static IAnalyticsClient()
		{
			Il2CppClassPointerStore<IAnalyticsClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "IAnalyticsClient");
			IAnalyticsClient.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Abstract_Virtual_New_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAnalyticsClient>.NativeClassPtr, 100663313);
			IAnalyticsClient.NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAnalyticsClient>.NativeClassPtr, 100663314);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000025C6 File Offset: 0x000007C6
		public IAnalyticsClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Abstract_Virtual_New_Void_Product_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Abstract_Virtual_New_Void_Product_PurchaseFailureDescription_0;
	}
}
