using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.ObjectModel;
using Uniject;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000081 RID: 129
	public class MetricizedAppleStoreImpl : AppleStoreImpl
	{
		// Token: 0x060004EE RID: 1262 RVA: 0x00017E50 File Offset: 0x00016050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066520, XrefRangeEnd = 1066536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetricizedAppleStoreImpl(IUtil util, ITelemetryDiagnostics telemetryDiagnostics, ITelemetryMetricsService telemetryMetricsService)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(util);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnostics);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryMetricsService);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.NativeMethodInfoPtr__ctor_Public_Void_IUtil_ITelemetryDiagnostics_ITelemetryMetricsService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00017EE4 File Offset: 0x000160E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066536, XrefRangeEnd = 1066555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreTransactions(Action<bool> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedAppleStoreImpl.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00017F48 File Offset: 0x00016148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066555, XrefRangeEnd = 1066574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreTransactions(Action<bool, string> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedAppleStoreImpl.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_2_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00017FAC File Offset: 0x000161AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066574, XrefRangeEnd = 1066593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedAppleStoreImpl.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00018010 File Offset: 0x00016210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066593, XrefRangeEnd = 1066613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Purchase(ProductDefinition product, string developerPayload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(developerPayload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedAppleStoreImpl.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001808C File Offset: 0x0001628C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__3(Action<bool> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.NativeMethodInfoPtr___n__3_Private_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000180E8 File Offset: 0x000162E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__4(Action<bool, string> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.NativeMethodInfoPtr___n__4_Private_Void_Action_2_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00018144 File Offset: 0x00016344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066613, XrefRangeEnd = 1066618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__6(ReadOnlyCollection<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.NativeMethodInfoPtr___n__6_Private_Void_ReadOnlyCollection_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x000181A0 File Offset: 0x000163A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066618, XrefRangeEnd = 1066619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__7(ProductDefinition product, string developerPayload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(developerPayload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.NativeMethodInfoPtr___n__7_Private_Void_ProductDefinition_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00018214 File Offset: 0x00016414
		// Note: this type is marked as 'beforefieldinit'.
		static MetricizedAppleStoreImpl()
		{
			Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "MetricizedAppleStoreImpl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr);
			MetricizedAppleStoreImpl.NativeFieldInfoPtr_m_TelemetryMetricsService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, "m_TelemetryMetricsService");
			MetricizedAppleStoreImpl.NativeMethodInfoPtr__ctor_Public_Void_IUtil_ITelemetryDiagnostics_ITelemetryMetricsService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, 100663755);
			MetricizedAppleStoreImpl.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, 100663756);
			MetricizedAppleStoreImpl.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_2_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, 100663757);
			MetricizedAppleStoreImpl.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, 100663758);
			MetricizedAppleStoreImpl.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, 100663759);
			MetricizedAppleStoreImpl.NativeMethodInfoPtr___n__3_Private_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, 100663760);
			MetricizedAppleStoreImpl.NativeMethodInfoPtr___n__4_Private_Void_Action_2_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, 100663761);
			MetricizedAppleStoreImpl.NativeMethodInfoPtr___n__6_Private_Void_ReadOnlyCollection_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, 100663762);
			MetricizedAppleStoreImpl.NativeMethodInfoPtr___n__7_Private_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, 100663763);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001830C File Offset: 0x0001650C
		public MetricizedAppleStoreImpl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00018318 File Offset: 0x00016518
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0001834C File Offset: 0x0001654C
		public unsafe ITelemetryMetricsService m_TelemetryMetricsService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.NativeFieldInfoPtr_m_TelemetryMetricsService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryMetricsService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.NativeFieldInfoPtr_m_TelemetryMetricsService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryMetricsService;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IUtil_ITelemetryDiagnostics_ITelemetryMetricsService_0;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_1_Boolean_0;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_2_Boolean_String_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr___n__3_Private_Void_Action_1_Boolean_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr___n__4_Private_Void_Action_2_Boolean_String_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr___n__6_Private_Void_ReadOnlyCollection_1_ProductDefinition_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr___n__7_Private_Void_ProductDefinition_String_0;

		// Token: 0x02000082 RID: 130
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedAppleStoreImpl/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique : Object
		{
			// Token: 0x060004FB RID: 1275 RVA: 0x00018374 File Offset: 0x00016574
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004FC RID: 1276 RVA: 0x000183C0 File Offset: 0x000165C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066505, XrefRangeEnd = 1066509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RestoreTransactions_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004FD RID: 1277 RVA: 0x00018404 File Offset: 0x00016604
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique()
			{
				Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr);
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr, "<>4__this");
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr, "callback");
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr, 100663764);
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr, 100663765);
			}

			// Token: 0x060004FE RID: 1278 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x060004FF RID: 1279 RVA: 0x00018480 File Offset: 0x00016680
			// (set) Token: 0x06000500 RID: 1280 RVA: 0x000184B4 File Offset: 0x000166B4
			public unsafe MetricizedAppleStoreImpl field_Public_MetricizedAppleStoreImpl_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedAppleStoreImpl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x06000501 RID: 1281 RVA: 0x000184DC File Offset: 0x000166DC
			// (set) Token: 0x06000502 RID: 1282 RVA: 0x00018510 File Offset: 0x00016710
			public unsafe Action<bool> callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002F4 RID: 756
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0;

			// Token: 0x040002F5 RID: 757
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x040002F6 RID: 758
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002F7 RID: 759
			private static readonly IntPtr NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0;
		}

		// Token: 0x02000083 RID: 131
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedAppleStoreImpl/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique : Object
		{
			// Token: 0x06000503 RID: 1283 RVA: 0x00018538 File Offset: 0x00016738
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000504 RID: 1284 RVA: 0x00018584 File Offset: 0x00016784
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066509, XrefRangeEnd = 1066513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RestoreTransactions_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000505 RID: 1285 RVA: 0x000185C8 File Offset: 0x000167C8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique()
			{
				Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr);
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr, "<>4__this");
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr, "callback");
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr, 100663766);
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr, 100663767);
			}

			// Token: 0x06000506 RID: 1286 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x06000507 RID: 1287 RVA: 0x00018644 File Offset: 0x00016844
			// (set) Token: 0x06000508 RID: 1288 RVA: 0x00018678 File Offset: 0x00016878
			public unsafe MetricizedAppleStoreImpl field_Public_MetricizedAppleStoreImpl_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedAppleStoreImpl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x06000509 RID: 1289 RVA: 0x000186A0 File Offset: 0x000168A0
			// (set) Token: 0x0600050A RID: 1290 RVA: 0x000186D4 File Offset: 0x000168D4
			public unsafe Action<bool, string> callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002F8 RID: 760
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0;

			// Token: 0x040002F9 RID: 761
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x040002FA RID: 762
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002FB RID: 763
			private static readonly IntPtr NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0;
		}

		// Token: 0x02000084 RID: 132
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedAppleStoreImpl/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique : Object
		{
			// Token: 0x0600050B RID: 1291 RVA: 0x000186FC File Offset: 0x000168FC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600050C RID: 1292 RVA: 0x00018748 File Offset: 0x00016948
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066513, XrefRangeEnd = 1066518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RetrieveProducts_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeMethodInfoPtr__RetrieveProducts_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600050D RID: 1293 RVA: 0x0001878C File Offset: 0x0001698C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique()
			{
				Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr);
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr, "<>4__this");
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_products = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr, "products");
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr, 100663768);
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeMethodInfoPtr__RetrieveProducts_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr, 100663769);
			}

			// Token: 0x0600050E RID: 1294 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x0600050F RID: 1295 RVA: 0x00018808 File Offset: 0x00016A08
			// (set) Token: 0x06000510 RID: 1296 RVA: 0x0001883C File Offset: 0x00016A3C
			public unsafe MetricizedAppleStoreImpl field_Public_MetricizedAppleStoreImpl_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedAppleStoreImpl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012A RID: 298
			// (get) Token: 0x06000511 RID: 1297 RVA: 0x00018864 File Offset: 0x00016A64
			// (set) Token: 0x06000512 RID: 1298 RVA: 0x00018898 File Offset: 0x00016A98
			public unsafe ReadOnlyCollection<ProductDefinition> products
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_products);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ProductDefinition>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_products), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002FC RID: 764
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0;

			// Token: 0x040002FD RID: 765
			private static readonly IntPtr NativeFieldInfoPtr_products;

			// Token: 0x040002FE RID: 766
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002FF RID: 767
			private static readonly IntPtr NativeMethodInfoPtr__RetrieveProducts_b__0_Internal_Void_0;
		}

		// Token: 0x02000085 RID: 133
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedAppleStoreImpl/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique : Object
		{
			// Token: 0x06000513 RID: 1299 RVA: 0x000188C0 File Offset: 0x00016AC0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000514 RID: 1300 RVA: 0x0001890C File Offset: 0x00016B0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066518, XrefRangeEnd = 1066520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Purchase_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeMethodInfoPtr__Purchase_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000515 RID: 1301 RVA: 0x00018950 File Offset: 0x00016B50
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique()
			{
				Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedAppleStoreImpl>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr);
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr, "<>4__this");
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr, "product");
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_developerPayload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr, "developerPayload");
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr, 100663770);
				MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeMethodInfoPtr__Purchase_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr, 100663771);
			}

			// Token: 0x06000516 RID: 1302 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x06000517 RID: 1303 RVA: 0x000189E0 File Offset: 0x00016BE0
			// (set) Token: 0x06000518 RID: 1304 RVA: 0x00018A14 File Offset: 0x00016C14
			public unsafe MetricizedAppleStoreImpl field_Public_MetricizedAppleStoreImpl_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedAppleStoreImpl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x06000519 RID: 1305 RVA: 0x00018A3C File Offset: 0x00016C3C
			// (set) Token: 0x0600051A RID: 1306 RVA: 0x00018A70 File Offset: 0x00016C70
			public unsafe ProductDefinition product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x0600051B RID: 1307 RVA: 0x00018A98 File Offset: 0x00016C98
			// (set) Token: 0x0600051C RID: 1308 RVA: 0x00018AC1 File Offset: 0x00016CC1
			public unsafe string developerPayload
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_developerPayload);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedAppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_developerPayload), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000300 RID: 768
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedAppleStoreImpl_0;

			// Token: 0x04000301 RID: 769
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x04000302 RID: 770
			private static readonly IntPtr NativeFieldInfoPtr_developerPayload;

			// Token: 0x04000303 RID: 771
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000304 RID: 772
			private static readonly IntPtr NativeMethodInfoPtr__Purchase_b__0_Internal_Void_0;
		}
	}
}
