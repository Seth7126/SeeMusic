using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Security;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000040 RID: 64
	public class GooglePlayStoreExtensions : Object
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x0000DA08 File Offset: 0x0000BC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063831, XrefRangeEnd = 1063836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePlayStoreExtensions(IGooglePlayStoreService googlePlayStoreService, IGooglePlayStoreFinishTransactionService googlePlayStoreFinishTransactionService, ILogger logger, ITelemetryDiagnostics telemetryDiagnostics)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreService);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreFinishTransactionService);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(logger);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnostics);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreExtensions.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IGooglePlayStoreFinishTransactionService_ILogger_ITelemetryDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000DAB4 File Offset: 0x0000BCB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063836, XrefRangeEnd = 1063854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RestoreTransactions(Action<bool> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000DB18 File Offset: 0x0000BD18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063854, XrefRangeEnd = 1063872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RestoreTransactions(Action<bool, string> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_2_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000DB7C File Offset: 0x0000BD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetStoreCallback(IStoreCallback storeCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreExtensions.NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000DBD8 File Offset: 0x0000BDD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063872, XrefRangeEnd = 1063884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsPurchasedProductDeferred(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreExtensions.NativeMethodInfoPtr_IsPurchasedProductDeferred_Public_Virtual_Final_New_Boolean_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000DC40 File Offset: 0x0000BE40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063884, XrefRangeEnd = 1063885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryIsPurchasedProductDeferred(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreExtensions.NativeMethodInfoPtr_TryIsPurchasedProductDeferred_Private_Boolean_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000DCA8 File Offset: 0x0000BEA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1063911, RefRangeEnd = 1063913, XrefRangeStart = 1063885, XrefRangeEnd = 1063911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual GooglePurchaseState GetPurchaseState(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreExtensions.NativeMethodInfoPtr_GetPurchaseState_Public_Virtual_Final_New_GooglePurchaseState_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000DD10 File Offset: 0x0000BF10
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePlayStoreExtensions()
		{
			Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePlayStoreExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr);
			GooglePlayStoreExtensions.NativeFieldInfoPtr_m_GooglePlayStoreService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, "m_GooglePlayStoreService");
			GooglePlayStoreExtensions.NativeFieldInfoPtr_m_GooglePlayStoreFinishTransactionService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, "m_GooglePlayStoreFinishTransactionService");
			GooglePlayStoreExtensions.NativeFieldInfoPtr_m_TelemetryDiagnostics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, "m_TelemetryDiagnostics");
			GooglePlayStoreExtensions.NativeFieldInfoPtr_m_Logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, "m_Logger");
			GooglePlayStoreExtensions.NativeFieldInfoPtr_m_StoreCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, "m_StoreCallback");
			GooglePlayStoreExtensions.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IGooglePlayStoreFinishTransactionService_ILogger_ITelemetryDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, 100663520);
			GooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, 100663521);
			GooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_2_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, 100663522);
			GooglePlayStoreExtensions.NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, 100663523);
			GooglePlayStoreExtensions.NativeMethodInfoPtr_IsPurchasedProductDeferred_Public_Virtual_Final_New_Boolean_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, 100663524);
			GooglePlayStoreExtensions.NativeMethodInfoPtr_TryIsPurchasedProductDeferred_Private_Boolean_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, 100663525);
			GooglePlayStoreExtensions.NativeMethodInfoPtr_GetPurchaseState_Public_Virtual_Final_New_GooglePurchaseState_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, 100663526);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePlayStoreExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000DE30 File Offset: 0x0000C030
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000DE64 File Offset: 0x0000C064
		public unsafe IGooglePlayStoreService m_GooglePlayStoreService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.NativeFieldInfoPtr_m_GooglePlayStoreService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePlayStoreService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.NativeFieldInfoPtr_m_GooglePlayStoreService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000DE8C File Offset: 0x0000C08C
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000DEC0 File Offset: 0x0000C0C0
		public unsafe IGooglePlayStoreFinishTransactionService m_GooglePlayStoreFinishTransactionService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.NativeFieldInfoPtr_m_GooglePlayStoreFinishTransactionService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePlayStoreFinishTransactionService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.NativeFieldInfoPtr_m_GooglePlayStoreFinishTransactionService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
		// (set) Token: 0x060002AE RID: 686 RVA: 0x0000DF1C File Offset: 0x0000C11C
		public unsafe ITelemetryDiagnostics m_TelemetryDiagnostics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.NativeFieldInfoPtr_m_TelemetryDiagnostics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.NativeFieldInfoPtr_m_TelemetryDiagnostics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000DF44 File Offset: 0x0000C144
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0000DF78 File Offset: 0x0000C178
		public unsafe ILogger m_Logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.NativeFieldInfoPtr_m_Logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.NativeFieldInfoPtr_m_Logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000DFA0 File Offset: 0x0000C1A0
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x0000DFD4 File Offset: 0x0000C1D4
		public unsafe IStoreCallback m_StoreCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.NativeFieldInfoPtr_m_StoreCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.NativeFieldInfoPtr_m_StoreCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePlayStoreService;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePlayStoreFinishTransactionService;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryDiagnostics;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeFieldInfoPtr_m_Logger;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeFieldInfoPtr_m_StoreCallback;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IGooglePlayStoreFinishTransactionService_ILogger_ITelemetryDiagnostics_0;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_1_Boolean_0;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_2_Boolean_String_0;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeMethodInfoPtr_IsPurchasedProductDeferred_Public_Virtual_Final_New_Boolean_Product_0;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeMethodInfoPtr_TryIsPurchasedProductDeferred_Private_Boolean_Product_0;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeMethodInfoPtr_GetPurchaseState_Public_Virtual_Final_New_GooglePurchaseState_Product_0;

		// Token: 0x02000041 RID: 65
		[ObfuscatedName("UnityEngine.Purchasing.GooglePlayStoreExtensions/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique : Object
		{
			// Token: 0x060002B3 RID: 691 RVA: 0x0000DFFC File Offset: 0x0000C1FC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x0000E048 File Offset: 0x0000C248
			[CallerCount(0)]
			public unsafe void _RestoreTransactions_b__0(List<IGooglePurchase> _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002B5 RID: 693 RVA: 0x0000E0A4 File Offset: 0x0000C2A4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique()
			{
				Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique>.NativeClassPtr);
				GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique>.NativeClassPtr, "callback");
				GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique>.NativeClassPtr, 100663527);
				GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique>.NativeClassPtr, 100663528);
			}

			// Token: 0x060002B6 RID: 694 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000E10C File Offset: 0x0000C30C
			// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000E140 File Offset: 0x0000C340
			public unsafe Action<bool> callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc1BocaUnique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x04000198 RID: 408
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000199 RID: 409
			private static readonly IntPtr NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_List_1_IGooglePurchase_0;
		}

		// Token: 0x02000042 RID: 66
		[ObfuscatedName("UnityEngine.Purchasing.GooglePlayStoreExtensions/<>c__DisplayClass12_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique : Object
		{
			// Token: 0x060002B9 RID: 697 RVA: 0x0000E168 File Offset: 0x0000C368
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002BA RID: 698 RVA: 0x0000E1B4 File Offset: 0x0000C3B4
			[CallerCount(0)]
			public unsafe void _RestoreTransactions_b__0(List<IGooglePurchase> _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002BB RID: 699 RVA: 0x0000E210 File Offset: 0x0000C410
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique()
			{
				Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePlayStoreExtensions>.NativeClassPtr, "<>c__DisplayClass12_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique>.NativeClassPtr);
				GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique>.NativeClassPtr, "callback");
				GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique>.NativeClassPtr, 100663529);
				GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique>.NativeClassPtr, 100663530);
			}

			// Token: 0x060002BC RID: 700 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x060002BD RID: 701 RVA: 0x0000E278 File Offset: 0x0000C478
			// (set) Token: 0x060002BE RID: 702 RVA: 0x0000E2AC File Offset: 0x0000C4AC
			public unsafe Action<bool, string> callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedAc2BoStcaUnique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400019A RID: 410
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x0400019B RID: 411
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400019C RID: 412
			private static readonly IntPtr NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_List_1_IGooglePurchase_0;
		}
	}
}
