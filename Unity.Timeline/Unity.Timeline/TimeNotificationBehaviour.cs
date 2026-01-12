using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x02000034 RID: 52
	public class TimeNotificationBehaviour : PlayableBehaviour
	{
		// Token: 0x1700012B RID: 299
		// (set) Token: 0x06000354 RID: 852 RVA: 0x00012F6C File Offset: 0x0001116C
		public unsafe Playable timeSource
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 722833, RefRangeEnd = 722838, XrefRangeStart = 722833, XrefRangeEnd = 722838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NativeMethodInfoPtr_set_timeSource_Public_set_Void_Playable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00012FC0 File Offset: 0x000111C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135837, RefRangeEnd = 1135838, XrefRangeStart = 1135822, XrefRangeEnd = 1135837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScriptPlayable<TimeNotificationBehaviour> Create(PlayableGraph graph, double duration, DirectorWrapMode loopMode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loopMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_Double_DirectorWrapMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ScriptPlayable<TimeNotificationBehaviour>(intPtr);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00013034 File Offset: 0x00011234
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1135843, RefRangeEnd = 1135845, XrefRangeStart = 1135838, XrefRangeEnd = 1135843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNotification(double time, INotification payload, NotificationFlags flags = NotificationFlags.Retroactive)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(payload);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NativeMethodInfoPtr_AddNotification_Public_Void_Double_INotification_NotificationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000130B4 File Offset: 0x000112B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135845, XrefRangeEnd = 1135863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnGraphStart(Playable playable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeNotificationBehaviour.NativeMethodInfoPtr_OnGraphStart_Public_Virtual_Void_Playable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00013114 File Offset: 0x00011314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135863, XrefRangeEnd = 1135882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnBehaviourPause(Playable playable, FrameData info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref info;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeNotificationBehaviour.NativeMethodInfoPtr_OnBehaviourPause_Public_Virtual_Void_Playable_FrameData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00013188 File Offset: 0x00011388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135882, XrefRangeEnd = 1135930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PrepareFrame(Playable playable, FrameData info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref info;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeNotificationBehaviour.NativeMethodInfoPtr_PrepareFrame_Public_Virtual_Void_Playable_FrameData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000131FC File Offset: 0x000113FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1135948, RefRangeEnd = 1135951, XrefRangeStart = 1135930, XrefRangeEnd = 1135948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortNotifications()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NativeMethodInfoPtr_SortNotifications_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00013240 File Offset: 0x00011440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135951, XrefRangeEnd = 1135952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanRestoreNotification(TimeNotificationBehaviour.NotificationEntry e, FrameData info, double currentTime, double previousTime)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(e));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref info;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref previousTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NativeMethodInfoPtr_CanRestoreNotification_Private_Static_Boolean_NotificationEntry_FrameData_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000132D8 File Offset: 0x000114D8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1135970, RefRangeEnd = 1135974, XrefRangeStart = 1135952, XrefRangeEnd = 1135970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TriggerNotificationsInRange(double start, double end, FrameData info, Playable playable, bool checkState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref info;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playable;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NativeMethodInfoPtr_TriggerNotificationsInRange_Private_Void_Double_Double_FrameData_Playable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00013378 File Offset: 0x00011578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135974, XrefRangeEnd = 1135989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SyncDurationWithExternalSource(Playable playable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NativeMethodInfoPtr_SyncDurationWithExternalSource_Private_Void_Playable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000133CC File Offset: 0x000115CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135989, XrefRangeEnd = 1135992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Trigger_internal(Playable playable, PlayableOutput output, ref TimeNotificationBehaviour.NotificationEntry e)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref output;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NativeMethodInfoPtr_Trigger_internal_Private_Static_Void_Playable_PlayableOutput_byref_NotificationEntry_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00013440 File Offset: 0x00011640
		[CallerCount(0)]
		public unsafe static void Restore_internal(ref TimeNotificationBehaviour.NotificationEntry e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NativeMethodInfoPtr_Restore_internal_Private_Static_Void_byref_NotificationEntry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0001348C File Offset: 0x0001168C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135992, XrefRangeEnd = 1136001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeNotificationBehaviour()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000134D8 File Offset: 0x000116D8
		// Note: this type is marked as 'beforefieldinit'.
		static TimeNotificationBehaviour()
		{
			Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TimeNotificationBehaviour");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr);
			TimeNotificationBehaviour.NativeFieldInfoPtr_m_Notifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, "m_Notifications");
			TimeNotificationBehaviour.NativeFieldInfoPtr_m_PreviousTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, "m_PreviousTime");
			TimeNotificationBehaviour.NativeFieldInfoPtr_m_NeedSortNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, "m_NeedSortNotifications");
			TimeNotificationBehaviour.NativeFieldInfoPtr_m_TimeSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, "m_TimeSource");
			TimeNotificationBehaviour.NativeMethodInfoPtr_set_timeSource_Public_set_Void_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663775);
			TimeNotificationBehaviour.NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_Double_DirectorWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663776);
			TimeNotificationBehaviour.NativeMethodInfoPtr_AddNotification_Public_Void_Double_INotification_NotificationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663777);
			TimeNotificationBehaviour.NativeMethodInfoPtr_OnGraphStart_Public_Virtual_Void_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663778);
			TimeNotificationBehaviour.NativeMethodInfoPtr_OnBehaviourPause_Public_Virtual_Void_Playable_FrameData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663779);
			TimeNotificationBehaviour.NativeMethodInfoPtr_PrepareFrame_Public_Virtual_Void_Playable_FrameData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663780);
			TimeNotificationBehaviour.NativeMethodInfoPtr_SortNotifications_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663781);
			TimeNotificationBehaviour.NativeMethodInfoPtr_CanRestoreNotification_Private_Static_Boolean_NotificationEntry_FrameData_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663782);
			TimeNotificationBehaviour.NativeMethodInfoPtr_TriggerNotificationsInRange_Private_Void_Double_Double_FrameData_Playable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663783);
			TimeNotificationBehaviour.NativeMethodInfoPtr_SyncDurationWithExternalSource_Private_Void_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663784);
			TimeNotificationBehaviour.NativeMethodInfoPtr_Trigger_internal_Private_Static_Void_Playable_PlayableOutput_byref_NotificationEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663785);
			TimeNotificationBehaviour.NativeMethodInfoPtr_Restore_internal_Private_Static_Void_byref_NotificationEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663786);
			TimeNotificationBehaviour.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, 100663787);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0001365C File Offset: 0x0001185C
		public TimeNotificationBehaviour(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00013668 File Offset: 0x00011868
		// (set) Token: 0x06000364 RID: 868 RVA: 0x0001369C File Offset: 0x0001189C
		public unsafe List<TimeNotificationBehaviour.NotificationEntry> m_Notifications
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NativeFieldInfoPtr_m_Notifications);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TimeNotificationBehaviour.NotificationEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NativeFieldInfoPtr_m_Notifications), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000365 RID: 869 RVA: 0x000136C4 File Offset: 0x000118C4
		// (set) Token: 0x06000366 RID: 870 RVA: 0x000136EC File Offset: 0x000118EC
		public unsafe double m_PreviousTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NativeFieldInfoPtr_m_PreviousTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NativeFieldInfoPtr_m_PreviousTime)) = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000367 RID: 871 RVA: 0x00013710 File Offset: 0x00011910
		// (set) Token: 0x06000368 RID: 872 RVA: 0x00013738 File Offset: 0x00011938
		public unsafe bool m_NeedSortNotifications
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NativeFieldInfoPtr_m_NeedSortNotifications);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NativeFieldInfoPtr_m_NeedSortNotifications)) = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000369 RID: 873 RVA: 0x0001375C File Offset: 0x0001195C
		// (set) Token: 0x0600036A RID: 874 RVA: 0x00013784 File Offset: 0x00011984
		public unsafe Playable m_TimeSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NativeFieldInfoPtr_m_TimeSource);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NativeFieldInfoPtr_m_TimeSource)) = value;
			}
		}

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeFieldInfoPtr_m_Notifications;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousTime;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeFieldInfoPtr_m_NeedSortNotifications;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeFieldInfoPtr_m_TimeSource;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeMethodInfoPtr_set_timeSource_Public_set_Void_Playable_0;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_Double_DirectorWrapMode_0;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeMethodInfoPtr_AddNotification_Public_Void_Double_INotification_NotificationFlags_0;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeMethodInfoPtr_OnGraphStart_Public_Virtual_Void_Playable_0;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeMethodInfoPtr_OnBehaviourPause_Public_Virtual_Void_Playable_FrameData_0;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeMethodInfoPtr_PrepareFrame_Public_Virtual_Void_Playable_FrameData_0;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_SortNotifications_Private_Void_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_CanRestoreNotification_Private_Static_Boolean_NotificationEntry_FrameData_Double_Double_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_TriggerNotificationsInRange_Private_Void_Double_Double_FrameData_Playable_Boolean_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr_SyncDurationWithExternalSource_Private_Void_Playable_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_Trigger_internal_Private_Static_Void_Playable_PlayableOutput_byref_NotificationEntry_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr_Restore_internal_Private_Static_Void_byref_NotificationEntry_0;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000035 RID: 53
		public sealed class NotificationEntry : ValueType
		{
			// Token: 0x17000130 RID: 304
			// (get) Token: 0x0600036B RID: 875 RVA: 0x000137A8 File Offset: 0x000119A8
			public unsafe bool triggerInEditor
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NotificationEntry.NativeMethodInfoPtr_get_triggerInEditor_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x0600036C RID: 876 RVA: 0x00013800 File Offset: 0x00011A00
			public unsafe bool prewarm
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NotificationEntry.NativeMethodInfoPtr_get_prewarm_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x0600036D RID: 877 RVA: 0x00013858 File Offset: 0x00011A58
			public unsafe bool triggerOnce
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.NotificationEntry.NativeMethodInfoPtr_get_triggerOnce_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600036E RID: 878 RVA: 0x000138B0 File Offset: 0x00011AB0
			// Note: this type is marked as 'beforefieldinit'.
			static NotificationEntry()
			{
				Il2CppClassPointerStore<TimeNotificationBehaviour.NotificationEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, "NotificationEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeNotificationBehaviour.NotificationEntry>.NativeClassPtr);
				TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeNotificationBehaviour.NotificationEntry>.NativeClassPtr, "time");
				TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_payload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeNotificationBehaviour.NotificationEntry>.NativeClassPtr, "payload");
				TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_notificationFired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeNotificationBehaviour.NotificationEntry>.NativeClassPtr, "notificationFired");
				TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeNotificationBehaviour.NotificationEntry>.NativeClassPtr, "flags");
				TimeNotificationBehaviour.NotificationEntry.NativeMethodInfoPtr_get_triggerInEditor_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour.NotificationEntry>.NativeClassPtr, 100663788);
				TimeNotificationBehaviour.NotificationEntry.NativeMethodInfoPtr_get_prewarm_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour.NotificationEntry>.NativeClassPtr, 100663789);
				TimeNotificationBehaviour.NotificationEntry.NativeMethodInfoPtr_get_triggerOnce_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour.NotificationEntry>.NativeClassPtr, 100663790);
			}

			// Token: 0x0600036F RID: 879 RVA: 0x0000F007 File Offset: 0x0000D207
			public NotificationEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000370 RID: 880 RVA: 0x00013967 File Offset: 0x00011B67
			public NotificationEntry()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeNotificationBehaviour.NotificationEntry>.NativeClassPtr))
			{
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x06000371 RID: 881 RVA: 0x0001397C File Offset: 0x00011B7C
			// (set) Token: 0x06000372 RID: 882 RVA: 0x000139A4 File Offset: 0x00011BA4
			public unsafe double time
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_time);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_time)) = value;
				}
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x06000373 RID: 883 RVA: 0x000139C8 File Offset: 0x00011BC8
			// (set) Token: 0x06000374 RID: 884 RVA: 0x000139FC File Offset: 0x00011BFC
			public unsafe INotification payload
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_payload);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<INotification>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_payload), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012E RID: 302
			// (get) Token: 0x06000375 RID: 885 RVA: 0x00013A24 File Offset: 0x00011C24
			// (set) Token: 0x06000376 RID: 886 RVA: 0x00013A4C File Offset: 0x00011C4C
			public unsafe bool notificationFired
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_notificationFired);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_notificationFired)) = value;
				}
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x06000377 RID: 887 RVA: 0x00013A70 File Offset: 0x00011C70
			// (set) Token: 0x06000378 RID: 888 RVA: 0x00013A98 File Offset: 0x00011C98
			public unsafe NotificationFlags flags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_flags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeNotificationBehaviour.NotificationEntry.NativeFieldInfoPtr_flags)) = value;
				}
			}

			// Token: 0x040002C5 RID: 709
			private static readonly IntPtr NativeFieldInfoPtr_time;

			// Token: 0x040002C6 RID: 710
			private static readonly IntPtr NativeFieldInfoPtr_payload;

			// Token: 0x040002C7 RID: 711
			private static readonly IntPtr NativeFieldInfoPtr_notificationFired;

			// Token: 0x040002C8 RID: 712
			private static readonly IntPtr NativeFieldInfoPtr_flags;

			// Token: 0x040002C9 RID: 713
			private static readonly IntPtr NativeMethodInfoPtr_get_triggerInEditor_Public_get_Boolean_0;

			// Token: 0x040002CA RID: 714
			private static readonly IntPtr NativeMethodInfoPtr_get_prewarm_Public_get_Boolean_0;

			// Token: 0x040002CB RID: 715
			private static readonly IntPtr NativeMethodInfoPtr_get_triggerOnce_Public_get_Boolean_0;
		}

		// Token: 0x02000036 RID: 54
		[ObfuscatedName("UnityEngine.Timeline.TimeNotificationBehaviour/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique : Object
		{
			// Token: 0x06000379 RID: 889 RVA: 0x00013ABC File Offset: 0x00011CBC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600037A RID: 890 RVA: 0x00013B08 File Offset: 0x00011D08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135821, XrefRangeEnd = 1135822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _SortNotifications_b__12_0(TimeNotificationBehaviour.NotificationEntry x, TimeNotificationBehaviour.NotificationEntry y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique.NativeMethodInfoPtr__SortNotifications_b__12_0_Internal_Int32_NotificationEntry_NotificationEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600037B RID: 891 RVA: 0x00013B94 File Offset: 0x00011D94
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique()
			{
				Il2CppClassPointerStore<TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeNotificationBehaviour>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique>.NativeClassPtr);
				TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique>.NativeClassPtr, "<>9");
				TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique>.NativeClassPtr, "<>9__12_0");
				TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique>.NativeClassPtr, 100663792);
				TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique.NativeMethodInfoPtr__SortNotifications_b__12_0_Internal_Int32_NotificationEntry_NotificationEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique>.NativeClassPtr, 100663793);
			}

			// Token: 0x0600037C RID: 892 RVA: 0x0000225C File Offset: 0x0000045C
			public ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x0600037D RID: 893 RVA: 0x00013C10 File Offset: 0x00011E10
			// (set) Token: 0x0600037E RID: 894 RVA: 0x00013C3B File Offset: 0x00011E3B
			public unsafe static TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x0600037F RID: 895 RVA: 0x00013C50 File Offset: 0x00011E50
			// (set) Token: 0x06000380 RID: 896 RVA: 0x00013C7B File Offset: 0x00011E7B
			public unsafe static Comparison<TimeNotificationBehaviour.NotificationEntry> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<TimeNotificationBehaviour.NotificationEntry>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TimeNotificationBehaviour.ObjectCompilerGeneratedNPrivateSealedObCo1NoUnique.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002CC RID: 716
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040002CD RID: 717
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x040002CE RID: 718
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002CF RID: 719
			private static readonly IntPtr NativeMethodInfoPtr__SortNotifications_b__12_0_Internal_Int32_NotificationEntry_NotificationEntry_0;
		}
	}
}
