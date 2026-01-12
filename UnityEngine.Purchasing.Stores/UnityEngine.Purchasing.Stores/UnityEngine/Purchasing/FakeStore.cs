using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000090 RID: 144
	public class FakeStore : JSONStore
	{
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0001A390 File Offset: 0x00018590
		public unsafe virtual string unavailableProductId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.NativeMethodInfoPtr_get_unavailableProductId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001A3DC File Offset: 0x000185DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066898, XrefRangeEnd = 1066906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Initialize(IStoreCallback biller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(biller);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FakeStore.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001A440 File Offset: 0x00018640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066906, XrefRangeEnd = 1066925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RetrieveProducts(string json)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001A49C File Offset: 0x0001869C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067013, RefRangeEnd = 1067014, XrefRangeStart = 1066925, XrefRangeEnd = 1067013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StoreRetrieveProducts(ReadOnlyCollection<ProductDefinition> productDefinitions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(productDefinitions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.NativeMethodInfoPtr_StoreRetrieveProducts_Public_Void_ReadOnlyCollection_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001A4F8 File Offset: 0x000186F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067014, XrefRangeEnd = 1067056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Purchase(string productJSON, string developerPayload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productJSON);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(developerPayload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.NativeMethodInfoPtr_Purchase_Public_Virtual_Final_New_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001A56C File Offset: 0x0001876C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067090, RefRangeEnd = 1067091, XrefRangeStart = 1067056, XrefRangeEnd = 1067090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FakePurchase(ProductDefinition product, string developerPayload)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.NativeMethodInfoPtr_FakePurchase_Private_Void_ProductDefinition_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001A5E0 File Offset: 0x000187E0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FinishTransaction(string productJSON, string transactionID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productJSON);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionID);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001A654 File Offset: 0x00018854
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FakeStore.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001A6D0 File Offset: 0x000188D0
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartUI<T>(Object model, FakeStore.DialogType dialogType, Action<bool, T> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dialogType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FakeStore.MethodInfoStoreGeneric_StartUI_Protected_Virtual_New_Boolean_Object_DialogType_Action_2_Boolean_T_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001A770 File Offset: 0x00018970
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1067100, RefRangeEnd = 1067102, XrefRangeStart = 1067091, XrefRangeEnd = 1067100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FakeStore()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeStore>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001A7BC File Offset: 0x000189BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067102, XrefRangeEnd = 1067103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__0(string id, string receipt, string transactionID)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.NativeMethodInfoPtr___n__0_Private_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001A848 File Offset: 0x00018A48
		// Note: this type is marked as 'beforefieldinit'.
		static FakeStore()
		{
			Il2CppClassPointerStore<FakeStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "FakeStore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeStore>.NativeClassPtr);
			FakeStore.NativeFieldInfoPtr_m_Biller = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, "m_Biller");
			FakeStore.NativeFieldInfoPtr_m_PurchasedProducts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, "m_PurchasedProducts");
			FakeStore.NativeFieldInfoPtr_purchaseCalled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, "purchaseCalled");
			FakeStore.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, "<unavailableProductId>k__BackingField");
			FakeStore.NativeFieldInfoPtr_UIMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, "UIMode");
			FakeStore.NativeMethodInfoPtr_get_unavailableProductId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663804);
			FakeStore.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663805);
			FakeStore.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663806);
			FakeStore.NativeMethodInfoPtr_StoreRetrieveProducts_Public_Void_ReadOnlyCollection_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663807);
			FakeStore.NativeMethodInfoPtr_Purchase_Public_Virtual_Final_New_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663808);
			FakeStore.NativeMethodInfoPtr_FakePurchase_Private_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663809);
			FakeStore.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663810);
			FakeStore.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663811);
			FakeStore.NativeMethodInfoPtr_StartUI_Protected_Virtual_New_Boolean_Object_DialogType_Action_2_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663812);
			FakeStore.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663813);
			FakeStore.NativeMethodInfoPtr___n__0_Private_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, 100663814);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00014310 File Offset: 0x00012510
		public FakeStore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0001A9B8 File Offset: 0x00018BB8
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x0001A9EC File Offset: 0x00018BEC
		public unsafe IStoreCallback m_Biller
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.NativeFieldInfoPtr_m_Biller);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.NativeFieldInfoPtr_m_Biller), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x0001AA14 File Offset: 0x00018C14
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x0001AA48 File Offset: 0x00018C48
		public unsafe List<string> m_PurchasedProducts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.NativeFieldInfoPtr_m_PurchasedProducts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.NativeFieldInfoPtr_m_PurchasedProducts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0001AA70 File Offset: 0x00018C70
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x0001AA98 File Offset: 0x00018C98
		public unsafe bool purchaseCalled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.NativeFieldInfoPtr_purchaseCalled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.NativeFieldInfoPtr_purchaseCalled)) = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0001AABC File Offset: 0x00018CBC
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x0001AAE5 File Offset: 0x00018CE5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0001AB0C File Offset: 0x00018D0C
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x0001AB34 File Offset: 0x00018D34
		public unsafe FakeStoreUIMode UIMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.NativeFieldInfoPtr_UIMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.NativeFieldInfoPtr_UIMode)) = value;
			}
		}

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeFieldInfoPtr_m_Biller;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeFieldInfoPtr_m_PurchasedProducts;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeFieldInfoPtr_purchaseCalled;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeFieldInfoPtr_UIMode;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_get_unavailableProductId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_StoreRetrieveProducts_Public_Void_ReadOnlyCollection_1_ProductDefinition_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Virtual_Final_New_Void_String_String_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_FakePurchase_Private_Void_ProductDefinition_String_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_String_String_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_StartUI_Protected_Virtual_New_Boolean_Object_DialogType_Action_2_Boolean_T_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr___n__0_Private_Void_String_String_String_0;

		// Token: 0x02000091 RID: 145
		public enum DialogType
		{
			// Token: 0x04000355 RID: 853
			Purchase,
			// Token: 0x04000356 RID: 854
			RetrieveProducts
		}

		// Token: 0x02000092 RID: 146
		[ObfuscatedName("UnityEngine.Purchasing.FakeStore/<>c__DisplayClass13_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique : Object
		{
			// Token: 0x06000588 RID: 1416 RVA: 0x0001AB58 File Offset: 0x00018D58
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000589 RID: 1417 RVA: 0x0001ABA4 File Offset: 0x00018DA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066871, XrefRangeEnd = 1066874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _StoreRetrieveProducts_g__handleAllowInitializeOrRetrieveProducts_0(bool allow, InitializationFailureReason failureReason)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref allow;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref failureReason;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique.NativeMethodInfoPtr__StoreRetrieveProducts_g__handleAllowInitializeOrRetrieveProducts_0_Internal_Void_Boolean_InitializationFailureReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600058A RID: 1418 RVA: 0x0001AC0C File Offset: 0x00018E0C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique()
			{
				Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique>.NativeClassPtr);
				FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique.NativeFieldInfoPtr_field_Public_FakeStore_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique>.NativeClassPtr, "<>4__this");
				FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique.NativeFieldInfoPtr_products = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique>.NativeClassPtr, "products");
				FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique>.NativeClassPtr, 100663815);
				FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique.NativeMethodInfoPtr__StoreRetrieveProducts_g__handleAllowInitializeOrRetrieveProducts_0_Internal_Void_Boolean_InitializationFailureReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique>.NativeClassPtr, 100663816);
			}

			// Token: 0x0600058B RID: 1419 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000146 RID: 326
			// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001AC88 File Offset: 0x00018E88
			// (set) Token: 0x0600058D RID: 1421 RVA: 0x0001ACBC File Offset: 0x00018EBC
			public unsafe FakeStore field_Public_FakeStore_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique.NativeFieldInfoPtr_field_Public_FakeStore_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FakeStore>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique.NativeFieldInfoPtr_field_Public_FakeStore_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000147 RID: 327
			// (get) Token: 0x0600058E RID: 1422 RVA: 0x0001ACE4 File Offset: 0x00018EE4
			// (set) Token: 0x0600058F RID: 1423 RVA: 0x0001AD18 File Offset: 0x00018F18
			public unsafe List<ProductDescription> products
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique.NativeFieldInfoPtr_products);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProductDescription>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaLi1PrprUnique.NativeFieldInfoPtr_products), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000357 RID: 855
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FakeStore_0;

			// Token: 0x04000358 RID: 856
			private static readonly IntPtr NativeFieldInfoPtr_products;

			// Token: 0x04000359 RID: 857
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400035A RID: 858
			private static readonly IntPtr NativeMethodInfoPtr__StoreRetrieveProducts_g__handleAllowInitializeOrRetrieveProducts_0_Internal_Void_Boolean_InitializationFailureReason_0;
		}

		// Token: 0x02000093 RID: 147
		[ObfuscatedName("UnityEngine.Purchasing.FakeStore/<>c__DisplayClass15_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedFaPrprUnique : Object
		{
			// Token: 0x06000590 RID: 1424 RVA: 0x0001AD40 File Offset: 0x00018F40
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedFaPrprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000591 RID: 1425 RVA: 0x0001AD8C File Offset: 0x00018F8C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1066897, RefRangeEnd = 1066898, XrefRangeStart = 1066874, XrefRangeEnd = 1066897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FakePurchase_g__handleAllowPurchase_0(bool allow, PurchaseFailureReason failureReason)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref allow;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref failureReason;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique.NativeMethodInfoPtr__FakePurchase_g__handleAllowPurchase_0_Internal_Void_Boolean_PurchaseFailureReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000592 RID: 1426 RVA: 0x0001ADF4 File Offset: 0x00018FF4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedFaPrprUnique()
			{
				Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FakeStore>.NativeClassPtr, "<>c__DisplayClass15_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique>.NativeClassPtr);
				FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique.NativeFieldInfoPtr_field_Public_FakeStore_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique>.NativeClassPtr, "<>4__this");
				FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique>.NativeClassPtr, "product");
				FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique>.NativeClassPtr, 100663817);
				FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique.NativeMethodInfoPtr__FakePurchase_g__handleAllowPurchase_0_Internal_Void_Boolean_PurchaseFailureReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique>.NativeClassPtr, 100663818);
			}

			// Token: 0x06000593 RID: 1427 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedFaPrprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000148 RID: 328
			// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001AE70 File Offset: 0x00019070
			// (set) Token: 0x06000595 RID: 1429 RVA: 0x0001AEA4 File Offset: 0x000190A4
			public unsafe FakeStore field_Public_FakeStore_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique.NativeFieldInfoPtr_field_Public_FakeStore_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FakeStore>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique.NativeFieldInfoPtr_field_Public_FakeStore_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000149 RID: 329
			// (get) Token: 0x06000596 RID: 1430 RVA: 0x0001AECC File Offset: 0x000190CC
			// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001AF00 File Offset: 0x00019100
			public unsafe ProductDefinition product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FakeStore.ObjectCompilerGeneratedNPrivateSealedFaPrprUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400035B RID: 859
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_FakeStore_0;

			// Token: 0x0400035C RID: 860
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x0400035D RID: 861
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400035E RID: 862
			private static readonly IntPtr NativeMethodInfoPtr__FakePurchase_g__handleAllowPurchase_0_Internal_Void_Boolean_PurchaseFailureReason_0;
		}

		// Token: 0x02000094 RID: 148
		private sealed class MethodInfoStoreGeneric_StartUI_Protected_Virtual_New_Boolean_Object_DialogType_Action_2_Boolean_T_0<T>
		{
			// Token: 0x0400035F RID: 863
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(FakeStore.NativeMethodInfoPtr_StartUI_Protected_Virtual_New_Boolean_Object_DialogType_Action_2_Boolean_T_0, Il2CppClassPointerStore<FakeStore>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
