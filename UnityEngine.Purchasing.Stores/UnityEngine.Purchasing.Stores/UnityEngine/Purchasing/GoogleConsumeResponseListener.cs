using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000023 RID: 35
	public class GoogleConsumeResponseListener : AndroidJavaProxy
	{
		// Token: 0x06000142 RID: 322 RVA: 0x000076B0 File Offset: 0x000058B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1062654, RefRangeEnd = 1062655, XrefRangeStart = 1062647, XrefRangeEnd = 1062654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GoogleConsumeResponseListener(Action<IGoogleBillingResult> onConsumeResponseAction)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleConsumeResponseListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onConsumeResponseAction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleConsumeResponseListener.NativeMethodInfoPtr__ctor_Internal_Void_Action_1_IGoogleBillingResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00007714 File Offset: 0x00005914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062655, XrefRangeEnd = 1062660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onConsumeResponse(AndroidJavaObject billingResult, string purchaseToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleConsumeResponseListener.NativeMethodInfoPtr_onConsumeResponse_Private_Void_AndroidJavaObject_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00007788 File Offset: 0x00005988
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleConsumeResponseListener()
		{
			Il2CppClassPointerStore<GoogleConsumeResponseListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GoogleConsumeResponseListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleConsumeResponseListener>.NativeClassPtr);
			GoogleConsumeResponseListener.NativeFieldInfoPtr_m_OnConsumeResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleConsumeResponseListener>.NativeClassPtr, "m_OnConsumeResponse");
			GoogleConsumeResponseListener.NativeMethodInfoPtr__ctor_Internal_Void_Action_1_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleConsumeResponseListener>.NativeClassPtr, 100663403);
			GoogleConsumeResponseListener.NativeMethodInfoPtr_onConsumeResponse_Private_Void_AndroidJavaObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleConsumeResponseListener>.NativeClassPtr, 100663404);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00007464 File Offset: 0x00005664
		public GoogleConsumeResponseListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000077F4 File Offset: 0x000059F4
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00007828 File Offset: 0x00005A28
		public unsafe Action<IGoogleBillingResult> m_OnConsumeResponse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleConsumeResponseListener.NativeFieldInfoPtr_m_OnConsumeResponse);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IGoogleBillingResult>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleConsumeResponseListener.NativeFieldInfoPtr_m_OnConsumeResponse), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeFieldInfoPtr_m_OnConsumeResponse;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Action_1_IGoogleBillingResult_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_onConsumeResponse_Private_Void_AndroidJavaObject_String_0;
	}
}
