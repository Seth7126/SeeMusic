using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;
using UnityEngine.Purchasing.Utils;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200001B RID: 27
	public class GoogleQueryPurchasesService : Object
	{
		// Token: 0x06000102 RID: 258 RVA: 0x00006654 File Offset: 0x00004854
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GoogleQueryPurchasesService(IGoogleBillingClient billingClient, IGooglePurchaseBuilder purchaseBuilder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingClient);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchaseBuilder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleQueryPurchasesService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGooglePurchaseBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000066D0 File Offset: 0x000048D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062576, XrefRangeEnd = 1062590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<List<IGooglePurchase>> QueryPurchases()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleQueryPurchasesService.NativeMethodInfoPtr_QueryPurchases_Public_Virtual_Final_New_Task_1_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<List<IGooglePurchase>>>(intPtr3) : null;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00006728 File Offset: 0x00004928
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1062612, RefRangeEnd = 1062614, XrefRangeStart = 1062590, XrefRangeEnd = 1062612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<IEnumerable<IGooglePurchase>> QueryPurchasesWithSkuType(string skuType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(skuType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleQueryPurchasesService.NativeMethodInfoPtr_QueryPurchasesWithSkuType_Private_Task_1_IEnumerable_1_IGooglePurchase_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IEnumerable<IGooglePurchase>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006798 File Offset: 0x00004998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062614, XrefRangeEnd = 1062617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsResultOk(IGoogleBillingResult result)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleQueryPurchasesService.NativeMethodInfoPtr_IsResultOk_Private_Static_Boolean_IGoogleBillingResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000067F0 File Offset: 0x000049F0
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleQueryPurchasesService()
		{
			Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GoogleQueryPurchasesService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr);
			GoogleQueryPurchasesService.NativeFieldInfoPtr_m_BillingClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr, "m_BillingClient");
			GoogleQueryPurchasesService.NativeFieldInfoPtr_m_PurchaseBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr, "m_PurchaseBuilder");
			GoogleQueryPurchasesService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGooglePurchaseBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr, 100663381);
			GoogleQueryPurchasesService.NativeMethodInfoPtr_QueryPurchases_Public_Virtual_Final_New_Task_1_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr, 100663382);
			GoogleQueryPurchasesService.NativeMethodInfoPtr_QueryPurchasesWithSkuType_Private_Task_1_IEnumerable_1_IGooglePurchase_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr, 100663383);
			GoogleQueryPurchasesService.NativeMethodInfoPtr_IsResultOk_Private_Static_Boolean_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr, 100663384);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00002510 File Offset: 0x00000710
		public GoogleQueryPurchasesService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00006898 File Offset: 0x00004A98
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000068CC File Offset: 0x00004ACC
		public unsafe IGoogleBillingClient m_BillingClient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService.NativeFieldInfoPtr_m_BillingClient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleBillingClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService.NativeFieldInfoPtr_m_BillingClient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600010A RID: 266 RVA: 0x000068F4 File Offset: 0x00004AF4
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00006928 File Offset: 0x00004B28
		public unsafe IGooglePurchaseBuilder m_PurchaseBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService.NativeFieldInfoPtr_m_PurchaseBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePurchaseBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService.NativeFieldInfoPtr_m_PurchaseBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeFieldInfoPtr_m_BillingClient;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_m_PurchaseBuilder;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGooglePurchaseBuilder_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_QueryPurchases_Public_Virtual_Final_New_Task_1_List_1_IGooglePurchase_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_QueryPurchasesWithSkuType_Private_Task_1_IEnumerable_1_IGooglePurchase_String_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_IsResultOk_Private_Static_Boolean_IGoogleBillingResult_0;

		// Token: 0x0200001C RID: 28
		[ObfuscatedName("UnityEngine.Purchasing.GoogleQueryPurchasesService/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique : Object
		{
			// Token: 0x0600010C RID: 268 RVA: 0x00006950 File Offset: 0x00004B50
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600010D RID: 269 RVA: 0x0000699C File Offset: 0x00004B9C
			[CallerCount(0)]
			public unsafe IEnumerable<IGooglePurchase> _QueryPurchases_b__3_0(IEnumerable<IGooglePurchase> result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique.NativeMethodInfoPtr__QueryPurchases_b__3_0_Internal_IEnumerable_1_IGooglePurchase_IEnumerable_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IGooglePurchase>>(intPtr3) : null;
				}
			}

			// Token: 0x0600010E RID: 270 RVA: 0x00006A0C File Offset: 0x00004C0C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique()
			{
				Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique>.NativeClassPtr);
				GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique>.NativeClassPtr, "<>9");
				GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique>.NativeClassPtr, "<>9__3_0");
				GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique>.NativeClassPtr, 100663386);
				GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique.NativeMethodInfoPtr__QueryPurchases_b__3_0_Internal_IEnumerable_1_IGooglePurchase_IEnumerable_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique>.NativeClassPtr, 100663387);
			}

			// Token: 0x0600010F RID: 271 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x06000110 RID: 272 RVA: 0x00006A88 File Offset: 0x00004C88
			// (set) Token: 0x06000111 RID: 273 RVA: 0x00006AB3 File Offset: 0x00004CB3
			public unsafe static GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x06000112 RID: 274 RVA: 0x00006AC8 File Offset: 0x00004CC8
			// (set) Token: 0x06000113 RID: 275 RVA: 0x00006AF3 File Offset: 0x00004CF3
			public unsafe static Func<IEnumerable<IGooglePurchase>, IEnumerable<IGooglePurchase>> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IEnumerable<IGooglePurchase>, IEnumerable<IGooglePurchase>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedObFu2IE1IGIE1IGUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000096 RID: 150
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000097 RID: 151
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04000098 RID: 152
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000099 RID: 153
			private static readonly IntPtr NativeMethodInfoPtr__QueryPurchases_b__3_0_Internal_IEnumerable_1_IGooglePurchase_IEnumerable_1_IGooglePurchase_0;
		}

		// Token: 0x0200001D RID: 29
		[ObfuscatedName("UnityEngine.Purchasing.GoogleQueryPurchasesService/<QueryPurchases>d__3")]
		public sealed class _QueryPurchases_d__3 : ValueType
		{
			// Token: 0x06000114 RID: 276 RVA: 0x00006B08 File Offset: 0x00004D08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062499, XrefRangeEnd = 1062554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleQueryPurchasesService._QueryPurchases_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000115 RID: 277 RVA: 0x00006B50 File Offset: 0x00004D50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062554, XrefRangeEnd = 1062560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleQueryPurchasesService._QueryPurchases_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000116 RID: 278 RVA: 0x00006BB0 File Offset: 0x00004DB0
			// Note: this type is marked as 'beforefieldinit'.
			static _QueryPurchases_d__3()
			{
				Il2CppClassPointerStore<GoogleQueryPurchasesService._QueryPurchases_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr, "<QueryPurchases>d__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleQueryPurchasesService._QueryPurchases_d__3>.NativeClassPtr);
				GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleQueryPurchasesService._QueryPurchases_d__3>.NativeClassPtr, "<>1__state");
				GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleQueryPurchasesService._QueryPurchases_d__3>.NativeClassPtr, "<>t__builder");
				GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr_field_Public_GoogleQueryPurchasesService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleQueryPurchasesService._QueryPurchases_d__3>.NativeClassPtr, "<>4__this");
				GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleQueryPurchasesService._QueryPurchases_d__3>.NativeClassPtr, "<>u__1");
				GoogleQueryPurchasesService._QueryPurchases_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleQueryPurchasesService._QueryPurchases_d__3>.NativeClassPtr, 100663388);
				GoogleQueryPurchasesService._QueryPurchases_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleQueryPurchasesService._QueryPurchases_d__3>.NativeClassPtr, 100663389);
			}

			// Token: 0x06000117 RID: 279 RVA: 0x000036AF File Offset: 0x000018AF
			public _QueryPurchases_d__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000118 RID: 280 RVA: 0x00006C53 File Offset: 0x00004E53
			public _QueryPurchases_d__3()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleQueryPurchasesService._QueryPurchases_d__3>.NativeClassPtr))
			{
			}

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x06000119 RID: 281 RVA: 0x00006C68 File Offset: 0x00004E68
			// (set) Token: 0x0600011A RID: 282 RVA: 0x00006C90 File Offset: 0x00004E90
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x0600011B RID: 283 RVA: 0x00006CB4 File Offset: 0x00004EB4
			// (set) Token: 0x0600011C RID: 284 RVA: 0x00006CE8 File Offset: 0x00004EE8
			public unsafe AsyncTaskMethodBuilder<List<IGooglePurchase>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<List<IGooglePurchase>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x0600011D RID: 285 RVA: 0x00006D10 File Offset: 0x00004F10
			// (set) Token: 0x0600011E RID: 286 RVA: 0x00006D44 File Offset: 0x00004F44
			public unsafe GoogleQueryPurchasesService field_Public_GoogleQueryPurchasesService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr_field_Public_GoogleQueryPurchasesService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleQueryPurchasesService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr_field_Public_GoogleQueryPurchasesService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x0600011F RID: 287 RVA: 0x00006D6C File Offset: 0x00004F6C
			// (set) Token: 0x06000120 RID: 288 RVA: 0x00006DA0 File Offset: 0x00004FA0
			public unsafe TaskAwaiter<Il2CppReferenceArray<IEnumerable<IGooglePurchase>>> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<IEnumerable<IGooglePurchase>>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService._QueryPurchases_d__3.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400009A RID: 154
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400009B RID: 155
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400009C RID: 156
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GoogleQueryPurchasesService_0;

			// Token: 0x0400009D RID: 157
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400009E RID: 158
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400009F RID: 159
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200001E RID: 30
		[ObfuscatedName("UnityEngine.Purchasing.GoogleQueryPurchasesService/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique : Object
		{
			// Token: 0x06000121 RID: 289 RVA: 0x00006DC8 File Offset: 0x00004FC8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000122 RID: 290 RVA: 0x00006E14 File Offset: 0x00005014
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062560, XrefRangeEnd = 1062576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _QueryPurchasesWithSkuType_b__0(IGoogleBillingResult billingResult, IEnumerable<IAndroidJavaObjectWrapper> purchases)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique.NativeMethodInfoPtr__QueryPurchasesWithSkuType_b__0_Internal_Void_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000123 RID: 291 RVA: 0x00006E88 File Offset: 0x00005088
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique()
			{
				Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleQueryPurchasesService>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique>.NativeClassPtr);
				GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique.NativeFieldInfoPtr_field_Public_GoogleQueryPurchasesService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique>.NativeClassPtr, "<>4__this");
				GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique.NativeFieldInfoPtr_taskCompletion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique>.NativeClassPtr, "taskCompletion");
				GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique>.NativeClassPtr, 100663390);
				GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique.NativeMethodInfoPtr__QueryPurchasesWithSkuType_b__0_Internal_Void_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique>.NativeClassPtr, 100663391);
			}

			// Token: 0x06000124 RID: 292 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x06000125 RID: 293 RVA: 0x00006F04 File Offset: 0x00005104
			// (set) Token: 0x06000126 RID: 294 RVA: 0x00006F38 File Offset: 0x00005138
			public unsafe GoogleQueryPurchasesService field_Public_GoogleQueryPurchasesService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique.NativeFieldInfoPtr_field_Public_GoogleQueryPurchasesService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleQueryPurchasesService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique.NativeFieldInfoPtr_field_Public_GoogleQueryPurchasesService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x06000127 RID: 295 RVA: 0x00006F60 File Offset: 0x00005160
			// (set) Token: 0x06000128 RID: 296 RVA: 0x00006F94 File Offset: 0x00005194
			public unsafe TaskCompletionSource<IEnumerable<IGooglePurchase>> taskCompletion
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique.NativeFieldInfoPtr_taskCompletion);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<IEnumerable<IGooglePurchase>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleQueryPurchasesService.ObjectCompilerGeneratedNPrivateSealedGoTa1IEIG1taUnique.NativeFieldInfoPtr_taskCompletion), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000A0 RID: 160
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GoogleQueryPurchasesService_0;

			// Token: 0x040000A1 RID: 161
			private static readonly IntPtr NativeFieldInfoPtr_taskCompletion;

			// Token: 0x040000A2 RID: 162
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000A3 RID: 163
			private static readonly IntPtr NativeMethodInfoPtr__QueryPurchasesWithSkuType_b__0_Internal_Void_IGoogleBillingResult_IEnumerable_1_IAndroidJavaObjectWrapper_0;
		}
	}
}
