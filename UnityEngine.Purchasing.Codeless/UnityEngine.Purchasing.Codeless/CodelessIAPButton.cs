using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Events;
using UnityEngine.Purchasing.Extension;
using UnityEngine.UI;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000004 RID: 4
	public class CodelessIAPButton : BaseIAPButton
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002784 File Offset: 0x00000984
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetProductId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodelessIAPButton.NativeMethodInfoPtr_GetProductId_Internal_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000027DC File Offset: 0x000009DC
		[CallerCount(0)]
		public unsafe override bool IsAPurchaseButton()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodelessIAPButton.NativeMethodInfoPtr_IsAPurchaseButton_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002838 File Offset: 0x00000A38
		[CallerCount(0)]
		public unsafe override bool IsARestoreButton()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodelessIAPButton.NativeMethodInfoPtr_IsARestoreButton_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002894 File Offset: 0x00000A94
		[CallerCount(0)]
		public unsafe override bool ShouldConsumePurchase()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodelessIAPButton.NativeMethodInfoPtr_ShouldConsumePurchase_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000028F0 File Offset: 0x00000AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176779, XrefRangeEnd = 1176782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnTransactionsRestored(bool success, string error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref success;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(error);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodelessIAPButton.NativeMethodInfoPtr_OnTransactionsRestored_Protected_Virtual_Void_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002968 File Offset: 0x00000B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176782, XrefRangeEnd = 1176785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPurchaseComplete(Product purchasedProduct)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchasedProduct);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodelessIAPButton.NativeMethodInfoPtr_OnPurchaseComplete_Protected_Virtual_Void_Product_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000029CC File Offset: 0x00000BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176785, XrefRangeEnd = 1176788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(failureDescription);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPButton.NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002A40 File Offset: 0x00000C40
		[CallerCount(0)]
		public unsafe override Button GetPurchaseButton()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodelessIAPButton.NativeMethodInfoPtr_GetPurchaseButton_Protected_Virtual_Button_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Button>(intPtr3) : null;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002AA4 File Offset: 0x00000CA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176788, XrefRangeEnd = 1176796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AddButtonToCodelessListener()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodelessIAPButton.NativeMethodInfoPtr_AddButtonToCodelessListener_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002AF4 File Offset: 0x00000CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176796, XrefRangeEnd = 1176804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RemoveButtonToCodelessListener()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodelessIAPButton.NativeMethodInfoPtr_RemoveButtonToCodelessListener_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002B44 File Offset: 0x00000D44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176804, XrefRangeEnd = 1176812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnInitCompleted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CodelessIAPButton.NativeMethodInfoPtr_OnInitCompleted_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002B94 File Offset: 0x00000D94
		[CallerCount(0)]
		public unsafe PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPButton.NativeMethodInfoPtr_ProcessPurchase_Public_PurchaseProcessingResult_PurchaseEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002BFC File Offset: 0x00000DFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176812, XrefRangeEnd = 1176813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CodelessIAPButton()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPButton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002C48 File Offset: 0x00000E48
		// Note: this type is marked as 'beforefieldinit'.
		static CodelessIAPButton()
		{
			Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Codeless.dll", "UnityEngine.Purchasing", "CodelessIAPButton");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr);
			CodelessIAPButton.NativeFieldInfoPtr_productId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "productId");
			CodelessIAPButton.NativeFieldInfoPtr_buttonType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "buttonType");
			CodelessIAPButton.NativeFieldInfoPtr_consumePurchase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "consumePurchase");
			CodelessIAPButton.NativeFieldInfoPtr_onTransactionsRestored = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "onTransactionsRestored");
			CodelessIAPButton.NativeFieldInfoPtr_onPurchaseComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "onPurchaseComplete");
			CodelessIAPButton.NativeFieldInfoPtr_onPurchaseFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "onPurchaseFailed");
			CodelessIAPButton.NativeFieldInfoPtr_onProductFetched = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "onProductFetched");
			CodelessIAPButton.NativeFieldInfoPtr_button = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "button");
			CodelessIAPButton.NativeMethodInfoPtr_GetProductId_Internal_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663314);
			CodelessIAPButton.NativeMethodInfoPtr_IsAPurchaseButton_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663315);
			CodelessIAPButton.NativeMethodInfoPtr_IsARestoreButton_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663316);
			CodelessIAPButton.NativeMethodInfoPtr_ShouldConsumePurchase_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663317);
			CodelessIAPButton.NativeMethodInfoPtr_OnTransactionsRestored_Protected_Virtual_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663318);
			CodelessIAPButton.NativeMethodInfoPtr_OnPurchaseComplete_Protected_Virtual_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663319);
			CodelessIAPButton.NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663320);
			CodelessIAPButton.NativeMethodInfoPtr_GetPurchaseButton_Protected_Virtual_Button_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663321);
			CodelessIAPButton.NativeMethodInfoPtr_AddButtonToCodelessListener_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663322);
			CodelessIAPButton.NativeMethodInfoPtr_RemoveButtonToCodelessListener_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663323);
			CodelessIAPButton.NativeMethodInfoPtr_OnInitCompleted_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663324);
			CodelessIAPButton.NativeMethodInfoPtr_ProcessPurchase_Public_PurchaseProcessingResult_PurchaseEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663325);
			CodelessIAPButton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, 100663326);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002E1C File Offset: 0x0000101C
		public CodelessIAPButton(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002E28 File Offset: 0x00001028
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002E51 File Offset: 0x00001051
		public unsafe string productId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_productId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_productId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002E78 File Offset: 0x00001078
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002EA0 File Offset: 0x000010A0
		public unsafe CodelessButtonType buttonType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_buttonType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_buttonType)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002EC4 File Offset: 0x000010C4
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002EEC File Offset: 0x000010EC
		public unsafe bool consumePurchase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_consumePurchase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_consumePurchase)) = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002F10 File Offset: 0x00001110
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002F44 File Offset: 0x00001144
		public unsafe CodelessIAPButton.OnTransactionsRestoredEvent onTransactionsRestored
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_onTransactionsRestored);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodelessIAPButton.OnTransactionsRestoredEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_onTransactionsRestored), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002F6C File Offset: 0x0000116C
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002FA0 File Offset: 0x000011A0
		public unsafe CodelessIAPButton.OnPurchaseCompletedEvent onPurchaseComplete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_onPurchaseComplete);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodelessIAPButton.OnPurchaseCompletedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_onPurchaseComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002FC8 File Offset: 0x000011C8
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002FFC File Offset: 0x000011FC
		public unsafe CodelessIAPButton.OnPurchaseFailedEvent onPurchaseFailed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_onPurchaseFailed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodelessIAPButton.OnPurchaseFailedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_onPurchaseFailed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00003024 File Offset: 0x00001224
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00003058 File Offset: 0x00001258
		public unsafe CodelessIAPButton.OnProductFetchedEvent onProductFetched
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_onProductFetched);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodelessIAPButton.OnProductFetchedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_onProductFetched), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00003080 File Offset: 0x00001280
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000030B4 File Offset: 0x000012B4
		public unsafe Button button
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_button);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Button>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodelessIAPButton.NativeFieldInfoPtr_button), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeFieldInfoPtr_productId;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeFieldInfoPtr_buttonType;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr_consumePurchase;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_onTransactionsRestored;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeFieldInfoPtr_onPurchaseComplete;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr_onPurchaseFailed;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr_onProductFetched;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr_button;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_GetProductId_Internal_Virtual_String_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_IsAPurchaseButton_Internal_Virtual_Boolean_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_IsARestoreButton_Protected_Virtual_Boolean_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_ShouldConsumePurchase_Protected_Virtual_Boolean_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_OnTransactionsRestored_Protected_Virtual_Void_Boolean_String_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseComplete_Protected_Virtual_Void_Product_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureDescription_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_GetPurchaseButton_Protected_Virtual_Button_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_AddButtonToCodelessListener_Protected_Virtual_Void_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_RemoveButtonToCodelessListener_Protected_Virtual_Void_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_OnInitCompleted_Internal_Virtual_Void_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPurchase_Public_PurchaseProcessingResult_PurchaseEventArgs_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000005 RID: 5
		[Serializable]
		public class OnProductFetchedEvent : UnityEvent<Product>
		{
			// Token: 0x06000033 RID: 51 RVA: 0x000030DC File Offset: 0x000012DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176767, XrefRangeEnd = 1176770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnProductFetchedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPButton.OnProductFetchedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPButton.OnProductFetchedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000034 RID: 52 RVA: 0x00003127 File Offset: 0x00001327
			// Note: this type is marked as 'beforefieldinit'.
			static OnProductFetchedEvent()
			{
				Il2CppClassPointerStore<CodelessIAPButton.OnProductFetchedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "OnProductFetchedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPButton.OnProductFetchedEvent>.NativeClassPtr);
				CodelessIAPButton.OnProductFetchedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton.OnProductFetchedEvent>.NativeClassPtr, 100663327);
			}

			// Token: 0x06000035 RID: 53 RVA: 0x0000315B File Offset: 0x0000135B
			public OnProductFetchedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400002A RID: 42
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000006 RID: 6
		[Serializable]
		public class OnPurchaseCompletedEvent : UnityEvent<Product>
		{
			// Token: 0x06000036 RID: 54 RVA: 0x00003164 File Offset: 0x00001364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176770, XrefRangeEnd = 1176773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnPurchaseCompletedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPButton.OnPurchaseCompletedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPButton.OnPurchaseCompletedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000037 RID: 55 RVA: 0x000031AF File Offset: 0x000013AF
			// Note: this type is marked as 'beforefieldinit'.
			static OnPurchaseCompletedEvent()
			{
				Il2CppClassPointerStore<CodelessIAPButton.OnPurchaseCompletedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "OnPurchaseCompletedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPButton.OnPurchaseCompletedEvent>.NativeClassPtr);
				CodelessIAPButton.OnPurchaseCompletedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton.OnPurchaseCompletedEvent>.NativeClassPtr, 100663328);
			}

			// Token: 0x06000038 RID: 56 RVA: 0x0000315B File Offset: 0x0000135B
			public OnPurchaseCompletedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400002B RID: 43
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000007 RID: 7
		[Serializable]
		public class OnPurchaseFailedEvent : UnityEvent<Product, PurchaseFailureDescription>
		{
			// Token: 0x06000039 RID: 57 RVA: 0x000031E4 File Offset: 0x000013E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176773, XrefRangeEnd = 1176776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnPurchaseFailedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPButton.OnPurchaseFailedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPButton.OnPurchaseFailedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600003A RID: 58 RVA: 0x0000322F File Offset: 0x0000142F
			// Note: this type is marked as 'beforefieldinit'.
			static OnPurchaseFailedEvent()
			{
				Il2CppClassPointerStore<CodelessIAPButton.OnPurchaseFailedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "OnPurchaseFailedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPButton.OnPurchaseFailedEvent>.NativeClassPtr);
				CodelessIAPButton.OnPurchaseFailedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton.OnPurchaseFailedEvent>.NativeClassPtr, 100663329);
			}

			// Token: 0x0600003B RID: 59 RVA: 0x00003263 File Offset: 0x00001463
			public OnPurchaseFailedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400002C RID: 44
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000008 RID: 8
		[Serializable]
		public class OnTransactionsRestoredEvent : UnityEvent<bool, string>
		{
			// Token: 0x0600003C RID: 60 RVA: 0x0000326C File Offset: 0x0000146C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176776, XrefRangeEnd = 1176779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnTransactionsRestoredEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodelessIAPButton.OnTransactionsRestoredEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodelessIAPButton.OnTransactionsRestoredEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600003D RID: 61 RVA: 0x000032B7 File Offset: 0x000014B7
			// Note: this type is marked as 'beforefieldinit'.
			static OnTransactionsRestoredEvent()
			{
				Il2CppClassPointerStore<CodelessIAPButton.OnTransactionsRestoredEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodelessIAPButton>.NativeClassPtr, "OnTransactionsRestoredEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodelessIAPButton.OnTransactionsRestoredEvent>.NativeClassPtr);
				CodelessIAPButton.OnTransactionsRestoredEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodelessIAPButton.OnTransactionsRestoredEvent>.NativeClassPtr, 100663330);
			}

			// Token: 0x0600003E RID: 62 RVA: 0x000032EB File Offset: 0x000014EB
			public OnTransactionsRestoredEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400002D RID: 45
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
