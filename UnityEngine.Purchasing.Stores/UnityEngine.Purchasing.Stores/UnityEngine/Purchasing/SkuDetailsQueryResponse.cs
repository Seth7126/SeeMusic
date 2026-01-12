using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000034 RID: 52
	public class SkuDetailsQueryResponse : Object
	{
		// Token: 0x06000217 RID: 535 RVA: 0x0000B464 File Offset: 0x00009664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063570, XrefRangeEnd = 1063576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddResponse(IGoogleBillingResult billingResult, IEnumerable<AndroidJavaObject> skuDetails)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(skuDetails);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsQueryResponse.NativeMethodInfoPtr_AddResponse_Public_Virtual_Final_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000B4D8 File Offset: 0x000096D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063576, XrefRangeEnd = 1063615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual List<AndroidJavaObject> SkuDetails()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsQueryResponse.NativeMethodInfoPtr_SkuDetails_Public_Virtual_Final_New_List_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<AndroidJavaObject>>(intPtr3) : null;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000B530 File Offset: 0x00009730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063615, XrefRangeEnd = 1063643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsRecoverable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsQueryResponse.NativeMethodInfoPtr_IsRecoverable_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000B580 File Offset: 0x00009780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063643, XrefRangeEnd = 1063646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsRecoverable(IGoogleBillingResult billingResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsQueryResponse.NativeMethodInfoPtr_IsRecoverable_Private_Static_Boolean_IGoogleBillingResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000B5D8 File Offset: 0x000097D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063646, XrefRangeEnd = 1063655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SkuDetailsQueryResponse()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SkuDetailsQueryResponse>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsQueryResponse.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000B624 File Offset: 0x00009824
		// Note: this type is marked as 'beforefieldinit'.
		static SkuDetailsQueryResponse()
		{
			Il2CppClassPointerStore<SkuDetailsQueryResponse>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "SkuDetailsQueryResponse");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SkuDetailsQueryResponse>.NativeClassPtr);
			SkuDetailsQueryResponse.NativeFieldInfoPtr_m_Responses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsQueryResponse>.NativeClassPtr, "m_Responses");
			SkuDetailsQueryResponse.NativeMethodInfoPtr_AddResponse_Public_Virtual_Final_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsQueryResponse>.NativeClassPtr, 100663474);
			SkuDetailsQueryResponse.NativeMethodInfoPtr_SkuDetails_Public_Virtual_Final_New_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsQueryResponse>.NativeClassPtr, 100663475);
			SkuDetailsQueryResponse.NativeMethodInfoPtr_IsRecoverable_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsQueryResponse>.NativeClassPtr, 100663476);
			SkuDetailsQueryResponse.NativeMethodInfoPtr_IsRecoverable_Private_Static_Boolean_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsQueryResponse>.NativeClassPtr, 100663477);
			SkuDetailsQueryResponse.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsQueryResponse>.NativeClassPtr, 100663478);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00002510 File Offset: 0x00000710
		public SkuDetailsQueryResponse(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000B6CC File Offset: 0x000098CC
		// (set) Token: 0x0600021F RID: 543 RVA: 0x0000B700 File Offset: 0x00009900
		public unsafe ConcurrentBag<ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>>> m_Responses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsQueryResponse.NativeFieldInfoPtr_m_Responses);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentBag<ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsQueryResponse.NativeFieldInfoPtr_m_Responses), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeFieldInfoPtr_m_Responses;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeMethodInfoPtr_AddResponse_Public_Virtual_Final_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_SkuDetails_Public_Virtual_Final_New_List_1_AndroidJavaObject_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_IsRecoverable_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_IsRecoverable_Private_Static_Boolean_IGoogleBillingResult_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000035 RID: 53
		[ObfuscatedName("UnityEngine.Purchasing.SkuDetailsQueryResponse/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique : Object
		{
			// Token: 0x06000220 RID: 544 RVA: 0x0000B728 File Offset: 0x00009928
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000221 RID: 545 RVA: 0x0000B774 File Offset: 0x00009974
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063567, XrefRangeEnd = 1063570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SkuDetails_b__2_0(ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>> response)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(response);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeMethodInfoPtr__SkuDetails_b__2_0_Internal_Boolean_ValueTuple_2_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000222 RID: 546 RVA: 0x0000B7DC File Offset: 0x000099DC
			[CallerCount(0)]
			public unsafe IEnumerable<AndroidJavaObject> _SkuDetails_b__2_1(ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>> response)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(response);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeMethodInfoPtr__SkuDetails_b__2_1_Internal_IEnumerable_1_AndroidJavaObject_ValueTuple_2_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<AndroidJavaObject>>(intPtr3) : null;
				}
			}

			// Token: 0x06000223 RID: 547 RVA: 0x0000B84C File Offset: 0x00009A4C
			[CallerCount(0)]
			public unsafe IGoogleBillingResult _IsRecoverable_b__3_0(ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>> response)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(response);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeMethodInfoPtr__IsRecoverable_b__3_0_Internal_IGoogleBillingResult_ValueTuple_2_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IGoogleBillingResult>(intPtr3) : null;
				}
			}

			// Token: 0x06000224 RID: 548 RVA: 0x0000B8BC File Offset: 0x00009ABC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique()
			{
				Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SkuDetailsQueryResponse>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr);
				SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr, "<>9");
				SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr, "<>9__2_0");
				SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9__2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr, "<>9__2_1");
				SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr, "<>9__3_0");
				SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr, 100663480);
				SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeMethodInfoPtr__SkuDetails_b__2_0_Internal_Boolean_ValueTuple_2_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr, 100663481);
				SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeMethodInfoPtr__SkuDetails_b__2_1_Internal_IEnumerable_1_AndroidJavaObject_ValueTuple_2_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr, 100663482);
				SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeMethodInfoPtr__IsRecoverable_b__3_0_Internal_IGoogleBillingResult_ValueTuple_2_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>.NativeClassPtr, 100663483);
			}

			// Token: 0x06000225 RID: 549 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x06000226 RID: 550 RVA: 0x0000B988 File Offset: 0x00009B88
			// (set) Token: 0x06000227 RID: 551 RVA: 0x0000B9B3 File Offset: 0x00009BB3
			public unsafe static SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x06000228 RID: 552 RVA: 0x0000B9C8 File Offset: 0x00009BC8
			// (set) Token: 0x06000229 RID: 553 RVA: 0x0000B9F3 File Offset: 0x00009BF3
			public unsafe static Func<ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>>, bool> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000087 RID: 135
			// (get) Token: 0x0600022A RID: 554 RVA: 0x0000BA08 File Offset: 0x00009C08
			// (set) Token: 0x0600022B RID: 555 RVA: 0x0000BA33 File Offset: 0x00009C33
			public unsafe static Func<ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>>, IEnumerable<AndroidJavaObject>> __9__2_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9__2_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>>, IEnumerable<AndroidJavaObject>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9__2_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x0600022C RID: 556 RVA: 0x0000BA48 File Offset: 0x00009C48
			// (set) Token: 0x0600022D RID: 557 RVA: 0x0000BA73 File Offset: 0x00009C73
			public unsafe static Func<ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>>, IGoogleBillingResult> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ValueTuple<IGoogleBillingResult, IEnumerable<AndroidJavaObject>>, IGoogleBillingResult>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SkuDetailsQueryResponse.ObjectCompilerGeneratedNPrivateSealedObFu2VaIG2IE1AnBoUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400013A RID: 314
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400013B RID: 315
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x0400013C RID: 316
			private static readonly IntPtr NativeFieldInfoPtr___9__2_1;

			// Token: 0x0400013D RID: 317
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x0400013E RID: 318
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400013F RID: 319
			private static readonly IntPtr NativeMethodInfoPtr__SkuDetails_b__2_0_Internal_Boolean_ValueTuple_2_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0;

			// Token: 0x04000140 RID: 320
			private static readonly IntPtr NativeMethodInfoPtr__SkuDetails_b__2_1_Internal_IEnumerable_1_AndroidJavaObject_ValueTuple_2_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0;

			// Token: 0x04000141 RID: 321
			private static readonly IntPtr NativeMethodInfoPtr__IsRecoverable_b__3_0_Internal_IGoogleBillingResult_ValueTuple_2_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0;
		}
	}
}
