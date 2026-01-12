using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000049 RID: 73
	public class IGooglePlayStorePurchaseService : Il2CppObjectBase
	{
		// Token: 0x060002DA RID: 730 RVA: 0x0000EAFC File Offset: 0x0000CCFC
		[CallerCount(0)]
		public unsafe virtual void Purchase(ProductDefinition product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePlayStorePurchaseService.NativeMethodInfoPtr_Purchase_Public_Abstract_Virtual_New_Void_ProductDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000EB60 File Offset: 0x0000CD60
		// Note: this type is marked as 'beforefieldinit'.
		static IGooglePlayStorePurchaseService()
		{
			Il2CppClassPointerStore<IGooglePlayStorePurchaseService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "IGooglePlayStorePurchaseService");
			IGooglePlayStorePurchaseService.NativeMethodInfoPtr_Purchase_Public_Abstract_Virtual_New_Void_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePlayStorePurchaseService>.NativeClassPtr, 100663546);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGooglePlayStorePurchaseService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Abstract_Virtual_New_Void_ProductDefinition_0;
	}
}
