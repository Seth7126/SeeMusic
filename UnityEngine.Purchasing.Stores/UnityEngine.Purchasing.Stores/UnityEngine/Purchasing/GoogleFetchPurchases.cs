using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200004F RID: 79
	public class GoogleFetchPurchases : Object
	{
		// Token: 0x06000311 RID: 785 RVA: 0x0000FA68 File Offset: 0x0000DC68
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1064029, RefRangeEnd = 1064033, XrefRangeStart = 1064026, XrefRangeEnd = 1064029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GoogleFetchPurchases(IGooglePlayStoreService googlePlayStoreService, IUtil util)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreService);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IUtil_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000FAE4 File Offset: 0x0000DCE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetStoreCallback(IStoreCallback storeCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000FB40 File Offset: 0x0000DD40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064033, XrefRangeEnd = 1064043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FetchPurchases()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_FetchPurchases_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000FB84 File Offset: 0x0000DD84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064043, XrefRangeEnd = 1064059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FetchPurchases(Action<List<Product>> onQueryPurchaseSucceed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onQueryPurchaseSucceed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_FetchPurchases_Public_Virtual_Final_New_Void_Action_1_List_1_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000FBE0 File Offset: 0x0000DDE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1064072, RefRangeEnd = 1064074, XrefRangeStart = 1064059, XrefRangeEnd = 1064072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<Product> FillProductsWithPurchases(IEnumerable<IGooglePurchase> purchases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchases);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_FillProductsWithPurchases_Private_List_1_Product_IEnumerable_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Product>>(intPtr3) : null;
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000FC50 File Offset: 0x0000DE50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064074, XrefRangeEnd = 1064104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<Product> BuildProductsFromPurchase(IGooglePurchase purchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_BuildProductsFromPurchase_Private_IEnumerable_1_Product_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Product>>(intPtr3) : null;
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000FCC0 File Offset: 0x0000DEC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064104, XrefRangeEnd = 1064114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Product CompleteProductInfoWithPurchase(Product product, IGooglePurchase purchase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchase);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_CompleteProductInfoWithPurchase_Private_Static_Product_Product_IGooglePurchase_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Product>(intPtr3) : null;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000FD38 File Offset: 0x0000DF38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064114, XrefRangeEnd = 1064176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFetchedPurchase(List<IGooglePurchase> purchases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchases);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_OnFetchedPurchase_Private_Void_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000FD94 File Offset: 0x0000DF94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064176, XrefRangeEnd = 1064191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Func<IGooglePurchase, bool> PurchaseIsPurchased()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_PurchaseIsPurchased_Private_Static_Func_2_IGooglePurchase_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<IGooglePurchase, bool>>(intPtr3) : null;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000FDDC File Offset: 0x0000DFDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064191, XrefRangeEnd = 1064206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Func<IGooglePurchase, bool> PurchaseIsPending()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_PurchaseIsPending_Private_Static_Func_2_IGooglePurchase_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<IGooglePurchase, bool>>(intPtr3) : null;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000FE24 File Offset: 0x0000E024
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1064221, RefRangeEnd = 1064222, XrefRangeStart = 1064206, XrefRangeEnd = 1064221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDeferredProductsByPurchases(List<IGooglePurchase> deferredPurchases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(deferredPurchases);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_UpdateDeferredProductsByPurchases_Private_Void_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000FE80 File Offset: 0x0000E080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1064256, RefRangeEnd = 1064257, XrefRangeStart = 1064222, XrefRangeEnd = 1064256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDeferredProductsByPurchase(IGooglePurchase deferredPurchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(deferredPurchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_UpdateDeferredProductsByPurchase_Private_Void_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000FEDC File Offset: 0x0000E0DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064257, XrefRangeEnd = 1064274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDeferredProduct(IGooglePurchase deferredPurchase, string sku)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(deferredPurchase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sku);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.NativeMethodInfoPtr_UpdateDeferredProduct_Private_Void_IGooglePurchase_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000FF50 File Offset: 0x0000E150
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleFetchPurchases()
		{
			Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GoogleFetchPurchases");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr);
			GoogleFetchPurchases.NativeFieldInfoPtr_m_GooglePlayStoreService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, "m_GooglePlayStoreService");
			GoogleFetchPurchases.NativeFieldInfoPtr_m_StoreCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, "m_StoreCallback");
			GoogleFetchPurchases.NativeFieldInfoPtr_m_Util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, "m_Util");
			GoogleFetchPurchases.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663567);
			GoogleFetchPurchases.NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663568);
			GoogleFetchPurchases.NativeMethodInfoPtr_FetchPurchases_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663569);
			GoogleFetchPurchases.NativeMethodInfoPtr_FetchPurchases_Public_Virtual_Final_New_Void_Action_1_List_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663570);
			GoogleFetchPurchases.NativeMethodInfoPtr_FillProductsWithPurchases_Private_List_1_Product_IEnumerable_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663571);
			GoogleFetchPurchases.NativeMethodInfoPtr_BuildProductsFromPurchase_Private_IEnumerable_1_Product_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663572);
			GoogleFetchPurchases.NativeMethodInfoPtr_CompleteProductInfoWithPurchase_Private_Static_Product_Product_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663573);
			GoogleFetchPurchases.NativeMethodInfoPtr_OnFetchedPurchase_Private_Void_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663574);
			GoogleFetchPurchases.NativeMethodInfoPtr_PurchaseIsPurchased_Private_Static_Func_2_IGooglePurchase_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663575);
			GoogleFetchPurchases.NativeMethodInfoPtr_PurchaseIsPending_Private_Static_Func_2_IGooglePurchase_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663576);
			GoogleFetchPurchases.NativeMethodInfoPtr_UpdateDeferredProductsByPurchases_Private_Void_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663577);
			GoogleFetchPurchases.NativeMethodInfoPtr_UpdateDeferredProductsByPurchase_Private_Void_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663578);
			GoogleFetchPurchases.NativeMethodInfoPtr_UpdateDeferredProduct_Private_Void_IGooglePurchase_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, 100663579);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00002510 File Offset: 0x00000710
		public GoogleFetchPurchases(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000320 RID: 800 RVA: 0x000100C0 File Offset: 0x0000E2C0
		// (set) Token: 0x06000321 RID: 801 RVA: 0x000100F4 File Offset: 0x0000E2F4
		public unsafe IGooglePlayStoreService m_GooglePlayStoreService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.NativeFieldInfoPtr_m_GooglePlayStoreService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePlayStoreService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.NativeFieldInfoPtr_m_GooglePlayStoreService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0001011C File Offset: 0x0000E31C
		// (set) Token: 0x06000323 RID: 803 RVA: 0x00010150 File Offset: 0x0000E350
		public unsafe IStoreCallback m_StoreCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.NativeFieldInfoPtr_m_StoreCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.NativeFieldInfoPtr_m_StoreCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00010178 File Offset: 0x0000E378
		// (set) Token: 0x06000325 RID: 805 RVA: 0x000101AC File Offset: 0x0000E3AC
		public unsafe IUtil m_Util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.NativeFieldInfoPtr_m_Util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.NativeFieldInfoPtr_m_Util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePlayStoreService;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeFieldInfoPtr_m_StoreCallback;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeFieldInfoPtr_m_Util;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IUtil_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_FetchPurchases_Public_Virtual_Final_New_Void_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_FetchPurchases_Public_Virtual_Final_New_Void_Action_1_List_1_Product_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_FillProductsWithPurchases_Private_List_1_Product_IEnumerable_1_IGooglePurchase_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_BuildProductsFromPurchase_Private_IEnumerable_1_Product_IGooglePurchase_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_CompleteProductInfoWithPurchase_Private_Static_Product_Product_IGooglePurchase_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_OnFetchedPurchase_Private_Void_List_1_IGooglePurchase_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_PurchaseIsPurchased_Private_Static_Func_2_IGooglePurchase_Boolean_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr_PurchaseIsPending_Private_Static_Func_2_IGooglePurchase_Boolean_0;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDeferredProductsByPurchases_Private_Void_List_1_IGooglePurchase_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDeferredProductsByPurchase_Private_Void_IGooglePurchase_0;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDeferredProduct_Private_Void_IGooglePurchase_String_0;

		// Token: 0x02000050 RID: 80
		[ObfuscatedName("UnityEngine.Purchasing.GoogleFetchPurchases/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique : Object
		{
			// Token: 0x06000326 RID: 806 RVA: 0x000101D4 File Offset: 0x0000E3D4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000327 RID: 807 RVA: 0x00010220 File Offset: 0x0000E420
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063995, XrefRangeEnd = 1063997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FetchPurchases_b__0(List<IGooglePurchase> googlePurchases)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePurchases);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique.NativeMethodInfoPtr__FetchPurchases_b__0_Internal_Void_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000328 RID: 808 RVA: 0x0001027C File Offset: 0x0000E47C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique()
			{
				Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique>.NativeClassPtr);
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique.NativeFieldInfoPtr_onQueryPurchaseSucceed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique>.NativeClassPtr, "onQueryPurchaseSucceed");
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique.NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique>.NativeClassPtr, "<>4__this");
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique>.NativeClassPtr, 100663580);
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique.NativeMethodInfoPtr__FetchPurchases_b__0_Internal_Void_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique>.NativeClassPtr, 100663581);
			}

			// Token: 0x06000329 RID: 809 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x0600032A RID: 810 RVA: 0x000102F8 File Offset: 0x0000E4F8
			// (set) Token: 0x0600032B RID: 811 RVA: 0x0001032C File Offset: 0x0000E52C
			public unsafe Action<List<Product>> onQueryPurchaseSucceed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique.NativeFieldInfoPtr_onQueryPurchaseSucceed);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<Product>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique.NativeFieldInfoPtr_onQueryPurchaseSucceed), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x0600032C RID: 812 RVA: 0x00010354 File Offset: 0x0000E554
			// (set) Token: 0x0600032D RID: 813 RVA: 0x00010388 File Offset: 0x0000E588
			public unsafe GoogleFetchPurchases field_Public_GoogleFetchPurchases_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique.NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleFetchPurchases>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onGoUnique.NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001DC RID: 476
			private static readonly IntPtr NativeFieldInfoPtr_onQueryPurchaseSucceed;

			// Token: 0x040001DD RID: 477
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0;

			// Token: 0x040001DE RID: 478
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001DF RID: 479
			private static readonly IntPtr NativeMethodInfoPtr__FetchPurchases_b__0_Internal_Void_List_1_IGooglePurchase_0;
		}

		// Token: 0x02000051 RID: 81
		[ObfuscatedName("UnityEngine.Purchasing.GoogleFetchPurchases/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique : Object
		{
			// Token: 0x0600032E RID: 814 RVA: 0x000103B0 File Offset: 0x0000E5B0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600032F RID: 815 RVA: 0x000103FC File Offset: 0x0000E5FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063997, XrefRangeEnd = 1064006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Product _BuildProductsFromPurchase_b__0(string sku)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeMethodInfoPtr__BuildProductsFromPurchase_b__0_Internal_Product_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Product>(intPtr3) : null;
				}
			}

			// Token: 0x06000330 RID: 816 RVA: 0x0001046C File Offset: 0x0000E66C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064006, XrefRangeEnd = 1064016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Product _BuildProductsFromPurchase_b__1(Product product)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeMethodInfoPtr__BuildProductsFromPurchase_b__1_Internal_Product_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Product>(intPtr3) : null;
				}
			}

			// Token: 0x06000331 RID: 817 RVA: 0x000104DC File Offset: 0x0000E6DC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique()
			{
				Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique>.NativeClassPtr);
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique>.NativeClassPtr, "<>4__this");
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeFieldInfoPtr_purchase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique>.NativeClassPtr, "purchase");
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique>.NativeClassPtr, 100663582);
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeMethodInfoPtr__BuildProductsFromPurchase_b__0_Internal_Product_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique>.NativeClassPtr, 100663583);
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeMethodInfoPtr__BuildProductsFromPurchase_b__1_Internal_Product_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique>.NativeClassPtr, 100663584);
			}

			// Token: 0x06000332 RID: 818 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x06000333 RID: 819 RVA: 0x0001056C File Offset: 0x0000E76C
			// (set) Token: 0x06000334 RID: 820 RVA: 0x000105A0 File Offset: 0x0000E7A0
			public unsafe GoogleFetchPurchases field_Public_GoogleFetchPurchases_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleFetchPurchases>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x06000335 RID: 821 RVA: 0x000105C8 File Offset: 0x0000E7C8
			// (set) Token: 0x06000336 RID: 822 RVA: 0x000105FC File Offset: 0x0000E7FC
			public unsafe IGooglePurchase purchase
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeFieldInfoPtr_purchase);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePurchase>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoIGpuUnique.NativeFieldInfoPtr_purchase), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001E0 RID: 480
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0;

			// Token: 0x040001E1 RID: 481
			private static readonly IntPtr NativeFieldInfoPtr_purchase;

			// Token: 0x040001E2 RID: 482
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001E3 RID: 483
			private static readonly IntPtr NativeMethodInfoPtr__BuildProductsFromPurchase_b__0_Internal_Product_String_0;

			// Token: 0x040001E4 RID: 484
			private static readonly IntPtr NativeMethodInfoPtr__BuildProductsFromPurchase_b__1_Internal_Product_Product_0;
		}

		// Token: 0x02000052 RID: 82
		[ObfuscatedName("UnityEngine.Purchasing.GoogleFetchPurchases/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique : Object
		{
			// Token: 0x06000337 RID: 823 RVA: 0x00010624 File Offset: 0x0000E824
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000338 RID: 824 RVA: 0x00010670 File Offset: 0x0000E870
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064016, XrefRangeEnd = 1064018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OnFetchedPurchase_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique.NativeMethodInfoPtr__OnFetchedPurchase_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000339 RID: 825 RVA: 0x000106B4 File Offset: 0x0000E8B4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique()
			{
				Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique>.NativeClassPtr);
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique.NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique>.NativeClassPtr, "<>4__this");
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique.NativeFieldInfoPtr_deferredPurchases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique>.NativeClassPtr, "deferredPurchases");
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique>.NativeClassPtr, 100663585);
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique.NativeMethodInfoPtr__OnFetchedPurchase_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique>.NativeClassPtr, 100663586);
			}

			// Token: 0x0600033A RID: 826 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x0600033B RID: 827 RVA: 0x00010730 File Offset: 0x0000E930
			// (set) Token: 0x0600033C RID: 828 RVA: 0x00010764 File Offset: 0x0000E964
			public unsafe GoogleFetchPurchases field_Public_GoogleFetchPurchases_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique.NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleFetchPurchases>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique.NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x0600033D RID: 829 RVA: 0x0001078C File Offset: 0x0000E98C
			// (set) Token: 0x0600033E RID: 830 RVA: 0x000107C0 File Offset: 0x0000E9C0
			public unsafe List<IGooglePurchase> deferredPurchases
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique.NativeFieldInfoPtr_deferredPurchases);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IGooglePurchase>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedGoLi1IGdeUnique.NativeFieldInfoPtr_deferredPurchases), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001E5 RID: 485
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GoogleFetchPurchases_0;

			// Token: 0x040001E6 RID: 486
			private static readonly IntPtr NativeFieldInfoPtr_deferredPurchases;

			// Token: 0x040001E7 RID: 487
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001E8 RID: 488
			private static readonly IntPtr NativeMethodInfoPtr__OnFetchedPurchase_b__0_Internal_Void_0;
		}

		// Token: 0x02000053 RID: 83
		[ObfuscatedName("UnityEngine.Purchasing.GoogleFetchPurchases/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique : Object
		{
			// Token: 0x0600033F RID: 831 RVA: 0x000107E8 File Offset: 0x0000E9E8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000340 RID: 832 RVA: 0x00010834 File Offset: 0x0000EA34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064018, XrefRangeEnd = 1064022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _PurchaseIsPurchased_b__11_0(IGooglePurchase purchase)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeMethodInfoPtr__PurchaseIsPurchased_b__11_0_Internal_Boolean_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000341 RID: 833 RVA: 0x0001089C File Offset: 0x0000EA9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064022, XrefRangeEnd = 1064026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _PurchaseIsPending_b__12_0(IGooglePurchase purchase)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeMethodInfoPtr__PurchaseIsPending_b__12_0_Internal_Boolean_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000342 RID: 834 RVA: 0x00010904 File Offset: 0x0000EB04
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique()
			{
				Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleFetchPurchases>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique>.NativeClassPtr);
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique>.NativeClassPtr, "<>9");
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique>.NativeClassPtr, "<>9__11_0");
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique>.NativeClassPtr, "<>9__12_0");
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique>.NativeClassPtr, 100663588);
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeMethodInfoPtr__PurchaseIsPurchased_b__11_0_Internal_Boolean_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique>.NativeClassPtr, 100663589);
				GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeMethodInfoPtr__PurchaseIsPending_b__12_0_Internal_Boolean_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique>.NativeClassPtr, 100663590);
			}

			// Token: 0x06000343 RID: 835 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000344 RID: 836 RVA: 0x000109A8 File Offset: 0x0000EBA8
			// (set) Token: 0x06000345 RID: 837 RVA: 0x000109D3 File Offset: 0x0000EBD3
			public unsafe static GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000346 RID: 838 RVA: 0x000109E8 File Offset: 0x0000EBE8
			// (set) Token: 0x06000347 RID: 839 RVA: 0x00010A13 File Offset: 0x0000EC13
			public unsafe static Func<IGooglePurchase, bool> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IGooglePurchase, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000348 RID: 840 RVA: 0x00010A28 File Offset: 0x0000EC28
			// (set) Token: 0x06000349 RID: 841 RVA: 0x00010A53 File Offset: 0x0000EC53
			public unsafe static Func<IGooglePurchase, bool> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IGooglePurchase, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GoogleFetchPurchases.ObjectCompilerGeneratedNPrivateSealedObFu2IGBoFu2IGBoUnique.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001E9 RID: 489
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040001EA RID: 490
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x040001EB RID: 491
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x040001EC RID: 492
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001ED RID: 493
			private static readonly IntPtr NativeMethodInfoPtr__PurchaseIsPurchased_b__11_0_Internal_Boolean_IGooglePurchase_0;

			// Token: 0x040001EE RID: 494
			private static readonly IntPtr NativeMethodInfoPtr__PurchaseIsPending_b__12_0_Internal_Boolean_IGooglePurchase_0;
		}
	}
}
