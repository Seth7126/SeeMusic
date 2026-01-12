using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000060 RID: 96
	public class ScriptingStoreCallback : Object
	{
		// Token: 0x060003AB RID: 939 RVA: 0x00012530 File Offset: 0x00010730
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptingStoreCallback(IStoreCallback forwardTo, IUtil util)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(forwardTo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.NativeMethodInfoPtr__ctor_Public_Void_IStoreCallback_IUtil_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003AC RID: 940 RVA: 0x000125AC File Offset: 0x000107AC
		public unsafe virtual ProductCollection products
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065045, XrefRangeEnd = 1065049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.NativeMethodInfoPtr_get_products_Public_Virtual_Final_New_get_ProductCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductCollection>(intPtr3) : null;
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00012604 File Offset: 0x00010804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065049, XrefRangeEnd = 1065065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnSetupFailed(InitializationFailureReason reason, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref reason;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.NativeMethodInfoPtr_OnSetupFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00012670 File Offset: 0x00010870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065065, XrefRangeEnd = 1065081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnProductsRetrieved(List<ProductDescription> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_Final_New_Void_List_1_ProductDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x000126CC File Offset: 0x000108CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065081, XrefRangeEnd = 1065099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseSucceeded(string id, string receipt, string transactionID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionID);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_Final_New_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00012758 File Offset: 0x00010958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065099, XrefRangeEnd = 1065115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAllPurchasesRetrieved(List<Product> purchasedProducts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchasedProducts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.NativeMethodInfoPtr_OnAllPurchasesRetrieved_Public_Virtual_Final_New_Void_List_1_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x000127B4 File Offset: 0x000109B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065115, XrefRangeEnd = 1065131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseFailed(PurchaseFailureDescription desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00012810 File Offset: 0x00010A10
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptingStoreCallback()
		{
			Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ScriptingStoreCallback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr);
			ScriptingStoreCallback.NativeFieldInfoPtr_m_ForwardTo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, "m_ForwardTo");
			ScriptingStoreCallback.NativeFieldInfoPtr_m_Util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, "m_Util");
			ScriptingStoreCallback.NativeMethodInfoPtr__ctor_Public_Void_IStoreCallback_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, 100663628);
			ScriptingStoreCallback.NativeMethodInfoPtr_get_products_Public_Virtual_Final_New_get_ProductCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, 100663629);
			ScriptingStoreCallback.NativeMethodInfoPtr_OnSetupFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, 100663630);
			ScriptingStoreCallback.NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_Final_New_Void_List_1_ProductDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, 100663631);
			ScriptingStoreCallback.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_Final_New_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, 100663632);
			ScriptingStoreCallback.NativeMethodInfoPtr_OnAllPurchasesRetrieved_Public_Virtual_Final_New_Void_List_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, 100663633);
			ScriptingStoreCallback.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, 100663634);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00002510 File Offset: 0x00000710
		public ScriptingStoreCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x000128F4 File Offset: 0x00010AF4
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00012928 File Offset: 0x00010B28
		public unsafe IStoreCallback m_ForwardTo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.NativeFieldInfoPtr_m_ForwardTo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.NativeFieldInfoPtr_m_ForwardTo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00012950 File Offset: 0x00010B50
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00012984 File Offset: 0x00010B84
		public unsafe IUtil m_Util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.NativeFieldInfoPtr_m_Util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.NativeFieldInfoPtr_m_Util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000226 RID: 550
		private static readonly IntPtr NativeFieldInfoPtr_m_ForwardTo;

		// Token: 0x04000227 RID: 551
		private static readonly IntPtr NativeFieldInfoPtr_m_Util;

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IStoreCallback_IUtil_0;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeMethodInfoPtr_get_products_Public_Virtual_Final_New_get_ProductCollection_0;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeMethodInfoPtr_OnSetupFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0;

		// Token: 0x0400022B RID: 555
		private static readonly IntPtr NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_Final_New_Void_List_1_ProductDescription_0;

		// Token: 0x0400022C RID: 556
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_Final_New_Void_String_String_String_0;

		// Token: 0x0400022D RID: 557
		private static readonly IntPtr NativeMethodInfoPtr_OnAllPurchasesRetrieved_Public_Virtual_Final_New_Void_List_1_Product_0;

		// Token: 0x0400022E RID: 558
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_PurchaseFailureDescription_0;

		// Token: 0x02000061 RID: 97
		[ObfuscatedName("UnityEngine.Purchasing.ScriptingStoreCallback/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique : Object
		{
			// Token: 0x060003B8 RID: 952 RVA: 0x000129AC File Offset: 0x00010BAC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003B9 RID: 953 RVA: 0x000129F8 File Offset: 0x00010BF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065027, XrefRangeEnd = 1065030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OnSetupFailed_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeMethodInfoPtr__OnSetupFailed_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003BA RID: 954 RVA: 0x00012A3C File Offset: 0x00010C3C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique()
			{
				Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique>.NativeClassPtr);
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique>.NativeClassPtr, "<>4__this");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeFieldInfoPtr_reason = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique>.NativeClassPtr, "reason");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeFieldInfoPtr_message = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique>.NativeClassPtr, "message");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique>.NativeClassPtr, 100663635);
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeMethodInfoPtr__OnSetupFailed_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique>.NativeClassPtr, 100663636);
			}

			// Token: 0x060003BB RID: 955 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x060003BC RID: 956 RVA: 0x00012ACC File Offset: 0x00010CCC
			// (set) Token: 0x060003BD RID: 957 RVA: 0x00012B00 File Offset: 0x00010D00
			public unsafe ScriptingStoreCallback field_Public_ScriptingStoreCallback_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptingStoreCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x060003BE RID: 958 RVA: 0x00012B28 File Offset: 0x00010D28
			// (set) Token: 0x060003BF RID: 959 RVA: 0x00012B50 File Offset: 0x00010D50
			public unsafe InitializationFailureReason reason
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeFieldInfoPtr_reason);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeFieldInfoPtr_reason)) = value;
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x060003C0 RID: 960 RVA: 0x00012B74 File Offset: 0x00010D74
			// (set) Token: 0x060003C1 RID: 961 RVA: 0x00012B9D File Offset: 0x00010D9D
			public unsafe string message
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeFieldInfoPtr_message);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScInreStmeUnique.NativeFieldInfoPtr_message), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400022F RID: 559
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0;

			// Token: 0x04000230 RID: 560
			private static readonly IntPtr NativeFieldInfoPtr_reason;

			// Token: 0x04000231 RID: 561
			private static readonly IntPtr NativeFieldInfoPtr_message;

			// Token: 0x04000232 RID: 562
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000233 RID: 563
			private static readonly IntPtr NativeMethodInfoPtr__OnSetupFailed_b__0_Internal_Void_0;
		}

		// Token: 0x02000062 RID: 98
		[ObfuscatedName("UnityEngine.Purchasing.ScriptingStoreCallback/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique : Object
		{
			// Token: 0x060003C2 RID: 962 RVA: 0x00012BC4 File Offset: 0x00010DC4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003C3 RID: 963 RVA: 0x00012C10 File Offset: 0x00010E10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065030, XrefRangeEnd = 1065034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OnProductsRetrieved_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique.NativeMethodInfoPtr__OnProductsRetrieved_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003C4 RID: 964 RVA: 0x00012C54 File Offset: 0x00010E54
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique()
			{
				Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique>.NativeClassPtr);
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique>.NativeClassPtr, "<>4__this");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique.NativeFieldInfoPtr_products = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique>.NativeClassPtr, "products");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique>.NativeClassPtr, 100663637);
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique.NativeMethodInfoPtr__OnProductsRetrieved_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique>.NativeClassPtr, 100663638);
			}

			// Token: 0x060003C5 RID: 965 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x060003C6 RID: 966 RVA: 0x00012CD0 File Offset: 0x00010ED0
			// (set) Token: 0x060003C7 RID: 967 RVA: 0x00012D04 File Offset: 0x00010F04
			public unsafe ScriptingStoreCallback field_Public_ScriptingStoreCallback_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptingStoreCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x060003C8 RID: 968 RVA: 0x00012D2C File Offset: 0x00010F2C
			// (set) Token: 0x060003C9 RID: 969 RVA: 0x00012D60 File Offset: 0x00010F60
			public unsafe List<ProductDescription> products
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique.NativeFieldInfoPtr_products);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProductDescription>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrprUnique.NativeFieldInfoPtr_products), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000234 RID: 564
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0;

			// Token: 0x04000235 RID: 565
			private static readonly IntPtr NativeFieldInfoPtr_products;

			// Token: 0x04000236 RID: 566
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000237 RID: 567
			private static readonly IntPtr NativeMethodInfoPtr__OnProductsRetrieved_b__0_Internal_Void_0;
		}

		// Token: 0x02000063 RID: 99
		[ObfuscatedName("UnityEngine.Purchasing.ScriptingStoreCallback/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique : Object
		{
			// Token: 0x060003CA RID: 970 RVA: 0x00012D88 File Offset: 0x00010F88
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003CB RID: 971 RVA: 0x00012DD4 File Offset: 0x00010FD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065034, XrefRangeEnd = 1065037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OnPurchaseSucceeded_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeMethodInfoPtr__OnPurchaseSucceeded_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003CC RID: 972 RVA: 0x00012E18 File Offset: 0x00011018
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique()
			{
				Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique>.NativeClassPtr);
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique>.NativeClassPtr, "<>4__this");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique>.NativeClassPtr, "id");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_receipt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique>.NativeClassPtr, "receipt");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_transactionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique>.NativeClassPtr, "transactionID");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique>.NativeClassPtr, 100663639);
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeMethodInfoPtr__OnPurchaseSucceeded_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique>.NativeClassPtr, 100663640);
			}

			// Token: 0x060003CD RID: 973 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x060003CE RID: 974 RVA: 0x00012EBC File Offset: 0x000110BC
			// (set) Token: 0x060003CF RID: 975 RVA: 0x00012EF0 File Offset: 0x000110F0
			public unsafe ScriptingStoreCallback field_Public_ScriptingStoreCallback_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptingStoreCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x060003D0 RID: 976 RVA: 0x00012F18 File Offset: 0x00011118
			// (set) Token: 0x060003D1 RID: 977 RVA: 0x00012F41 File Offset: 0x00011141
			public unsafe string id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_id);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x060003D2 RID: 978 RVA: 0x00012F68 File Offset: 0x00011168
			// (set) Token: 0x060003D3 RID: 979 RVA: 0x00012F91 File Offset: 0x00011191
			public unsafe string receipt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_receipt);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_receipt), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x060003D4 RID: 980 RVA: 0x00012FB8 File Offset: 0x000111B8
			// (set) Token: 0x060003D5 RID: 981 RVA: 0x00012FE1 File Offset: 0x000111E1
			public unsafe string transactionID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_transactionID);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScStidreSttrStUnique.NativeFieldInfoPtr_transactionID), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000238 RID: 568
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0;

			// Token: 0x04000239 RID: 569
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0400023A RID: 570
			private static readonly IntPtr NativeFieldInfoPtr_receipt;

			// Token: 0x0400023B RID: 571
			private static readonly IntPtr NativeFieldInfoPtr_transactionID;

			// Token: 0x0400023C RID: 572
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400023D RID: 573
			private static readonly IntPtr NativeMethodInfoPtr__OnPurchaseSucceeded_b__0_Internal_Void_0;
		}

		// Token: 0x02000064 RID: 100
		[ObfuscatedName("UnityEngine.Purchasing.ScriptingStoreCallback/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique : Object
		{
			// Token: 0x060003D6 RID: 982 RVA: 0x00013008 File Offset: 0x00011208
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003D7 RID: 983 RVA: 0x00013054 File Offset: 0x00011254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065037, XrefRangeEnd = 1065041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OnAllPurchasesRetrieved_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique.NativeMethodInfoPtr__OnAllPurchasesRetrieved_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003D8 RID: 984 RVA: 0x00013098 File Offset: 0x00011298
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique()
			{
				Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique>.NativeClassPtr);
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique>.NativeClassPtr, "<>4__this");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique.NativeFieldInfoPtr_purchasedProducts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique>.NativeClassPtr, "purchasedProducts");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique>.NativeClassPtr, 100663641);
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique.NativeMethodInfoPtr__OnAllPurchasesRetrieved_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique>.NativeClassPtr, 100663642);
			}

			// Token: 0x060003D9 RID: 985 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x060003DA RID: 986 RVA: 0x00013114 File Offset: 0x00011314
			// (set) Token: 0x060003DB RID: 987 RVA: 0x00013148 File Offset: 0x00011348
			public unsafe ScriptingStoreCallback field_Public_ScriptingStoreCallback_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptingStoreCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x060003DC RID: 988 RVA: 0x00013170 File Offset: 0x00011370
			// (set) Token: 0x060003DD RID: 989 RVA: 0x000131A4 File Offset: 0x000113A4
			public unsafe List<Product> purchasedProducts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique.NativeFieldInfoPtr_purchasedProducts);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Product>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScLi1PrpuUnique.NativeFieldInfoPtr_purchasedProducts), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400023E RID: 574
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0;

			// Token: 0x0400023F RID: 575
			private static readonly IntPtr NativeFieldInfoPtr_purchasedProducts;

			// Token: 0x04000240 RID: 576
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000241 RID: 577
			private static readonly IntPtr NativeMethodInfoPtr__OnAllPurchasesRetrieved_b__0_Internal_Void_0;
		}

		// Token: 0x02000065 RID: 101
		[ObfuscatedName("UnityEngine.Purchasing.ScriptingStoreCallback/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedScPudeUnique : Object
		{
			// Token: 0x060003DE RID: 990 RVA: 0x000131CC File Offset: 0x000113CC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedScPudeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003DF RID: 991 RVA: 0x00013218 File Offset: 0x00011418
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065041, XrefRangeEnd = 1065045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OnPurchaseFailed_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique.NativeMethodInfoPtr__OnPurchaseFailed_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003E0 RID: 992 RVA: 0x0001325C File Offset: 0x0001145C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedScPudeUnique()
			{
				Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptingStoreCallback>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique>.NativeClassPtr);
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique>.NativeClassPtr, "<>4__this");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique.NativeFieldInfoPtr_desc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique>.NativeClassPtr, "desc");
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique>.NativeClassPtr, 100663643);
				ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique.NativeMethodInfoPtr__OnPurchaseFailed_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique>.NativeClassPtr, 100663644);
			}

			// Token: 0x060003E1 RID: 993 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedScPudeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x060003E2 RID: 994 RVA: 0x000132D8 File Offset: 0x000114D8
			// (set) Token: 0x060003E3 RID: 995 RVA: 0x0001330C File Offset: 0x0001150C
			public unsafe ScriptingStoreCallback field_Public_ScriptingStoreCallback_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptingStoreCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique.NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x060003E4 RID: 996 RVA: 0x00013334 File Offset: 0x00011534
			// (set) Token: 0x060003E5 RID: 997 RVA: 0x00013368 File Offset: 0x00011568
			public unsafe PurchaseFailureDescription desc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique.NativeFieldInfoPtr_desc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PurchaseFailureDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingStoreCallback.ObjectCompilerGeneratedNPrivateSealedScPudeUnique.NativeFieldInfoPtr_desc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000242 RID: 578
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ScriptingStoreCallback_0;

			// Token: 0x04000243 RID: 579
			private static readonly IntPtr NativeFieldInfoPtr_desc;

			// Token: 0x04000244 RID: 580
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000245 RID: 581
			private static readonly IntPtr NativeMethodInfoPtr__OnPurchaseFailed_b__0_Internal_Void_0;
		}
	}
}
