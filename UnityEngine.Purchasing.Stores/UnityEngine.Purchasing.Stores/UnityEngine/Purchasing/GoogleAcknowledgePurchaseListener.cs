using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000022 RID: 34
	public class GoogleAcknowledgePurchaseListener : AndroidJavaProxy
	{
		// Token: 0x0600013C RID: 316 RVA: 0x00007528 File Offset: 0x00005728
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1062641, RefRangeEnd = 1062642, XrefRangeStart = 1062634, XrefRangeEnd = 1062641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GoogleAcknowledgePurchaseListener(Action<IGoogleBillingResult> onAcknowledgePurchaseResponseAction)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleAcknowledgePurchaseListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onAcknowledgePurchaseResponseAction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleAcknowledgePurchaseListener.NativeMethodInfoPtr__ctor_Internal_Void_Action_1_IGoogleBillingResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000758C File Offset: 0x0000578C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062642, XrefRangeEnd = 1062647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onAcknowledgePurchaseResponse(AndroidJavaObject billingResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleAcknowledgePurchaseListener.NativeMethodInfoPtr_onAcknowledgePurchaseResponse_Private_Void_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000075E8 File Offset: 0x000057E8
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleAcknowledgePurchaseListener()
		{
			Il2CppClassPointerStore<GoogleAcknowledgePurchaseListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GoogleAcknowledgePurchaseListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleAcknowledgePurchaseListener>.NativeClassPtr);
			GoogleAcknowledgePurchaseListener.NativeFieldInfoPtr_m_OnAcknowledgePurchaseResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleAcknowledgePurchaseListener>.NativeClassPtr, "m_OnAcknowledgePurchaseResponse");
			GoogleAcknowledgePurchaseListener.NativeMethodInfoPtr__ctor_Internal_Void_Action_1_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleAcknowledgePurchaseListener>.NativeClassPtr, 100663401);
			GoogleAcknowledgePurchaseListener.NativeMethodInfoPtr_onAcknowledgePurchaseResponse_Private_Void_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleAcknowledgePurchaseListener>.NativeClassPtr, 100663402);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007464 File Offset: 0x00005664
		public GoogleAcknowledgePurchaseListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00007654 File Offset: 0x00005854
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00007688 File Offset: 0x00005888
		public unsafe Action<IGoogleBillingResult> m_OnAcknowledgePurchaseResponse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleAcknowledgePurchaseListener.NativeFieldInfoPtr_m_OnAcknowledgePurchaseResponse);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IGoogleBillingResult>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleAcknowledgePurchaseListener.NativeFieldInfoPtr_m_OnAcknowledgePurchaseResponse), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr_m_OnAcknowledgePurchaseResponse;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Action_1_IGoogleBillingResult_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_onAcknowledgePurchaseResponse_Private_Void_AndroidJavaObject_0;
	}
}
