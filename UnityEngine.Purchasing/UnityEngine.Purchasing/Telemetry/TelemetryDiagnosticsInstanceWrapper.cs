using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Uniject;
using Unity.Services.Core.Telemetry.Internal;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x0200003A RID: 58
	public class TelemetryDiagnosticsInstanceWrapper : Object
	{
		// Token: 0x060001CA RID: 458 RVA: 0x0000A88C File Offset: 0x00008A8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159198, RefRangeEnd = 1159199, XrefRangeStart = 1159181, XrefRangeEnd = 1159198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryDiagnosticsInstanceWrapper(ILogger logger, IUtil util)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr__ctor_Public_Void_ILogger_IUtil_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000A908 File Offset: 0x00008B08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159199, XrefRangeEnd = 1159204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetDiagnosticsInstance(IDiagnostics diagnosticsInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(diagnosticsInstance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SetDiagnosticsInstance_Public_Virtual_Final_New_Void_IDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000A964 File Offset: 0x00008B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159204, XrefRangeEnd = 1159209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SendDiagnostic(string diagnosticName, string diagnosticException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(diagnosticName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(diagnosticException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SendDiagnostic_Public_Virtual_Final_New_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000A9D8 File Offset: 0x00008BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159209, XrefRangeEnd = 1159225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendDiagnosticOnMainThread(TelemetryDiagnosticParams diagnosticParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(diagnosticParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SendDiagnosticOnMainThread_Private_Void_TelemetryDiagnosticParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000AA38 File Offset: 0x00008C38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159238, RefRangeEnd = 1159239, XrefRangeStart = 1159225, XrefRangeEnd = 1159238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendDiagnosticAndCatchExceptions(TelemetryDiagnosticParams diagnosticParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(diagnosticParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SendDiagnosticAndCatchExceptions_Private_Void_TelemetryDiagnosticParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000AA98 File Offset: 0x00008C98
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryDiagnosticsInstanceWrapper()
		{
			Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "TelemetryDiagnosticsInstanceWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr);
			TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, "m_Instance");
			TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, "m_Logger");
			TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, "m_Util");
			TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Queue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, "m_Queue");
			TelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr__ctor_Public_Void_ILogger_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, 100663496);
			TelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SetDiagnosticsInstance_Public_Virtual_Final_New_Void_IDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, 100663497);
			TelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SendDiagnostic_Public_Virtual_Final_New_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, 100663498);
			TelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SendDiagnosticOnMainThread_Private_Void_TelemetryDiagnosticParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, 100663499);
			TelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SendDiagnosticAndCatchExceptions_Private_Void_TelemetryDiagnosticParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, 100663500);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000027B0 File Offset: 0x000009B0
		public TelemetryDiagnosticsInstanceWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000AB7C File Offset: 0x00008D7C
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x0000ABB0 File Offset: 0x00008DB0
		public unsafe IDiagnostics m_Instance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Instance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Instance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000ABD8 File Offset: 0x00008DD8
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x0000AC0C File Offset: 0x00008E0C
		public unsafe ILogger m_Logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000AC34 File Offset: 0x00008E34
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000AC68 File Offset: 0x00008E68
		public unsafe IUtil m_Util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000AC90 File Offset: 0x00008E90
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000ACC4 File Offset: 0x00008EC4
		public unsafe TelemetryQueue<TelemetryDiagnosticParams> m_Queue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Queue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TelemetryQueue<TelemetryDiagnosticParams>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.NativeFieldInfoPtr_m_Queue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeFieldInfoPtr_m_Instance;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeFieldInfoPtr_m_Logger;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeFieldInfoPtr_m_Util;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeFieldInfoPtr_m_Queue;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ILogger_IUtil_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_SetDiagnosticsInstance_Public_Virtual_Final_New_Void_IDiagnostics_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_SendDiagnostic_Public_Virtual_Final_New_Void_String_String_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_SendDiagnosticOnMainThread_Private_Void_TelemetryDiagnosticParams_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_SendDiagnosticAndCatchExceptions_Private_Void_TelemetryDiagnosticParams_0;

		// Token: 0x0200003B RID: 59
		[ObfuscatedName("UnityEngine.Purchasing.Telemetry.TelemetryDiagnosticsInstanceWrapper/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTediTeUnique : Object
		{
			// Token: 0x060001D9 RID: 473 RVA: 0x0000ACEC File Offset: 0x00008EEC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTediTeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001DA RID: 474 RVA: 0x0000AD38 File Offset: 0x00008F38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159180, XrefRangeEnd = 1159181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SendDiagnosticOnMainThread_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique.NativeMethodInfoPtr__SendDiagnosticOnMainThread_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001DB RID: 475 RVA: 0x0000AD7C File Offset: 0x00008F7C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTediTeUnique()
			{
				Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique>.NativeClassPtr);
				TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique.NativeFieldInfoPtr_field_Public_TelemetryDiagnosticsInstanceWrapper_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique>.NativeClassPtr, "<>4__this");
				TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique.NativeFieldInfoPtr_diagnosticParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique>.NativeClassPtr, "diagnosticParams");
				TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique>.NativeClassPtr, 100663501);
				TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique.NativeMethodInfoPtr__SendDiagnosticOnMainThread_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique>.NativeClassPtr, 100663502);
			}

			// Token: 0x060001DC RID: 476 RVA: 0x000027B0 File Offset: 0x000009B0
			public ObjectCompilerGeneratedNPrivateSealedTediTeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x060001DD RID: 477 RVA: 0x0000ADF8 File Offset: 0x00008FF8
			// (set) Token: 0x060001DE RID: 478 RVA: 0x0000AE2C File Offset: 0x0000902C
			public unsafe TelemetryDiagnosticsInstanceWrapper field_Public_TelemetryDiagnosticsInstanceWrapper_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique.NativeFieldInfoPtr_field_Public_TelemetryDiagnosticsInstanceWrapper_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TelemetryDiagnosticsInstanceWrapper>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique.NativeFieldInfoPtr_field_Public_TelemetryDiagnosticsInstanceWrapper_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x060001DF RID: 479 RVA: 0x0000AE54 File Offset: 0x00009054
			// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000AE86 File Offset: 0x00009086
			public TelemetryDiagnosticParams diagnosticParams
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique.NativeFieldInfoPtr_diagnosticParams);
					return new TelemetryDiagnosticParams(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryDiagnosticParams>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryDiagnosticsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTediTeUnique.NativeFieldInfoPtr_diagnosticParams), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryDiagnosticParams>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400013E RID: 318
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TelemetryDiagnosticsInstanceWrapper_0;

			// Token: 0x0400013F RID: 319
			private static readonly IntPtr NativeFieldInfoPtr_diagnosticParams;

			// Token: 0x04000140 RID: 320
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000141 RID: 321
			private static readonly IntPtr NativeMethodInfoPtr__SendDiagnosticOnMainThread_b__0_Internal_Void_0;
		}
	}
}
