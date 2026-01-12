using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000047 RID: 71
	public class IGoogleFetchPurchases : Il2CppObjectBase
	{
		// Token: 0x060002D1 RID: 721 RVA: 0x0000E850 File Offset: 0x0000CA50
		[CallerCount(0)]
		public unsafe virtual void SetStoreCallback(IStoreCallback storeCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleFetchPurchases.NativeMethodInfoPtr_SetStoreCallback_Public_Abstract_Virtual_New_Void_IStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000E8B4 File Offset: 0x0000CAB4
		[CallerCount(0)]
		public unsafe virtual void FetchPurchases()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleFetchPurchases.NativeMethodInfoPtr_FetchPurchases_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000E904 File Offset: 0x0000CB04
		[CallerCount(0)]
		public unsafe virtual void FetchPurchases(Action<List<Product>> onQueryPurchaseSucceed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onQueryPurchaseSucceed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleFetchPurchases.NativeMethodInfoPtr_FetchPurchases_Public_Abstract_Virtual_New_Void_Action_1_List_1_Product_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000E968 File Offset: 0x0000CB68
		// Note: this type is marked as 'beforefieldinit'.
		static IGoogleFetchPurchases()
		{
			Il2CppClassPointerStore<IGoogleFetchPurchases>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "IGoogleFetchPurchases");
			IGoogleFetchPurchases.NativeMethodInfoPtr_SetStoreCallback_Public_Abstract_Virtual_New_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleFetchPurchases>.NativeClassPtr, 100663541);
			IGoogleFetchPurchases.NativeMethodInfoPtr_FetchPurchases_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleFetchPurchases>.NativeClassPtr, 100663542);
			IGoogleFetchPurchases.NativeMethodInfoPtr_FetchPurchases_Public_Abstract_Virtual_New_Void_Action_1_List_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleFetchPurchases>.NativeClassPtr, 100663543);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGoogleFetchPurchases(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreCallback_Public_Abstract_Virtual_New_Void_IStoreCallback_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_FetchPurchases_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_FetchPurchases_Public_Abstract_Virtual_New_Void_Action_1_List_1_Product_0;
	}
}
