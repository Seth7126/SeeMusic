using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200002D RID: 45
	public class StoreListenerProxy : Object
	{
		// Token: 0x06000172 RID: 370 RVA: 0x0000903C File Offset: 0x0000723C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158847, XrefRangeEnd = 1158851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StoreListenerProxy(IStoreListener forwardTo, IAnalyticsClient analytics, IExtensionProvider extensions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(forwardTo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(analytics);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreListenerProxy.NativeMethodInfoPtr__ctor_Public_Void_IStoreListener_IAnalyticsClient_IExtensionProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000090D0 File Offset: 0x000072D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158851, XrefRangeEnd = 1158856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnInitialized(IStoreController controller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreListenerProxy.NativeMethodInfoPtr_OnInitialized_Public_Virtual_Final_New_Void_IStoreController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000912C File Offset: 0x0000732C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158856, XrefRangeEnd = 1158859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnInitializeFailed(InitializationFailureReason error, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreListenerProxy.NativeMethodInfoPtr_OnInitializeFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00009198 File Offset: 0x00007398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158859, XrefRangeEnd = 1158863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreListenerProxy.NativeMethodInfoPtr_ProcessPurchase_Public_Virtual_Final_New_PurchaseProcessingResult_PurchaseEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00009200 File Offset: 0x00007400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158863, XrefRangeEnd = 1158875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseFailed(Product i, PurchaseFailureDescription p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreListenerProxy.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00009274 File Offset: 0x00007474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158875, XrefRangeEnd = 1158879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SendTransactionEvent(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreListenerProxy.NativeMethodInfoPtr_SendTransactionEvent_Public_Virtual_Final_New_Void_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000092D0 File Offset: 0x000074D0
		// Note: this type is marked as 'beforefieldinit'.
		static StoreListenerProxy()
		{
			Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "StoreListenerProxy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr);
			StoreListenerProxy.NativeFieldInfoPtr_m_Analytics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr, "m_Analytics");
			StoreListenerProxy.NativeFieldInfoPtr_m_ForwardTo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr, "m_ForwardTo");
			StoreListenerProxy.NativeFieldInfoPtr_m_Extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr, "m_Extensions");
			StoreListenerProxy.NativeMethodInfoPtr__ctor_Public_Void_IStoreListener_IAnalyticsClient_IExtensionProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr, 100663465);
			StoreListenerProxy.NativeMethodInfoPtr_OnInitialized_Public_Virtual_Final_New_Void_IStoreController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr, 100663466);
			StoreListenerProxy.NativeMethodInfoPtr_OnInitializeFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr, 100663467);
			StoreListenerProxy.NativeMethodInfoPtr_ProcessPurchase_Public_Virtual_Final_New_PurchaseProcessingResult_PurchaseEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr, 100663468);
			StoreListenerProxy.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr, 100663469);
			StoreListenerProxy.NativeMethodInfoPtr_SendTransactionEvent_Public_Virtual_Final_New_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreListenerProxy>.NativeClassPtr, 100663470);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000027B0 File Offset: 0x000009B0
		public StoreListenerProxy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600017A RID: 378 RVA: 0x000093B4 File Offset: 0x000075B4
		// (set) Token: 0x0600017B RID: 379 RVA: 0x000093E8 File Offset: 0x000075E8
		public unsafe IAnalyticsClient m_Analytics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreListenerProxy.NativeFieldInfoPtr_m_Analytics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAnalyticsClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreListenerProxy.NativeFieldInfoPtr_m_Analytics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00009410 File Offset: 0x00007610
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00009444 File Offset: 0x00007644
		public unsafe IStoreListener m_ForwardTo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreListenerProxy.NativeFieldInfoPtr_m_ForwardTo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreListener>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreListenerProxy.NativeFieldInfoPtr_m_ForwardTo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000946C File Offset: 0x0000766C
		// (set) Token: 0x0600017F RID: 383 RVA: 0x000094A0 File Offset: 0x000076A0
		public unsafe IExtensionProvider m_Extensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreListenerProxy.NativeFieldInfoPtr_m_Extensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IExtensionProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreListenerProxy.NativeFieldInfoPtr_m_Extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeFieldInfoPtr_m_Analytics;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeFieldInfoPtr_m_ForwardTo;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeFieldInfoPtr_m_Extensions;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IStoreListener_IAnalyticsClient_IExtensionProvider_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_OnInitialized_Public_Virtual_Final_New_Void_IStoreController_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_OnInitializeFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPurchase_Public_Virtual_Final_New_PurchaseProcessingResult_PurchaseEventArgs_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_SendTransactionEvent_Public_Virtual_Final_New_Void_Product_0;
	}
}
