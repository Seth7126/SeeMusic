using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Models;
using UnityEngine.Purchasing.Utils;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000D3 RID: 211
	public class IGoogleBillingClient : Il2CppObjectBase
	{
		// Token: 0x0600080D RID: 2061 RVA: 0x000259C0 File Offset: 0x00023BC0
		[CallerCount(0)]
		public unsafe virtual void StartConnection(IBillingClientStateListener billingClientStateListener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingClientStateListener);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleBillingClient.NativeMethodInfoPtr_StartConnection_Public_Abstract_Virtual_New_Void_IBillingClientStateListener_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00025A24 File Offset: 0x00023C24
		[CallerCount(0)]
		public unsafe virtual GoogleBillingConnectionState GetConnectionState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleBillingClient.NativeMethodInfoPtr_GetConnectionState_Public_Abstract_Virtual_New_GoogleBillingConnectionState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00025A80 File Offset: 0x00023C80
		[CallerCount(0)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleBillingClient.NativeMethodInfoPtr_QueryPurchasesAsync_Public_Abstract_Virtual_New_Void_String_Action_2_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00025AFC File Offset: 0x00023CFC
		[CallerCount(0)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleBillingClient.NativeMethodInfoPtr_QuerySkuDetailsAsync_Public_Abstract_Virtual_New_Void_List_1_String_String_Action_2_IGoogleBillingResult_List_1_AndroidJavaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00025B90 File Offset: 0x00023D90
		[CallerCount(0)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleBillingClient.NativeMethodInfoPtr_LaunchBillingFlow_Public_Abstract_Virtual_New_AndroidJavaObject_AndroidJavaObject_String_Nullable_1_GooglePlayProrationMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00025C40 File Offset: 0x00023E40
		[CallerCount(0)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleBillingClient.NativeMethodInfoPtr_ConsumeAsync_Public_Abstract_Virtual_New_Void_String_Action_1_IGoogleBillingResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00025CBC File Offset: 0x00023EBC
		[CallerCount(0)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleBillingClient.NativeMethodInfoPtr_AcknowledgePurchase_Public_Abstract_Virtual_New_Void_String_Action_1_IGoogleBillingResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00025D38 File Offset: 0x00023F38
		// Note: this type is marked as 'beforefieldinit'.
		static IGoogleBillingClient()
		{
			Il2CppClassPointerStore<IGoogleBillingClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IGoogleBillingClient");
			IGoogleBillingClient.NativeMethodInfoPtr_StartConnection_Public_Abstract_Virtual_New_Void_IBillingClientStateListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleBillingClient>.NativeClassPtr, 100664061);
			IGoogleBillingClient.NativeMethodInfoPtr_GetConnectionState_Public_Abstract_Virtual_New_GoogleBillingConnectionState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleBillingClient>.NativeClassPtr, 100664062);
			IGoogleBillingClient.NativeMethodInfoPtr_QueryPurchasesAsync_Public_Abstract_Virtual_New_Void_String_Action_2_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleBillingClient>.NativeClassPtr, 100664063);
			IGoogleBillingClient.NativeMethodInfoPtr_QuerySkuDetailsAsync_Public_Abstract_Virtual_New_Void_List_1_String_String_Action_2_IGoogleBillingResult_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleBillingClient>.NativeClassPtr, 100664064);
			IGoogleBillingClient.NativeMethodInfoPtr_LaunchBillingFlow_Public_Abstract_Virtual_New_AndroidJavaObject_AndroidJavaObject_String_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleBillingClient>.NativeClassPtr, 100664065);
			IGoogleBillingClient.NativeMethodInfoPtr_ConsumeAsync_Public_Abstract_Virtual_New_Void_String_Action_1_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleBillingClient>.NativeClassPtr, 100664066);
			IGoogleBillingClient.NativeMethodInfoPtr_AcknowledgePurchase_Public_Abstract_Virtual_New_Void_String_Action_1_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleBillingClient>.NativeClassPtr, 100664067);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGoogleBillingClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_StartConnection_Public_Abstract_Virtual_New_Void_IBillingClientStateListener_0;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_GetConnectionState_Public_Abstract_Virtual_New_GoogleBillingConnectionState_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_QueryPurchasesAsync_Public_Abstract_Virtual_New_Void_String_Action_2_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr_QuerySkuDetailsAsync_Public_Abstract_Virtual_New_Void_List_1_String_String_Action_2_IGoogleBillingResult_List_1_AndroidJavaObject_0;

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeMethodInfoPtr_LaunchBillingFlow_Public_Abstract_Virtual_New_AndroidJavaObject_AndroidJavaObject_String_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeMethodInfoPtr_ConsumeAsync_Public_Abstract_Virtual_New_Void_String_Action_1_IGoogleBillingResult_0;

		// Token: 0x0400053D RID: 1341
		private static readonly IntPtr NativeMethodInfoPtr_AcknowledgePurchase_Public_Abstract_Virtual_New_Void_String_Action_1_IGoogleBillingResult_0;
	}
}
