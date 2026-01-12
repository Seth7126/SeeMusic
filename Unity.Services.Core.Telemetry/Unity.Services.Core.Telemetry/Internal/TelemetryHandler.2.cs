using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Services.Core.Configuration.Internal;
using Unity.Services.Core.Environments.Internal;
using Unity.Services.Core.Scheduler.Internal;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x0200000F RID: 15
	public class TelemetryHandler<TPayload, TEvent> : TelemetryHandler
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003E34 File Offset: 0x00002034
		public unsafe TelemetryConfig Config
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_get_Config_Public_get_TelemetryConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TelemetryConfig>(intPtr3) : null;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003E8C File Offset: 0x0000208C
		public unsafe CachedPayload<TPayload> Cache
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_get_Cache_Public_get_CachedPayload_1_TPayload_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CachedPayload<TPayload>>(intPtr3) : null;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003EE4 File Offset: 0x000020E4
		public unsafe Object Lock
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_get_Lock_Protected_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003F3C File Offset: 0x0000213C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1168718, RefRangeEnd = 1168720, XrefRangeStart = 1168691, XrefRangeEnd = 1168718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryHandler(TelemetryConfig config, CachedPayload<TPayload> cache, IActionScheduler scheduler, ICachePersister<TPayload> cachePersister, TelemetrySender sender)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr__ctor_Protected_Void_TelemetryConfig_CachedPayload_1_TPayload_IActionScheduler_ICachePersister_1_TPayload_TelemetrySender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004000 File Offset: 0x00002200
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1168722, RefRangeEnd = 1168724, XrefRangeStart = 1168720, XrefRangeEnd = 1168722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(ICloudProjectId cloudProjectId, IEnvironments environments)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_Initialize_Public_Void_ICloudProjectId_IEnvironments_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004074 File Offset: 0x00002274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168724, XrefRangeEnd = 1168739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandlePersistedCache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_HandlePersistedCache_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000040B8 File Offset: 0x000022B8
		[CallerCount(0)]
		public unsafe virtual void SendPersistedCache(CachedPayload<TPayload> persistedCache)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistedCache);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_SendPersistedCache_Internal_Abstract_Virtual_New_Void_CachedPayload_1_TPayload_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000411C File Offset: 0x0000231C
		[CallerCount(0)]
		public unsafe void FetchAllCommonTags(ICloudProjectId cloudProjectId, IEnvironments environments)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_FetchAllCommonTags_Private_Void_ICloudProjectId_IEnvironments_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004190 File Offset: 0x00002390
		[CallerCount(0)]
		public unsafe virtual void FetchSpecificCommonTags(ICloudProjectId cloudProjectId, IEnvironments environments)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_FetchSpecificCommonTags_Internal_Abstract_Virtual_New_Void_ICloudProjectId_IEnvironments_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000420C File Offset: 0x0000240C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168739, XrefRangeEnd = 1168776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FetchTelemetryCommonTags()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_FetchTelemetryCommonTags_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004250 File Offset: 0x00002450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168776, XrefRangeEnd = 1168787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScheduleSendingLoop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_ScheduleSendingLoop_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004294 File Offset: 0x00002494
		[CallerCount(0)]
		public unsafe virtual void SendCachedPayload()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_SendCachedPayload_Internal_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000042E4 File Offset: 0x000024E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168787, XrefRangeEnd = 1168798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SchedulePersistenceLoop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_SchedulePersistenceLoop_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004328 File Offset: 0x00002528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168798, XrefRangeEnd = 1168810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PersistCache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_PersistCache_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000436C File Offset: 0x0000256C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1168825, RefRangeEnd = 1168826, XrefRangeStart = 1168810, XrefRangeEnd = 1168825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Register(TEvent telemetryEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TEvent).IsValueType)
				{
					TEvent tevent = telemetryEvent;
					intPtr = ((tevent is string) ? IL2CPP.ManagedStringToIl2Cpp(tevent as string) : IL2CPP.Il2CppObjectBaseToPtr(tevent as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref telemetryEvent;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_Register_Public_Void_TEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004404 File Offset: 0x00002604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168826, XrefRangeEnd = 1168835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _ScheduleSendingLoop_g__SendingLoop_21_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr__ScheduleSendingLoop_g__SendingLoop_21_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004448 File Offset: 0x00002648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168835, XrefRangeEnd = 1168839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _SchedulePersistenceLoop_g__PersistenceLoop_23_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr__SchedulePersistenceLoop_g__PersistenceLoop_23_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000448C File Offset: 0x0000268C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168839, XrefRangeEnd = 1168840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _Register_g__IsCacheFull_25_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr__Register_g__IsCacheFull_25_0_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000044DC File Offset: 0x000026DC
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryHandler()
		{
			Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "TelemetryHandler`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEvent>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr);
			TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_m_Scheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, "m_Scheduler");
			TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_m_CachePersister = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, "m_CachePersister");
			TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_m_Sender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, "m_Sender");
			TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_SendingLoopScheduleId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, "SendingLoopScheduleId");
			TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_PersistenceLoopScheduleId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, "PersistenceLoopScheduleId");
			TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_field_Private_TelemetryConfig_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, "<Config>k__BackingField");
			TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_field_Private_CachedPayload_1_TPayload_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, "<Cache>k__BackingField");
			TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, "<Lock>k__BackingField");
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_get_Config_Public_get_TelemetryConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663340);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_get_Cache_Public_get_CachedPayload_1_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663341);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_get_Lock_Protected_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663342);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr__ctor_Protected_Void_TelemetryConfig_CachedPayload_1_TPayload_IActionScheduler_ICachePersister_1_TPayload_TelemetrySender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663343);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_Initialize_Public_Void_ICloudProjectId_IEnvironments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663344);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_HandlePersistedCache_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663345);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_SendPersistedCache_Internal_Abstract_Virtual_New_Void_CachedPayload_1_TPayload_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663346);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_FetchAllCommonTags_Private_Void_ICloudProjectId_IEnvironments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663347);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_FetchSpecificCommonTags_Internal_Abstract_Virtual_New_Void_ICloudProjectId_IEnvironments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663348);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_FetchTelemetryCommonTags_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663349);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_ScheduleSendingLoop_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663350);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_SendCachedPayload_Internal_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663351);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_SchedulePersistenceLoop_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663352);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_PersistCache_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663353);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr_Register_Public_Void_TEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663354);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr__ScheduleSendingLoop_g__SendingLoop_21_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663355);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr__SchedulePersistenceLoop_g__PersistenceLoop_23_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663356);
			TelemetryHandler<TPayload, TEvent>.NativeMethodInfoPtr__Register_g__IsCacheFull_25_0_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler<TPayload, TEvent>>.NativeClassPtr, 100663357);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004761 File Offset: 0x00002961
		public TelemetryHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000077 RID: 119 RVA: 0x0000476C File Offset: 0x0000296C
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000047A0 File Offset: 0x000029A0
		public unsafe IActionScheduler m_Scheduler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_m_Scheduler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IActionScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_m_Scheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000047C8 File Offset: 0x000029C8
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000047FC File Offset: 0x000029FC
		public unsafe ICachePersister<TPayload> m_CachePersister
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_m_CachePersister);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICachePersister<TPayload>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_m_CachePersister), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004824 File Offset: 0x00002A24
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00004858 File Offset: 0x00002A58
		public unsafe TelemetrySender m_Sender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_m_Sender);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TelemetrySender>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_m_Sender), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00004880 File Offset: 0x00002A80
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000048A8 File Offset: 0x00002AA8
		public unsafe long SendingLoopScheduleId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_SendingLoopScheduleId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_SendingLoopScheduleId)) = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000048CC File Offset: 0x00002ACC
		// (set) Token: 0x06000080 RID: 128 RVA: 0x000048F4 File Offset: 0x00002AF4
		public unsafe long PersistenceLoopScheduleId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_PersistenceLoopScheduleId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_PersistenceLoopScheduleId)) = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00004918 File Offset: 0x00002B18
		// (set) Token: 0x06000082 RID: 130 RVA: 0x0000494C File Offset: 0x00002B4C
		public unsafe TelemetryConfig field_Private_TelemetryConfig_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_field_Private_TelemetryConfig_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TelemetryConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_field_Private_TelemetryConfig_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00004974 File Offset: 0x00002B74
		// (set) Token: 0x06000084 RID: 132 RVA: 0x000049A8 File Offset: 0x00002BA8
		public unsafe CachedPayload<TPayload> field_Private_CachedPayload_1_TPayload_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_field_Private_CachedPayload_1_TPayload_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CachedPayload<TPayload>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_field_Private_CachedPayload_1_TPayload_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000049D0 File Offset: 0x00002BD0
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00004A04 File Offset: 0x00002C04
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryHandler<TPayload, TEvent>.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeFieldInfoPtr_m_Scheduler;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_m_CachePersister;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr_m_Sender;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_SendingLoopScheduleId;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr_PersistenceLoopScheduleId;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TelemetryConfig_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CachedPayload_1_TPayload_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_get_Config_Public_get_TelemetryConfig_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_get_Cache_Public_get_CachedPayload_1_TPayload_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_get_Lock_Protected_get_Object_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_TelemetryConfig_CachedPayload_1_TPayload_IActionScheduler_ICachePersister_1_TPayload_TelemetrySender_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_ICloudProjectId_IEnvironments_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_HandlePersistedCache_Internal_Void_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_SendPersistedCache_Internal_Abstract_Virtual_New_Void_CachedPayload_1_TPayload_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_FetchAllCommonTags_Private_Void_ICloudProjectId_IEnvironments_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_FetchSpecificCommonTags_Internal_Abstract_Virtual_New_Void_ICloudProjectId_IEnvironments_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_FetchTelemetryCommonTags_Internal_Void_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleSendingLoop_Internal_Void_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_SendCachedPayload_Internal_Abstract_Virtual_New_Void_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_SchedulePersistenceLoop_Internal_Void_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_PersistCache_Internal_Void_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Void_TEvent_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr__ScheduleSendingLoop_g__SendingLoop_21_0_Private_Void_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr__SchedulePersistenceLoop_g__PersistenceLoop_23_0_Private_Void_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr__Register_g__IsCacheFull_25_0_Private_Boolean_0;
	}
}
