using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000011 RID: 17
	public class IAPButton : BaseIAPButton
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x00004F64 File Offset: 0x00003164
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetProductId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAPButton.NativeMethodInfoPtr_GetProductId_Internal_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004FBC File Offset: 0x000031BC
		[CallerCount(0)]
		public unsafe override bool IsAPurchaseButton()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAPButton.NativeMethodInfoPtr_IsAPurchaseButton_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005018 File Offset: 0x00003218
		[CallerCount(0)]
		public unsafe override bool IsARestoreButton()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAPButton.NativeMethodInfoPtr_IsARestoreButton_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005074 File Offset: 0x00003274
		[CallerCount(0)]
		public unsafe override bool ShouldConsumePurchase()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAPButton.NativeMethodInfoPtr_ShouldConsumePurchase_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000050D0 File Offset: 0x000032D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177426, XrefRangeEnd = 1177429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAPButton.NativeMethodInfoPtr_OnTransactionsRestored_Protected_Virtual_Void_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005148 File Offset: 0x00003348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177429, XrefRangeEnd = 1177432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPurchaseComplete(Product purchasedProduct)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchasedProduct);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAPButton.NativeMethodInfoPtr_OnPurchaseComplete_Protected_Virtual_Void_Product_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000051AC File Offset: 0x000033AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177432, XrefRangeEnd = 1177435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPButton.NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005218 File Offset: 0x00003418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177435, XrefRangeEnd = 1177438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Button GetPurchaseButton()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAPButton.NativeMethodInfoPtr_GetPurchaseButton_Protected_Virtual_Button_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Button>(intPtr3) : null;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000527C File Offset: 0x0000347C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177438, XrefRangeEnd = 1177446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AddButtonToCodelessListener()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAPButton.NativeMethodInfoPtr_AddButtonToCodelessListener_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000052CC File Offset: 0x000034CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177446, XrefRangeEnd = 1177454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RemoveButtonToCodelessListener()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAPButton.NativeMethodInfoPtr_RemoveButtonToCodelessListener_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000531C File Offset: 0x0000351C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177454, XrefRangeEnd = 1177455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnInitCompleted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAPButton.NativeMethodInfoPtr_OnInitCompleted_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000536C File Offset: 0x0000356C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1177470, RefRangeEnd = 1177471, XrefRangeStart = 1177455, XrefRangeEnd = 1177470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAllTexts()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPButton.NativeMethodInfoPtr_UpdateAllTexts_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000053B0 File Offset: 0x000035B0
		[CallerCount(0)]
		public unsafe PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPButton.NativeMethodInfoPtr_ProcessPurchase_Public_PurchaseProcessingResult_PurchaseEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005418 File Offset: 0x00003618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177471, XrefRangeEnd = 1177476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAPButton()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IAPButton>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPButton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005464 File Offset: 0x00003664
		// Note: this type is marked as 'beforefieldinit'.
		static IAPButton()
		{
			Il2CppClassPointerStore<IAPButton>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Codeless.dll", "UnityEngine.Purchasing", "IAPButton");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPButton>.NativeClassPtr);
			IAPButton.NativeFieldInfoPtr_productId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "productId");
			IAPButton.NativeFieldInfoPtr_buttonType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "buttonType");
			IAPButton.NativeFieldInfoPtr_consumePurchase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "consumePurchase");
			IAPButton.NativeFieldInfoPtr_onTransactionsRestored = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "onTransactionsRestored");
			IAPButton.NativeFieldInfoPtr_onPurchaseComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "onPurchaseComplete");
			IAPButton.NativeFieldInfoPtr_onPurchaseFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "onPurchaseFailed");
			IAPButton.NativeFieldInfoPtr_titleText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "titleText");
			IAPButton.NativeFieldInfoPtr_descriptionText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "descriptionText");
			IAPButton.NativeFieldInfoPtr_priceText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "priceText");
			IAPButton.NativeMethodInfoPtr_GetProductId_Internal_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663371);
			IAPButton.NativeMethodInfoPtr_IsAPurchaseButton_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663372);
			IAPButton.NativeMethodInfoPtr_IsARestoreButton_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663373);
			IAPButton.NativeMethodInfoPtr_ShouldConsumePurchase_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663374);
			IAPButton.NativeMethodInfoPtr_OnTransactionsRestored_Protected_Virtual_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663375);
			IAPButton.NativeMethodInfoPtr_OnPurchaseComplete_Protected_Virtual_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663376);
			IAPButton.NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663377);
			IAPButton.NativeMethodInfoPtr_GetPurchaseButton_Protected_Virtual_Button_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663378);
			IAPButton.NativeMethodInfoPtr_AddButtonToCodelessListener_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663379);
			IAPButton.NativeMethodInfoPtr_RemoveButtonToCodelessListener_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663380);
			IAPButton.NativeMethodInfoPtr_OnInitCompleted_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663381);
			IAPButton.NativeMethodInfoPtr_UpdateAllTexts_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663382);
			IAPButton.NativeMethodInfoPtr_ProcessPurchase_Public_PurchaseProcessingResult_PurchaseEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663383);
			IAPButton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, 100663384);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002E1C File Offset: 0x0000101C
		public IAPButton(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00005660 File Offset: 0x00003860
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00005689 File Offset: 0x00003889
		public unsafe string productId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_productId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_productId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000056B0 File Offset: 0x000038B0
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x000056D8 File Offset: 0x000038D8
		public unsafe IAPButton.ButtonType buttonType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_buttonType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_buttonType)) = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000056FC File Offset: 0x000038FC
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00005724 File Offset: 0x00003924
		public unsafe bool consumePurchase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_consumePurchase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_consumePurchase)) = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00005748 File Offset: 0x00003948
		// (set) Token: 0x060000BB RID: 187 RVA: 0x0000577C File Offset: 0x0000397C
		public unsafe IAPButton.OnTransactionsRestoredEvent onTransactionsRestored
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_onTransactionsRestored);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAPButton.OnTransactionsRestoredEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_onTransactionsRestored), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000057A4 File Offset: 0x000039A4
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000057D8 File Offset: 0x000039D8
		public unsafe IAPButton.OnPurchaseCompletedEvent onPurchaseComplete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_onPurchaseComplete);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAPButton.OnPurchaseCompletedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_onPurchaseComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00005800 File Offset: 0x00003A00
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00005834 File Offset: 0x00003A34
		public unsafe IAPButton.OnPurchaseFailedEvent onPurchaseFailed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_onPurchaseFailed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAPButton.OnPurchaseFailedEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_onPurchaseFailed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x0000585C File Offset: 0x00003A5C
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00005890 File Offset: 0x00003A90
		public unsafe Text titleText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_titleText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_titleText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000058B8 File Offset: 0x00003AB8
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000058EC File Offset: 0x00003AEC
		public unsafe Text descriptionText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_descriptionText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_descriptionText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00005914 File Offset: 0x00003B14
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00005948 File Offset: 0x00003B48
		public unsafe Text priceText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_priceText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IAPButton.NativeFieldInfoPtr_priceText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr_productId;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_buttonType;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_consumePurchase;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_onTransactionsRestored;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_onPurchaseComplete;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_onPurchaseFailed;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_titleText;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_descriptionText;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_priceText;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_GetProductId_Internal_Virtual_String_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_IsAPurchaseButton_Internal_Virtual_Boolean_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_IsARestoreButton_Protected_Virtual_Boolean_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_ShouldConsumePurchase_Protected_Virtual_Boolean_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_OnTransactionsRestored_Protected_Virtual_Void_Boolean_String_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseComplete_Protected_Virtual_Void_Product_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Void_Product_PurchaseFailureReason_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_GetPurchaseButton_Protected_Virtual_Button_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_AddButtonToCodelessListener_Protected_Virtual_Void_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_RemoveButtonToCodelessListener_Protected_Virtual_Void_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_OnInitCompleted_Internal_Virtual_Void_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAllTexts_Private_Void_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPurchase_Public_PurchaseProcessingResult_PurchaseEventArgs_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000012 RID: 18
		public enum ButtonType
		{
			// Token: 0x04000087 RID: 135
			Purchase,
			// Token: 0x04000088 RID: 136
			Restore
		}

		// Token: 0x02000013 RID: 19
		[Serializable]
		public class OnPurchaseCompletedEvent : UnityEvent<Product>
		{
			// Token: 0x060000C6 RID: 198 RVA: 0x00005970 File Offset: 0x00003B70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177417, XrefRangeEnd = 1177420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnPurchaseCompletedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IAPButton.OnPurchaseCompletedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPButton.OnPurchaseCompletedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000C7 RID: 199 RVA: 0x000059BB File Offset: 0x00003BBB
			// Note: this type is marked as 'beforefieldinit'.
			static OnPurchaseCompletedEvent()
			{
				Il2CppClassPointerStore<IAPButton.OnPurchaseCompletedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "OnPurchaseCompletedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPButton.OnPurchaseCompletedEvent>.NativeClassPtr);
				IAPButton.OnPurchaseCompletedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton.OnPurchaseCompletedEvent>.NativeClassPtr, 100663385);
			}

			// Token: 0x060000C8 RID: 200 RVA: 0x0000315B File Offset: 0x0000135B
			public OnPurchaseCompletedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000089 RID: 137
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000014 RID: 20
		[Serializable]
		public class OnPurchaseFailedEvent : UnityEvent<Product, PurchaseFailureReason>
		{
			// Token: 0x060000C9 RID: 201 RVA: 0x000059F0 File Offset: 0x00003BF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177420, XrefRangeEnd = 1177423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnPurchaseFailedEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IAPButton.OnPurchaseFailedEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPButton.OnPurchaseFailedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000CA RID: 202 RVA: 0x00005A3B File Offset: 0x00003C3B
			// Note: this type is marked as 'beforefieldinit'.
			static OnPurchaseFailedEvent()
			{
				Il2CppClassPointerStore<IAPButton.OnPurchaseFailedEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "OnPurchaseFailedEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPButton.OnPurchaseFailedEvent>.NativeClassPtr);
				IAPButton.OnPurchaseFailedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton.OnPurchaseFailedEvent>.NativeClassPtr, 100663386);
			}

			// Token: 0x060000CB RID: 203 RVA: 0x00005A6F File Offset: 0x00003C6F
			public OnPurchaseFailedEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400008A RID: 138
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000015 RID: 21
		[Serializable]
		public class OnTransactionsRestoredEvent : UnityEvent<bool, string>
		{
			// Token: 0x060000CC RID: 204 RVA: 0x00005A78 File Offset: 0x00003C78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177423, XrefRangeEnd = 1177426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnTransactionsRestoredEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IAPButton.OnTransactionsRestoredEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IAPButton.OnTransactionsRestoredEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000CD RID: 205 RVA: 0x00005AC3 File Offset: 0x00003CC3
			// Note: this type is marked as 'beforefieldinit'.
			static OnTransactionsRestoredEvent()
			{
				Il2CppClassPointerStore<IAPButton.OnTransactionsRestoredEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IAPButton>.NativeClassPtr, "OnTransactionsRestoredEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IAPButton.OnTransactionsRestoredEvent>.NativeClassPtr);
				IAPButton.OnTransactionsRestoredEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAPButton.OnTransactionsRestoredEvent>.NativeClassPtr, 100663387);
			}

			// Token: 0x060000CE RID: 206 RVA: 0x000032EB File Offset: 0x000014EB
			public OnTransactionsRestoredEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400008B RID: 139
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
