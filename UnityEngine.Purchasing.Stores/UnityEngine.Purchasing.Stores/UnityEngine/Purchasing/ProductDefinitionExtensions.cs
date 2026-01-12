using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000C4 RID: 196
	public static class ProductDefinitionExtensions : Object
	{
		// Token: 0x06000789 RID: 1929 RVA: 0x000233E0 File Offset: 0x000215E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1069259, RefRangeEnd = 1069260, XrefRangeStart = 1069170, XrefRangeEnd = 1069259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<ProductDefinition> DecodeJSON(this List<Object> productsList, string storeName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(productsList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(storeName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductDefinitionExtensions.NativeMethodInfoPtr_DecodeJSON_Internal_Static_List_1_ProductDefinition_List_1_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ProductDefinition>>(intPtr3) : null;
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00023456 File Offset: 0x00021656
		// Note: this type is marked as 'beforefieldinit'.
		static ProductDefinitionExtensions()
		{
			Il2CppClassPointerStore<ProductDefinitionExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ProductDefinitionExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProductDefinitionExtensions>.NativeClassPtr);
			ProductDefinitionExtensions.NativeMethodInfoPtr_DecodeJSON_Internal_Static_List_1_ProductDefinition_List_1_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductDefinitionExtensions>.NativeClassPtr, 100663994);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00002510 File Offset: 0x00000710
		public ProductDefinitionExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeMethodInfoPtr_DecodeJSON_Internal_Static_List_1_ProductDefinition_List_1_Object_String_0;
	}
}
