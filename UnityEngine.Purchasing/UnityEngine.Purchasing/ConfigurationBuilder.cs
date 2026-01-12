using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200000C RID: 12
	public class ConfigurationBuilder : Object
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00003348 File Offset: 0x00001548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158052, XrefRangeEnd = 1158062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfigurationBuilder(PurchasingFactory factory)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(factory);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationBuilder.NativeMethodInfoPtr__ctor_Internal_Void_PurchasingFactory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000033AC File Offset: 0x000015AC
		public unsafe bool useCatalogProvider
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationBuilder.NativeMethodInfoPtr_get_useCatalogProvider_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000033FC File Offset: 0x000015FC
		public unsafe HashSet<ProductDefinition> products
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationBuilder.NativeMethodInfoPtr_get_products_Public_get_HashSet_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashSet<ProductDefinition>>(intPtr3) : null;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003454 File Offset: 0x00001654
		public unsafe PurchasingFactory factory
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationBuilder.NativeMethodInfoPtr_get_factory_Internal_get_PurchasingFactory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PurchasingFactory>(intPtr3) : null;
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000034AC File Offset: 0x000016AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158062, XrefRangeEnd = 1158063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Configure<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationBuilder.MethodInfoStoreGeneric_Configure_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000034FC File Offset: 0x000016FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158079, RefRangeEnd = 1158080, XrefRangeStart = 1158063, XrefRangeEnd = 1158079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConfigurationBuilder Instance(IPurchasingModule first, Il2CppReferenceArray<IPurchasingModule> rest = null)
		{
			if (rest == null)
			{
				rest = new Il2CppReferenceArray<IPurchasingModule>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationBuilder.NativeMethodInfoPtr_Instance_Public_Static_ConfigurationBuilder_IPurchasingModule_Il2CppReferenceArray_1_IPurchasingModule_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConfigurationBuilder>(intPtr3) : null;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003588 File Offset: 0x00001788
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158099, RefRangeEnd = 1158100, XrefRangeStart = 1158080, XrefRangeEnd = 1158099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfigurationBuilder AddProduct(string id, ProductType type, IDs storeIDs, IEnumerable<PayoutDefinition> payouts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(storeIDs);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(payouts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigurationBuilder.NativeMethodInfoPtr_AddProduct_Public_ConfigurationBuilder_String_ProductType_IDs_IEnumerable_1_PayoutDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConfigurationBuilder>(intPtr3) : null;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003638 File Offset: 0x00001838
		public static ConfigurationBuilder Instance(IPurchasingModule first, params IPurchasingModule[] rest)
		{
			return ConfigurationBuilder.Instance(first, new Il2CppReferenceArray<IPurchasingModule>(rest));
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000364C File Offset: 0x0000184C
		// Note: this type is marked as 'beforefieldinit'.
		static ConfigurationBuilder()
		{
			Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "ConfigurationBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr);
			ConfigurationBuilder.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr, "<useCatalogProvider>k__BackingField");
			ConfigurationBuilder.NativeFieldInfoPtr_field_Private_HashSet_1_ProductDefinition_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr, "<products>k__BackingField");
			ConfigurationBuilder.NativeFieldInfoPtr_field_Private_PurchasingFactory_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr, "<factory>k__BackingField");
			ConfigurationBuilder.NativeMethodInfoPtr__ctor_Internal_Void_PurchasingFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr, 100663325);
			ConfigurationBuilder.NativeMethodInfoPtr_get_useCatalogProvider_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr, 100663326);
			ConfigurationBuilder.NativeMethodInfoPtr_get_products_Public_get_HashSet_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr, 100663327);
			ConfigurationBuilder.NativeMethodInfoPtr_get_factory_Internal_get_PurchasingFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr, 100663328);
			ConfigurationBuilder.NativeMethodInfoPtr_Configure_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr, 100663329);
			ConfigurationBuilder.NativeMethodInfoPtr_Instance_Public_Static_ConfigurationBuilder_IPurchasingModule_Il2CppReferenceArray_1_IPurchasingModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr, 100663330);
			ConfigurationBuilder.NativeMethodInfoPtr_AddProduct_Public_ConfigurationBuilder_String_ProductType_IDs_IEnumerable_1_PayoutDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr, 100663331);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000027B0 File Offset: 0x000009B0
		public ConfigurationBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003744 File Offset: 0x00001944
		// (set) Token: 0x0600004D RID: 77 RVA: 0x0000376C File Offset: 0x0000196C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigurationBuilder.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigurationBuilder.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00003790 File Offset: 0x00001990
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000037C4 File Offset: 0x000019C4
		public unsafe HashSet<ProductDefinition> field_Private_HashSet_1_ProductDefinition_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigurationBuilder.NativeFieldInfoPtr_field_Private_HashSet_1_ProductDefinition_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<ProductDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigurationBuilder.NativeFieldInfoPtr_field_Private_HashSet_1_ProductDefinition_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000037EC File Offset: 0x000019EC
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00003820 File Offset: 0x00001A20
		public unsafe PurchasingFactory field_Private_PurchasingFactory_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigurationBuilder.NativeFieldInfoPtr_field_Private_PurchasingFactory_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PurchasingFactory>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfigurationBuilder.NativeFieldInfoPtr_field_Private_PurchasingFactory_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HashSet_1_ProductDefinition_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PurchasingFactory_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PurchasingFactory_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_get_useCatalogProvider_Public_get_Boolean_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_get_products_Public_get_HashSet_1_ProductDefinition_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_get_factory_Internal_get_PurchasingFactory_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_T_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_Instance_Public_Static_ConfigurationBuilder_IPurchasingModule_Il2CppReferenceArray_1_IPurchasingModule_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_AddProduct_Public_ConfigurationBuilder_String_ProductType_IDs_IEnumerable_1_PayoutDefinition_0;

		// Token: 0x0200000D RID: 13
		private sealed class MethodInfoStoreGeneric_Configure_Public_T_0<T>
		{
			// Token: 0x0400002F RID: 47
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ConfigurationBuilder.NativeMethodInfoPtr_Configure_Public_T_0, Il2CppClassPointerStore<ConfigurationBuilder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
