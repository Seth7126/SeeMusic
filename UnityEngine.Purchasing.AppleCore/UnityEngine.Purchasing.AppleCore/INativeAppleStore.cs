using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000002 RID: 2
	public class INativeAppleStore : Il2CppObjectBase
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		public unsafe virtual void SetUnityPurchasingCallback(UnityPurchasingCallback AsyncCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(AsyncCallback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), INativeAppleStore.NativeMethodInfoPtr_SetUnityPurchasingCallback_Public_Abstract_Virtual_New_Void_UnityPurchasingCallback_PDM_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020B4 File Offset: 0x000002B4
		[CallerCount(0)]
		public unsafe virtual void RestoreTransactions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), INativeAppleStore.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_PDM_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002104 File Offset: 0x00000304
		[CallerCount(0)]
		public unsafe virtual void AddTransactionObserver()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), INativeAppleStore.NativeMethodInfoPtr_AddTransactionObserver_Public_Abstract_Virtual_New_Void_PDM_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002154 File Offset: 0x00000354
		public unsafe virtual string appReceipt
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), INativeAppleStore.NativeMethodInfoPtr_get_appReceipt_Public_Abstract_Virtual_New_get_String_PDM_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000021AC File Offset: 0x000003AC
		public unsafe virtual double appReceiptModificationDate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), INativeAppleStore.NativeMethodInfoPtr_get_appReceiptModificationDate_Public_Abstract_Virtual_New_get_Double_PDM_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002208 File Offset: 0x00000408
		[CallerCount(0)]
		public unsafe virtual void InterceptPromotionalPurchases()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), INativeAppleStore.NativeMethodInfoPtr_InterceptPromotionalPurchases_Public_Abstract_Virtual_New_Void_PDM_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002258 File Offset: 0x00000458
		// Note: this type is marked as 'beforefieldinit'.
		static INativeAppleStore()
		{
			Il2CppClassPointerStore<INativeAppleStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.AppleCore.dll", "UnityEngine.Purchasing", "INativeAppleStore");
			INativeAppleStore.NativeMethodInfoPtr_SetUnityPurchasingCallback_Public_Abstract_Virtual_New_Void_UnityPurchasingCallback_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INativeAppleStore>.NativeClassPtr, 100663297);
			INativeAppleStore.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INativeAppleStore>.NativeClassPtr, 100663298);
			INativeAppleStore.NativeMethodInfoPtr_AddTransactionObserver_Public_Abstract_Virtual_New_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INativeAppleStore>.NativeClassPtr, 100663299);
			INativeAppleStore.NativeMethodInfoPtr_get_appReceipt_Public_Abstract_Virtual_New_get_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INativeAppleStore>.NativeClassPtr, 100663300);
			INativeAppleStore.NativeMethodInfoPtr_get_appReceiptModificationDate_Public_Abstract_Virtual_New_get_Double_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INativeAppleStore>.NativeClassPtr, 100663301);
			INativeAppleStore.NativeMethodInfoPtr_InterceptPromotionalPurchases_Public_Abstract_Virtual_New_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INativeAppleStore>.NativeClassPtr, 100663302);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000022F6 File Offset: 0x000004F6
		public INativeAppleStore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr_SetUnityPurchasingCallback_Public_Abstract_Virtual_New_Void_UnityPurchasingCallback_PDM_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_PDM_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_AddTransactionObserver_Public_Abstract_Virtual_New_Void_PDM_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_get_appReceipt_Public_Abstract_Virtual_New_get_String_PDM_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_get_appReceiptModificationDate_Public_Abstract_Virtual_New_get_Double_PDM_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_InterceptPromotionalPurchases_Public_Abstract_Virtual_New_Void_PDM_0;
	}
}
