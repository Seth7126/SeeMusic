using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000A6 RID: 166
	public class IProductCatalogImpl : Il2CppObjectBase
	{
		// Token: 0x06000662 RID: 1634 RVA: 0x0001E370 File Offset: 0x0001C570
		[CallerCount(0)]
		public unsafe virtual ProductCatalog LoadDefaultCatalog()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IProductCatalogImpl.NativeMethodInfoPtr_LoadDefaultCatalog_Public_Abstract_Virtual_New_ProductCatalog_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductCatalog>(intPtr3) : null;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0001E3D1 File Offset: 0x0001C5D1
		// Note: this type is marked as 'beforefieldinit'.
		static IProductCatalogImpl()
		{
			Il2CppClassPointerStore<IProductCatalogImpl>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "IProductCatalogImpl");
			IProductCatalogImpl.NativeMethodInfoPtr_LoadDefaultCatalog_Public_Abstract_Virtual_New_ProductCatalog_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IProductCatalogImpl>.NativeClassPtr, 100663890);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x000026D3 File Offset: 0x000008D3
		public IProductCatalogImpl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_LoadDefaultCatalog_Public_Abstract_Virtual_New_ProductCatalog_0;
	}
}
