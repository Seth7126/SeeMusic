using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Concurrent;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000048 RID: 72
	public class TelemetryQueue<TTelemetryEventParams> : Object
	{
		// Token: 0x06000250 RID: 592 RVA: 0x0000CA1C File Offset: 0x0000AC1C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryQueue(Action<TTelemetryEventParams> sendTelemetryEvent)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryQueue<TTelemetryEventParams>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sendTelemetryEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryQueue<TTelemetryEventParams>.NativeMethodInfoPtr__ctor_Public_Void_Action_1_TTelemetryEventParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000CA80 File Offset: 0x0000AC80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159388, XrefRangeEnd = 1159391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QueueEvent(TTelemetryEventParams telemetryEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TTelemetryEventParams).IsValueType)
				{
					TTelemetryEventParams ttelemetryEventParams = telemetryEvent;
					intPtr = ((ttelemetryEventParams is string) ? IL2CPP.ManagedStringToIl2Cpp(ttelemetryEventParams as string) : IL2CPP.Il2CppObjectBaseToPtr(ttelemetryEventParams as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref telemetryEvent;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TelemetryQueue<TTelemetryEventParams>.NativeMethodInfoPtr_QueueEvent_Internal_Void_TTelemetryEventParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000CB18 File Offset: 0x0000AD18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159391, XrefRangeEnd = 1159392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendQueuedEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryQueue<TTelemetryEventParams>.NativeMethodInfoPtr_SendQueuedEvents_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000CB5C File Offset: 0x0000AD5C
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryQueue()
		{
			Il2CppClassPointerStore<TelemetryQueue<TTelemetryEventParams>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "TelemetryQueue`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TTelemetryEventParams>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryQueue<TTelemetryEventParams>>.NativeClassPtr);
			TelemetryQueue<TTelemetryEventParams>.NativeFieldInfoPtr_m_SendTelemetryEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryQueue<TTelemetryEventParams>>.NativeClassPtr, "m_SendTelemetryEvent");
			TelemetryQueue<TTelemetryEventParams>.NativeFieldInfoPtr_m_Queue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryQueue<TTelemetryEventParams>>.NativeClassPtr, "m_Queue");
			TelemetryQueue<TTelemetryEventParams>.NativeMethodInfoPtr__ctor_Public_Void_Action_1_TTelemetryEventParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryQueue<TTelemetryEventParams>>.NativeClassPtr, 100663529);
			TelemetryQueue<TTelemetryEventParams>.NativeMethodInfoPtr_QueueEvent_Internal_Void_TTelemetryEventParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryQueue<TTelemetryEventParams>>.NativeClassPtr, 100663530);
			TelemetryQueue<TTelemetryEventParams>.NativeMethodInfoPtr_SendQueuedEvents_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryQueue<TTelemetryEventParams>>.NativeClassPtr, 100663531);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x000027B0 File Offset: 0x000009B0
		public TelemetryQueue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000CC2C File Offset: 0x0000AE2C
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000CC60 File Offset: 0x0000AE60
		public unsafe Action<TTelemetryEventParams> m_SendTelemetryEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryQueue<TTelemetryEventParams>.NativeFieldInfoPtr_m_SendTelemetryEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TTelemetryEventParams>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryQueue<TTelemetryEventParams>.NativeFieldInfoPtr_m_SendTelemetryEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000CC88 File Offset: 0x0000AE88
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000CCBC File Offset: 0x0000AEBC
		public unsafe ConcurrentQueue<TTelemetryEventParams> m_Queue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryQueue<TTelemetryEventParams>.NativeFieldInfoPtr_m_Queue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<TTelemetryEventParams>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryQueue<TTelemetryEventParams>.NativeFieldInfoPtr_m_Queue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeFieldInfoPtr_m_SendTelemetryEvent;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeFieldInfoPtr_m_Queue;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Action_1_TTelemetryEventParams_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_QueueEvent_Internal_Void_TTelemetryEventParams_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_SendQueuedEvents_Internal_Void_0;
	}
}
