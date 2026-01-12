using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;
using Stores.Util;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000089 RID: 137
	public class JSONStore : AbstractStore
	{
		// Token: 0x06000524 RID: 1316 RVA: 0x00018D00 File Offset: 0x00016F00
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1066626, RefRangeEnd = 1066637, XrefRangeStart = 1066619, XrefRangeEnd = 1066626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JSONStore()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JSONStore>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONStore.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00018D4C File Offset: 0x00016F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNativeStore(INativeStore native)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(native);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONStore.NativeMethodInfoPtr_SetNativeStore_Public_Void_INativeStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00018DA8 File Offset: 0x00016FA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066637, XrefRangeEnd = 1066646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_Purchasing_IStoreInternal_SetModule(StandardPurchasingModule module)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(module);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONStore.NativeMethodInfoPtr_UnityEngine_Purchasing_IStoreInternal_SetModule_Private_Virtual_Final_New_Void_StandardPurchasingModule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00018E04 File Offset: 0x00017004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066646, XrefRangeEnd = 1066650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Initialize(IStoreCallback callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JSONStore.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00018E68 File Offset: 0x00017068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JSONStore.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00018ECC File Offset: 0x000170CC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1066655, RefRangeEnd = 1066659, XrefRangeStart = 1066650, XrefRangeEnd = 1066655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Purchase(ProductDefinition product, string developerPayload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(developerPayload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JSONStore.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00018F48 File Offset: 0x00017148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066659, XrefRangeEnd = 1066665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FinishTransaction(ProductDefinition product, string transactionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JSONStore.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00018FC4 File Offset: 0x000171C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066665, XrefRangeEnd = 1066681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnSetupFailed(string reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(reason);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONStore.NativeMethodInfoPtr_OnSetupFailed_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00019020 File Offset: 0x00017220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066681, XrefRangeEnd = 1066686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnProductsRetrieved(string json)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JSONStore.NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00019084 File Offset: 0x00017284
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1066689, RefRangeEnd = 1066691, XrefRangeStart = 1066686, XrefRangeEnd = 1066689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseSucceeded(string id, string receipt, string transactionID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionID);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JSONStore.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_New_Void_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00019118 File Offset: 0x00017318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066691, XrefRangeEnd = 1066693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseFailed(string json)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONStore.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00019174 File Offset: 0x00017374
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1066699, RefRangeEnd = 1066702, XrefRangeStart = 1066693, XrefRangeEnd = 1066699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseFailed(PurchaseFailureDescription failure, string json = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(failure);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(json);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONStore.NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_PurchaseFailureDescription_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000191E8 File Offset: 0x000173E8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual PurchaseFailureDescription GetLastPurchaseFailureDescription()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONStore.NativeMethodInfoPtr_GetLastPurchaseFailureDescription_Public_Virtual_Final_New_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PurchaseFailureDescription>(intPtr3) : null;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00019240 File Offset: 0x00017440
		[CallerCount(0)]
		public unsafe virtual StoreSpecificPurchaseErrorCode GetLastStoreSpecificPurchaseErrorCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONStore.NativeMethodInfoPtr_GetLastStoreSpecificPurchaseErrorCode_Public_Virtual_Final_New_StoreSpecificPurchaseErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00019290 File Offset: 0x00017490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1066741, RefRangeEnd = 1066742, XrefRangeStart = 1066702, XrefRangeEnd = 1066741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StoreSpecificPurchaseErrorCode ParseStoreSpecificPurchaseErrorCode(string json)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JSONStore.NativeMethodInfoPtr_ParseStoreSpecificPurchaseErrorCode_Private_StoreSpecificPurchaseErrorCode_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x000192F8 File Offset: 0x000174F8
		// Note: this type is marked as 'beforefieldinit'.
		static JSONStore()
		{
			Il2CppClassPointerStore<JSONStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "JSONStore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JSONStore>.NativeClassPtr);
			JSONStore.NativeFieldInfoPtr_unity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, "unity");
			JSONStore.NativeFieldInfoPtr_m_Store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, "m_Store");
			JSONStore.NativeFieldInfoPtr_m_Module = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, "m_Module");
			JSONStore.NativeFieldInfoPtr_m_Logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, "m_Logger");
			JSONStore.NativeFieldInfoPtr_m_ProductDescriptionsDeserializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, "m_ProductDescriptionsDeserializer");
			JSONStore.NativeFieldInfoPtr_m_LastPurchaseFailureDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, "m_LastPurchaseFailureDescription");
			JSONStore.NativeFieldInfoPtr_m_LastPurchaseErrorCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, "m_LastPurchaseErrorCode");
			JSONStore.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663775);
			JSONStore.NativeMethodInfoPtr_SetNativeStore_Public_Void_INativeStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663776);
			JSONStore.NativeMethodInfoPtr_UnityEngine_Purchasing_IStoreInternal_SetModule_Private_Virtual_Final_New_Void_StandardPurchasingModule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663777);
			JSONStore.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663778);
			JSONStore.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663779);
			JSONStore.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663780);
			JSONStore.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663781);
			JSONStore.NativeMethodInfoPtr_OnSetupFailed_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663782);
			JSONStore.NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663783);
			JSONStore.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_New_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663784);
			JSONStore.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663785);
			JSONStore.NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_PurchaseFailureDescription_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663786);
			JSONStore.NativeMethodInfoPtr_GetLastPurchaseFailureDescription_Public_Virtual_Final_New_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663787);
			JSONStore.NativeMethodInfoPtr_GetLastStoreSpecificPurchaseErrorCode_Public_Virtual_Final_New_StoreSpecificPurchaseErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663788);
			JSONStore.NativeMethodInfoPtr_ParseStoreSpecificPurchaseErrorCode_Private_StoreSpecificPurchaseErrorCode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JSONStore>.NativeClassPtr, 100663789);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0000D71C File Offset: 0x0000B91C
		public JSONStore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x000194E0 File Offset: 0x000176E0
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x00019514 File Offset: 0x00017714
		public unsafe IStoreCallback unity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_unity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_unity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0001953C File Offset: 0x0001773C
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x00019570 File Offset: 0x00017770
		public unsafe INativeStore m_Store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_Store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<INativeStore>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_Store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00019598 File Offset: 0x00017798
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x000195CC File Offset: 0x000177CC
		public unsafe StandardPurchasingModule m_Module
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_Module);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StandardPurchasingModule>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_Module), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x000195F4 File Offset: 0x000177F4
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00019628 File Offset: 0x00017828
		public unsafe ILogger m_Logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_Logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_Logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00019650 File Offset: 0x00017850
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00019684 File Offset: 0x00017884
		public unsafe JsonProductDescriptionsDeserializer m_ProductDescriptionsDeserializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_ProductDescriptionsDeserializer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonProductDescriptionsDeserializer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_ProductDescriptionsDeserializer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x000196AC File Offset: 0x000178AC
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x000196E0 File Offset: 0x000178E0
		public unsafe PurchaseFailureDescription m_LastPurchaseFailureDescription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_LastPurchaseFailureDescription);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PurchaseFailureDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_LastPurchaseFailureDescription), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00019708 File Offset: 0x00017908
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00019730 File Offset: 0x00017930
		public unsafe StoreSpecificPurchaseErrorCode m_LastPurchaseErrorCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_LastPurchaseErrorCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JSONStore.NativeFieldInfoPtr_m_LastPurchaseErrorCode)) = value;
			}
		}

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeFieldInfoPtr_unity;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeFieldInfoPtr_m_Store;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeFieldInfoPtr_m_Module;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeFieldInfoPtr_m_Logger;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeFieldInfoPtr_m_ProductDescriptionsDeserializer;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeFieldInfoPtr_m_LastPurchaseFailureDescription;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeFieldInfoPtr_m_LastPurchaseErrorCode;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_SetNativeStore_Public_Void_INativeStore_0;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Purchasing_IStoreInternal_SetModule_Private_Virtual_Final_New_Void_StandardPurchasingModule_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeMethodInfoPtr_OnSetupFailed_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_New_Void_String_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_New_Void_String_String_String_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_PurchaseFailureDescription_String_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_GetLastPurchaseFailureDescription_Public_Virtual_Final_New_PurchaseFailureDescription_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_GetLastStoreSpecificPurchaseErrorCode_Public_Virtual_Final_New_StoreSpecificPurchaseErrorCode_0;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeMethodInfoPtr_ParseStoreSpecificPurchaseErrorCode_Private_StoreSpecificPurchaseErrorCode_String_0;
	}
}
