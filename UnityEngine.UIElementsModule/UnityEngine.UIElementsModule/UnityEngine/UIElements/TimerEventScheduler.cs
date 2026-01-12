using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200006B RID: 107
	public class TimerEventScheduler : Object
	{
		// Token: 0x0600051D RID: 1309 RVA: 0x00019574 File Offset: 0x00017774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624834, XrefRangeEnd = 624841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Schedule(ScheduledItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerEventScheduler.NativeMethodInfoPtr_Schedule_Public_Virtual_Final_New_Void_ScheduledItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x000195D0 File Offset: 0x000177D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624841, XrefRangeEnd = 624842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RemovedScheduledItemAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerEventScheduler.NativeMethodInfoPtr_RemovedScheduledItemAt_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00019634 File Offset: 0x00017834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624842, XrefRangeEnd = 624856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Unschedule(ScheduledItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerEventScheduler.NativeMethodInfoPtr_Unschedule_Public_Virtual_Final_New_Void_ScheduledItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00019690 File Offset: 0x00017890
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 624863, RefRangeEnd = 624865, XrefRangeStart = 624856, XrefRangeEnd = 624863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PrivateUnSchedule(ScheduledItem sItem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sItem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerEventScheduler.NativeMethodInfoPtr_PrivateUnSchedule_Private_Boolean_ScheduledItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x000196F8 File Offset: 0x000178F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624865, XrefRangeEnd = 624908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateScheduledEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerEventScheduler.NativeMethodInfoPtr_UpdateScheduledEvents_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001973C File Offset: 0x0001793C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624908, XrefRangeEnd = 624929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimerEventScheduler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerEventScheduler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00019788 File Offset: 0x00017988
		// Note: this type is marked as 'beforefieldinit'.
		static TimerEventScheduler()
		{
			Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TimerEventScheduler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr);
			TimerEventScheduler.NativeFieldInfoPtr_m_ScheduledItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, "m_ScheduledItems");
			TimerEventScheduler.NativeFieldInfoPtr_m_TransactionMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, "m_TransactionMode");
			TimerEventScheduler.NativeFieldInfoPtr_m_ScheduleTransactions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, "m_ScheduleTransactions");
			TimerEventScheduler.NativeFieldInfoPtr_m_UnscheduleTransactions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, "m_UnscheduleTransactions");
			TimerEventScheduler.NativeFieldInfoPtr_disableThrottling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, "disableThrottling");
			TimerEventScheduler.NativeFieldInfoPtr_m_LastUpdatedIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, "m_LastUpdatedIndex");
			TimerEventScheduler.NativeMethodInfoPtr_Schedule_Public_Virtual_Final_New_Void_ScheduledItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, 100663886);
			TimerEventScheduler.NativeMethodInfoPtr_RemovedScheduledItemAt_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, 100663887);
			TimerEventScheduler.NativeMethodInfoPtr_Unschedule_Public_Virtual_Final_New_Void_ScheduledItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, 100663888);
			TimerEventScheduler.NativeMethodInfoPtr_PrivateUnSchedule_Private_Boolean_ScheduledItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, 100663889);
			TimerEventScheduler.NativeMethodInfoPtr_UpdateScheduledEvents_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, 100663890);
			TimerEventScheduler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerEventScheduler>.NativeClassPtr, 100663891);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x000022B4 File Offset: 0x000004B4
		public TimerEventScheduler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x000198A8 File Offset: 0x00017AA8
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x000198DC File Offset: 0x00017ADC
		public unsafe List<ScheduledItem> m_ScheduledItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_m_ScheduledItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ScheduledItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_m_ScheduledItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00019904 File Offset: 0x00017B04
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0001992C File Offset: 0x00017B2C
		public unsafe bool m_TransactionMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_m_TransactionMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_m_TransactionMode)) = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x00019950 File Offset: 0x00017B50
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x00019984 File Offset: 0x00017B84
		public unsafe List<ScheduledItem> m_ScheduleTransactions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_m_ScheduleTransactions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ScheduledItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_m_ScheduleTransactions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x000199AC File Offset: 0x00017BAC
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x000199E0 File Offset: 0x00017BE0
		public unsafe HashSet<ScheduledItem> m_UnscheduleTransactions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_m_UnscheduleTransactions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<ScheduledItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_m_UnscheduleTransactions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00019A08 File Offset: 0x00017C08
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00019A30 File Offset: 0x00017C30
		public unsafe bool disableThrottling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_disableThrottling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_disableThrottling)) = value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00019A54 File Offset: 0x00017C54
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x00019A7C File Offset: 0x00017C7C
		public unsafe int m_LastUpdatedIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_m_LastUpdatedIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimerEventScheduler.NativeFieldInfoPtr_m_LastUpdatedIndex)) = value;
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00019AA0 File Offset: 0x00017CA0
		public ScheduledItem ScheduleOnce(Action<TimerState> timerUpdateEvent, long delayMs)
		{
			TimerEventScheduler.TimerEventSchedulerItem timerEventSchedulerItem = new TimerEventScheduler.TimerEventSchedulerItem(timerUpdateEvent)
			{
				delayMs = delayMs
			};
			this.Schedule(timerEventSchedulerItem);
			return timerEventSchedulerItem;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00019ACC File Offset: 0x00017CCC
		public ScheduledItem ScheduleForDuration(Action<TimerState> timerUpdateEvent, long delayMs, long intervalMs, long durationMs)
		{
			TimerEventScheduler.TimerEventSchedulerItem timerEventSchedulerItem = new TimerEventScheduler.TimerEventSchedulerItem(timerUpdateEvent)
			{
				delayMs = delayMs,
				intervalMs = intervalMs,
				timerUpdateStopCondition = null
			};
			timerEventSchedulerItem.SetDuration(durationMs);
			this.Schedule(timerEventSchedulerItem);
			return timerEventSchedulerItem;
		}

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeFieldInfoPtr_m_ScheduledItems;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeFieldInfoPtr_m_TransactionMode;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeFieldInfoPtr_m_ScheduleTransactions;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeFieldInfoPtr_m_UnscheduleTransactions;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeFieldInfoPtr_disableThrottling;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeFieldInfoPtr_m_LastUpdatedIndex;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_Schedule_Public_Virtual_Final_New_Void_ScheduledItem_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_RemovedScheduledItemAt_Private_Boolean_Int32_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_Unschedule_Public_Virtual_Final_New_Void_ScheduledItem_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_PrivateUnSchedule_Private_Boolean_ScheduledItem_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_UpdateScheduledEvents_Public_Virtual_Final_New_Void_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200006C RID: 108
		public class TimerEventSchedulerItem : ScheduledItem
		{
		}
	}
}
