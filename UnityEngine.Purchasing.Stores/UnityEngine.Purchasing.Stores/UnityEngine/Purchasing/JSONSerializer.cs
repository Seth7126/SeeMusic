using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200005F RID: 95
	public class JSONSerializer : Object
	{
		// Token: 0x060003A0 RID: 928 RVA: 0x0001211C File Offset: 0x0001031C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064532, XrefRangeEnd = 1064534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeProductDef(ProductDefinition product)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONSerializer.NativeMethodInfoPtr_SerializeProductDef_Public_Static_String_ProductDefinition_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00012170 File Offset: 0x00010370
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1064562, RefRangeEnd = 1064567, XrefRangeStart = 1064534, XrefRangeEnd = 1064562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeProductDefs(IEnumerable<ProductDefinition> products)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONSerializer.NativeMethodInfoPtr_SerializeProductDefs_Public_Static_String_IEnumerable_1_ProductDefinition_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000121C4 File Offset: 0x000103C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1064595, RefRangeEnd = 1064596, XrefRangeStart = 1064567, XrefRangeEnd = 1064595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeProductDescs(IEnumerable<ProductDescription> products)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONSerializer.NativeMethodInfoPtr_SerializeProductDescs_Public_Static_String_IEnumerable_1_ProductDescription_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00012218 File Offset: 0x00010418
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1064740, RefRangeEnd = 1064741, XrefRangeStart = 1064596, XrefRangeEnd = 1064740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, string> DeserializeSubscriptionDescriptions(string json)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONSerializer.NativeMethodInfoPtr_DeserializeSubscriptionDescriptions_Public_Static_Dictionary_2_String_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00012278 File Offset: 0x00010478
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1064791, RefRangeEnd = 1064793, XrefRangeStart = 1064741, XrefRangeEnd = 1064791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PurchaseFailureDescription DeserializeFailureReason(string json)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONSerializer.NativeMethodInfoPtr_DeserializeFailureReason_Public_Static_PurchaseFailureDescription_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PurchaseFailureDescription>(intPtr3) : null;
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x000122D8 File Offset: 0x000104D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1064800, RefRangeEnd = 1064801, XrefRangeStart = 1064793, XrefRangeEnd = 1064800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BuildPurchaseFailureDescriptionMessage(Dictionary<string, Object> dic)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dic);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONSerializer.NativeMethodInfoPtr_BuildPurchaseFailureDescriptionMessage_Private_Static_String_Dictionary_2_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0001232C File Offset: 0x0001052C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1064918, RefRangeEnd = 1064922, XrefRangeStart = 1064801, XrefRangeEnd = 1064918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, Object> EncodeProductDef(ProductDefinition product)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONSerializer.NativeMethodInfoPtr_EncodeProductDef_Private_Static_Dictionary_2_String_Object_ProductDefinition_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0001238C File Offset: 0x0001058C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1064992, RefRangeEnd = 1064993, XrefRangeStart = 1064922, XrefRangeEnd = 1064992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, Object> EncodeProductDesc(ProductDescription product)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONSerializer.NativeMethodInfoPtr_EncodeProductDesc_Private_Static_Dictionary_2_String_Object_ProductDescription_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000123EC File Offset: 0x000105EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064993, XrefRangeEnd = 1065027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, Object> EncodeProductMeta(ProductMetadata product)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONSerializer.NativeMethodInfoPtr_EncodeProductMeta_Private_Static_Dictionary_2_String_Object_ProductMetadata_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0001244C File Offset: 0x0001064C
		// Note: this type is marked as 'beforefieldinit'.
		static JSONSerializer()
		{
			Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "JSONSerializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr);
			JSONSerializer.NativeMethodInfoPtr_SerializeProductDef_Public_Static_String_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr, 100663619);
			JSONSerializer.NativeMethodInfoPtr_SerializeProductDefs_Public_Static_String_IEnumerable_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr, 100663620);
			JSONSerializer.NativeMethodInfoPtr_SerializeProductDescs_Public_Static_String_IEnumerable_1_ProductDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr, 100663621);
			JSONSerializer.NativeMethodInfoPtr_DeserializeSubscriptionDescriptions_Public_Static_Dictionary_2_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr, 100663622);
			JSONSerializer.NativeMethodInfoPtr_DeserializeFailureReason_Public_Static_PurchaseFailureDescription_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr, 100663623);
			JSONSerializer.NativeMethodInfoPtr_BuildPurchaseFailureDescriptionMessage_Private_Static_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr, 100663624);
			JSONSerializer.NativeMethodInfoPtr_EncodeProductDef_Private_Static_Dictionary_2_String_Object_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr, 100663625);
			JSONSerializer.NativeMethodInfoPtr_EncodeProductDesc_Private_Static_Dictionary_2_String_Object_ProductDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr, 100663626);
			JSONSerializer.NativeMethodInfoPtr_EncodeProductMeta_Private_Static_Dictionary_2_String_Object_ProductMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONSerializer>.NativeClassPtr, 100663627);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00002510 File Offset: 0x00000710
		public JSONSerializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400021D RID: 541
		private static readonly IntPtr NativeMethodInfoPtr_SerializeProductDef_Public_Static_String_ProductDefinition_0;

		// Token: 0x0400021E RID: 542
		private static readonly IntPtr NativeMethodInfoPtr_SerializeProductDefs_Public_Static_String_IEnumerable_1_ProductDefinition_0;

		// Token: 0x0400021F RID: 543
		private static readonly IntPtr NativeMethodInfoPtr_SerializeProductDescs_Public_Static_String_IEnumerable_1_ProductDescription_0;

		// Token: 0x04000220 RID: 544
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeSubscriptionDescriptions_Public_Static_Dictionary_2_String_String_String_0;

		// Token: 0x04000221 RID: 545
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeFailureReason_Public_Static_PurchaseFailureDescription_String_0;

		// Token: 0x04000222 RID: 546
		private static readonly IntPtr NativeMethodInfoPtr_BuildPurchaseFailureDescriptionMessage_Private_Static_String_Dictionary_2_String_Object_0;

		// Token: 0x04000223 RID: 547
		private static readonly IntPtr NativeMethodInfoPtr_EncodeProductDef_Private_Static_Dictionary_2_String_Object_ProductDefinition_0;

		// Token: 0x04000224 RID: 548
		private static readonly IntPtr NativeMethodInfoPtr_EncodeProductDesc_Private_Static_Dictionary_2_String_Object_ProductDescription_0;

		// Token: 0x04000225 RID: 549
		private static readonly IntPtr NativeMethodInfoPtr_EncodeProductMeta_Private_Static_Dictionary_2_String_Object_ProductMetadata_0;
	}
}
