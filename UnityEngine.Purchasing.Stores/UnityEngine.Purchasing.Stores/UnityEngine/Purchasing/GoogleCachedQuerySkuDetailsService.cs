using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200000D RID: 13
	public class GoogleCachedQuerySkuDetailsService : Object
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00002BA0 File Offset: 0x00000DA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061802, XrefRangeEnd = 1061806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerable<AndroidJavaObject> GetCachedQueriedSkus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Virtual_Final_New_IEnumerable_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<AndroidJavaObject>>(intPtr3) : null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061806, XrefRangeEnd = 1061810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject GetCachedQueriedSku(string sku)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSku_Private_AndroidJavaObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002C68 File Offset: 0x00000E68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061810, XrefRangeEnd = 1061820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<AndroidJavaObject> GetCachedQueriedSkus(IEnumerable<string> skus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSkus_Private_IEnumerable_1_AndroidJavaObject_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<AndroidJavaObject>>(intPtr3) : null;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002CD8 File Offset: 0x00000ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061820, XrefRangeEnd = 1061848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerable<AndroidJavaObject> GetCachedQueriedSkus(IEnumerable<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Virtual_Final_New_IEnumerable_1_AndroidJavaObject_IEnumerable_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<AndroidJavaObject>>(intPtr3) : null;
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002D48 File Offset: 0x00000F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061848, XrefRangeEnd = 1061852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(string sku)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_Contains_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002DB0 File Offset: 0x00000FB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061852, XrefRangeEnd = 1061856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Contains(ProductDefinition products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002E18 File Offset: 0x00001018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061856, XrefRangeEnd = 1061884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddCachedQueriedSkus(IEnumerable<AndroidJavaObject> queriedSkus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(queriedSkus);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_AddCachedQueriedSkus_Public_Virtual_Final_New_Void_IEnumerable_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002E74 File Offset: 0x00001074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061884, XrefRangeEnd = 1061893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GoogleCachedQuerySkuDetailsService()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002EC0 File Offset: 0x000010C0
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleCachedQuerySkuDetailsService()
		{
			Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GoogleCachedQuerySkuDetailsService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr);
			GoogleCachedQuerySkuDetailsService.NativeFieldInfoPtr_m_CachedQueriedSkus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr, "m_CachedQueriedSkus");
			GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Virtual_Final_New_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663314);
			GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSku_Private_AndroidJavaObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663315);
			GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSkus_Private_IEnumerable_1_AndroidJavaObject_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663316);
			GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Virtual_Final_New_IEnumerable_1_AndroidJavaObject_IEnumerable_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663317);
			GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_Contains_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663318);
			GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663319);
			GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr_AddCachedQueriedSkus_Public_Virtual_Final_New_Void_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663320);
			GoogleCachedQuerySkuDetailsService.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr, 100663321);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002510 File Offset: 0x00000710
		public GoogleCachedQuerySkuDetailsService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002FA4 File Offset: 0x000011A4
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002FD8 File Offset: 0x000011D8
		public unsafe Dictionary<string, AndroidJavaObject> m_CachedQueriedSkus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleCachedQuerySkuDetailsService.NativeFieldInfoPtr_m_CachedQueriedSkus);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, AndroidJavaObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleCachedQuerySkuDetailsService.NativeFieldInfoPtr_m_CachedQueriedSkus), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedQueriedSkus;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Virtual_Final_New_IEnumerable_1_AndroidJavaObject_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedQueriedSku_Private_AndroidJavaObject_String_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedQueriedSkus_Private_IEnumerable_1_AndroidJavaObject_IEnumerable_1_String_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedQueriedSkus_Public_Virtual_Final_New_IEnumerable_1_AndroidJavaObject_IEnumerable_1_ProductDefinition_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Private_Boolean_String_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Virtual_Final_New_Boolean_ProductDefinition_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_AddCachedQueriedSkus_Public_Virtual_Final_New_Void_IEnumerable_1_AndroidJavaObject_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("UnityEngine.Purchasing.GoogleCachedQuerySkuDetailsService/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique : Object
		{
			// Token: 0x0600003C RID: 60 RVA: 0x00003000 File Offset: 0x00001200
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600003D RID: 61 RVA: 0x0000304C File Offset: 0x0000124C
			[CallerCount(0)]
			public unsafe string _GetCachedQueriedSkus_b__4_0(ProductDefinition product)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeMethodInfoPtr__GetCachedQueriedSkus_b__4_0_Internal_String_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600003E RID: 62 RVA: 0x000030B0 File Offset: 0x000012B0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique()
			{
				Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr);
				GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr, "<>9");
				GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr, "<>9__4_0");
				GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr, 100663323);
				GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeMethodInfoPtr__GetCachedQueriedSkus_b__4_0_Internal_String_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>.NativeClassPtr, 100663324);
			}

			// Token: 0x0600003F RID: 63 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000040 RID: 64 RVA: 0x0000312C File Offset: 0x0000132C
			// (set) Token: 0x06000041 RID: 65 RVA: 0x00003157 File Offset: 0x00001357
			public unsafe static GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x06000042 RID: 66 RVA: 0x0000316C File Offset: 0x0000136C
			// (set) Token: 0x06000043 RID: 67 RVA: 0x00003197 File Offset: 0x00001397
			public unsafe static Func<ProductDefinition, string> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProductDefinition, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GoogleCachedQuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2PrStUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400001F RID: 31
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000020 RID: 32
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x04000021 RID: 33
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000022 RID: 34
			private static readonly IntPtr NativeMethodInfoPtr__GetCachedQueriedSkus_b__4_0_Internal_String_ProductDefinition_0;
		}
	}
}
