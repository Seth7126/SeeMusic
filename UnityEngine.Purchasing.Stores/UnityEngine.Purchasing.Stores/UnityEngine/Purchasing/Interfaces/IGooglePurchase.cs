using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000D8 RID: 216
	public class IGooglePurchase : Il2CppObjectBase
	{
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x0002656C File Offset: 0x0002476C
		public unsafe virtual int purchaseState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchase.NativeMethodInfoPtr_get_purchaseState_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x000265C8 File Offset: 0x000247C8
		public unsafe virtual List<string> skus
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchase.NativeMethodInfoPtr_get_skus_Public_Abstract_Virtual_New_get_List_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x0002662C File Offset: 0x0002482C
		public unsafe virtual string receipt
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchase.NativeMethodInfoPtr_get_receipt_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x00026684 File Offset: 0x00024884
		public unsafe virtual string purchaseToken
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchase.NativeMethodInfoPtr_get_purchaseToken_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x000266DC File Offset: 0x000248DC
		public unsafe virtual string sku
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchase.NativeMethodInfoPtr_get_sku_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00026734 File Offset: 0x00024934
		[CallerCount(0)]
		public unsafe virtual bool IsAcknowledged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchase.NativeMethodInfoPtr_IsAcknowledged_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00026790 File Offset: 0x00024990
		[CallerCount(0)]
		public unsafe virtual bool IsPurchased()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchase.NativeMethodInfoPtr_IsPurchased_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x000267EC File Offset: 0x000249EC
		[CallerCount(0)]
		public unsafe virtual bool IsPending()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGooglePurchase.NativeMethodInfoPtr_IsPending_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00026848 File Offset: 0x00024A48
		// Note: this type is marked as 'beforefieldinit'.
		static IGooglePurchase()
		{
			Il2CppClassPointerStore<IGooglePurchase>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "IGooglePurchase");
			IGooglePurchase.NativeMethodInfoPtr_get_purchaseState_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchase>.NativeClassPtr, 100664082);
			IGooglePurchase.NativeMethodInfoPtr_get_skus_Public_Abstract_Virtual_New_get_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchase>.NativeClassPtr, 100664083);
			IGooglePurchase.NativeMethodInfoPtr_get_receipt_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchase>.NativeClassPtr, 100664084);
			IGooglePurchase.NativeMethodInfoPtr_get_purchaseToken_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchase>.NativeClassPtr, 100664085);
			IGooglePurchase.NativeMethodInfoPtr_get_sku_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchase>.NativeClassPtr, 100664086);
			IGooglePurchase.NativeMethodInfoPtr_IsAcknowledged_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchase>.NativeClassPtr, 100664087);
			IGooglePurchase.NativeMethodInfoPtr_IsPurchased_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchase>.NativeClassPtr, 100664088);
			IGooglePurchase.NativeMethodInfoPtr_IsPending_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGooglePurchase>.NativeClassPtr, 100664089);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGooglePurchase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400054C RID: 1356
		private static readonly IntPtr NativeMethodInfoPtr_get_purchaseState_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x0400054D RID: 1357
		private static readonly IntPtr NativeMethodInfoPtr_get_skus_Public_Abstract_Virtual_New_get_List_1_String_0;

		// Token: 0x0400054E RID: 1358
		private static readonly IntPtr NativeMethodInfoPtr_get_receipt_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x0400054F RID: 1359
		private static readonly IntPtr NativeMethodInfoPtr_get_purchaseToken_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000550 RID: 1360
		private static readonly IntPtr NativeMethodInfoPtr_get_sku_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000551 RID: 1361
		private static readonly IntPtr NativeMethodInfoPtr_IsAcknowledged_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000552 RID: 1362
		private static readonly IntPtr NativeMethodInfoPtr_IsPurchased_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000553 RID: 1363
		private static readonly IntPtr NativeMethodInfoPtr_IsPending_Public_Abstract_Virtual_New_Boolean_0;
	}
}
