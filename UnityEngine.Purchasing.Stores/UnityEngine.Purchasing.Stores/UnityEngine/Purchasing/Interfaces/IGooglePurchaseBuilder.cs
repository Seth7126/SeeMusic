using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Utils;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000D9 RID: 217
	public class IGooglePurchaseBuilder : Il2CppObjectBase
	{
		// Token: 0x06000836 RID: 2102 RVA: 0x00026910 File Offset: 0x00024B10
		[CallerCount(0)]
		public unsafe virtual IEnumerable<IGooglePurchase> BuildPurchases(IEnumerable<IAndroidJavaObjectWrapper> purchases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchases);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchaseBuilder.NativeMethodInfoPtr_BuildPurchases_Public_Abstract_Virtual_New_IEnumerable_1_IGooglePurchase_IEnumerable_1_IAndroidJavaObjectWrapper_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IGooglePurchase>>(intPtr3) : null;
			}
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00026988 File Offset: 0x00024B88
		// Note: this type is marked as 'beforefieldinit'.
		static IGooglePurchaseBuilder()
		{
			Il2CppClassPointerStore<IGooglePurchaseBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IGooglePurchaseBuilder");
			IGooglePurchaseBuilder.NativeMethodInfoPtr_BuildPurchases_Public_Abstract_Virtual_New_IEnumerable_1_IGooglePurchase_IEnumerable_1_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchaseBuilder>.NativeClassPtr, 100664090);
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGooglePurchaseBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000554 RID: 1364
		private static readonly IntPtr NativeMethodInfoPtr_BuildPurchases_Public_Abstract_Virtual_New_IEnumerable_1_IGooglePurchase_IEnumerable_1_IAndroidJavaObjectWrapper_0;
	}
}
