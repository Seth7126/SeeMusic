using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x02000048 RID: 72
	public static class NotificationUtilities : Object
	{
		// Token: 0x060003E5 RID: 997 RVA: 0x0001584C File Offset: 0x00013A4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136416, XrefRangeEnd = 1136417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScriptPlayable<TimeNotificationBehaviour> CreateNotificationsPlayable(PlayableGraph graph, IEnumerable<IMarker> markers, PlayableDirector director)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(markers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(director);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotificationUtilities.NativeMethodInfoPtr_CreateNotificationsPlayable_Public_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_IEnumerable_1_IMarker_PlayableDirector_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ScriptPlayable<TimeNotificationBehaviour>(intPtr);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000158CC File Offset: 0x00013ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136417, XrefRangeEnd = 1136418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScriptPlayable<TimeNotificationBehaviour> CreateNotificationsPlayable(PlayableGraph graph, IEnumerable<IMarker> markers, TimelineAsset timelineAsset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(markers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timelineAsset);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotificationUtilities.NativeMethodInfoPtr_CreateNotificationsPlayable_Public_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_IEnumerable_1_IMarker_TimelineAsset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ScriptPlayable<TimeNotificationBehaviour>(intPtr);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001594C File Offset: 0x00013B4C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1136505, RefRangeEnd = 1136509, XrefRangeStart = 1136418, XrefRangeEnd = 1136505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScriptPlayable<TimeNotificationBehaviour> CreateNotificationsPlayable(PlayableGraph graph, IEnumerable<IMarker> markers, IPlayableAsset asset, PlayableDirector director)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(markers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asset);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(director);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotificationUtilities.NativeMethodInfoPtr_CreateNotificationsPlayable_Private_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_IEnumerable_1_IMarker_IPlayableAsset_PlayableDirector_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ScriptPlayable<TimeNotificationBehaviour>(intPtr);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x000159E4 File Offset: 0x00013BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136509, XrefRangeEnd = 1136524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TrackTypeSupportsNotifications(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotificationUtilities.NativeMethodInfoPtr_TrackTypeSupportsNotifications_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00015A3C File Offset: 0x00013C3C
		// Note: this type is marked as 'beforefieldinit'.
		static NotificationUtilities()
		{
			Il2CppClassPointerStore<NotificationUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "NotificationUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotificationUtilities>.NativeClassPtr);
			NotificationUtilities.NativeMethodInfoPtr_CreateNotificationsPlayable_Public_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_IEnumerable_1_IMarker_PlayableDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationUtilities>.NativeClassPtr, 100663833);
			NotificationUtilities.NativeMethodInfoPtr_CreateNotificationsPlayable_Public_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_IEnumerable_1_IMarker_TimelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationUtilities>.NativeClassPtr, 100663834);
			NotificationUtilities.NativeMethodInfoPtr_CreateNotificationsPlayable_Private_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_IEnumerable_1_IMarker_IPlayableAsset_PlayableDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationUtilities>.NativeClassPtr, 100663835);
			NotificationUtilities.NativeMethodInfoPtr_TrackTypeSupportsNotifications_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotificationUtilities>.NativeClassPtr, 100663836);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000225C File Offset: 0x0000045C
		public NotificationUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeMethodInfoPtr_CreateNotificationsPlayable_Public_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_IEnumerable_1_IMarker_PlayableDirector_0;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeMethodInfoPtr_CreateNotificationsPlayable_Public_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_IEnumerable_1_IMarker_TimelineAsset_0;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeMethodInfoPtr_CreateNotificationsPlayable_Private_Static_ScriptPlayable_1_TimeNotificationBehaviour_PlayableGraph_IEnumerable_1_IMarker_IPlayableAsset_PlayableDirector_0;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeMethodInfoPtr_TrackTypeSupportsNotifications_Public_Static_Boolean_Type_0;
	}
}
