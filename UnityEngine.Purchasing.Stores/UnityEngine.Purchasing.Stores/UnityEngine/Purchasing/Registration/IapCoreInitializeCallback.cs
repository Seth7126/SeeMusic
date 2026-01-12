using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;
using Unity.Services.Core.Internal;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing.Registration
{
	// Token: 0x020000D0 RID: 208
	public class IapCoreInitializeCallback : Object
	{
		// Token: 0x060007F7 RID: 2039 RVA: 0x000253D8 File Offset: 0x000235D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069579, XrefRangeEnd = 1069597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Register()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IapCoreInitializeCallback.NativeMethodInfoPtr_Register_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0002540C File Offset: 0x0002360C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069597, XrefRangeEnd = 1069633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task Initialize(CoreRegistry registry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(registry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IapCoreInitializeCallback.NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Task_CoreRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0002547C File Offset: 0x0002367C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069633, XrefRangeEnd = 1069637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CacheInitializedEnvironment(CoreRegistry registry)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(registry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IapCoreInitializeCallback.NativeMethodInfoPtr_CacheInitializedEnvironment_Private_Static_Void_CoreRegistry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x000254C8 File Offset: 0x000236C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1069645, RefRangeEnd = 1069647, XrefRangeStart = 1069637, XrefRangeEnd = 1069645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetCurrentEnvironment(CoreRegistry registry)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(registry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IapCoreInitializeCallback.NativeMethodInfoPtr_GetCurrentEnvironment_Private_Static_String_CoreRegistry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0002551C File Offset: 0x0002371C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069647, XrefRangeEnd = 1069673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeTelemetryComponents(ITelemetryMetricsInstanceWrapper metricsInstanceWrapper, ITelemetryDiagnosticsInstanceWrapper diagnosticsInstanceWrapper)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(metricsInstanceWrapper);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(diagnosticsInstanceWrapper);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IapCoreInitializeCallback.NativeMethodInfoPtr_InitializeTelemetryComponents_Private_Static_Void_ITelemetryMetricsInstanceWrapper_ITelemetryDiagnosticsInstanceWrapper_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00025580 File Offset: 0x00023780
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IapCoreInitializeCallback()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IapCoreInitializeCallback>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IapCoreInitializeCallback.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x000255CC File Offset: 0x000237CC
		// Note: this type is marked as 'beforefieldinit'.
		static IapCoreInitializeCallback()
		{
			Il2CppClassPointerStore<IapCoreInitializeCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Registration", "IapCoreInitializeCallback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IapCoreInitializeCallback>.NativeClassPtr);
			IapCoreInitializeCallback.NativeMethodInfoPtr_Register_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapCoreInitializeCallback>.NativeClassPtr, 100664051);
			IapCoreInitializeCallback.NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Task_CoreRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapCoreInitializeCallback>.NativeClassPtr, 100664052);
			IapCoreInitializeCallback.NativeMethodInfoPtr_CacheInitializedEnvironment_Private_Static_Void_CoreRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapCoreInitializeCallback>.NativeClassPtr, 100664053);
			IapCoreInitializeCallback.NativeMethodInfoPtr_GetCurrentEnvironment_Private_Static_String_CoreRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapCoreInitializeCallback>.NativeClassPtr, 100664054);
			IapCoreInitializeCallback.NativeMethodInfoPtr_InitializeTelemetryComponents_Private_Static_Void_ITelemetryMetricsInstanceWrapper_ITelemetryDiagnosticsInstanceWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapCoreInitializeCallback>.NativeClassPtr, 100664055);
			IapCoreInitializeCallback.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapCoreInitializeCallback>.NativeClassPtr, 100664056);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00002510 File Offset: 0x00000710
		public IapCoreInitializeCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeMethodInfoPtr_Register_Private_Static_Void_0;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Task_CoreRegistry_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_CacheInitializedEnvironment_Private_Static_Void_CoreRegistry_0;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentEnvironment_Private_Static_String_CoreRegistry_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_InitializeTelemetryComponents_Private_Static_Void_ITelemetryMetricsInstanceWrapper_ITelemetryDiagnosticsInstanceWrapper_0;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000D1 RID: 209
		[ObfuscatedName("UnityEngine.Purchasing.Registration.IapCoreInitializeCallback/<>c__DisplayClass2_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique : Object
		{
			// Token: 0x060007FF RID: 2047 RVA: 0x00025674 File Offset: 0x00023874
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000800 RID: 2048 RVA: 0x000256C0 File Offset: 0x000238C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069550, XrefRangeEnd = 1069579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Initialize_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeMethodInfoPtr__Initialize_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000801 RID: 2049 RVA: 0x00025704 File Offset: 0x00023904
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique()
			{
				Il2CppClassPointerStore<IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IapCoreInitializeCallback>.NativeClassPtr, "<>c__DisplayClass2_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique>.NativeClassPtr);
				IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeFieldInfoPtr_registry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique>.NativeClassPtr, "registry");
				IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeFieldInfoPtr_metricsInstanceWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique>.NativeClassPtr, "metricsInstanceWrapper");
				IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeFieldInfoPtr_diagnosticsInstanceWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique>.NativeClassPtr, "diagnosticsInstanceWrapper");
				IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique>.NativeClassPtr, 100664057);
				IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeMethodInfoPtr__Initialize_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique>.NativeClassPtr, 100664058);
			}

			// Token: 0x06000802 RID: 2050 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000201 RID: 513
			// (get) Token: 0x06000803 RID: 2051 RVA: 0x00025794 File Offset: 0x00023994
			// (set) Token: 0x06000804 RID: 2052 RVA: 0x000257C8 File Offset: 0x000239C8
			public unsafe CoreRegistry registry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeFieldInfoPtr_registry);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRegistry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeFieldInfoPtr_registry), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000202 RID: 514
			// (get) Token: 0x06000805 RID: 2053 RVA: 0x000257F0 File Offset: 0x000239F0
			// (set) Token: 0x06000806 RID: 2054 RVA: 0x00025824 File Offset: 0x00023A24
			public unsafe ITelemetryMetricsInstanceWrapper metricsInstanceWrapper
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeFieldInfoPtr_metricsInstanceWrapper);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryMetricsInstanceWrapper>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeFieldInfoPtr_metricsInstanceWrapper), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000203 RID: 515
			// (get) Token: 0x06000807 RID: 2055 RVA: 0x0002584C File Offset: 0x00023A4C
			// (set) Token: 0x06000808 RID: 2056 RVA: 0x00025880 File Offset: 0x00023A80
			public unsafe ITelemetryDiagnosticsInstanceWrapper diagnosticsInstanceWrapper
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeFieldInfoPtr_diagnosticsInstanceWrapper);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnosticsInstanceWrapper>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IapCoreInitializeCallback.ObjectCompilerGeneratedNPrivateSealedCoreITmediITUnique.NativeFieldInfoPtr_diagnosticsInstanceWrapper), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000530 RID: 1328
			private static readonly IntPtr NativeFieldInfoPtr_registry;

			// Token: 0x04000531 RID: 1329
			private static readonly IntPtr NativeFieldInfoPtr_metricsInstanceWrapper;

			// Token: 0x04000532 RID: 1330
			private static readonly IntPtr NativeFieldInfoPtr_diagnosticsInstanceWrapper;

			// Token: 0x04000533 RID: 1331
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000534 RID: 1332
			private static readonly IntPtr NativeMethodInfoPtr__Initialize_b__0_Internal_Void_0;
		}
	}
}
