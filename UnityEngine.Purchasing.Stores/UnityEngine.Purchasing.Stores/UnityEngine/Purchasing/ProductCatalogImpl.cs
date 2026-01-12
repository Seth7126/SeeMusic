using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000A7 RID: 167
	public class ProductCatalogImpl : Object
	{
		// Token: 0x06000665 RID: 1637 RVA: 0x0001E400 File Offset: 0x0001C600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067792, XrefRangeEnd = 1067814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ProductCatalog LoadDefaultCatalog()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalogImpl.NativeMethodInfoPtr_LoadDefaultCatalog_Public_Virtual_Final_New_ProductCatalog_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductCatalog>(intPtr3) : null;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001E458 File Offset: 0x0001C658
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProductCatalogImpl()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProductCatalogImpl>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalogImpl.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001E4A4 File Offset: 0x0001C6A4
		// Note: this type is marked as 'beforefieldinit'.
		static ProductCatalogImpl()
		{
			Il2CppClassPointerStore<ProductCatalogImpl>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ProductCatalogImpl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProductCatalogImpl>.NativeClassPtr);
			ProductCatalogImpl.NativeMethodInfoPtr_LoadDefaultCatalog_Public_Virtual_Final_New_ProductCatalog_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalogImpl>.NativeClassPtr, 100663891);
			ProductCatalogImpl.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalogImpl>.NativeClassPtr, 100663892);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00002510 File Offset: 0x00000710
		public ProductCatalogImpl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeMethodInfoPtr_LoadDefaultCatalog_Public_Virtual_Final_New_ProductCatalog_0;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
