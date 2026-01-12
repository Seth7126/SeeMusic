using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000024 RID: 36
	public class GooglePriceChangeConfirmationListener : AndroidJavaProxy
	{
		// Token: 0x06000148 RID: 328 RVA: 0x00007850 File Offset: 0x00005A50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062660, XrefRangeEnd = 1062665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onPriceChangeConfirmationResult(AndroidJavaObject javaBillingResult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(javaBillingResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePriceChangeConfirmationListener.NativeMethodInfoPtr_onPriceChangeConfirmationResult_Private_Void_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000078AC File Offset: 0x00005AAC
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePriceChangeConfirmationListener()
		{
			Il2CppClassPointerStore<GooglePriceChangeConfirmationListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePriceChangeConfirmationListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePriceChangeConfirmationListener>.NativeClassPtr);
			GooglePriceChangeConfirmationListener.NativeFieldInfoPtr_m_OnPriceChangeConfirmationResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePriceChangeConfirmationListener>.NativeClassPtr, "m_OnPriceChangeConfirmationResult");
			GooglePriceChangeConfirmationListener.NativeMethodInfoPtr_onPriceChangeConfirmationResult_Private_Void_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePriceChangeConfirmationListener>.NativeClassPtr, 100663405);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00007464 File Offset: 0x00005664
		public GooglePriceChangeConfirmationListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00007904 File Offset: 0x00005B04
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00007938 File Offset: 0x00005B38
		public unsafe Action<IGoogleBillingResult> m_OnPriceChangeConfirmationResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePriceChangeConfirmationListener.NativeFieldInfoPtr_m_OnPriceChangeConfirmationResult);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IGoogleBillingResult>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePriceChangeConfirmationListener.NativeFieldInfoPtr_m_OnPriceChangeConfirmationResult), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeFieldInfoPtr_m_OnPriceChangeConfirmationResult;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_onPriceChangeConfirmationResult_Private_Void_AndroidJavaObject_0;
	}
}
