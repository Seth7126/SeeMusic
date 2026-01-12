using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing.Extension
{
	// Token: 0x0200004D RID: 77
	public class ICatalogProvider : Il2CppObjectBase
	{
		// Token: 0x0600026C RID: 620 RVA: 0x0000D3E0 File Offset: 0x0000B5E0
		[CallerCount(0)]
		public unsafe virtual void FetchProducts(Action<HashSet<ProductDefinition>> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICatalogProvider.NativeMethodInfoPtr_FetchProducts_Public_Abstract_Virtual_New_Void_Action_1_HashSet_1_ProductDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000D444 File Offset: 0x0000B644
		// Note: this type is marked as 'beforefieldinit'.
		static ICatalogProvider()
		{
			Il2CppClassPointerStore<ICatalogProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Extension", "ICatalogProvider");
			ICatalogProvider.NativeMethodInfoPtr_FetchProducts_Public_Abstract_Virtual_New_Void_Action_1_HashSet_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICatalogProvider>.NativeClassPtr, 100663543);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000025C6 File Offset: 0x000007C6
		public ICatalogProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeMethodInfoPtr_FetchProducts_Public_Abstract_Virtual_New_Void_Action_1_HashSet_1_ProductDefinition_0;
	}
}
