using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000026 RID: 38
	public class GooglePurchaseUpdatedListener : AndroidJavaProxy
	{
		// Token: 0x06000153 RID: 339 RVA: 0x00007B00 File Offset: 0x00005D00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062721, XrefRangeEnd = 1062733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePurchaseUpdatedListener(IGoogleLastKnownProductService googleLastKnownProductService, IGooglePurchaseCallback googlePurchaseCallback, IGooglePurchaseBuilder purchaseBuilder, IGoogleCachedQuerySkuDetailsService googleCachedQuerySkuDetailsService, IGooglePurchaseStateEnumProvider googlePurchaseStateEnumProvider, IGoogleQueryPurchasesService googleQueryPurchasesService = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googleLastKnownProductService);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googlePurchaseCallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchaseBuilder);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googleCachedQuerySkuDetailsService);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googlePurchaseStateEnumProvider);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googleQueryPurchasesService);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleLastKnownProductService_IGooglePurchaseCallback_IGooglePurchaseBuilder_IGoogleCachedQuerySkuDetailsService_IGooglePurchaseStateEnumProvider_IGoogleQueryPurchasesService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00007BDC File Offset: 0x00005DDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGoogleQueryPurchaseService(IGoogleQueryPurchasesService googleFetchPurchases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googleFetchPurchases);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_SetGoogleQueryPurchaseService_Public_Void_IGoogleQueryPurchasesService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00007C38 File Offset: 0x00005E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062733, XrefRangeEnd = 1062746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onPurchasesUpdated(AndroidJavaObject billingResult, AndroidJavaObject javaPurchasesList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(javaPurchasesList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_onPurchasesUpdated_Private_Void_AndroidJavaObject_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00007CAC File Offset: 0x00005EAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1062781, RefRangeEnd = 1062782, XrefRangeStart = 1062746, XrefRangeEnd = 1062781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchasesUpdated(IGoogleBillingResult result, List<IGooglePurchase> purchases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchases);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchasesUpdated_Internal_Void_IGoogleBillingResult_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00007D20 File Offset: 0x00005F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062782, XrefRangeEnd = 1062794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleResultOkCases(IGoogleBillingResult result, List<IGooglePurchase> purchases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchases);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandleResultOkCases_Private_Void_IGoogleBillingResult_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00007D94 File Offset: 0x00005F94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1062804, RefRangeEnd = 1062806, XrefRangeStart = 1062794, XrefRangeEnd = 1062804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleErrorCases(IGoogleBillingResult billingResult, List<IGooglePurchase> purchases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchases);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandleErrorCases_Private_Void_IGoogleBillingResult_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00007E08 File Offset: 0x00006008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062806, XrefRangeEnd = 1062866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleErrorGoogleBillingResult(IGoogleBillingResult billingResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandleErrorGoogleBillingResult_Private_Void_IGoogleBillingResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00007E64 File Offset: 0x00006064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062866, XrefRangeEnd = 1062873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleUserCancelledPurchaseFailure(IGoogleBillingResult billingResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandleUserCancelledPurchaseFailure_Private_Void_IGoogleBillingResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00007EC0 File Offset: 0x000060C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062873, XrefRangeEnd = 1062886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleUserCancelledPurchaseFailure(IGoogleBillingResult billingResult, List<IGooglePurchase> googlePurchases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googlePurchases);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandleUserCancelledPurchaseFailure_Private_Void_IGoogleBillingResult_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00007F34 File Offset: 0x00006134
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1062900, RefRangeEnd = 1062902, XrefRangeStart = 1062886, XrefRangeEnd = 1062900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyOnPurchases(List<IGooglePurchase> purchases, Action<IGooglePurchase> action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchases);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_ApplyOnPurchases_Private_Void_List_1_IGooglePurchase_Action_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00007FA8 File Offset: 0x000061A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1062923, RefRangeEnd = 1062924, XrefRangeStart = 1062902, XrefRangeEnd = 1062923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyOnPurchases(IEnumerable<IGooglePurchase> purchases, IGoogleBillingResult billingResult, Action<IGooglePurchase, string> action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchases);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_ApplyOnPurchases_Private_Void_IEnumerable_1_IGooglePurchase_IGoogleBillingResult_Action_2_IGooglePurchase_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00008034 File Offset: 0x00006234
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1062950, RefRangeEnd = 1062952, XrefRangeStart = 1062924, XrefRangeEnd = 1062950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseOk(IGooglePurchase googlePurchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePurchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchaseOk_Private_Void_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00008090 File Offset: 0x00006290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062952, XrefRangeEnd = 1062975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandlePurchasedProduct(IGooglePurchase googlePurchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePurchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandlePurchasedProduct_Private_Void_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000080EC File Offset: 0x000062EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062975, XrefRangeEnd = 1062982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDeferredSubscriptionChange(IGooglePurchase googlePurchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePurchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_IsDeferredSubscriptionChange_Private_Boolean_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00008154 File Offset: 0x00006354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062982, XrefRangeEnd = 1062987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLastProrationModeDeferred()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_IsLastProrationModeDeferred_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x000081A4 File Offset: 0x000063A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062987, XrefRangeEnd = 1063001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseCancelled(IGoogleBillingResult billingResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchaseCancelled_Private_Void_IGoogleBillingResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00008200 File Offset: 0x00006400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063001, XrefRangeEnd = 1063014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseCancelled(IGooglePurchase googlePurchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePurchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchaseCancelled_Private_Void_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000825C File Offset: 0x0000645C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063014, XrefRangeEnd = 1063027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseAlreadyOwned(IGooglePurchase googlePurchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePurchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchaseAlreadyOwned_Private_Void_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000082B8 File Offset: 0x000064B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063027, XrefRangeEnd = 1063041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseFailed(IGooglePurchase googlePurchase, string debugMessage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePurchase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(debugMessage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchaseFailed_Private_Void_IGooglePurchase_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000832C File Offset: 0x0000652C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063041, XrefRangeEnd = 1063049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _HandleUserCancelledPurchaseFailure_b__15_0(IGooglePurchase purchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener.NativeMethodInfoPtr__HandleUserCancelledPurchaseFailure_b__15_0_Private_Boolean_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00008394 File Offset: 0x00006594
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePurchaseUpdatedListener()
		{
			Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePurchaseUpdatedListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr);
			GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_LastKnownProductService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, "m_LastKnownProductService");
			GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GooglePurchaseCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, "m_GooglePurchaseCallback");
			GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_PurchaseBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, "m_PurchaseBuilder");
			GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GoogleCachedQuerySkuDetailsService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, "m_GoogleCachedQuerySkuDetailsService");
			GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GooglePurchaseStateEnumProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, "m_GooglePurchaseStateEnumProvider");
			GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GoogleQueryPurchasesService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, "m_GoogleQueryPurchasesService");
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleLastKnownProductService_IGooglePurchaseCallback_IGooglePurchaseBuilder_IGoogleCachedQuerySkuDetailsService_IGooglePurchaseStateEnumProvider_IGoogleQueryPurchasesService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663408);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_SetGoogleQueryPurchaseService_Public_Void_IGoogleQueryPurchasesService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663409);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_onPurchasesUpdated_Private_Void_AndroidJavaObject_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663410);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchasesUpdated_Internal_Void_IGoogleBillingResult_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663411);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandleResultOkCases_Private_Void_IGoogleBillingResult_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663412);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandleErrorCases_Private_Void_IGoogleBillingResult_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663413);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandleErrorGoogleBillingResult_Private_Void_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663414);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandleUserCancelledPurchaseFailure_Private_Void_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663415);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandleUserCancelledPurchaseFailure_Private_Void_IGoogleBillingResult_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663416);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_ApplyOnPurchases_Private_Void_List_1_IGooglePurchase_Action_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663417);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_ApplyOnPurchases_Private_Void_IEnumerable_1_IGooglePurchase_IGoogleBillingResult_Action_2_IGooglePurchase_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663418);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchaseOk_Private_Void_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663419);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_HandlePurchasedProduct_Private_Void_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663420);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_IsDeferredSubscriptionChange_Private_Boolean_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663421);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_IsLastProrationModeDeferred_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663422);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchaseCancelled_Private_Void_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663423);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchaseCancelled_Private_Void_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663424);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchaseAlreadyOwned_Private_Void_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663425);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr_OnPurchaseFailed_Private_Void_IGooglePurchase_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663426);
			GooglePurchaseUpdatedListener.NativeMethodInfoPtr__HandleUserCancelledPurchaseFailure_b__15_0_Private_Boolean_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, 100663427);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00007464 File Offset: 0x00005664
		public GooglePurchaseUpdatedListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000085CC File Offset: 0x000067CC
		// (set) Token: 0x0600016A RID: 362 RVA: 0x00008600 File Offset: 0x00006800
		public unsafe IGoogleLastKnownProductService m_LastKnownProductService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_LastKnownProductService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleLastKnownProductService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_LastKnownProductService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00008628 File Offset: 0x00006828
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0000865C File Offset: 0x0000685C
		public unsafe IGooglePurchaseCallback m_GooglePurchaseCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GooglePurchaseCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePurchaseCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GooglePurchaseCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00008684 File Offset: 0x00006884
		// (set) Token: 0x0600016E RID: 366 RVA: 0x000086B8 File Offset: 0x000068B8
		public unsafe IGooglePurchaseBuilder m_PurchaseBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_PurchaseBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePurchaseBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_PurchaseBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600016F RID: 367 RVA: 0x000086E0 File Offset: 0x000068E0
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00008714 File Offset: 0x00006914
		public unsafe IGoogleCachedQuerySkuDetailsService m_GoogleCachedQuerySkuDetailsService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GoogleCachedQuerySkuDetailsService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleCachedQuerySkuDetailsService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GoogleCachedQuerySkuDetailsService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0000873C File Offset: 0x0000693C
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00008770 File Offset: 0x00006970
		public unsafe IGooglePurchaseStateEnumProvider m_GooglePurchaseStateEnumProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GooglePurchaseStateEnumProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePurchaseStateEnumProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GooglePurchaseStateEnumProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00008798 File Offset: 0x00006998
		// (set) Token: 0x06000174 RID: 372 RVA: 0x000087CC File Offset: 0x000069CC
		public unsafe IGoogleQueryPurchasesService m_GoogleQueryPurchasesService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GoogleQueryPurchasesService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleQueryPurchasesService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener.NativeFieldInfoPtr_m_GoogleQueryPurchasesService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeFieldInfoPtr_m_LastKnownProductService;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePurchaseCallback;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeFieldInfoPtr_m_PurchaseBuilder;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeFieldInfoPtr_m_GoogleCachedQuerySkuDetailsService;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePurchaseStateEnumProvider;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeFieldInfoPtr_m_GoogleQueryPurchasesService;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGoogleLastKnownProductService_IGooglePurchaseCallback_IGooglePurchaseBuilder_IGoogleCachedQuerySkuDetailsService_IGooglePurchaseStateEnumProvider_IGoogleQueryPurchasesService_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_SetGoogleQueryPurchaseService_Public_Void_IGoogleQueryPurchasesService_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_onPurchasesUpdated_Private_Void_AndroidJavaObject_AndroidJavaObject_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchasesUpdated_Internal_Void_IGoogleBillingResult_List_1_IGooglePurchase_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_HandleResultOkCases_Private_Void_IGoogleBillingResult_List_1_IGooglePurchase_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_HandleErrorCases_Private_Void_IGoogleBillingResult_List_1_IGooglePurchase_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_HandleErrorGoogleBillingResult_Private_Void_IGoogleBillingResult_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_HandleUserCancelledPurchaseFailure_Private_Void_IGoogleBillingResult_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_HandleUserCancelledPurchaseFailure_Private_Void_IGoogleBillingResult_List_1_IGooglePurchase_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_ApplyOnPurchases_Private_Void_List_1_IGooglePurchase_Action_1_IGooglePurchase_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_ApplyOnPurchases_Private_Void_IEnumerable_1_IGooglePurchase_IGoogleBillingResult_Action_2_IGooglePurchase_String_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseOk_Private_Void_IGooglePurchase_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_HandlePurchasedProduct_Private_Void_IGooglePurchase_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_IsDeferredSubscriptionChange_Private_Boolean_IGooglePurchase_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr_IsLastProrationModeDeferred_Private_Boolean_0;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseCancelled_Private_Void_IGoogleBillingResult_0;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseCancelled_Private_Void_IGooglePurchase_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseAlreadyOwned_Private_Void_IGooglePurchase_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Private_Void_IGooglePurchase_String_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr__HandleUserCancelledPurchaseFailure_b__15_0_Private_Boolean_IGooglePurchase_0;

		// Token: 0x02000027 RID: 39
		[ObfuscatedName("UnityEngine.Purchasing.GooglePurchaseUpdatedListener/<HandleUserCancelledPurchaseFailure>d__14")]
		public sealed class _HandleUserCancelledPurchaseFailure_d__14 : ValueType
		{
			// Token: 0x06000175 RID: 373 RVA: 0x000087F4 File Offset: 0x000069F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062679, XrefRangeEnd = 1062721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000176 RID: 374 RVA: 0x0000883C File Offset: 0x00006A3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000177 RID: 375 RVA: 0x0000889C File Offset: 0x00006A9C
			// Note: this type is marked as 'beforefieldinit'.
			static _HandleUserCancelledPurchaseFailure_d__14()
			{
				Il2CppClassPointerStore<GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePurchaseUpdatedListener>.NativeClassPtr, "<HandleUserCancelledPurchaseFailure>d__14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14>.NativeClassPtr);
				GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14>.NativeClassPtr, "<>1__state");
				GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14>.NativeClassPtr, "<>t__builder");
				GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr_field_Public_GooglePurchaseUpdatedListener_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14>.NativeClassPtr, "<>4__this");
				GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr_billingResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14>.NativeClassPtr, "billingResult");
				GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14>.NativeClassPtr, "<>u__1");
				GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14>.NativeClassPtr, 100663428);
				GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14>.NativeClassPtr, 100663429);
			}

			// Token: 0x06000178 RID: 376 RVA: 0x000036AF File Offset: 0x000018AF
			public _HandleUserCancelledPurchaseFailure_d__14(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000179 RID: 377 RVA: 0x00008953 File Offset: 0x00006B53
			public _HandleUserCancelledPurchaseFailure_d__14()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14>.NativeClassPtr))
			{
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x0600017A RID: 378 RVA: 0x00008968 File Offset: 0x00006B68
			// (set) Token: 0x0600017B RID: 379 RVA: 0x00008990 File Offset: 0x00006B90
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x0600017C RID: 380 RVA: 0x000089B4 File Offset: 0x00006BB4
			// (set) Token: 0x0600017D RID: 381 RVA: 0x000089E6 File Offset: 0x00006BE6
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x0600017E RID: 382 RVA: 0x00008A1C File Offset: 0x00006C1C
			// (set) Token: 0x0600017F RID: 383 RVA: 0x00008A50 File Offset: 0x00006C50
			public unsafe GooglePurchaseUpdatedListener field_Public_GooglePurchaseUpdatedListener_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr_field_Public_GooglePurchaseUpdatedListener_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GooglePurchaseUpdatedListener>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr_field_Public_GooglePurchaseUpdatedListener_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x06000180 RID: 384 RVA: 0x00008A78 File Offset: 0x00006C78
			// (set) Token: 0x06000181 RID: 385 RVA: 0x00008AAC File Offset: 0x00006CAC
			public unsafe IGoogleBillingResult billingResult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr_billingResult);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleBillingResult>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr_billingResult), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x06000182 RID: 386 RVA: 0x00008AD4 File Offset: 0x00006CD4
			// (set) Token: 0x06000183 RID: 387 RVA: 0x00008B08 File Offset: 0x00006D08
			public unsafe TaskAwaiter<List<IGooglePurchase>> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<List<IGooglePurchase>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseUpdatedListener._HandleUserCancelledPurchaseFailure_d__14.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GooglePurchaseUpdatedListener_0;

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeFieldInfoPtr_billingResult;

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000DA RID: 218
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
