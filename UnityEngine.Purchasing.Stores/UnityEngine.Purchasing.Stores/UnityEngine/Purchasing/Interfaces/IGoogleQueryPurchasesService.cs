using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading.Tasks;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000DE RID: 222
	public class IGoogleQueryPurchasesService : Il2CppObjectBase
	{
		// Token: 0x0600084A RID: 2122 RVA: 0x00026EFC File Offset: 0x000250FC
		[CallerCount(0)]
		public unsafe virtual Task<List<IGooglePurchase>> QueryPurchases()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleQueryPurchasesService.NativeMethodInfoPtr_QueryPurchases_Public_Abstract_Virtual_New_Task_1_List_1_IGooglePurchase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<List<IGooglePurchase>>>(intPtr3) : null;
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00026F5D File Offset: 0x0002515D
		// Note: this type is marked as 'beforefieldinit'.
		static IGoogleQueryPurchasesService()
		{
			Il2CppClassPointerStore<IGoogleQueryPurchasesService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IGoogleQueryPurchasesService");
			IGoogleQueryPurchasesService.NativeMethodInfoPtr_QueryPurchases_Public_Abstract_Virtual_New_Task_1_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleQueryPurchasesService>.NativeClassPtr, 100664100);
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGoogleQueryPurchasesService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400055E RID: 1374
		private static readonly IntPtr NativeMethodInfoPtr_QueryPurchases_Public_Abstract_Virtual_New_Task_1_List_1_IGooglePurchase_0;
	}
}
