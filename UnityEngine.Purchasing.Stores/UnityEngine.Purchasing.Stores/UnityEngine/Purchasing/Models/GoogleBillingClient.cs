using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Telemetry;
using UnityEngine.Purchasing.Utils;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000F1 RID: 241
	public class GoogleBillingClient : Object
	{
		// Token: 0x060008A3 RID: 2211 RVA: 0x00028794 File Offset: 0x00026994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070017, XrefRangeEnd = 1070023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaClass GetSkuDetailsParamClass()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_GetSkuDetailsParamClass_Private_Static_AndroidJavaClass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaClass>(intPtr3) : null;
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x000287DC File Offset: 0x000269DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070023, XrefRangeEnd = 1070029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaClass GetBillingFlowParamClass()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_GetBillingFlowParamClass_Private_Static_AndroidJavaClass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaClass>(intPtr3) : null;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00028824 File Offset: 0x00026A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070029, XrefRangeEnd = 1070035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaClass GetSubscriptionUpdateParamClass()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_GetSubscriptionUpdateParamClass_Private_Static_AndroidJavaClass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaClass>(intPtr3) : null;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0002886C File Offset: 0x00026A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070035, XrefRangeEnd = 1070041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaClass GetConsumeParamsClass()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_GetConsumeParamsClass_Private_Static_AndroidJavaClass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaClass>(intPtr3) : null;
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x000288B4 File Offset: 0x00026AB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070041, XrefRangeEnd = 1070047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaClass GetAcknowledgePurchaseParamsClass()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_GetAcknowledgePurchaseParamsClass_Private_Static_AndroidJavaClass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaClass>(intPtr3) : null;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x000288FC File Offset: 0x00026AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070047, XrefRangeEnd = 1070053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaClass GetBillingClientClass()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_GetBillingClientClass_Private_Static_AndroidJavaClass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaClass>(intPtr3) : null;
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00028944 File Offset: 0x00026B44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070102, RefRangeEnd = 1070103, XrefRangeStart = 1070053, XrefRangeEnd = 1070102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GoogleBillingClient(IGooglePurchaseUpdatedListener googlePurchaseUpdatedListener, IUtil util, ITelemetryDiagnostics telemetryDiagnostics)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePurchaseUpdatedListener);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnostics);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePurchaseUpdatedListener_IUtil_ITelemetryDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x000289D8 File Offset: 0x00026BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070103, XrefRangeEnd = 1070115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void StartConnection(IBillingClientStateListener billingClientStateListener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingClientStateListener);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_StartConnection_Public_Virtual_Final_New_Void_IBillingClientStateListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00028A34 File Offset: 0x00026C34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070115, XrefRangeEnd = 1070124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GoogleBillingConnectionState GetConnectionState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_GetConnectionState_Public_Virtual_Final_New_GoogleBillingConnectionState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00028A84 File Offset: 0x00026C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070124, XrefRangeEnd = 1070144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void QueryPurchasesAsync(string skuType, Action<IGoogleBillingResult, IEnumerable<IAndroidJavaObjectWrapper>> onQueryPurchasesResponse)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(skuType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onQueryPurchasesResponse);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_QueryPurchasesAsync_Public_Virtual_Final_New_Void_String_Action_2_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00028AF8 File Offset: 0x00026CF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070144, XrefRangeEnd = 1070206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void QuerySkuDetailsAsync(List<string> skus, string type, Action<IGoogleBillingResult, List<AndroidJavaObject>> onSkuDetailsResponseAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSkuDetailsResponseAction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_QuerySkuDetailsAsync_Public_Virtual_Final_New_Void_List_1_String_String_Action_2_IGoogleBillingResult_List_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00028B84 File Offset: 0x00026D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070206, XrefRangeEnd = 1070226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AndroidJavaObject LaunchBillingFlow(AndroidJavaObject sku, string oldPurchaseToken, Nullable<GooglePlayProrationMode> prorationMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sku);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(oldPurchaseToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(prorationMode));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_LaunchBillingFlow_Public_Virtual_Final_New_AndroidJavaObject_AndroidJavaObject_String_Nullable_1_GooglePlayProrationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00028C28 File Offset: 0x00026E28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070289, RefRangeEnd = 1070290, XrefRangeStart = 1070226, XrefRangeEnd = 1070289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject MakeBillingFlowParams(AndroidJavaObject sku, string oldPurchaseToken, Nullable<GooglePlayProrationMode> prorationMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sku);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(oldPurchaseToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(prorationMode));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_MakeBillingFlowParams_Private_AndroidJavaObject_AndroidJavaObject_String_Nullable_1_GooglePlayProrationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00028CCC File Offset: 0x00026ECC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070331, RefRangeEnd = 1070332, XrefRangeStart = 1070290, XrefRangeEnd = 1070331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaObject BuildSubscriptionUpdateParams(string oldPurchaseToken, GooglePlayProrationMode prorationMode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(oldPurchaseToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prorationMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_BuildSubscriptionUpdateParams_Private_Static_AndroidJavaObject_String_GooglePlayProrationMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00028D40 File Offset: 0x00026F40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070332, XrefRangeEnd = 1070342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject SetObfuscatedProfileIdIfNeeded(AndroidJavaObject billingFlowParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingFlowParams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_SetObfuscatedProfileIdIfNeeded_Private_AndroidJavaObject_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
			}
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00028DB0 File Offset: 0x00026FB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070342, XrefRangeEnd = 1070352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AndroidJavaObject SetObfuscatedAccountIdIfNeeded(AndroidJavaObject billingFlowParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingFlowParams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_SetObfuscatedAccountIdIfNeeded_Private_AndroidJavaObject_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00028E20 File Offset: 0x00027020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070352, XrefRangeEnd = 1070403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ConsumeAsync(string purchaseToken, Action<IGoogleBillingResult> onConsume)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onConsume);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_ConsumeAsync_Public_Virtual_Final_New_Void_String_Action_1_IGoogleBillingResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00028E94 File Offset: 0x00027094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070403, XrefRangeEnd = 1070454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AcknowledgePurchase(string purchaseToken, Action<IGoogleBillingResult> onAcknowledge)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onAcknowledge);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingClient.NativeMethodInfoPtr_AcknowledgePurchase_Public_Virtual_Final_New_Void_String_Action_1_IGoogleBillingResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00028F08 File Offset: 0x00027108
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleBillingClient()
		{
			Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Models", "GoogleBillingClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr);
			GoogleBillingClient.NativeFieldInfoPtr_m_BillingClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, "m_BillingClient");
			GoogleBillingClient.NativeFieldInfoPtr_m_ObfuscatedAccountId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, "m_ObfuscatedAccountId");
			GoogleBillingClient.NativeFieldInfoPtr_m_ObfuscatedProfileId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, "m_ObfuscatedProfileId");
			GoogleBillingClient.NativeFieldInfoPtr_m_Util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, "m_Util");
			GoogleBillingClient.NativeFieldInfoPtr_m_TelemetryDiagnostics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, "m_TelemetryDiagnostics");
			GoogleBillingClient.NativeMethodInfoPtr_GetSkuDetailsParamClass_Private_Static_AndroidJavaClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664137);
			GoogleBillingClient.NativeMethodInfoPtr_GetBillingFlowParamClass_Private_Static_AndroidJavaClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664138);
			GoogleBillingClient.NativeMethodInfoPtr_GetSubscriptionUpdateParamClass_Private_Static_AndroidJavaClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664139);
			GoogleBillingClient.NativeMethodInfoPtr_GetConsumeParamsClass_Private_Static_AndroidJavaClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664140);
			GoogleBillingClient.NativeMethodInfoPtr_GetAcknowledgePurchaseParamsClass_Private_Static_AndroidJavaClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664141);
			GoogleBillingClient.NativeMethodInfoPtr_GetBillingClientClass_Private_Static_AndroidJavaClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664142);
			GoogleBillingClient.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePurchaseUpdatedListener_IUtil_ITelemetryDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664143);
			GoogleBillingClient.NativeMethodInfoPtr_StartConnection_Public_Virtual_Final_New_Void_IBillingClientStateListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664144);
			GoogleBillingClient.NativeMethodInfoPtr_GetConnectionState_Public_Virtual_Final_New_GoogleBillingConnectionState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664145);
			GoogleBillingClient.NativeMethodInfoPtr_QueryPurchasesAsync_Public_Virtual_Final_New_Void_String_Action_2_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664146);
			GoogleBillingClient.NativeMethodInfoPtr_QuerySkuDetailsAsync_Public_Virtual_Final_New_Void_List_1_String_String_Action_2_IGoogleBillingResult_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664147);
			GoogleBillingClient.NativeMethodInfoPtr_LaunchBillingFlow_Public_Virtual_Final_New_AndroidJavaObject_AndroidJavaObject_String_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664148);
			GoogleBillingClient.NativeMethodInfoPtr_MakeBillingFlowParams_Private_AndroidJavaObject_AndroidJavaObject_String_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664149);
			GoogleBillingClient.NativeMethodInfoPtr_BuildSubscriptionUpdateParams_Private_Static_AndroidJavaObject_String_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664150);
			GoogleBillingClient.NativeMethodInfoPtr_SetObfuscatedProfileIdIfNeeded_Private_AndroidJavaObject_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664151);
			GoogleBillingClient.NativeMethodInfoPtr_SetObfuscatedAccountIdIfNeeded_Private_AndroidJavaObject_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664152);
			GoogleBillingClient.NativeMethodInfoPtr_ConsumeAsync_Public_Virtual_Final_New_Void_String_Action_1_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664153);
			GoogleBillingClient.NativeMethodInfoPtr_AcknowledgePurchase_Public_Virtual_Final_New_Void_String_Action_1_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingClient>.NativeClassPtr, 100664154);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00002510 File Offset: 0x00000710
		public GoogleBillingClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00029104 File Offset: 0x00027304
		// (set) Token: 0x060008B8 RID: 2232 RVA: 0x00029138 File Offset: 0x00027338
		public unsafe AndroidJavaObject m_BillingClient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingClient.NativeFieldInfoPtr_m_BillingClient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingClient.NativeFieldInfoPtr_m_BillingClient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00029160 File Offset: 0x00027360
		// (set) Token: 0x060008BA RID: 2234 RVA: 0x00029189 File Offset: 0x00027389
		public unsafe string m_ObfuscatedAccountId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingClient.NativeFieldInfoPtr_m_ObfuscatedAccountId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingClient.NativeFieldInfoPtr_m_ObfuscatedAccountId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x000291B0 File Offset: 0x000273B0
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x000291D9 File Offset: 0x000273D9
		public unsafe string m_ObfuscatedProfileId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingClient.NativeFieldInfoPtr_m_ObfuscatedProfileId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingClient.NativeFieldInfoPtr_m_ObfuscatedProfileId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x00029200 File Offset: 0x00027400
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x00029234 File Offset: 0x00027434
		public unsafe IUtil m_Util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingClient.NativeFieldInfoPtr_m_Util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingClient.NativeFieldInfoPtr_m_Util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0002925C File Offset: 0x0002745C
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x00029290 File Offset: 0x00027490
		public unsafe ITelemetryDiagnostics m_TelemetryDiagnostics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingClient.NativeFieldInfoPtr_m_TelemetryDiagnostics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleBillingClient.NativeFieldInfoPtr_m_TelemetryDiagnostics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400058D RID: 1421
		private static readonly IntPtr NativeFieldInfoPtr_m_BillingClient;

		// Token: 0x0400058E RID: 1422
		private static readonly IntPtr NativeFieldInfoPtr_m_ObfuscatedAccountId;

		// Token: 0x0400058F RID: 1423
		private static readonly IntPtr NativeFieldInfoPtr_m_ObfuscatedProfileId;

		// Token: 0x04000590 RID: 1424
		private static readonly IntPtr NativeFieldInfoPtr_m_Util;

		// Token: 0x04000591 RID: 1425
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryDiagnostics;

		// Token: 0x04000592 RID: 1426
		private static readonly IntPtr NativeMethodInfoPtr_GetSkuDetailsParamClass_Private_Static_AndroidJavaClass_0;

		// Token: 0x04000593 RID: 1427
		private static readonly IntPtr NativeMethodInfoPtr_GetBillingFlowParamClass_Private_Static_AndroidJavaClass_0;

		// Token: 0x04000594 RID: 1428
		private static readonly IntPtr NativeMethodInfoPtr_GetSubscriptionUpdateParamClass_Private_Static_AndroidJavaClass_0;

		// Token: 0x04000595 RID: 1429
		private static readonly IntPtr NativeMethodInfoPtr_GetConsumeParamsClass_Private_Static_AndroidJavaClass_0;

		// Token: 0x04000596 RID: 1430
		private static readonly IntPtr NativeMethodInfoPtr_GetAcknowledgePurchaseParamsClass_Private_Static_AndroidJavaClass_0;

		// Token: 0x04000597 RID: 1431
		private static readonly IntPtr NativeMethodInfoPtr_GetBillingClientClass_Private_Static_AndroidJavaClass_0;

		// Token: 0x04000598 RID: 1432
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGooglePurchaseUpdatedListener_IUtil_ITelemetryDiagnostics_0;

		// Token: 0x04000599 RID: 1433
		private static readonly IntPtr NativeMethodInfoPtr_StartConnection_Public_Virtual_Final_New_Void_IBillingClientStateListener_0;

		// Token: 0x0400059A RID: 1434
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectionState_Public_Virtual_Final_New_GoogleBillingConnectionState_0;

		// Token: 0x0400059B RID: 1435
		private static readonly IntPtr NativeMethodInfoPtr_QueryPurchasesAsync_Public_Virtual_Final_New_Void_String_Action_2_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0;

		// Token: 0x0400059C RID: 1436
		private static readonly IntPtr NativeMethodInfoPtr_QuerySkuDetailsAsync_Public_Virtual_Final_New_Void_List_1_String_String_Action_2_IGoogleBillingResult_List_1_AndroidJavaObject_0;

		// Token: 0x0400059D RID: 1437
		private static readonly IntPtr NativeMethodInfoPtr_LaunchBillingFlow_Public_Virtual_Final_New_AndroidJavaObject_AndroidJavaObject_String_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x0400059E RID: 1438
		private static readonly IntPtr NativeMethodInfoPtr_MakeBillingFlowParams_Private_AndroidJavaObject_AndroidJavaObject_String_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x0400059F RID: 1439
		private static readonly IntPtr NativeMethodInfoPtr_BuildSubscriptionUpdateParams_Private_Static_AndroidJavaObject_String_GooglePlayProrationMode_0;

		// Token: 0x040005A0 RID: 1440
		private static readonly IntPtr NativeMethodInfoPtr_SetObfuscatedProfileIdIfNeeded_Private_AndroidJavaObject_AndroidJavaObject_0;

		// Token: 0x040005A1 RID: 1441
		private static readonly IntPtr NativeMethodInfoPtr_SetObfuscatedAccountIdIfNeeded_Private_AndroidJavaObject_AndroidJavaObject_0;

		// Token: 0x040005A2 RID: 1442
		private static readonly IntPtr NativeMethodInfoPtr_ConsumeAsync_Public_Virtual_Final_New_Void_String_Action_1_IGoogleBillingResult_0;

		// Token: 0x040005A3 RID: 1443
		private static readonly IntPtr NativeMethodInfoPtr_AcknowledgePurchase_Public_Virtual_Final_New_Void_String_Action_1_IGoogleBillingResult_0;
	}
}
