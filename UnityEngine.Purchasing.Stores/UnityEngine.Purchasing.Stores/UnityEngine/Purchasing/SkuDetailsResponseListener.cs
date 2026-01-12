using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Models;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000028 RID: 40
	public class SkuDetailsResponseListener : AndroidJavaProxy
	{
		// Token: 0x06000184 RID: 388 RVA: 0x00008B30 File Offset: 0x00006D30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1063069, RefRangeEnd = 1063070, XrefRangeStart = 1063060, XrefRangeEnd = 1063069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SkuDetailsResponseListener(Action<IGoogleBillingResult, List<AndroidJavaObject>> onSkuDetailsResponseAction, IUtil util, ITelemetryDiagnostics telemetryDiagnostics)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SkuDetailsResponseListener>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onSkuDetailsResponseAction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnostics);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsResponseListener.NativeMethodInfoPtr__ctor_Internal_Void_Action_2_IGoogleBillingResult_List_1_AndroidJavaObject_IUtil_ITelemetryDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00008BC4 File Offset: 0x00006DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063070, XrefRangeEnd = 1063090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void onSkuDetailsResponse(AndroidJavaObject billingResult, AndroidJavaObject skuDetails)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsResponseListener.NativeMethodInfoPtr_onSkuDetailsResponse_Internal_Void_AndroidJavaObject_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00008C38 File Offset: 0x00006E38
		// Note: this type is marked as 'beforefieldinit'.
		static SkuDetailsResponseListener()
		{
			Il2CppClassPointerStore<SkuDetailsResponseListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "SkuDetailsResponseListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SkuDetailsResponseListener>.NativeClassPtr);
			SkuDetailsResponseListener.NativeFieldInfoPtr_m_OnSkuDetailsResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseListener>.NativeClassPtr, "m_OnSkuDetailsResponse");
			SkuDetailsResponseListener.NativeFieldInfoPtr_m_Util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseListener>.NativeClassPtr, "m_Util");
			SkuDetailsResponseListener.NativeFieldInfoPtr_m_TelemetryDiagnostics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseListener>.NativeClassPtr, "m_TelemetryDiagnostics");
			SkuDetailsResponseListener.NativeMethodInfoPtr__ctor_Internal_Void_Action_2_IGoogleBillingResult_List_1_AndroidJavaObject_IUtil_ITelemetryDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsResponseListener>.NativeClassPtr, 100663430);
			SkuDetailsResponseListener.NativeMethodInfoPtr_onSkuDetailsResponse_Internal_Void_AndroidJavaObject_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsResponseListener>.NativeClassPtr, 100663431);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00007464 File Offset: 0x00005664
		public SkuDetailsResponseListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00008CCC File Offset: 0x00006ECC
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00008D00 File Offset: 0x00006F00
		public unsafe Action<IGoogleBillingResult, List<AndroidJavaObject>> m_OnSkuDetailsResponse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.NativeFieldInfoPtr_m_OnSkuDetailsResponse);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IGoogleBillingResult, List<AndroidJavaObject>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.NativeFieldInfoPtr_m_OnSkuDetailsResponse), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00008D28 File Offset: 0x00006F28
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00008D5C File Offset: 0x00006F5C
		public unsafe IUtil m_Util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.NativeFieldInfoPtr_m_Util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.NativeFieldInfoPtr_m_Util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00008D84 File Offset: 0x00006F84
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00008DB8 File Offset: 0x00006FB8
		public unsafe ITelemetryDiagnostics m_TelemetryDiagnostics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.NativeFieldInfoPtr_m_TelemetryDiagnostics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.NativeFieldInfoPtr_m_TelemetryDiagnostics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_m_OnSkuDetailsResponse;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_m_Util;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryDiagnostics;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Action_2_IGoogleBillingResult_List_1_AndroidJavaObject_IUtil_ITelemetryDiagnostics_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_onSkuDetailsResponse_Internal_Void_AndroidJavaObject_AndroidJavaObject_0;

		// Token: 0x02000029 RID: 41
		[ObfuscatedName("UnityEngine.Purchasing.SkuDetailsResponseListener/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique : Object
		{
			// Token: 0x0600018E RID: 398 RVA: 0x00008DE0 File Offset: 0x00006FE0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600018F RID: 399 RVA: 0x00008E2C File Offset: 0x0000702C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063049, XrefRangeEnd = 1063060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _onSkuDetailsResponse_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeMethodInfoPtr__onSkuDetailsResponse_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000190 RID: 400 RVA: 0x00008E70 File Offset: 0x00007070
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique()
			{
				Il2CppClassPointerStore<SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SkuDetailsResponseListener>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique>.NativeClassPtr);
				SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeFieldInfoPtr_skuDetails = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique>.NativeClassPtr, "skuDetails");
				SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeFieldInfoPtr_field_Public_SkuDetailsResponseListener_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique>.NativeClassPtr, "<>4__this");
				SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeFieldInfoPtr_billingResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique>.NativeClassPtr, "billingResult");
				SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique>.NativeClassPtr, 100663432);
				SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeMethodInfoPtr__onSkuDetailsResponse_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique>.NativeClassPtr, 100663433);
			}

			// Token: 0x06000191 RID: 401 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x06000192 RID: 402 RVA: 0x00008F00 File Offset: 0x00007100
			// (set) Token: 0x06000193 RID: 403 RVA: 0x00008F34 File Offset: 0x00007134
			public unsafe AndroidJavaObject skuDetails
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeFieldInfoPtr_skuDetails);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeFieldInfoPtr_skuDetails), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x06000194 RID: 404 RVA: 0x00008F5C File Offset: 0x0000715C
			// (set) Token: 0x06000195 RID: 405 RVA: 0x00008F90 File Offset: 0x00007190
			public unsafe SkuDetailsResponseListener field_Public_SkuDetailsResponseListener_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeFieldInfoPtr_field_Public_SkuDetailsResponseListener_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SkuDetailsResponseListener>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeFieldInfoPtr_field_Public_SkuDetailsResponseListener_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x06000196 RID: 406 RVA: 0x00008FB8 File Offset: 0x000071B8
			// (set) Token: 0x06000197 RID: 407 RVA: 0x00008FEC File Offset: 0x000071EC
			public unsafe AndroidJavaObject billingResult
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeFieldInfoPtr_billingResult);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SkuDetailsResponseListener.ObjectCompilerGeneratedNPrivateSealedAnskSkbiAnUnique.NativeFieldInfoPtr_billingResult), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000E0 RID: 224
			private static readonly IntPtr NativeFieldInfoPtr_skuDetails;

			// Token: 0x040000E1 RID: 225
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_SkuDetailsResponseListener_0;

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeFieldInfoPtr_billingResult;

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeMethodInfoPtr__onSkuDetailsResponse_b__0_Internal_Void_0;
		}
	}
}
