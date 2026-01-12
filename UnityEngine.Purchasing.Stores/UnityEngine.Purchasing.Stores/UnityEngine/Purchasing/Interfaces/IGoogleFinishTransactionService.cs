using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000D4 RID: 212
	public class IGoogleFinishTransactionService : Il2CppObjectBase
	{
		// Token: 0x06000816 RID: 2070 RVA: 0x00025DEC File Offset: 0x00023FEC
		[CallerCount(0)]
		public unsafe virtual void FinishTransaction(ProductDefinition product, string purchaseToken, Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onTransactionFinished);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleFinishTransactionService.NativeMethodInfoPtr_FinishTransaction_Public_Abstract_Virtual_New_Void_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00025E80 File Offset: 0x00024080
		// Note: this type is marked as 'beforefieldinit'.
		static IGoogleFinishTransactionService()
		{
			Il2CppClassPointerStore<IGoogleFinishTransactionService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IGoogleFinishTransactionService");
			IGoogleFinishTransactionService.NativeMethodInfoPtr_FinishTransaction_Public_Abstract_Virtual_New_Void_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleFinishTransactionService>.NativeClassPtr, 100664068);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGoogleFinishTransactionService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400053E RID: 1342
		private static readonly IntPtr NativeMethodInfoPtr_FinishTransaction_Public_Abstract_Virtual_New_Void_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0;
	}
}
