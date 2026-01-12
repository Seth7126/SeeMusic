using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;
using Unity.Services.Core.Configuration.Internal;
using Unity.Services.Core.Environments.Internal;
using Unity.Services.Core.Scheduler.Internal;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x0200000A RID: 10
	public class DiagnosticsHandler : TelemetryHandler<DiagnosticsPayload, Diagnostic>
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00003444 File Offset: 0x00001644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168480, XrefRangeEnd = 1168483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiagnosticsHandler(TelemetryConfig config, CachedPayload<DiagnosticsPayload> cache, IActionScheduler scheduler, ICachePersister<DiagnosticsPayload> cachePersister, TelemetrySender sender)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiagnosticsHandler>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsHandler.NativeMethodInfoPtr__ctor_Public_Void_TelemetryConfig_CachedPayload_1_DiagnosticsPayload_IActionScheduler_ICachePersister_1_DiagnosticsPayload_TelemetrySender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003508 File Offset: 0x00001708
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168483, XrefRangeEnd = 1168509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SendPersistedCache(CachedPayload<DiagnosticsPayload> persistedCache)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistedCache);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DiagnosticsHandler.NativeMethodInfoPtr_SendPersistedCache_Internal_Virtual_Void_CachedPayload_1_DiagnosticsPayload_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000356C File Offset: 0x0000176C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168509, XrefRangeEnd = 1168513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnSendAsyncCompleted(Task sendOperation, Object state)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sendOperation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsHandler.NativeMethodInfoPtr_OnSendAsyncCompleted_Private_Static_Void_Task_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000035D0 File Offset: 0x000017D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1168527, RefRangeEnd = 1168528, XrefRangeStart = 1168513, XrefRangeEnd = 1168527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThreadSafeCache(CachedPayload<DiagnosticsPayload> payload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(payload);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsHandler.NativeMethodInfoPtr_ThreadSafeCache_Private_Void_CachedPayload_1_DiagnosticsPayload_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000362C File Offset: 0x0000182C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168528, XrefRangeEnd = 1168582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DiagnosticsHandler.NativeMethodInfoPtr_FetchSpecificCommonTags_Internal_Virtual_Void_ICloudProjectId_IEnvironments_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000036A8 File Offset: 0x000018A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168582, XrefRangeEnd = 1168635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SendCachedPayload()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DiagnosticsHandler.NativeMethodInfoPtr_SendCachedPayload_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000036F8 File Offset: 0x000018F8
		// Note: this type is marked as 'beforefieldinit'.
		static DiagnosticsHandler()
		{
			Il2CppClassPointerStore<DiagnosticsHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "DiagnosticsHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiagnosticsHandler>.NativeClassPtr);
			DiagnosticsHandler.NativeMethodInfoPtr__ctor_Public_Void_TelemetryConfig_CachedPayload_1_DiagnosticsPayload_IActionScheduler_ICachePersister_1_DiagnosticsPayload_TelemetrySender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsHandler>.NativeClassPtr, 100663326);
			DiagnosticsHandler.NativeMethodInfoPtr_SendPersistedCache_Internal_Virtual_Void_CachedPayload_1_DiagnosticsPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsHandler>.NativeClassPtr, 100663327);
			DiagnosticsHandler.NativeMethodInfoPtr_OnSendAsyncCompleted_Private_Static_Void_Task_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsHandler>.NativeClassPtr, 100663328);
			DiagnosticsHandler.NativeMethodInfoPtr_ThreadSafeCache_Private_Void_CachedPayload_1_DiagnosticsPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsHandler>.NativeClassPtr, 100663329);
			DiagnosticsHandler.NativeMethodInfoPtr_FetchSpecificCommonTags_Internal_Virtual_Void_ICloudProjectId_IEnvironments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsHandler>.NativeClassPtr, 100663330);
			DiagnosticsHandler.NativeMethodInfoPtr_SendCachedPayload_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsHandler>.NativeClassPtr, 100663331);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000037A0 File Offset: 0x000019A0
		public DiagnosticsHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TelemetryConfig_CachedPayload_1_DiagnosticsPayload_IActionScheduler_ICachePersister_1_DiagnosticsPayload_TelemetrySender_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_SendPersistedCache_Internal_Virtual_Void_CachedPayload_1_DiagnosticsPayload_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_OnSendAsyncCompleted_Private_Static_Void_Task_Object_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_ThreadSafeCache_Private_Void_CachedPayload_1_DiagnosticsPayload_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_FetchSpecificCommonTags_Internal_Virtual_Void_ICloudProjectId_IEnvironments_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_SendCachedPayload_Internal_Virtual_Void_0;

		// Token: 0x0200000B RID: 11
		public class SendState : Object
		{
			// Token: 0x0600004A RID: 74 RVA: 0x000037AC File Offset: 0x000019AC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SendState()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiagnosticsHandler.SendState>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsHandler.SendState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600004B RID: 75 RVA: 0x000037F8 File Offset: 0x000019F8
			// Note: this type is marked as 'beforefieldinit'.
			static SendState()
			{
				Il2CppClassPointerStore<DiagnosticsHandler.SendState>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DiagnosticsHandler>.NativeClassPtr, "SendState");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiagnosticsHandler.SendState>.NativeClassPtr);
				DiagnosticsHandler.SendState.NativeFieldInfoPtr_Self = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiagnosticsHandler.SendState>.NativeClassPtr, "Self");
				DiagnosticsHandler.SendState.NativeFieldInfoPtr_Payload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiagnosticsHandler.SendState>.NativeClassPtr, "Payload");
				DiagnosticsHandler.SendState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsHandler.SendState>.NativeClassPtr, 100663332);
			}

			// Token: 0x0600004C RID: 76 RVA: 0x000022DB File Offset: 0x000004DB
			public SendState(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x0600004D RID: 77 RVA: 0x00003860 File Offset: 0x00001A60
			// (set) Token: 0x0600004E RID: 78 RVA: 0x00003894 File Offset: 0x00001A94
			public unsafe DiagnosticsHandler Self
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsHandler.SendState.NativeFieldInfoPtr_Self);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DiagnosticsHandler>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsHandler.SendState.NativeFieldInfoPtr_Self), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600004F RID: 79 RVA: 0x000038BC File Offset: 0x00001ABC
			// (set) Token: 0x06000050 RID: 80 RVA: 0x000038F0 File Offset: 0x00001AF0
			public unsafe CachedPayload<DiagnosticsPayload> Payload
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsHandler.SendState.NativeFieldInfoPtr_Payload);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CachedPayload<DiagnosticsPayload>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsHandler.SendState.NativeFieldInfoPtr_Payload), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400002E RID: 46
			private static readonly IntPtr NativeFieldInfoPtr_Self;

			// Token: 0x0400002F RID: 47
			private static readonly IntPtr NativeFieldInfoPtr_Payload;

			// Token: 0x04000030 RID: 48
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
