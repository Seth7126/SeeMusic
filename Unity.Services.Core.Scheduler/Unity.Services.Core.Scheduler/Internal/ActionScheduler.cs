using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.LowLevel;

namespace Unity.Services.Core.Scheduler.Internal
{
	// Token: 0x02000002 RID: 2
	public class ActionScheduler : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1184449, RefRangeEnd = 1184450, XrefRangeStart = 1184443, XrefRangeEnd = 1184449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActionScheduler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActionScheduler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000209C File Offset: 0x0000029C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1184497, RefRangeEnd = 1184498, XrefRangeStart = 1184450, XrefRangeEnd = 1184497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActionScheduler(ITimeProvider timeProvider)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(timeProvider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActionScheduler.NativeMethodInfoPtr__ctor_Public_Void_ITimeProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002100 File Offset: 0x00000300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184498, XrefRangeEnd = 1184520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual long ScheduleAction(Action action, double delaySeconds = 0.0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delaySeconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActionScheduler.NativeMethodInfoPtr_ScheduleAction_Public_Virtual_Final_New_Int64_Action_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000217C File Offset: 0x0000037C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184520, XrefRangeEnd = 1184535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CancelAction(long actionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref actionId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActionScheduler.NativeMethodInfoPtr_CancelAction_Public_Virtual_Final_New_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021D0 File Offset: 0x000003D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184535, XrefRangeEnd = 1184587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteExpiredActions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActionScheduler.NativeMethodInfoPtr_ExecuteExpiredActions_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002214 File Offset: 0x00000414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184587, XrefRangeEnd = 1184592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateCurrentPlayerLoopWith(List<PlayerLoopSystem> subSystemList, PlayerLoopSystem currentPlayerLoop)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(subSystemList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(currentPlayerLoop));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActionScheduler.NativeMethodInfoPtr_UpdateCurrentPlayerLoopWith_Internal_Static_Void_List_1_PlayerLoopSystem_PlayerLoopSystem_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000227C File Offset: 0x0000047C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1184611, RefRangeEnd = 1184612, XrefRangeStart = 1184592, XrefRangeEnd = 1184611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void JoinPlayerLoopSystem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActionScheduler.NativeMethodInfoPtr_JoinPlayerLoopSystem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000022C0 File Offset: 0x000004C0
		// Note: this type is marked as 'beforefieldinit'.
		static ActionScheduler()
		{
			Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Scheduler.dll", "Unity.Services.Core.Scheduler.Internal", "ActionScheduler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr);
			ActionScheduler.NativeFieldInfoPtr_SchedulerLoopSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, "SchedulerLoopSystem");
			ActionScheduler.NativeFieldInfoPtr_m_TimeProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, "m_TimeProvider");
			ActionScheduler.NativeFieldInfoPtr_m_Lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, "m_Lock");
			ActionScheduler.NativeFieldInfoPtr_m_ScheduledActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, "m_ScheduledActions");
			ActionScheduler.NativeFieldInfoPtr_m_IdScheduledInvocationMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, "m_IdScheduledInvocationMap");
			ActionScheduler.NativeFieldInfoPtr_m_ExpiredActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, "m_ExpiredActions");
			ActionScheduler.NativeFieldInfoPtr_m_NextId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, "m_NextId");
			ActionScheduler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, 100663297);
			ActionScheduler.NativeMethodInfoPtr__ctor_Public_Void_ITimeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, 100663298);
			ActionScheduler.NativeMethodInfoPtr_ScheduleAction_Public_Virtual_Final_New_Int64_Action_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, 100663299);
			ActionScheduler.NativeMethodInfoPtr_CancelAction_Public_Virtual_Final_New_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, 100663300);
			ActionScheduler.NativeMethodInfoPtr_ExecuteExpiredActions_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, 100663301);
			ActionScheduler.NativeMethodInfoPtr_UpdateCurrentPlayerLoopWith_Internal_Static_Void_List_1_PlayerLoopSystem_PlayerLoopSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, 100663302);
			ActionScheduler.NativeMethodInfoPtr_JoinPlayerLoopSystem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActionScheduler>.NativeClassPtr, 100663303);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002408 File Offset: 0x00000608
		public ActionScheduler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002414 File Offset: 0x00000614
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002446 File Offset: 0x00000646
		public PlayerLoopSystem SchedulerLoopSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_SchedulerLoopSystem);
				return new PlayerLoopSystem(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PlayerLoopSystem>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_SchedulerLoopSystem), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<PlayerLoopSystem>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000247C File Offset: 0x0000067C
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000024B0 File Offset: 0x000006B0
		public unsafe ITimeProvider m_TimeProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_TimeProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITimeProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_TimeProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000024D8 File Offset: 0x000006D8
		// (set) Token: 0x0600000F RID: 15 RVA: 0x0000250C File Offset: 0x0000070C
		public unsafe Object m_Lock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_Lock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_Lock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002534 File Offset: 0x00000734
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002568 File Offset: 0x00000768
		public unsafe MinimumBinaryHeap<ScheduledInvocation> m_ScheduledActions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_ScheduledActions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MinimumBinaryHeap<ScheduledInvocation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_ScheduledActions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002590 File Offset: 0x00000790
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000025C4 File Offset: 0x000007C4
		public unsafe Dictionary<long, ScheduledInvocation> m_IdScheduledInvocationMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_IdScheduledInvocationMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<long, ScheduledInvocation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_IdScheduledInvocationMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000025EC File Offset: 0x000007EC
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002620 File Offset: 0x00000820
		public unsafe List<ScheduledInvocation> m_ExpiredActions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_ExpiredActions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ScheduledInvocation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_ExpiredActions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002648 File Offset: 0x00000848
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002670 File Offset: 0x00000870
		public unsafe long m_NextId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_NextId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActionScheduler.NativeFieldInfoPtr_m_NextId)) = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_SchedulerLoopSystem;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_m_TimeProvider;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_m_Lock;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_m_ScheduledActions;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_m_IdScheduledInvocationMap;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_m_ExpiredActions;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr_m_NextId;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ITimeProvider_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleAction_Public_Virtual_Final_New_Int64_Action_Double_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_CancelAction_Public_Virtual_Final_New_Void_Int64_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteExpiredActions_Internal_Void_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCurrentPlayerLoopWith_Internal_Static_Void_List_1_PlayerLoopSystem_PlayerLoopSystem_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_JoinPlayerLoopSystem_Public_Void_0;
	}
}
