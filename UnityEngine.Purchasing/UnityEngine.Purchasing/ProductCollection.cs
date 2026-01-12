using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200001D RID: 29
	public class ProductCollection : Object
	{
		// Token: 0x060000BA RID: 186 RVA: 0x0000567C File Offset: 0x0000387C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158292, XrefRangeEnd = 1158302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProductCollection(Il2CppReferenceArray<Product> products)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCollection.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000056E0 File Offset: 0x000038E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1158345, RefRangeEnd = 1158348, XrefRangeStart = 1158302, XrefRangeEnd = 1158345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddProducts(IEnumerable<Product> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCollection.NativeMethodInfoPtr_AddProducts_Internal_Void_IEnumerable_1_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000573C File Offset: 0x0000393C
		public unsafe HashSet<Product> set
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCollection.NativeMethodInfoPtr_get_set_Public_get_HashSet_1_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashSet<Product>>(intPtr3) : null;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00005794 File Offset: 0x00003994
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000057EC File Offset: 0x000039EC
		public unsafe Il2CppReferenceArray<Product> all
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCollection.NativeMethodInfoPtr_get_all_Public_get_Il2CppReferenceArray_1_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Product>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCollection.NativeMethodInfoPtr_set_all_Private_set_Void_Il2CppReferenceArray_1_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005848 File Offset: 0x00003A48
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1158351, RefRangeEnd = 1158358, XrefRangeStart = 1158348, XrefRangeEnd = 1158351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Product WithID(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCollection.NativeMethodInfoPtr_WithID_Public_Product_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Product>(intPtr3) : null;
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000058B8 File Offset: 0x00003AB8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1158361, RefRangeEnd = 1158377, XrefRangeStart = 1158358, XrefRangeEnd = 1158361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Product WithStoreSpecificID(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCollection.NativeMethodInfoPtr_WithStoreSpecificID_Public_Product_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Product>(intPtr3) : null;
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00005928 File Offset: 0x00003B28
		// Note: this type is marked as 'beforefieldinit'.
		static ProductCollection()
		{
			Il2CppClassPointerStore<ProductCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "ProductCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr);
			ProductCollection.NativeFieldInfoPtr_m_IdToProduct = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, "m_IdToProduct");
			ProductCollection.NativeFieldInfoPtr_m_StoreSpecificIdToProduct = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, "m_StoreSpecificIdToProduct");
			ProductCollection.NativeFieldInfoPtr_field_Private_HashSet_1_Product_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, "<set>k__BackingField");
			ProductCollection.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Product_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, "<all>k__BackingField");
			ProductCollection.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, 100663380);
			ProductCollection.NativeMethodInfoPtr_AddProducts_Internal_Void_IEnumerable_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, 100663381);
			ProductCollection.NativeMethodInfoPtr_get_set_Public_get_HashSet_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, 100663382);
			ProductCollection.NativeMethodInfoPtr_get_all_Public_get_Il2CppReferenceArray_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, 100663383);
			ProductCollection.NativeMethodInfoPtr_set_all_Private_set_Void_Il2CppReferenceArray_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, 100663384);
			ProductCollection.NativeMethodInfoPtr_WithID_Public_Product_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, 100663385);
			ProductCollection.NativeMethodInfoPtr_WithStoreSpecificID_Public_Product_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, 100663386);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000027B0 File Offset: 0x000009B0
		public ProductCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00005A34 File Offset: 0x00003C34
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00005A68 File Offset: 0x00003C68
		public unsafe Dictionary<string, Product> m_IdToProduct
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCollection.NativeFieldInfoPtr_m_IdToProduct);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Product>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCollection.NativeFieldInfoPtr_m_IdToProduct), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005A90 File Offset: 0x00003C90
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00005AC4 File Offset: 0x00003CC4
		public unsafe Dictionary<string, Product> m_StoreSpecificIdToProduct
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCollection.NativeFieldInfoPtr_m_StoreSpecificIdToProduct);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Product>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCollection.NativeFieldInfoPtr_m_StoreSpecificIdToProduct), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00005AEC File Offset: 0x00003CEC
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00005B20 File Offset: 0x00003D20
		public unsafe HashSet<Product> field_Private_HashSet_1_Product_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCollection.NativeFieldInfoPtr_field_Private_HashSet_1_Product_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<Product>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCollection.NativeFieldInfoPtr_field_Private_HashSet_1_Product_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00005B48 File Offset: 0x00003D48
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00005B7C File Offset: 0x00003D7C
		public unsafe Il2CppReferenceArray<Product> field_Private_Il2CppReferenceArray_1_Product_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCollection.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Product_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Product>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCollection.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Product_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_m_IdToProduct;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_m_StoreSpecificIdToProduct;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HashSet_1_Product_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Product_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Product_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_AddProducts_Internal_Void_IEnumerable_1_Product_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_get_set_Public_get_HashSet_1_Product_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_get_all_Public_get_Il2CppReferenceArray_1_Product_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_set_all_Private_set_Void_Il2CppReferenceArray_1_Product_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_WithID_Public_Product_String_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_WithStoreSpecificID_Public_Product_String_0;

		// Token: 0x0200001E RID: 30
		[ObfuscatedName("UnityEngine.Purchasing.ProductCollection/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique : Object
		{
			// Token: 0x060000CB RID: 203 RVA: 0x00005BA4 File Offset: 0x00003DA4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000CC RID: 204 RVA: 0x00005BF0 File Offset: 0x00003DF0
			[CallerCount(0)]
			public unsafe string _AddProducts_b__3_0(Product x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeMethodInfoPtr__AddProducts_b__3_0_Internal_String_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060000CD RID: 205 RVA: 0x00005C54 File Offset: 0x00003E54
			[CallerCount(0)]
			public unsafe string _AddProducts_b__3_1(Product x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeMethodInfoPtr__AddProducts_b__3_1_Internal_String_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060000CE RID: 206 RVA: 0x00005CB8 File Offset: 0x00003EB8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique()
			{
				Il2CppClassPointerStore<ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProductCollection>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique>.NativeClassPtr);
				ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique>.NativeClassPtr, "<>9");
				ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique>.NativeClassPtr, "<>9__3_0");
				ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeFieldInfoPtr___9__3_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique>.NativeClassPtr, "<>9__3_1");
				ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique>.NativeClassPtr, 100663388);
				ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeMethodInfoPtr__AddProducts_b__3_0_Internal_String_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique>.NativeClassPtr, 100663389);
				ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeMethodInfoPtr__AddProducts_b__3_1_Internal_String_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique>.NativeClassPtr, 100663390);
			}

			// Token: 0x060000CF RID: 207 RVA: 0x000027B0 File Offset: 0x000009B0
			public ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005D5C File Offset: 0x00003F5C
			// (set) Token: 0x060000D1 RID: 209 RVA: 0x00005D87 File Offset: 0x00003F87
			public unsafe static ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005D9C File Offset: 0x00003F9C
			// (set) Token: 0x060000D3 RID: 211 RVA: 0x00005DC7 File Offset: 0x00003FC7
			public unsafe static Func<Product, string> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Product, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000D4 RID: 212 RVA: 0x00005DDC File Offset: 0x00003FDC
			// (set) Token: 0x060000D5 RID: 213 RVA: 0x00005E07 File Offset: 0x00004007
			public unsafe static Func<Product, string> __9__3_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeFieldInfoPtr___9__3_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Product, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProductCollection.ObjectCompilerGeneratedNPrivateSealedObFu2PrStFu2PrStUnique.NativeFieldInfoPtr___9__3_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000084 RID: 132
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000085 RID: 133
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04000086 RID: 134
			private static readonly IntPtr NativeFieldInfoPtr___9__3_1;

			// Token: 0x04000087 RID: 135
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000088 RID: 136
			private static readonly IntPtr NativeMethodInfoPtr__AddProducts_b__3_0_Internal_String_Product_0;

			// Token: 0x04000089 RID: 137
			private static readonly IntPtr NativeMethodInfoPtr__AddProducts_b__3_1_Internal_String_Product_0;
		}
	}
}
