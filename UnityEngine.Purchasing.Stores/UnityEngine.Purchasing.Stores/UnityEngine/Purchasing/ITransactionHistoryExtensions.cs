using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000BA RID: 186
	public class ITransactionHistoryExtensions : Il2CppObjectBase
	{
		// Token: 0x06000728 RID: 1832 RVA: 0x00021AD8 File Offset: 0x0001FCD8
		[CallerCount(0)]
		public unsafe virtual PurchaseFailureDescription GetLastPurchaseFailureDescription()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITransactionHistoryExtensions.NativeMethodInfoPtr_GetLastPurchaseFailureDescription_Public_Abstract_Virtual_New_PurchaseFailureDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PurchaseFailureDescription>(intPtr3) : null;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00021B3C File Offset: 0x0001FD3C
		[CallerCount(0)]
		public unsafe virtual StoreSpecificPurchaseErrorCode GetLastStoreSpecificPurchaseErrorCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITransactionHistoryExtensions.NativeMethodInfoPtr_GetLastStoreSpecificPurchaseErrorCode_Public_Abstract_Virtual_New_StoreSpecificPurchaseErrorCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00021B98 File Offset: 0x0001FD98
		// Note: this type is marked as 'beforefieldinit'.
		static ITransactionHistoryExtensions()
		{
			Il2CppClassPointerStore<ITransactionHistoryExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ITransactionHistoryExtensions");
			ITransactionHistoryExtensions.NativeMethodInfoPtr_GetLastPurchaseFailureDescription_Public_Abstract_Virtual_New_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITransactionHistoryExtensions>.NativeClassPtr, 100663968);
			ITransactionHistoryExtensions.NativeMethodInfoPtr_GetLastStoreSpecificPurchaseErrorCode_Public_Abstract_Virtual_New_StoreSpecificPurchaseErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITransactionHistoryExtensions>.NativeClassPtr, 100663969);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x000026D3 File Offset: 0x000008D3
		public ITransactionHistoryExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004AA RID: 1194
		private static readonly IntPtr NativeMethodInfoPtr_GetLastPurchaseFailureDescription_Public_Abstract_Virtual_New_PurchaseFailureDescription_0;

		// Token: 0x040004AB RID: 1195
		private static readonly IntPtr NativeMethodInfoPtr_GetLastStoreSpecificPurchaseErrorCode_Public_Abstract_Virtual_New_StoreSpecificPurchaseErrorCode_0;
	}
}
