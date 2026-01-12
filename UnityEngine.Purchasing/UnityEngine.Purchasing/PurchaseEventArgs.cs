using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000022 RID: 34
	public class PurchaseEventArgs : Object
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00006FD8 File Offset: 0x000051D8
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PurchaseEventArgs(Product purchasedProduct)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PurchaseEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchasedProduct);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchaseEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000703C File Offset: 0x0000523C
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00007094 File Offset: 0x00005294
		public unsafe Product purchasedProduct
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchaseEventArgs.NativeMethodInfoPtr_get_purchasedProduct_Public_get_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Product>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchaseEventArgs.NativeMethodInfoPtr_set_purchasedProduct_Private_set_Void_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000070F0 File Offset: 0x000052F0
		// Note: this type is marked as 'beforefieldinit'.
		static PurchaseEventArgs()
		{
			Il2CppClassPointerStore<PurchaseEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "PurchaseEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PurchaseEventArgs>.NativeClassPtr);
			PurchaseEventArgs.NativeFieldInfoPtr_field_Private_Product_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchaseEventArgs>.NativeClassPtr, "<purchasedProduct>k__BackingField");
			PurchaseEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseEventArgs>.NativeClassPtr, 100663420);
			PurchaseEventArgs.NativeMethodInfoPtr_get_purchasedProduct_Public_get_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseEventArgs>.NativeClassPtr, 100663421);
			PurchaseEventArgs.NativeMethodInfoPtr_set_purchasedProduct_Private_set_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchaseEventArgs>.NativeClassPtr, 100663422);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000027B0 File Offset: 0x000009B0
		public PurchaseEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00007170 File Offset: 0x00005370
		// (set) Token: 0x06000111 RID: 273 RVA: 0x000071A4 File Offset: 0x000053A4
		public unsafe Product field_Private_Product_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchaseEventArgs.NativeFieldInfoPtr_field_Private_Product_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Product>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchaseEventArgs.NativeFieldInfoPtr_field_Private_Product_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Product_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Product_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_get_purchasedProduct_Public_get_Product_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_set_purchasedProduct_Private_set_Void_Product_0;
	}
}
