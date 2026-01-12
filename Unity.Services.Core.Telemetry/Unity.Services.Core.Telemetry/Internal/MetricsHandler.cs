using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Services.Core.Configuration.Internal;
using Unity.Services.Core.Environments.Internal;
using Unity.Services.Core.Scheduler.Internal;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x0200000C RID: 12
	public class MetricsHandler : TelemetryHandler<MetricsPayload, Metric>
	{
		// Token: 0x06000051 RID: 81 RVA: 0x00003918 File Offset: 0x00001B18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168635, XrefRangeEnd = 1168644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetricsHandler(TelemetryConfig config, CachedPayload<MetricsPayload> cache, IActionScheduler scheduler, ICachePersister<MetricsPayload> cachePersister, TelemetrySender sender)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricsHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(config);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cache);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachePersister);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sender);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricsHandler.NativeMethodInfoPtr__ctor_Public_Void_TelemetryConfig_CachedPayload_1_MetricsPayload_IActionScheduler_ICachePersister_1_MetricsPayload_TelemetrySender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000039DC File Offset: 0x00001BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168644, XrefRangeEnd = 1168663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SendPersistedCache(CachedPayload<MetricsPayload> persistedCache)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistedCache);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricsHandler.NativeMethodInfoPtr_SendPersistedCache_Internal_Virtual_Void_CachedPayload_1_MetricsPayload_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003A40 File Offset: 0x00001C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168663, XrefRangeEnd = 1168668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FetchSpecificCommonTags(ICloudProjectId cloudProjectId, IEnvironments environments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cloudProjectId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(environments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricsHandler.NativeMethodInfoPtr_FetchSpecificCommonTags_Internal_Virtual_Void_ICloudProjectId_IEnvironments_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003ABC File Offset: 0x00001CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168668, XrefRangeEnd = 1168680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SendCachedPayload()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricsHandler.NativeMethodInfoPtr_SendCachedPayload_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003B0C File Offset: 0x00001D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168680, XrefRangeEnd = 1168691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _SendPersistedCache_g__AreMetricsOutdated_1_0(ref MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique A_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricsHandler.NativeMethodInfoPtr__SendPersistedCache_g__AreMetricsOutdated_1_0_Private_Boolean_byref_ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003B74 File Offset: 0x00001D74
		// Note: this type is marked as 'beforefieldinit'.
		static MetricsHandler()
		{
			Il2CppClassPointerStore<MetricsHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "MetricsHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricsHandler>.NativeClassPtr);
			MetricsHandler.NativeMethodInfoPtr__ctor_Public_Void_TelemetryConfig_CachedPayload_1_MetricsPayload_IActionScheduler_ICachePersister_1_MetricsPayload_TelemetrySender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsHandler>.NativeClassPtr, 100663333);
			MetricsHandler.NativeMethodInfoPtr_SendPersistedCache_Internal_Virtual_Void_CachedPayload_1_MetricsPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsHandler>.NativeClassPtr, 100663334);
			MetricsHandler.NativeMethodInfoPtr_FetchSpecificCommonTags_Internal_Virtual_Void_ICloudProjectId_IEnvironments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsHandler>.NativeClassPtr, 100663335);
			MetricsHandler.NativeMethodInfoPtr_SendCachedPayload_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsHandler>.NativeClassPtr, 100663336);
			MetricsHandler.NativeMethodInfoPtr__SendPersistedCache_g__AreMetricsOutdated_1_0_Private_Boolean_byref_ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsHandler>.NativeClassPtr, 100663337);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003C08 File Offset: 0x00001E08
		public MetricsHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TelemetryConfig_CachedPayload_1_MetricsPayload_IActionScheduler_ICachePersister_1_MetricsPayload_TelemetrySender_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_SendPersistedCache_Internal_Virtual_Void_CachedPayload_1_MetricsPayload_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_FetchSpecificCommonTags_Internal_Virtual_Void_ICloudProjectId_IEnvironments_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_SendCachedPayload_Internal_Virtual_Void_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr__SendPersistedCache_g__AreMetricsOutdated_1_0_Private_Boolean_byref_ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique_0;

		// Token: 0x0200000D RID: 13
		[ObfuscatedName("Unity.Services.Core.Telemetry.Internal.MetricsHandler/<>c__DisplayClass1_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique : ValueType
		{
			// Token: 0x06000058 RID: 88 RVA: 0x00003C14 File Offset: 0x00001E14
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique()
			{
				Il2CppClassPointerStore<MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricsHandler>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique>.NativeClassPtr);
				MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique.NativeFieldInfoPtr_persistedCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique>.NativeClassPtr, "persistedCache");
				MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique.NativeFieldInfoPtr_field_Public_MetricsHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique>.NativeClassPtr, "<>4__this");
			}

			// Token: 0x06000059 RID: 89 RVA: 0x00003C67 File Offset: 0x00001E67
			public ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600005A RID: 90 RVA: 0x00003C70 File Offset: 0x00001E70
			public ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique>.NativeClassPtr))
			{
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x0600005B RID: 91 RVA: 0x00003C84 File Offset: 0x00001E84
			// (set) Token: 0x0600005C RID: 92 RVA: 0x00003CB8 File Offset: 0x00001EB8
			public unsafe CachedPayload<MetricsPayload> persistedCache
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique.NativeFieldInfoPtr_persistedCache);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CachedPayload<MetricsPayload>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique.NativeFieldInfoPtr_persistedCache), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600005D RID: 93 RVA: 0x00003CE0 File Offset: 0x00001EE0
			// (set) Token: 0x0600005E RID: 94 RVA: 0x00003D14 File Offset: 0x00001F14
			public unsafe MetricsHandler field_Public_MetricsHandler_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique.NativeFieldInfoPtr_field_Public_MetricsHandler_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricsHandler>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsHandler.ValueTypeCompilerGeneratedNPrivateSealedCa1MepeMeUnique.NativeFieldInfoPtr_field_Public_MetricsHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000036 RID: 54
			private static readonly IntPtr NativeFieldInfoPtr_persistedCache;

			// Token: 0x04000037 RID: 55
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricsHandler_0;
		}
	}
}
