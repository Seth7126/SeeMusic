using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Models;
using UnityEngine.Purchasing.Utils;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000025 RID: 37
	public class GooglePurchasesResponseListener : AndroidJavaProxy
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00007960 File Offset: 0x00005B60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1062672, RefRangeEnd = 1062673, XrefRangeStart = 1062665, XrefRangeEnd = 1062672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePurchasesResponseListener(Action<IGoogleBillingResult, IEnumerable<IAndroidJavaObjectWrapper>> onQueryPurchasesResponse)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchasesResponseListener>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onQueryPurchasesResponse);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchasesResponseListener.NativeMethodInfoPtr__ctor_Internal_Void_Action_2_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000079C4 File Offset: 0x00005BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062673, XrefRangeEnd = 1062679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onQueryPurchasesResponse(AndroidJavaObject billingResult, AndroidJavaObject purchases)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchasesResponseListener.NativeMethodInfoPtr_onQueryPurchasesResponse_Public_Void_AndroidJavaObject_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00007A38 File Offset: 0x00005C38
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePurchasesResponseListener()
		{
			Il2CppClassPointerStore<GooglePurchasesResponseListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePurchasesResponseListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchasesResponseListener>.NativeClassPtr);
			GooglePurchasesResponseListener.NativeFieldInfoPtr_m_OnQueryPurchasesResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchasesResponseListener>.NativeClassPtr, "m_OnQueryPurchasesResponse");
			GooglePurchasesResponseListener.NativeMethodInfoPtr__ctor_Internal_Void_Action_2_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchasesResponseListener>.NativeClassPtr, 100663406);
			GooglePurchasesResponseListener.NativeMethodInfoPtr_onQueryPurchasesResponse_Public_Void_AndroidJavaObject_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchasesResponseListener>.NativeClassPtr, 100663407);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00007464 File Offset: 0x00005664
		public GooglePurchasesResponseListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00007AA4 File Offset: 0x00005CA4
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00007AD8 File Offset: 0x00005CD8
		public unsafe Action<IGoogleBillingResult, IEnumerable<IAndroidJavaObjectWrapper>> m_OnQueryPurchasesResponse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchasesResponseListener.NativeFieldInfoPtr_m_OnQueryPurchasesResponse);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IGoogleBillingResult, IEnumerable<IAndroidJavaObjectWrapper>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchasesResponseListener.NativeFieldInfoPtr_m_OnQueryPurchasesResponse), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeFieldInfoPtr_m_OnQueryPurchasesResponse;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Action_2_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_onQueryPurchasesResponse_Public_Void_AndroidJavaObject_AndroidJavaObject_0;
	}
}
