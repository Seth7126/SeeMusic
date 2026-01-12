using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000036 RID: 54
	public class SkuDetailsResponseConsolidator : Object
	{
		// Token: 0x0600022E RID: 558 RVA: 0x0000BA88 File Offset: 0x00009C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063655, XrefRangeEnd = 1063672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SkuDetailsResponseConsolidator(IUtil util, ITelemetryDiagnostics telemetryDiagnostics, Action<ISkuDetailsQueryResponse> onSkuDetailsResponseConsolidated)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SkuDetailsResponseConsolidator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(util);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnostics);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSkuDetailsResponseConsolidated);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsResponseConsolidator.NativeMethodInfoPtr__ctor_Internal_Void_IUtil_ITelemetryDiagnostics_Action_1_ISkuDetailsQueryResponse_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000BB1C File Offset: 0x00009D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063672, XrefRangeEnd = 1063680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Consolidate(IGoogleBillingResult billingResult, IEnumerable<AndroidJavaObject> skuDetails)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsResponseConsolidator.NativeMethodInfoPtr_Consolidate_Public_Virtual_Final_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000BB90 File Offset: 0x00009D90
		// Note: this type is marked as 'beforefieldinit'.
		static SkuDetailsResponseConsolidator()
		{
			Il2CppClassPointerStore<SkuDetailsResponseConsolidator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "SkuDetailsResponseConsolidator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SkuDetailsResponseConsolidator>.NativeClassPtr);
			SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_NumberReceivedCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseConsolidator>.NativeClassPtr, "m_NumberReceivedCallbacks");
			SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_OnSkuDetailsResponseConsolidated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseConsolidator>.NativeClassPtr, "m_OnSkuDetailsResponseConsolidated");
			SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_Responses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseConsolidator>.NativeClassPtr, "m_Responses");
			SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_Util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseConsolidator>.NativeClassPtr, "m_Util");
			SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_TelemetryDiagnostics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseConsolidator>.NativeClassPtr, "m_TelemetryDiagnostics");
			SkuDetailsResponseConsolidator.NativeMethodInfoPtr__ctor_Internal_Void_IUtil_ITelemetryDiagnostics_Action_1_ISkuDetailsQueryResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsResponseConsolidator>.NativeClassPtr, 100663484);
			SkuDetailsResponseConsolidator.NativeMethodInfoPtr_Consolidate_Public_Virtual_Final_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsResponseConsolidator>.NativeClassPtr, 100663485);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00002510 File Offset: 0x00000710
		public SkuDetailsResponseConsolidator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000BC4C File Offset: 0x00009E4C
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000BC74 File Offset: 0x00009E74
		public unsafe int m_NumberReceivedCallbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_NumberReceivedCallbacks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_NumberReceivedCallbacks)) = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000BC98 File Offset: 0x00009E98
		// (set) Token: 0x06000235 RID: 565 RVA: 0x0000BCCC File Offset: 0x00009ECC
		public unsafe Action<ISkuDetailsQueryResponse> m_OnSkuDetailsResponseConsolidated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_OnSkuDetailsResponseConsolidated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ISkuDetailsQueryResponse>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_OnSkuDetailsResponseConsolidated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000BCF4 File Offset: 0x00009EF4
		// (set) Token: 0x06000237 RID: 567 RVA: 0x0000BD28 File Offset: 0x00009F28
		public unsafe ISkuDetailsQueryResponse m_Responses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_Responses);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISkuDetailsQueryResponse>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_Responses), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000BD50 File Offset: 0x00009F50
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0000BD84 File Offset: 0x00009F84
		public unsafe IUtil m_Util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_Util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_Util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000BDAC File Offset: 0x00009FAC
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000BDE0 File Offset: 0x00009FE0
		public unsafe ITelemetryDiagnostics m_TelemetryDiagnostics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_TelemetryDiagnostics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseConsolidator.NativeFieldInfoPtr_m_TelemetryDiagnostics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeFieldInfoPtr_m_NumberReceivedCallbacks;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeFieldInfoPtr_m_OnSkuDetailsResponseConsolidated;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeFieldInfoPtr_m_Responses;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeFieldInfoPtr_m_Util;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryDiagnostics;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IUtil_ITelemetryDiagnostics_Action_1_ISkuDetailsQueryResponse_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_Consolidate_Public_Virtual_Final_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0;
	}
}
