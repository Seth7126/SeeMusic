using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000068 RID: 104
	public class ScheduledItem : Object
	{
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00018C2C File Offset: 0x00016E2C
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00018C7C File Offset: 0x00016E7C
		public unsafe long startMs
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.NativeMethodInfoPtr_get_startMs_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.NativeMethodInfoPtr_set_startMs_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x00018CD0 File Offset: 0x00016ED0
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00018D20 File Offset: 0x00016F20
		public unsafe long delayMs
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.NativeMethodInfoPtr_get_delayMs_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 172953, RefRangeEnd = 172954, XrefRangeStart = 172953, XrefRangeEnd = 172954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.NativeMethodInfoPtr_set_delayMs_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00018D74 File Offset: 0x00016F74
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x00018DC4 File Offset: 0x00016FC4
		public unsafe long intervalMs
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.NativeMethodInfoPtr_get_intervalMs_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.NativeMethodInfoPtr_set_intervalMs_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00018E18 File Offset: 0x00017018
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe long endTimeMs
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.NativeMethodInfoPtr_get_endTimeMs_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00018E68 File Offset: 0x00017068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624827, RefRangeEnd = 624828, XrefRangeStart = 624817, XrefRangeEnd = 624827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScheduledItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00018EB4 File Offset: 0x000170B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 624832, RefRangeEnd = 624834, XrefRangeStart = 624828, XrefRangeEnd = 624832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetStartTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.NativeMethodInfoPtr_ResetStartTime_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00018EF8 File Offset: 0x000170F8
		[CallerCount(0)]
		public unsafe virtual void PerformTimerUpdate(TimerState state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScheduledItem.NativeMethodInfoPtr_PerformTimerUpdate_Public_Abstract_Virtual_New_Void_TimerState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00018F58 File Offset: 0x00017158
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnItemUnscheduled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScheduledItem.NativeMethodInfoPtr_OnItemUnscheduled_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00018FA8 File Offset: 0x000171A8
		[CallerCount(0)]
		public unsafe virtual bool ShouldUnschedule()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScheduledItem.NativeMethodInfoPtr_ShouldUnschedule_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00019004 File Offset: 0x00017204
		// Note: this type is marked as 'beforefieldinit'.
		static ScheduledItem()
		{
			Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ScheduledItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr);
			ScheduledItem.NativeFieldInfoPtr_timerUpdateStopCondition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, "timerUpdateStopCondition");
			ScheduledItem.NativeFieldInfoPtr_OnceCondition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, "OnceCondition");
			ScheduledItem.NativeFieldInfoPtr_ForeverCondition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, "ForeverCondition");
			ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, "<startMs>k__BackingField");
			ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, "<delayMs>k__BackingField");
			ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, "<intervalMs>k__BackingField");
			ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, "<endTimeMs>k__BackingField");
			ScheduledItem.NativeMethodInfoPtr_get_startMs_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663869);
			ScheduledItem.NativeMethodInfoPtr_set_startMs_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663870);
			ScheduledItem.NativeMethodInfoPtr_get_delayMs_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663871);
			ScheduledItem.NativeMethodInfoPtr_set_delayMs_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663872);
			ScheduledItem.NativeMethodInfoPtr_get_intervalMs_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663873);
			ScheduledItem.NativeMethodInfoPtr_set_intervalMs_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663874);
			ScheduledItem.NativeMethodInfoPtr_get_endTimeMs_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663875);
			ScheduledItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663876);
			ScheduledItem.NativeMethodInfoPtr_ResetStartTime_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663877);
			ScheduledItem.NativeMethodInfoPtr_PerformTimerUpdate_Public_Abstract_Virtual_New_Void_TimerState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663878);
			ScheduledItem.NativeMethodInfoPtr_OnItemUnscheduled_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663879);
			ScheduledItem.NativeMethodInfoPtr_ShouldUnschedule_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, 100663880);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000022B4 File Offset: 0x000004B4
		public ScheduledItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x000191B0 File Offset: 0x000173B0
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x000191E4 File Offset: 0x000173E4
		public unsafe Func<bool> timerUpdateStopCondition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledItem.NativeFieldInfoPtr_timerUpdateStopCondition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledItem.NativeFieldInfoPtr_timerUpdateStopCondition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0001920C File Offset: 0x0001740C
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x00019237 File Offset: 0x00017437
		public unsafe static Func<bool> OnceCondition
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScheduledItem.NativeFieldInfoPtr_OnceCondition, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScheduledItem.NativeFieldInfoPtr_OnceCondition, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0001924C File Offset: 0x0001744C
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00019277 File Offset: 0x00017477
		public unsafe static Func<bool> ForeverCondition
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScheduledItem.NativeFieldInfoPtr_ForeverCondition, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScheduledItem.NativeFieldInfoPtr_ForeverCondition, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0001928C File Offset: 0x0001748C
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x000192B4 File Offset: 0x000174B4
		public unsafe long field_Private_Int64_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_0)) = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x000192D8 File Offset: 0x000174D8
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x00019300 File Offset: 0x00017500
		public unsafe long field_Private_Int64_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_1)) = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x00019324 File Offset: 0x00017524
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x0001934C File Offset: 0x0001754C
		public unsafe long field_Private_Int64_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_2)) = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00019370 File Offset: 0x00017570
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00019398 File Offset: 0x00017598
		public unsafe long field_Private_Int64_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScheduledItem.NativeFieldInfoPtr_field_Private_Int64_3)) = value;
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000193B9 File Offset: 0x000175B9
		public void SetDuration(long durationMs)
		{
			this.endTimeMs = this.startMs + durationMs;
		}

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr_timerUpdateStopCondition;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeFieldInfoPtr_OnceCondition;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeFieldInfoPtr_ForeverCondition;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_1;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_2;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_3;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_get_startMs_Public_get_Int64_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_set_startMs_Public_set_Void_Int64_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_get_delayMs_Public_get_Int64_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_set_delayMs_Public_set_Void_Int64_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_get_intervalMs_Public_get_Int64_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_set_intervalMs_Public_set_Void_Int64_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_get_endTimeMs_Public_get_Int64_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_ResetStartTime_Protected_Void_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_PerformTimerUpdate_Public_Abstract_Virtual_New_Void_TimerState_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_OnItemUnscheduled_Internal_Virtual_New_Void_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_ShouldUnschedule_Public_Virtual_New_Boolean_0;

		// Token: 0x02000069 RID: 105
		[ObfuscatedName("UnityEngine.UIElements.ScheduledItem/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06000516 RID: 1302 RVA: 0x000193CC File Offset: 0x000175CC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000517 RID: 1303 RVA: 0x00019418 File Offset: 0x00017618
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__25_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__25_0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000518 RID: 1304 RVA: 0x00019468 File Offset: 0x00017668
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__25_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__25_1_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000519 RID: 1305 RVA: 0x000194B8 File Offset: 0x000176B8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScheduledItem>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663883);
				ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__25_0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663884);
				ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__25_1_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663885);
			}

			// Token: 0x0600051A RID: 1306 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000178 RID: 376
			// (get) Token: 0x0600051B RID: 1307 RVA: 0x00019534 File Offset: 0x00017734
			// (set) Token: 0x0600051C RID: 1308 RVA: 0x0001955F File Offset: 0x0001775F
			public unsafe static ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScheduledItem.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000395 RID: 917
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000396 RID: 918
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000397 RID: 919
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__25_0_Internal_Boolean_0;

			// Token: 0x04000398 RID: 920
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__25_1_Internal_Boolean_0;
		}

		// Token: 0x0200006A RID: 106
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
