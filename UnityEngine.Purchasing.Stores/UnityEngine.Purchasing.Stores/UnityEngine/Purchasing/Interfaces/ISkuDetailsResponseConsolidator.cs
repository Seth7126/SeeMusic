using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000E2 RID: 226
	public class ISkuDetailsResponseConsolidator : Il2CppObjectBase
	{
		// Token: 0x06000859 RID: 2137 RVA: 0x0002731C File Offset: 0x0002551C
		[CallerCount(0)]
		public unsafe virtual void Consolidate(IGoogleBillingResult billingResult, IEnumerable<AndroidJavaObject> skuDetails)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(skuDetails);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISkuDetailsResponseConsolidator.NativeMethodInfoPtr_Consolidate_Public_Abstract_Virtual_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00027398 File Offset: 0x00025598
		// Note: this type is marked as 'beforefieldinit'.
		static ISkuDetailsResponseConsolidator()
		{
			Il2CppClassPointerStore<ISkuDetailsResponseConsolidator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "ISkuDetailsResponseConsolidator");
			ISkuDetailsResponseConsolidator.NativeMethodInfoPtr_Consolidate_Public_Abstract_Virtual_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISkuDetailsResponseConsolidator>.NativeClassPtr, 100664107);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x000026D3 File Offset: 0x000008D3
		public ISkuDetailsResponseConsolidator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000565 RID: 1381
		private static readonly IntPtr NativeMethodInfoPtr_Consolidate_Public_Abstract_Virtual_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0;
	}
}
