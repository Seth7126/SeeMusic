using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000FA RID: 250
	public class ProductDescriptionQuery : Object
	{
		// Token: 0x06000901 RID: 2305 RVA: 0x0002A2E4 File Offset: 0x000284E4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 602317, RefRangeEnd = 602327, XrefRangeStart = 602317, XrefRangeEnd = 602327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProductDescriptionQuery(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onProductsReceived, Action<GoogleRetrieveProductsFailureReason, GoogleBillingResponseCode> onRetrieveProductsFailed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProductDescriptionQuery>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onProductsReceived);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onRetrieveProductsFailed);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductDescriptionQuery.NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0002A378 File Offset: 0x00028578
		// Note: this type is marked as 'beforefieldinit'.
		static ProductDescriptionQuery()
		{
			Il2CppClassPointerStore<ProductDescriptionQuery>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Models", "ProductDescriptionQuery");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProductDescriptionQuery>.NativeClassPtr);
			ProductDescriptionQuery.NativeFieldInfoPtr_products = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductDescriptionQuery>.NativeClassPtr, "products");
			ProductDescriptionQuery.NativeFieldInfoPtr_onProductsReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductDescriptionQuery>.NativeClassPtr, "onProductsReceived");
			ProductDescriptionQuery.NativeFieldInfoPtr_onRetrieveProductsFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductDescriptionQuery>.NativeClassPtr, "onRetrieveProductsFailed");
			ProductDescriptionQuery.NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductDescriptionQuery>.NativeClassPtr, 100664182);
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00002510 File Offset: 0x00000710
		public ProductDescriptionQuery(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x0002A3F8 File Offset: 0x000285F8
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x0002A42C File Offset: 0x0002862C
		public unsafe ReadOnlyCollection<ProductDefinition> products
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductDescriptionQuery.NativeFieldInfoPtr_products);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ProductDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductDescriptionQuery.NativeFieldInfoPtr_products), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x0002A454 File Offset: 0x00028654
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x0002A488 File Offset: 0x00028688
		public unsafe Action<List<ProductDescription>> onProductsReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductDescriptionQuery.NativeFieldInfoPtr_onProductsReceived);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<ProductDescription>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductDescriptionQuery.NativeFieldInfoPtr_onProductsReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0002A4B0 File Offset: 0x000286B0
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x0002A4E4 File Offset: 0x000286E4
		public unsafe Action<GoogleRetrieveProductsFailureReason, GoogleBillingResponseCode> onRetrieveProductsFailed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductDescriptionQuery.NativeFieldInfoPtr_onRetrieveProductsFailed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GoogleRetrieveProductsFailureReason, GoogleBillingResponseCode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductDescriptionQuery.NativeFieldInfoPtr_onRetrieveProductsFailed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeFieldInfoPtr_products;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeFieldInfoPtr_onProductsReceived;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeFieldInfoPtr_onRetrieveProductsFailed;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0;
	}
}
