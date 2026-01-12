using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000018 RID: 24
	public class GooglePriceChangeService : Object
	{
		// Token: 0x060000DC RID: 220 RVA: 0x00005A3C File Offset: 0x00003C3C
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePriceChangeService(IGoogleBillingClient billingClient, IQuerySkuDetailsService querySkuDetailsService)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePriceChangeService>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingClient);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(querySkuDetailsService);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePriceChangeService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IQuerySkuDetailsService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005AB8 File Offset: 0x00003CB8
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePriceChangeService()
		{
			Il2CppClassPointerStore<GooglePriceChangeService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePriceChangeService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePriceChangeService>.NativeClassPtr);
			GooglePriceChangeService.NativeFieldInfoPtr_m_BillingClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePriceChangeService>.NativeClassPtr, "m_BillingClient");
			GooglePriceChangeService.NativeFieldInfoPtr_m_QuerySkuDetailsService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePriceChangeService>.NativeClassPtr, "m_QuerySkuDetailsService");
			GooglePriceChangeService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IQuerySkuDetailsService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePriceChangeService>.NativeClassPtr, 100663367);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePriceChangeService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00005B24 File Offset: 0x00003D24
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00005B58 File Offset: 0x00003D58
		public unsafe IGoogleBillingClient m_BillingClient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePriceChangeService.NativeFieldInfoPtr_m_BillingClient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleBillingClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePriceChangeService.NativeFieldInfoPtr_m_BillingClient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00005B80 File Offset: 0x00003D80
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00005BB4 File Offset: 0x00003DB4
		public unsafe IQuerySkuDetailsService m_QuerySkuDetailsService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePriceChangeService.NativeFieldInfoPtr_m_QuerySkuDetailsService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IQuerySkuDetailsService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePriceChangeService.NativeFieldInfoPtr_m_QuerySkuDetailsService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_m_BillingClient;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_m_QuerySkuDetailsService;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IQuerySkuDetailsService_0;
	}
}
