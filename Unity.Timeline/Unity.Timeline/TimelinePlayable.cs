using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x02000042 RID: 66
	public class TimelinePlayable : PlayableBehaviour
	{
		// Token: 0x060003AD RID: 941 RVA: 0x000145C4 File Offset: 0x000127C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1136035, RefRangeEnd = 1136036, XrefRangeStart = 1136015, XrefRangeEnd = 1136035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScriptPlayable<TimelinePlayable> Create(PlayableGraph graph, IEnumerable<TrackAsset> tracks, GameObject go, bool autoRebalance, bool createOutputs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tracks);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref autoRebalance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createOutputs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelinePlayable.NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_TimelinePlayable_PlayableGraph_IEnumerable_1_TrackAsset_GameObject_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ScriptPlayable<TimelinePlayable>(intPtr);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00014668 File Offset: 0x00012868
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1136065, RefRangeEnd = 1136066, XrefRangeStart = 1136036, XrefRangeEnd = 1136065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Compile(PlayableGraph graph, Playable timelinePlayable, IEnumerable<TrackAsset> tracks, GameObject go, bool autoRebalance, bool createOutputs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timelinePlayable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tracks);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref autoRebalance;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createOutputs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelinePlayable.NativeMethodInfoPtr_Compile_Public_Void_PlayableGraph_Playable_IEnumerable_1_TrackAsset_GameObject_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00014728 File Offset: 0x00012928
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1136089, RefRangeEnd = 1136090, XrefRangeStart = 1136066, XrefRangeEnd = 1136089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileTrackList(PlayableGraph graph, Playable timelinePlayable, IEnumerable<TrackAsset> tracks, GameObject go, bool createOutputs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timelinePlayable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tracks);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createOutputs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelinePlayable.NativeMethodInfoPtr_CompileTrackList_Private_Void_PlayableGraph_Playable_IEnumerable_1_TrackAsset_GameObject_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x000147D4 File Offset: 0x000129D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1136160, RefRangeEnd = 1136161, XrefRangeStart = 1136090, XrefRangeEnd = 1136160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateTrackOutput(PlayableGraph graph, TrackAsset track, GameObject go, Playable playable, int port)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(track);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playable;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelinePlayable.NativeMethodInfoPtr_CreateTrackOutput_Private_Void_PlayableGraph_TrackAsset_GameObject_Playable_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00014880 File Offset: 0x00012A80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1136190, RefRangeEnd = 1136191, XrefRangeStart = 1136161, XrefRangeEnd = 1136190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EvaluateWeightsForAnimationPlayableOutput(TrackAsset track, AnimationPlayableOutput animOutput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref animOutput;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelinePlayable.NativeMethodInfoPtr_EvaluateWeightsForAnimationPlayableOutput_Private_Void_TrackAsset_AnimationPlayableOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000148EC File Offset: 0x00012AEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1136238, RefRangeEnd = 1136240, XrefRangeStart = 1136191, XrefRangeEnd = 1136238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Playable CreateTrackPlayable(PlayableGraph graph, Playable timelinePlayable, TrackAsset track, GameObject go, bool createOutputs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timelinePlayable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(track);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createOutputs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelinePlayable.NativeMethodInfoPtr_CreateTrackPlayable_Private_Playable_PlayableGraph_Playable_TrackAsset_GameObject_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x000149A4 File Offset: 0x00012BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136240, XrefRangeEnd = 1136241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimelinePlayable.NativeMethodInfoPtr_PrepareFrame_Public_Virtual_Void_Playable_FrameData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00014A18 File Offset: 0x00012C18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1136310, RefRangeEnd = 1136311, XrefRangeStart = 1136241, XrefRangeEnd = 1136310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Evaluate(Playable playable, FrameData frameData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playable;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelinePlayable.NativeMethodInfoPtr_Evaluate_Private_Void_Playable_FrameData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00014A80 File Offset: 0x00012C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136311, XrefRangeEnd = 1136314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CacheTrack(TrackAsset track, Playable playable, int port, Playable parent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref port;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelinePlayable.NativeMethodInfoPtr_CacheTrack_Private_Void_TrackAsset_Playable_Int32_Playable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00014B14 File Offset: 0x00012D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136314, XrefRangeEnd = 1136344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelinePlayable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelinePlayable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00014B60 File Offset: 0x00012D60
		// Note: this type is marked as 'beforefieldinit'.
		static TimelinePlayable()
		{
			Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TimelinePlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr);
			TimelinePlayable.NativeFieldInfoPtr_m_IntervalTree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, "m_IntervalTree");
			TimelinePlayable.NativeFieldInfoPtr_m_ActiveClips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, "m_ActiveClips");
			TimelinePlayable.NativeFieldInfoPtr_m_CurrentListOfActiveClips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, "m_CurrentListOfActiveClips");
			TimelinePlayable.NativeFieldInfoPtr_m_ActiveBit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, "m_ActiveBit");
			TimelinePlayable.NativeFieldInfoPtr_m_EvaluateCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, "m_EvaluateCallbacks");
			TimelinePlayable.NativeFieldInfoPtr_m_PlayableCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, "m_PlayableCache");
			TimelinePlayable.NativeFieldInfoPtr_muteAudioScrubbing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, "muteAudioScrubbing");
			TimelinePlayable.NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_TimelinePlayable_PlayableGraph_IEnumerable_1_TrackAsset_GameObject_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, 100663806);
			TimelinePlayable.NativeMethodInfoPtr_Compile_Public_Void_PlayableGraph_Playable_IEnumerable_1_TrackAsset_GameObject_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, 100663807);
			TimelinePlayable.NativeMethodInfoPtr_CompileTrackList_Private_Void_PlayableGraph_Playable_IEnumerable_1_TrackAsset_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, 100663808);
			TimelinePlayable.NativeMethodInfoPtr_CreateTrackOutput_Private_Void_PlayableGraph_TrackAsset_GameObject_Playable_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, 100663809);
			TimelinePlayable.NativeMethodInfoPtr_EvaluateWeightsForAnimationPlayableOutput_Private_Void_TrackAsset_AnimationPlayableOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, 100663810);
			TimelinePlayable.NativeMethodInfoPtr_CreateTrackPlayable_Private_Playable_PlayableGraph_Playable_TrackAsset_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, 100663811);
			TimelinePlayable.NativeMethodInfoPtr_PrepareFrame_Public_Virtual_Void_Playable_FrameData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, 100663812);
			TimelinePlayable.NativeMethodInfoPtr_Evaluate_Private_Void_Playable_FrameData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, 100663813);
			TimelinePlayable.NativeMethodInfoPtr_CacheTrack_Private_Void_TrackAsset_Playable_Int32_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, 100663814);
			TimelinePlayable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelinePlayable>.NativeClassPtr, 100663815);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0001365C File Offset: 0x0001185C
		public TimelinePlayable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00014CE4 File Offset: 0x00012EE4
		// (set) Token: 0x060003BA RID: 954 RVA: 0x00014D18 File Offset: 0x00012F18
		public unsafe IntervalTree<RuntimeElement> m_IntervalTree
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_IntervalTree);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IntervalTree<RuntimeElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_IntervalTree), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00014D40 File Offset: 0x00012F40
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00014D74 File Offset: 0x00012F74
		public unsafe List<RuntimeElement> m_ActiveClips
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_ActiveClips);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RuntimeElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_ActiveClips), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00014D9C File Offset: 0x00012F9C
		// (set) Token: 0x060003BE RID: 958 RVA: 0x00014DD0 File Offset: 0x00012FD0
		public unsafe List<RuntimeElement> m_CurrentListOfActiveClips
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_CurrentListOfActiveClips);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RuntimeElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_CurrentListOfActiveClips), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00014DF8 File Offset: 0x00012FF8
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00014E20 File Offset: 0x00013020
		public unsafe int m_ActiveBit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_ActiveBit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_ActiveBit)) = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00014E44 File Offset: 0x00013044
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00014E78 File Offset: 0x00013078
		public unsafe List<ITimelineEvaluateCallback> m_EvaluateCallbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_EvaluateCallbacks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ITimelineEvaluateCallback>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_EvaluateCallbacks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00014EA0 File Offset: 0x000130A0
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x00014ED4 File Offset: 0x000130D4
		public unsafe Dictionary<TrackAsset, Playable> m_PlayableCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_PlayableCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TrackAsset, Playable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelinePlayable.NativeFieldInfoPtr_m_PlayableCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00014EFC File Offset: 0x000130FC
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00014F1A File Offset: 0x0001311A
		public unsafe static bool muteAudioScrubbing
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TimelinePlayable.NativeFieldInfoPtr_muteAudioScrubbing, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimelinePlayable.NativeFieldInfoPtr_muteAudioScrubbing, (void*)(&value));
			}
		}

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeFieldInfoPtr_m_IntervalTree;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveClips;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentListOfActiveClips;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveBit;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeFieldInfoPtr_m_EvaluateCallbacks;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeFieldInfoPtr_m_PlayableCache;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeFieldInfoPtr_muteAudioScrubbing;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ScriptPlayable_1_TimelinePlayable_PlayableGraph_IEnumerable_1_TrackAsset_GameObject_Boolean_Boolean_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_Compile_Public_Void_PlayableGraph_Playable_IEnumerable_1_TrackAsset_GameObject_Boolean_Boolean_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_CompileTrackList_Private_Void_PlayableGraph_Playable_IEnumerable_1_TrackAsset_GameObject_Boolean_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_CreateTrackOutput_Private_Void_PlayableGraph_TrackAsset_GameObject_Playable_Int32_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateWeightsForAnimationPlayableOutput_Private_Void_TrackAsset_AnimationPlayableOutput_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_CreateTrackPlayable_Private_Playable_PlayableGraph_Playable_TrackAsset_GameObject_Boolean_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_PrepareFrame_Public_Virtual_Void_Playable_FrameData_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_Evaluate_Private_Void_Playable_FrameData_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_CacheTrack_Private_Void_TrackAsset_Playable_Int32_Playable_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
