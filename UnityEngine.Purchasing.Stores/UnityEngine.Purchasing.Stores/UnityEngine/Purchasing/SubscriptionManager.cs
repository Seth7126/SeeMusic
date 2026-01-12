using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Security;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000AE RID: 174
	public class SubscriptionManager : Object
	{
		// Token: 0x060006C7 RID: 1735 RVA: 0x00020168 File Offset: 0x0001E368
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1068419, RefRangeEnd = 1068425, XrefRangeStart = 1068414, XrefRangeEnd = 1068419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubscriptionManager(Product product, string intro_json)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(intro_json);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionManager.NativeMethodInfoPtr__ctor_Public_Void_Product_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x000201E4 File Offset: 0x0001E3E4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1068446, RefRangeEnd = 1068454, XrefRangeStart = 1068425, XrefRangeEnd = 1068446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubscriptionInfo getSubscriptionInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionManager.NativeMethodInfoPtr_getSubscriptionInfo_Public_SubscriptionInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SubscriptionInfo>(intPtr3) : null;
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0002023C File Offset: 0x0001E43C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068454, XrefRangeEnd = 1068465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubscriptionInfo getAmazonAppStoreSubInfo(string productId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionManager.NativeMethodInfoPtr_getAmazonAppStoreSubInfo_Private_SubscriptionInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SubscriptionInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x000202AC File Offset: 0x0001E4AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068465, XrefRangeEnd = 1068499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubscriptionInfo getAppleAppStoreSubInfo(string payload, string productId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(payload);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(productId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionManager.NativeMethodInfoPtr_getAppleAppStoreSubInfo_Private_SubscriptionInfo_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SubscriptionInfo>(intPtr3) : null;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00020334 File Offset: 0x0001E534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068499, XrefRangeEnd = 1068521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppleInAppPurchaseReceipt findMostRecentReceipt(List<AppleInAppPurchaseReceipt> receipts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(receipts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionManager.NativeMethodInfoPtr_findMostRecentReceipt_Private_AppleInAppPurchaseReceipt_List_1_AppleInAppPurchaseReceipt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppleInAppPurchaseReceipt>(intPtr3) : null;
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x000203A4 File Offset: 0x0001E5A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1068617, RefRangeEnd = 1068618, XrefRangeStart = 1068521, XrefRangeEnd = 1068617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubscriptionInfo getGooglePlayStoreSubInfo(string payload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(payload);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionManager.NativeMethodInfoPtr_getGooglePlayStoreSubInfo_Private_SubscriptionInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SubscriptionInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00020414 File Offset: 0x0001E614
		// Note: this type is marked as 'beforefieldinit'.
		static SubscriptionManager()
		{
			Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "SubscriptionManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr);
			SubscriptionManager.NativeFieldInfoPtr_receipt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr, "receipt");
			SubscriptionManager.NativeFieldInfoPtr_productId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr, "productId");
			SubscriptionManager.NativeFieldInfoPtr_intro_json = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr, "intro_json");
			SubscriptionManager.NativeMethodInfoPtr__ctor_Public_Void_Product_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr, 100663936);
			SubscriptionManager.NativeMethodInfoPtr_getSubscriptionInfo_Public_SubscriptionInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr, 100663937);
			SubscriptionManager.NativeMethodInfoPtr_getAmazonAppStoreSubInfo_Private_SubscriptionInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr, 100663938);
			SubscriptionManager.NativeMethodInfoPtr_getAppleAppStoreSubInfo_Private_SubscriptionInfo_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr, 100663939);
			SubscriptionManager.NativeMethodInfoPtr_findMostRecentReceipt_Private_AppleInAppPurchaseReceipt_List_1_AppleInAppPurchaseReceipt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr, 100663940);
			SubscriptionManager.NativeMethodInfoPtr_getGooglePlayStoreSubInfo_Private_SubscriptionInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr, 100663941);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00002510 File Offset: 0x00000710
		public SubscriptionManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x000204F8 File Offset: 0x0001E6F8
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x00020521 File Offset: 0x0001E721
		public unsafe string receipt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionManager.NativeFieldInfoPtr_receipt);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionManager.NativeFieldInfoPtr_receipt), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00020548 File Offset: 0x0001E748
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x00020571 File Offset: 0x0001E771
		public unsafe string productId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionManager.NativeFieldInfoPtr_productId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionManager.NativeFieldInfoPtr_productId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00020598 File Offset: 0x0001E798
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x000205C1 File Offset: 0x0001E7C1
		public unsafe string intro_json
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionManager.NativeFieldInfoPtr_intro_json);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionManager.NativeFieldInfoPtr_intro_json), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000464 RID: 1124
		private static readonly IntPtr NativeFieldInfoPtr_receipt;

		// Token: 0x04000465 RID: 1125
		private static readonly IntPtr NativeFieldInfoPtr_productId;

		// Token: 0x04000466 RID: 1126
		private static readonly IntPtr NativeFieldInfoPtr_intro_json;

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Product_String_0;

		// Token: 0x04000468 RID: 1128
		private static readonly IntPtr NativeMethodInfoPtr_getSubscriptionInfo_Public_SubscriptionInfo_0;

		// Token: 0x04000469 RID: 1129
		private static readonly IntPtr NativeMethodInfoPtr_getAmazonAppStoreSubInfo_Private_SubscriptionInfo_String_0;

		// Token: 0x0400046A RID: 1130
		private static readonly IntPtr NativeMethodInfoPtr_getAppleAppStoreSubInfo_Private_SubscriptionInfo_String_String_0;

		// Token: 0x0400046B RID: 1131
		private static readonly IntPtr NativeMethodInfoPtr_findMostRecentReceipt_Private_AppleInAppPurchaseReceipt_List_1_AppleInAppPurchaseReceipt_0;

		// Token: 0x0400046C RID: 1132
		private static readonly IntPtr NativeMethodInfoPtr_getGooglePlayStoreSubInfo_Private_SubscriptionInfo_String_0;

		// Token: 0x020000AF RID: 175
		[ObfuscatedName("UnityEngine.Purchasing.SubscriptionManager/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique : Object
		{
			// Token: 0x060006D5 RID: 1749 RVA: 0x000205E8 File Offset: 0x0001E7E8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006D6 RID: 1750 RVA: 0x00020634 File Offset: 0x0001E834
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068408, XrefRangeEnd = 1068412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _findMostRecentReceipt_b__11_0(AppleInAppPurchaseReceipt b, AppleInAppPurchaseReceipt a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(b);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeMethodInfoPtr__findMostRecentReceipt_b__11_0_Internal_Int32_AppleInAppPurchaseReceipt_AppleInAppPurchaseReceipt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060006D7 RID: 1751 RVA: 0x000206B4 File Offset: 0x0001E8B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068412, XrefRangeEnd = 1068414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _getGooglePlayStoreSubInfo_b__12_0(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeMethodInfoPtr__getGooglePlayStoreSubInfo_b__12_0_Internal_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060006D8 RID: 1752 RVA: 0x00020718 File Offset: 0x0001E918
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique()
			{
				Il2CppClassPointerStore<SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SubscriptionManager>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique>.NativeClassPtr);
				SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique>.NativeClassPtr, "<>9");
				SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique>.NativeClassPtr, "<>9__11_0");
				SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique>.NativeClassPtr, "<>9__12_0");
				SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique>.NativeClassPtr, 100663943);
				SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeMethodInfoPtr__findMostRecentReceipt_b__11_0_Internal_Int32_AppleInAppPurchaseReceipt_AppleInAppPurchaseReceipt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique>.NativeClassPtr, 100663944);
				SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeMethodInfoPtr__getGooglePlayStoreSubInfo_b__12_0_Internal_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique>.NativeClassPtr, 100663945);
			}

			// Token: 0x060006D9 RID: 1753 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001AB RID: 427
			// (get) Token: 0x060006DA RID: 1754 RVA: 0x000207BC File Offset: 0x0001E9BC
			// (set) Token: 0x060006DB RID: 1755 RVA: 0x000207E7 File Offset: 0x0001E9E7
			public unsafe static SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AC RID: 428
			// (get) Token: 0x060006DC RID: 1756 RVA: 0x000207FC File Offset: 0x0001E9FC
			// (set) Token: 0x060006DD RID: 1757 RVA: 0x00020827 File Offset: 0x0001EA27
			public unsafe static Comparison<AppleInAppPurchaseReceipt> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<AppleInAppPurchaseReceipt>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AD RID: 429
			// (get) Token: 0x060006DE RID: 1758 RVA: 0x0002083C File Offset: 0x0001EA3C
			// (set) Token: 0x060006DF RID: 1759 RVA: 0x00020867 File Offset: 0x0001EA67
			public unsafe static Func<Object, string> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SubscriptionManager.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2StObUnique.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400046D RID: 1133
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400046E RID: 1134
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x0400046F RID: 1135
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x04000470 RID: 1136
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000471 RID: 1137
			private static readonly IntPtr NativeMethodInfoPtr__findMostRecentReceipt_b__11_0_Internal_Int32_AppleInAppPurchaseReceipt_AppleInAppPurchaseReceipt_0;

			// Token: 0x04000472 RID: 1138
			private static readonly IntPtr NativeMethodInfoPtr__getGooglePlayStoreSubInfo_b__12_0_Internal_String_Object_0;
		}
	}
}
