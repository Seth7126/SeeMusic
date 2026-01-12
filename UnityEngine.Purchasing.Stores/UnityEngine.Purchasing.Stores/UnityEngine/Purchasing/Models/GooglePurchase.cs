using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Utils;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000F4 RID: 244
	public class GooglePurchase : Object
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x00029574 File Offset: 0x00027774
		public unsafe virtual IAndroidJavaObjectWrapper javaPurchase
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.NativeMethodInfoPtr_get_javaPurchase_Public_Virtual_Final_New_get_IAndroidJavaObjectWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAndroidJavaObjectWrapper>(intPtr3) : null;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x000295CC File Offset: 0x000277CC
		public unsafe virtual int purchaseState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.NativeMethodInfoPtr_get_purchaseState_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0002961C File Offset: 0x0002781C
		public unsafe virtual List<string> skus
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.NativeMethodInfoPtr_get_skus_Public_Virtual_Final_New_get_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x00029674 File Offset: 0x00027874
		public unsafe virtual string receipt
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.NativeMethodInfoPtr_get_receipt_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x000296C0 File Offset: 0x000278C0
		public unsafe virtual string signature
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.NativeMethodInfoPtr_get_signature_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x0002970C File Offset: 0x0002790C
		public unsafe virtual string originalJson
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.NativeMethodInfoPtr_get_originalJson_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00029758 File Offset: 0x00027958
		public unsafe virtual string purchaseToken
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.NativeMethodInfoPtr_get_purchaseToken_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x000297A4 File Offset: 0x000279A4
		public unsafe virtual string sku
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070496, XrefRangeEnd = 1070499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.NativeMethodInfoPtr_get_sku_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x000297F0 File Offset: 0x000279F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070594, RefRangeEnd = 1070595, XrefRangeStart = 1070499, XrefRangeEnd = 1070594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePurchase(IAndroidJavaObjectWrapper purchase, IEnumerable<IAndroidJavaObjectWrapper> skuDetails)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(skuDetails);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.NativeMethodInfoPtr__ctor_Internal_Void_IAndroidJavaObjectWrapper_IEnumerable_1_IAndroidJavaObjectWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0002986C File Offset: 0x00027A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070595, XrefRangeEnd = 1070598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsAcknowledged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GooglePurchase.NativeMethodInfoPtr_IsAcknowledged_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x000298C8 File Offset: 0x00027AC8
		[CallerCount(0)]
		public unsafe virtual bool IsPurchased()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GooglePurchase.NativeMethodInfoPtr_IsPurchased_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00029924 File Offset: 0x00027B24
		[CallerCount(0)]
		public unsafe virtual bool IsPending()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GooglePurchase.NativeMethodInfoPtr_IsPending_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00029980 File Offset: 0x00027B80
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePurchase()
		{
			Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Models", "GooglePurchase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr);
			GooglePurchase.NativeFieldInfoPtr_field_Private_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, "<javaPurchase>k__BackingField");
			GooglePurchase.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, "<purchaseState>k__BackingField");
			GooglePurchase.NativeFieldInfoPtr_field_Private_List_1_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, "<skus>k__BackingField");
			GooglePurchase.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, "<orderId>k__BackingField");
			GooglePurchase.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, "<receipt>k__BackingField");
			GooglePurchase.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, "<signature>k__BackingField");
			GooglePurchase.NativeFieldInfoPtr_field_Private_String_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, "<originalJson>k__BackingField");
			GooglePurchase.NativeFieldInfoPtr_field_Private_String_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, "<purchaseToken>k__BackingField");
			GooglePurchase.NativeMethodInfoPtr_get_javaPurchase_Public_Virtual_Final_New_get_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664159);
			GooglePurchase.NativeMethodInfoPtr_get_purchaseState_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664160);
			GooglePurchase.NativeMethodInfoPtr_get_skus_Public_Virtual_Final_New_get_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664161);
			GooglePurchase.NativeMethodInfoPtr_get_receipt_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664162);
			GooglePurchase.NativeMethodInfoPtr_get_signature_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664163);
			GooglePurchase.NativeMethodInfoPtr_get_originalJson_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664164);
			GooglePurchase.NativeMethodInfoPtr_get_purchaseToken_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664165);
			GooglePurchase.NativeMethodInfoPtr_get_sku_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664166);
			GooglePurchase.NativeMethodInfoPtr__ctor_Internal_Void_IAndroidJavaObjectWrapper_IEnumerable_1_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664167);
			GooglePurchase.NativeMethodInfoPtr_IsAcknowledged_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664168);
			GooglePurchase.NativeMethodInfoPtr_IsPurchased_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664169);
			GooglePurchase.NativeMethodInfoPtr_IsPending_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, 100664170);
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePurchase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x00029B40 File Offset: 0x00027D40
		// (set) Token: 0x060008DC RID: 2268 RVA: 0x00029B74 File Offset: 0x00027D74
		public unsafe IAndroidJavaObjectWrapper field_Private_IAndroidJavaObjectWrapper_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_IAndroidJavaObjectWrapper_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAndroidJavaObjectWrapper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_IAndroidJavaObjectWrapper_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00029B9C File Offset: 0x00027D9C
		// (set) Token: 0x060008DE RID: 2270 RVA: 0x00029BC4 File Offset: 0x00027DC4
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00029BE8 File Offset: 0x00027DE8
		// (set) Token: 0x060008E0 RID: 2272 RVA: 0x00029C1C File Offset: 0x00027E1C
		public unsafe List<string> field_Private_List_1_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_List_1_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_List_1_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x00029C44 File Offset: 0x00027E44
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x00029C6D File Offset: 0x00027E6D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00029C94 File Offset: 0x00027E94
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x00029CBD File Offset: 0x00027EBD
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00029CE4 File Offset: 0x00027EE4
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x00029D0D File Offset: 0x00027F0D
		public unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x00029D34 File Offset: 0x00027F34
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x00029D5D File Offset: 0x00027F5D
		public unsafe string field_Private_String_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_String_3);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_String_3), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00029D84 File Offset: 0x00027F84
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x00029DAD File Offset: 0x00027FAD
		public unsafe string field_Private_String_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_String_4);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchase.NativeFieldInfoPtr_field_Private_String_4), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040005AA RID: 1450
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IAndroidJavaObjectWrapper_0;

		// Token: 0x040005AB RID: 1451
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040005AC RID: 1452
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_String_0;

		// Token: 0x040005AD RID: 1453
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040005AE RID: 1454
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x040005AF RID: 1455
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x040005B0 RID: 1456
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_3;

		// Token: 0x040005B1 RID: 1457
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_4;

		// Token: 0x040005B2 RID: 1458
		private static readonly IntPtr NativeMethodInfoPtr_get_javaPurchase_Public_Virtual_Final_New_get_IAndroidJavaObjectWrapper_0;

		// Token: 0x040005B3 RID: 1459
		private static readonly IntPtr NativeMethodInfoPtr_get_purchaseState_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040005B4 RID: 1460
		private static readonly IntPtr NativeMethodInfoPtr_get_skus_Public_Virtual_Final_New_get_List_1_String_0;

		// Token: 0x040005B5 RID: 1461
		private static readonly IntPtr NativeMethodInfoPtr_get_receipt_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040005B6 RID: 1462
		private static readonly IntPtr NativeMethodInfoPtr_get_signature_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040005B7 RID: 1463
		private static readonly IntPtr NativeMethodInfoPtr_get_originalJson_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040005B8 RID: 1464
		private static readonly IntPtr NativeMethodInfoPtr_get_purchaseToken_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040005B9 RID: 1465
		private static readonly IntPtr NativeMethodInfoPtr_get_sku_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040005BA RID: 1466
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IAndroidJavaObjectWrapper_IEnumerable_1_IAndroidJavaObjectWrapper_0;

		// Token: 0x040005BB RID: 1467
		private static readonly IntPtr NativeMethodInfoPtr_IsAcknowledged_Public_Virtual_New_Boolean_0;

		// Token: 0x040005BC RID: 1468
		private static readonly IntPtr NativeMethodInfoPtr_IsPurchased_Public_Virtual_New_Boolean_0;

		// Token: 0x040005BD RID: 1469
		private static readonly IntPtr NativeMethodInfoPtr_IsPending_Public_Virtual_New_Boolean_0;

		// Token: 0x020000F5 RID: 245
		[ObfuscatedName("UnityEngine.Purchasing.Models.GooglePurchase/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique : Object
		{
			// Token: 0x060008EB RID: 2283 RVA: 0x00029DD4 File Offset: 0x00027FD4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008EC RID: 2284 RVA: 0x00029E20 File Offset: 0x00028020
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070487, XrefRangeEnd = 1070496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __ctor_b__26_0(IAndroidJavaObjectWrapper skuDetail)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(skuDetail);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique.NativeMethodInfoPtr___ctor_b__26_0_Internal_String_IAndroidJavaObjectWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060008ED RID: 2285 RVA: 0x00029E84 File Offset: 0x00028084
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique()
			{
				Il2CppClassPointerStore<GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePurchase>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique>.NativeClassPtr);
				GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique>.NativeClassPtr, "<>9");
				GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique.NativeFieldInfoPtr___9__26_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique>.NativeClassPtr, "<>9__26_0");
				GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique>.NativeClassPtr, 100664172);
				GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique.NativeMethodInfoPtr___ctor_b__26_0_Internal_String_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique>.NativeClassPtr, 100664173);
			}

			// Token: 0x060008EE RID: 2286 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000230 RID: 560
			// (get) Token: 0x060008EF RID: 2287 RVA: 0x00029F00 File Offset: 0x00028100
			// (set) Token: 0x060008F0 RID: 2288 RVA: 0x00029F2B File Offset: 0x0002812B
			public unsafe static GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000231 RID: 561
			// (get) Token: 0x060008F1 RID: 2289 RVA: 0x00029F40 File Offset: 0x00028140
			// (set) Token: 0x060008F2 RID: 2290 RVA: 0x00029F6B File Offset: 0x0002816B
			public unsafe static Func<IAndroidJavaObjectWrapper, string> __9__26_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique.NativeFieldInfoPtr___9__26_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IAndroidJavaObjectWrapper, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GooglePurchase.ObjectCompilerGeneratedNPrivateSealedObFu2IAStUnique.NativeFieldInfoPtr___9__26_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005BE RID: 1470
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040005BF RID: 1471
			private static readonly IntPtr NativeFieldInfoPtr___9__26_0;

			// Token: 0x040005C0 RID: 1472
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005C1 RID: 1473
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__26_0_Internal_String_IAndroidJavaObjectWrapper_0;
		}
	}
}
