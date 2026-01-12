using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class TimelineAsset : PlayableAsset
	{
		// Token: 0x0600017F RID: 383 RVA: 0x00009640 File Offset: 0x00007840
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpgradeToLatestVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_UpgradeToLatestVersion_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00009684 File Offset: 0x00007884
		public unsafe TimelineAsset.EditorSettings editorSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_get_editorSettings_Public_get_EditorSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineAsset.EditorSettings>(intPtr3) : null;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000181 RID: 385 RVA: 0x000096DC File Offset: 0x000078DC
		public unsafe override double duration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133329, XrefRangeEnd = 1133330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimelineAsset.NativeMethodInfoPtr_get_duration_Public_Virtual_get_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00009738 File Offset: 0x00007938
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00009788 File Offset: 0x00007988
		public unsafe double fixedDuration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133330, XrefRangeEnd = 1133343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_get_fixedDuration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133343, XrefRangeEnd = 1133347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_set_fixedDuration_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000184 RID: 388 RVA: 0x000097DC File Offset: 0x000079DC
		// (set) Token: 0x06000185 RID: 389 RVA: 0x0000982C File Offset: 0x00007A2C
		public unsafe TimelineAsset.DurationMode durationMode
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_get_durationMode_Public_get_DurationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_set_durationMode_Public_set_Void_DurationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00009880 File Offset: 0x00007A80
		public unsafe override IEnumerable<PlayableBinding> outputs
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133347, XrefRangeEnd = 1133353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimelineAsset.NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<PlayableBinding>>(intPtr3) : null;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000187 RID: 391 RVA: 0x000098E4 File Offset: 0x00007AE4
		public unsafe virtual ClipCaps clipCaps
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133353, XrefRangeEnd = 1133372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_get_clipCaps_Public_Virtual_Final_New_get_ClipCaps_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00009934 File Offset: 0x00007B34
		public unsafe int outputTrackCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133372, XrefRangeEnd = 1133373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_get_outputTrackCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00009984 File Offset: 0x00007B84
		public unsafe int rootTrackCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133373, XrefRangeEnd = 1133375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_get_rootTrackCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000099D4 File Offset: 0x00007BD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133375, XrefRangeEnd = 1133377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00009A18 File Offset: 0x00007C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133377, XrefRangeEnd = 1133382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackAsset GetRootTrack(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_GetRootTrack_Public_TrackAsset_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr3) : null;
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00009A80 File Offset: 0x00007C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133382, XrefRangeEnd = 1133383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<TrackAsset> GetRootTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_GetRootTracks_Public_IEnumerable_1_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TrackAsset>>(intPtr3) : null;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00009AD8 File Offset: 0x00007CD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133383, XrefRangeEnd = 1133384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackAsset GetOutputTrack(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_GetOutputTrack_Public_TrackAsset_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr3) : null;
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00009B40 File Offset: 0x00007D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133384, XrefRangeEnd = 1133385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<TrackAsset> GetOutputTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_GetOutputTracks_Public_IEnumerable_1_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TrackAsset>>(intPtr3) : null;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00009B98 File Offset: 0x00007D98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1133395, RefRangeEnd = 1133398, XrefRangeStart = 1133385, XrefRangeEnd = 1133395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double GetValidFrameRate(double frameRate)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_GetValidFrameRate_Private_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00009BEC File Offset: 0x00007DEC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1133443, RefRangeEnd = 1133448, XrefRangeStart = 1133398, XrefRangeEnd = 1133443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateRootTrackCache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_UpdateRootTrackCache_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00009C30 File Offset: 0x00007E30
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1133476, RefRangeEnd = 1133482, XrefRangeStart = 1133448, XrefRangeEnd = 1133476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateOutputTrackCache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_UpdateOutputTrackCache_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00009C74 File Offset: 0x00007E74
		public unsafe Il2CppReferenceArray<TrackAsset> flattenedTracks
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1133503, RefRangeEnd = 1133505, XrefRangeStart = 1133482, XrefRangeEnd = 1133503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_get_flattenedTracks_Internal_get_Il2CppReferenceArray_1_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TrackAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00009CCC File Offset: 0x00007ECC
		public unsafe MarkerTrack markerTrack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_get_markerTrack_Public_get_MarkerTrack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MarkerTrack>(intPtr3) : null;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00009D24 File Offset: 0x00007F24
		public unsafe List<ScriptableObject> trackObjects
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_get_trackObjects_Internal_get_List_1_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ScriptableObject>>(intPtr3) : null;
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00009D7C File Offset: 0x00007F7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133505, XrefRangeEnd = 1133513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddTrackInternal(TrackAsset track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_AddTrackInternal_Internal_Void_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00009DD8 File Offset: 0x00007FD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133513, XrefRangeEnd = 1133532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveTrack(TrackAsset track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_RemoveTrack_Internal_Void_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00009E34 File Offset: 0x00008034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133532, XrefRangeEnd = 1133558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Playable CreatePlayable(PlayableGraph graph, GameObject go)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimelineAsset.NativeMethodInfoPtr_CreatePlayable_Public_Virtual_Playable_PlayableGraph_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00009EBC File Offset: 0x000080BC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 142553, RefRangeEnd = 142561, XrefRangeStart = 142553, XrefRangeEnd = 142561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00009F00 File Offset: 0x00008100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133558, XrefRangeEnd = 1133561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00009F44 File Offset: 0x00008144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133561, XrefRangeEnd = 1133581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __internalAwake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr___internalAwake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00009F88 File Offset: 0x00008188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133581, XrefRangeEnd = 1133600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GatherProperties(PlayableDirector director, IPropertyCollector driver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(driver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_GatherProperties_Public_Virtual_Final_New_Void_PlayableDirector_IPropertyCollector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00009FFC File Offset: 0x000081FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133600, XrefRangeEnd = 1133616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateMarkerTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_CreateMarkerTrack_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000A040 File Offset: 0x00008240
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1133619, RefRangeEnd = 1133620, XrefRangeStart = 1133616, XrefRangeEnd = 1133619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Invalidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_Invalidate_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000A084 File Offset: 0x00008284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133620, XrefRangeEnd = 1133627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFixedDurationWithItemsDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_UpdateFixedDurationWithItemsDuration_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000A0C8 File Offset: 0x000082C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1133652, RefRangeEnd = 1133653, XrefRangeStart = 1133627, XrefRangeEnd = 1133652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiscreteTime CalculateItemsDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_CalculateItemsDuration_Private_DiscreteTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000A118 File Offset: 0x00008318
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1133680, RefRangeEnd = 1133682, XrefRangeStart = 1133653, XrefRangeEnd = 1133680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddSubTracksRecursive(TrackAsset track, ref List<TrackAsset> allTracks)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(allTracks);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_AddSubTracksRecursive_Private_Static_Void_TrackAsset_byref_List_1_TrackAsset_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			allTracks = ((intPtr4 == 0) ? null : new List(intPtr4));
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000A19C File Offset: 0x0000839C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1133737, RefRangeEnd = 1133740, XrefRangeStart = 1133682, XrefRangeEnd = 1133737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackAsset CreateTrack(Type type, TrackAsset parent, string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_CreateTrack_Public_TrackAsset_Type_TrackAsset_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr3) : null;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000A23C File Offset: 0x0000843C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133740, XrefRangeEnd = 1133747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T CreateTrack<T>(TrackAsset parent, string trackName) where T : TrackAsset, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(trackName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.MethodInfoStoreGeneric_CreateTrack_Public_T_TrackAsset_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000A2B8 File Offset: 0x000084B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133747, XrefRangeEnd = 1133754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T CreateTrack<T>(string trackName) where T : TrackAsset, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(trackName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.MethodInfoStoreGeneric_CreateTrack_Public_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000A31C File Offset: 0x0000851C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133754, XrefRangeEnd = 1133761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T CreateTrack<T>() where T : TrackAsset, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.MethodInfoStoreGeneric_CreateTrack_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000A36C File Offset: 0x0000856C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1133800, RefRangeEnd = 1133801, XrefRangeStart = 1133761, XrefRangeEnd = 1133800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeleteClip(TimelineClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_DeleteClip_Public_Boolean_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000A3D4 File Offset: 0x000085D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1133901, RefRangeEnd = 1133902, XrefRangeStart = 1133801, XrefRangeEnd = 1133901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeleteTrack(TrackAsset track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_DeleteTrack_Public_Boolean_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000A43C File Offset: 0x0000863C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133902, XrefRangeEnd = 1133927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveLastTrackBefore(TrackAsset asset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_MoveLastTrackBefore_Internal_Void_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000A498 File Offset: 0x00008698
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1133971, RefRangeEnd = 1133972, XrefRangeStart = 1133927, XrefRangeEnd = 1133971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackAsset AllocateTrack(TrackAsset trackAssetParent, string trackName, Type trackType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trackAssetParent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(trackName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(trackType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_AllocateTrack_Private_TrackAsset_TrackAsset_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr3) : null;
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000A538 File Offset: 0x00008738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133972, XrefRangeEnd = 1133988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeleteRecordedAnimation(TrackAsset track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_DeleteRecordedAnimation_Private_Void_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000A594 File Offset: 0x00008794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133988, XrefRangeEnd = 1134004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeleteRecordedAnimation(TimelineClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr_DeleteRecordedAnimation_Private_Void_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000A5F0 File Offset: 0x000087F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134004, XrefRangeEnd = 1134015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineAsset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000A63C File Offset: 0x0000883C
		// Note: this type is marked as 'beforefieldinit'.
		static TimelineAsset()
		{
			Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TimelineAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr);
			TimelineAsset.NativeFieldInfoPtr_k_LatestVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "k_LatestVersion");
			TimelineAsset.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "m_Version");
			TimelineAsset.NativeFieldInfoPtr_m_Tracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "m_Tracks");
			TimelineAsset.NativeFieldInfoPtr_m_FixedDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "m_FixedDuration");
			TimelineAsset.NativeFieldInfoPtr_m_CacheOutputTracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "m_CacheOutputTracks");
			TimelineAsset.NativeFieldInfoPtr_m_CacheRootTracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "m_CacheRootTracks");
			TimelineAsset.NativeFieldInfoPtr_m_CacheFlattenedTracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "m_CacheFlattenedTracks");
			TimelineAsset.NativeFieldInfoPtr_m_EditorSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "m_EditorSettings");
			TimelineAsset.NativeFieldInfoPtr_m_DurationMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "m_DurationMode");
			TimelineAsset.NativeFieldInfoPtr_m_MarkerTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "m_MarkerTrack");
			TimelineAsset.NativeMethodInfoPtr_UpgradeToLatestVersion_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663503);
			TimelineAsset.NativeMethodInfoPtr_get_editorSettings_Public_get_EditorSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663504);
			TimelineAsset.NativeMethodInfoPtr_get_duration_Public_Virtual_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663505);
			TimelineAsset.NativeMethodInfoPtr_get_fixedDuration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663506);
			TimelineAsset.NativeMethodInfoPtr_set_fixedDuration_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663507);
			TimelineAsset.NativeMethodInfoPtr_get_durationMode_Public_get_DurationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663508);
			TimelineAsset.NativeMethodInfoPtr_set_durationMode_Public_set_Void_DurationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663509);
			TimelineAsset.NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663510);
			TimelineAsset.NativeMethodInfoPtr_get_clipCaps_Public_Virtual_Final_New_get_ClipCaps_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663511);
			TimelineAsset.NativeMethodInfoPtr_get_outputTrackCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663512);
			TimelineAsset.NativeMethodInfoPtr_get_rootTrackCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663513);
			TimelineAsset.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663514);
			TimelineAsset.NativeMethodInfoPtr_GetRootTrack_Public_TrackAsset_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663515);
			TimelineAsset.NativeMethodInfoPtr_GetRootTracks_Public_IEnumerable_1_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663516);
			TimelineAsset.NativeMethodInfoPtr_GetOutputTrack_Public_TrackAsset_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663517);
			TimelineAsset.NativeMethodInfoPtr_GetOutputTracks_Public_IEnumerable_1_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663518);
			TimelineAsset.NativeMethodInfoPtr_GetValidFrameRate_Private_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663519);
			TimelineAsset.NativeMethodInfoPtr_UpdateRootTrackCache_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663520);
			TimelineAsset.NativeMethodInfoPtr_UpdateOutputTrackCache_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663521);
			TimelineAsset.NativeMethodInfoPtr_get_flattenedTracks_Internal_get_Il2CppReferenceArray_1_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663522);
			TimelineAsset.NativeMethodInfoPtr_get_markerTrack_Public_get_MarkerTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663523);
			TimelineAsset.NativeMethodInfoPtr_get_trackObjects_Internal_get_List_1_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663524);
			TimelineAsset.NativeMethodInfoPtr_AddTrackInternal_Internal_Void_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663525);
			TimelineAsset.NativeMethodInfoPtr_RemoveTrack_Internal_Void_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663526);
			TimelineAsset.NativeMethodInfoPtr_CreatePlayable_Public_Virtual_Playable_PlayableGraph_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663527);
			TimelineAsset.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663528);
			TimelineAsset.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663529);
			TimelineAsset.NativeMethodInfoPtr___internalAwake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663530);
			TimelineAsset.NativeMethodInfoPtr_GatherProperties_Public_Virtual_Final_New_Void_PlayableDirector_IPropertyCollector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663531);
			TimelineAsset.NativeMethodInfoPtr_CreateMarkerTrack_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663532);
			TimelineAsset.NativeMethodInfoPtr_Invalidate_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663533);
			TimelineAsset.NativeMethodInfoPtr_UpdateFixedDurationWithItemsDuration_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663534);
			TimelineAsset.NativeMethodInfoPtr_CalculateItemsDuration_Private_DiscreteTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663535);
			TimelineAsset.NativeMethodInfoPtr_AddSubTracksRecursive_Private_Static_Void_TrackAsset_byref_List_1_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663536);
			TimelineAsset.NativeMethodInfoPtr_CreateTrack_Public_TrackAsset_Type_TrackAsset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663537);
			TimelineAsset.NativeMethodInfoPtr_CreateTrack_Public_T_TrackAsset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663538);
			TimelineAsset.NativeMethodInfoPtr_CreateTrack_Public_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663539);
			TimelineAsset.NativeMethodInfoPtr_CreateTrack_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663540);
			TimelineAsset.NativeMethodInfoPtr_DeleteClip_Public_Boolean_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663541);
			TimelineAsset.NativeMethodInfoPtr_DeleteTrack_Public_Boolean_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663542);
			TimelineAsset.NativeMethodInfoPtr_MoveLastTrackBefore_Internal_Void_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663543);
			TimelineAsset.NativeMethodInfoPtr_AllocateTrack_Private_TrackAsset_TrackAsset_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663544);
			TimelineAsset.NativeMethodInfoPtr_DeleteRecordedAnimation_Private_Void_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663545);
			TimelineAsset.NativeMethodInfoPtr_DeleteRecordedAnimation_Private_Void_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663546);
			TimelineAsset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, 100663547);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000033A0 File Offset: 0x000015A0
		public TimelineAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000AAB8 File Offset: 0x00008CB8
		// (set) Token: 0x060001AF RID: 431 RVA: 0x0000AAD6 File Offset: 0x00008CD6
		public unsafe static int k_LatestVersion
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TimelineAsset.NativeFieldInfoPtr_k_LatestVersion, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimelineAsset.NativeFieldInfoPtr_k_LatestVersion, (void*)(&value));
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000AAE8 File Offset: 0x00008CE8
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x0000AB10 File Offset: 0x00008D10
		public unsafe int m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_Version)) = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000AB34 File Offset: 0x00008D34
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x0000AB68 File Offset: 0x00008D68
		public unsafe List<ScriptableObject> m_Tracks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_Tracks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ScriptableObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_Tracks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000AB90 File Offset: 0x00008D90
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x0000ABB8 File Offset: 0x00008DB8
		public unsafe double m_FixedDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_FixedDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_FixedDuration)) = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0000ABDC File Offset: 0x00008DDC
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x0000AC10 File Offset: 0x00008E10
		public unsafe Il2CppReferenceArray<TrackAsset> m_CacheOutputTracks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_CacheOutputTracks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TrackAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_CacheOutputTracks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x0000AC38 File Offset: 0x00008E38
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x0000AC6C File Offset: 0x00008E6C
		public unsafe List<TrackAsset> m_CacheRootTracks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_CacheRootTracks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TrackAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_CacheRootTracks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060001BA RID: 442 RVA: 0x0000AC94 File Offset: 0x00008E94
		// (set) Token: 0x060001BB RID: 443 RVA: 0x0000ACC8 File Offset: 0x00008EC8
		public unsafe Il2CppReferenceArray<TrackAsset> m_CacheFlattenedTracks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_CacheFlattenedTracks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TrackAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_CacheFlattenedTracks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060001BC RID: 444 RVA: 0x0000ACF0 File Offset: 0x00008EF0
		// (set) Token: 0x060001BD RID: 445 RVA: 0x0000AD24 File Offset: 0x00008F24
		public unsafe TimelineAsset.EditorSettings m_EditorSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_EditorSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimelineAsset.EditorSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_EditorSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0000AD4C File Offset: 0x00008F4C
		// (set) Token: 0x060001BF RID: 447 RVA: 0x0000AD74 File Offset: 0x00008F74
		public unsafe TimelineAsset.DurationMode m_DurationMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_DurationMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_DurationMode)) = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000AD98 File Offset: 0x00008F98
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x0000ADCC File Offset: 0x00008FCC
		public unsafe MarkerTrack m_MarkerTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_MarkerTrack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MarkerTrack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.NativeFieldInfoPtr_m_MarkerTrack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeFieldInfoPtr_k_LatestVersion;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeFieldInfoPtr_m_Tracks;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeFieldInfoPtr_m_FixedDuration;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeFieldInfoPtr_m_CacheOutputTracks;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeFieldInfoPtr_m_CacheRootTracks;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeFieldInfoPtr_m_CacheFlattenedTracks;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeFieldInfoPtr_m_EditorSettings;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeFieldInfoPtr_m_DurationMode;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeFieldInfoPtr_m_MarkerTrack;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeToLatestVersion_Private_Void_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_get_editorSettings_Public_get_EditorSettings_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_get_duration_Public_Virtual_get_Double_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedDuration_Public_get_Double_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_set_fixedDuration_Public_set_Void_Double_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_get_durationMode_Public_get_DurationMode_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_set_durationMode_Public_set_Void_DurationMode_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_get_clipCaps_Public_Virtual_Final_New_get_ClipCaps_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_get_outputTrackCount_Public_get_Int32_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_get_rootTrackCount_Public_get_Int32_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_GetRootTrack_Public_TrackAsset_Int32_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_GetRootTracks_Public_IEnumerable_1_TrackAsset_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_GetOutputTrack_Public_TrackAsset_Int32_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_GetOutputTracks_Public_IEnumerable_1_TrackAsset_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_GetValidFrameRate_Private_Static_Double_Double_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRootTrackCache_Private_Void_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_UpdateOutputTrackCache_Private_Void_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_get_flattenedTracks_Internal_get_Il2CppReferenceArray_1_TrackAsset_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_get_markerTrack_Public_get_MarkerTrack_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_get_trackObjects_Internal_get_List_1_ScriptableObject_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr_AddTrackInternal_Internal_Void_TrackAsset_0;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_RemoveTrack_Internal_Void_TrackAsset_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_CreatePlayable_Public_Virtual_Playable_PlayableGraph_GameObject_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr___internalAwake_Private_Void_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_GatherProperties_Public_Virtual_Final_New_Void_PlayableDirector_IPropertyCollector_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_CreateMarkerTrack_Public_Void_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_Invalidate_Internal_Void_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFixedDurationWithItemsDuration_Internal_Void_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_CalculateItemsDuration_Private_DiscreteTime_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_AddSubTracksRecursive_Private_Static_Void_TrackAsset_byref_List_1_TrackAsset_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_CreateTrack_Public_TrackAsset_Type_TrackAsset_String_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_CreateTrack_Public_T_TrackAsset_String_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_CreateTrack_Public_T_String_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_CreateTrack_Public_T_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_DeleteClip_Public_Boolean_TimelineClip_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_DeleteTrack_Public_Boolean_TrackAsset_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_MoveLastTrackBefore_Internal_Void_TrackAsset_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_AllocateTrack_Private_TrackAsset_TrackAsset_String_Type_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_DeleteRecordedAnimation_Private_Void_TrackAsset_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_DeleteRecordedAnimation_Private_Void_TimelineClip_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000015 RID: 21
		public enum DurationMode
		{
			// Token: 0x04000177 RID: 375
			BasedOnClips,
			// Token: 0x04000178 RID: 376
			FixedLength
		}

		// Token: 0x02000016 RID: 22
		[Serializable]
		public class EditorSettings : Object
		{
			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000ADF4 File Offset: 0x00008FF4
			// (set) Token: 0x060001C3 RID: 451 RVA: 0x0000AE44 File Offset: 0x00009044
			public unsafe double frameRate
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.EditorSettings.NativeMethodInfoPtr_get_frameRate_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133262, XrefRangeEnd = 1133263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.EditorSettings.NativeMethodInfoPtr_set_frameRate_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060001C4 RID: 452 RVA: 0x0000AE98 File Offset: 0x00009098
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133263, XrefRangeEnd = 1133268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EditorSettings()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset.EditorSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001C5 RID: 453 RVA: 0x0000AEE4 File Offset: 0x000090E4
			// Note: this type is marked as 'beforefieldinit'.
			static EditorSettings()
			{
				Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "EditorSettings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr);
				TimelineAsset.EditorSettings.NativeFieldInfoPtr_kMinFrameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr, "kMinFrameRate");
				TimelineAsset.EditorSettings.NativeFieldInfoPtr_kMaxFrameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr, "kMaxFrameRate");
				TimelineAsset.EditorSettings.NativeFieldInfoPtr_kDefaultFrameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr, "kDefaultFrameRate");
				TimelineAsset.EditorSettings.NativeFieldInfoPtr_m_Framerate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr, "m_Framerate");
				TimelineAsset.EditorSettings.NativeFieldInfoPtr_m_ScenePreview = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr, "m_ScenePreview");
				TimelineAsset.EditorSettings.NativeMethodInfoPtr_get_frameRate_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr, 100663548);
				TimelineAsset.EditorSettings.NativeMethodInfoPtr_set_frameRate_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr, 100663549);
				TimelineAsset.EditorSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset.EditorSettings>.NativeClassPtr, 100663550);
			}

			// Token: 0x060001C6 RID: 454 RVA: 0x0000225C File Offset: 0x0000045C
			public EditorSettings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000AFB0 File Offset: 0x000091B0
			// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000AFCE File Offset: 0x000091CE
			public unsafe static double kMinFrameRate
			{
				get
				{
					double num;
					IL2CPP.il2cpp_field_static_get_value(TimelineAsset.EditorSettings.NativeFieldInfoPtr_kMinFrameRate, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TimelineAsset.EditorSettings.NativeFieldInfoPtr_kMinFrameRate, (void*)(&value));
				}
			}

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000AFE0 File Offset: 0x000091E0
			// (set) Token: 0x060001CA RID: 458 RVA: 0x0000AFFE File Offset: 0x000091FE
			public unsafe static double kMaxFrameRate
			{
				get
				{
					double num;
					IL2CPP.il2cpp_field_static_get_value(TimelineAsset.EditorSettings.NativeFieldInfoPtr_kMaxFrameRate, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TimelineAsset.EditorSettings.NativeFieldInfoPtr_kMaxFrameRate, (void*)(&value));
				}
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x060001CB RID: 459 RVA: 0x0000B010 File Offset: 0x00009210
			// (set) Token: 0x060001CC RID: 460 RVA: 0x0000B02E File Offset: 0x0000922E
			public unsafe static double kDefaultFrameRate
			{
				get
				{
					double num;
					IL2CPP.il2cpp_field_static_get_value(TimelineAsset.EditorSettings.NativeFieldInfoPtr_kDefaultFrameRate, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TimelineAsset.EditorSettings.NativeFieldInfoPtr_kDefaultFrameRate, (void*)(&value));
				}
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x060001CD RID: 461 RVA: 0x0000B040 File Offset: 0x00009240
			// (set) Token: 0x060001CE RID: 462 RVA: 0x0000B068 File Offset: 0x00009268
			public unsafe double m_Framerate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.EditorSettings.NativeFieldInfoPtr_m_Framerate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.EditorSettings.NativeFieldInfoPtr_m_Framerate)) = value;
				}
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x060001CF RID: 463 RVA: 0x0000B08C File Offset: 0x0000928C
			// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000B0B4 File Offset: 0x000092B4
			public unsafe bool m_ScenePreview
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.EditorSettings.NativeFieldInfoPtr_m_ScenePreview);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset.EditorSettings.NativeFieldInfoPtr_m_ScenePreview)) = value;
				}
			}

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeFieldInfoPtr_kMinFrameRate;

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeFieldInfoPtr_kMaxFrameRate;

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeFieldInfoPtr_kDefaultFrameRate;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeFieldInfoPtr_m_Framerate;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeFieldInfoPtr_m_ScenePreview;

			// Token: 0x0400017E RID: 382
			private static readonly IntPtr NativeMethodInfoPtr_get_frameRate_Public_get_Double_0;

			// Token: 0x0400017F RID: 383
			private static readonly IntPtr NativeMethodInfoPtr_set_frameRate_Public_set_Void_Double_0;

			// Token: 0x04000180 RID: 384
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000017 RID: 23
		[ObfuscatedName("UnityEngine.Timeline.TimelineAsset/<get_outputs>d__27")]
		public sealed class _get_outputs_d__27 : Object
		{
			// Token: 0x060001D1 RID: 465 RVA: 0x0000B0D8 File Offset: 0x000092D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _get_outputs_d__27(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001D2 RID: 466 RVA: 0x0000B138 File Offset: 0x00009338
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133268, XrefRangeEnd = 1133278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001D3 RID: 467 RVA: 0x0000B17C File Offset: 0x0000937C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133278, XrefRangeEnd = 1133312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x0000B1CC File Offset: 0x000093CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133312, XrefRangeEnd = 1133315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001D5 RID: 469 RVA: 0x0000B210 File Offset: 0x00009410
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133315, XrefRangeEnd = 1133318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000B254 File Offset: 0x00009454
			public unsafe PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Playables_PlayableBinding__get_Current_Private_Virtual_Final_New_get_PlayableBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new PlayableBinding(intPtr);
				}
			}

			// Token: 0x060001D7 RID: 471 RVA: 0x0000B2A0 File Offset: 0x000094A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133318, XrefRangeEnd = 1133324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000B2E4 File Offset: 0x000094E4
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133324, XrefRangeEnd = 1133327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060001D9 RID: 473 RVA: 0x0000B33C File Offset: 0x0000953C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133327, XrefRangeEnd = 1133329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<PlayableBinding> System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_PlayableBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<PlayableBinding>>(intPtr3) : null;
			}

			// Token: 0x060001DA RID: 474 RVA: 0x0000B394 File Offset: 0x00009594
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060001DB RID: 475 RVA: 0x0000B3EC File Offset: 0x000095EC
			// Note: this type is marked as 'beforefieldinit'.
			static _get_outputs_d__27()
			{
				Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr, "<get_outputs>d__27");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr);
				TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, "<>1__state");
				TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Private_PlayableBinding_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, "<>2__current");
				TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, "<>l__initialThreadId");
				TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Public_TimelineAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, "<>4__this");
				TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, "<>7__wrap1");
				TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, "<>7__wrap2");
				TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, 100663552);
				TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, 100663553);
				TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, 100663554);
				TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, 100663555);
				TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, 100663556);
				TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Playables_PlayableBinding__get_Current_Private_Virtual_Final_New_get_PlayableBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, 100663557);
				TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, 100663558);
				TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, 100663559);
				TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_PlayableBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, 100663560);
				TimelineAsset._get_outputs_d__27.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineAsset._get_outputs_d__27>.NativeClassPtr, 100663561);
			}

			// Token: 0x060001DC RID: 476 RVA: 0x0000225C File Offset: 0x0000045C
			public _get_outputs_d__27(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x060001DD RID: 477 RVA: 0x0000B558 File Offset: 0x00009758
			// (set) Token: 0x060001DE RID: 478 RVA: 0x0000B580 File Offset: 0x00009780
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x060001DF RID: 479 RVA: 0x0000B5A4 File Offset: 0x000097A4
			// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000B5D6 File Offset: 0x000097D6
			public PlayableBinding field_Private_PlayableBinding_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Private_PlayableBinding_0);
					return new PlayableBinding(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Private_PlayableBinding_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000B60C File Offset: 0x0000980C
			// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000B634 File Offset: 0x00009834
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000B658 File Offset: 0x00009858
			// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000B68C File Offset: 0x0000988C
			public unsafe TimelineAsset field_Public_TimelineAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Public_TimelineAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimelineAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr_field_Public_TimelineAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000B6B4 File Offset: 0x000098B4
			// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000B6E8 File Offset: 0x000098E8
			public unsafe IEnumerator<TrackAsset> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<TrackAsset>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000B710 File Offset: 0x00009910
			// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000B744 File Offset: 0x00009944
			public unsafe IEnumerator<PlayableBinding> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<PlayableBinding>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineAsset._get_outputs_d__27.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000181 RID: 385
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000182 RID: 386
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_PlayableBinding_0;

			// Token: 0x04000183 RID: 387
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000184 RID: 388
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TimelineAsset_0;

			// Token: 0x04000185 RID: 389
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x04000186 RID: 390
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x04000187 RID: 391
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000188 RID: 392
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000189 RID: 393
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400018A RID: 394
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0400018B RID: 395
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x0400018C RID: 396
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Playables_PlayableBinding__get_Current_Private_Virtual_Final_New_get_PlayableBinding_0;

			// Token: 0x0400018D RID: 397
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400018E RID: 398
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400018F RID: 399
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_PlayableBinding_0;

			// Token: 0x04000190 RID: 400
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000018 RID: 24
		private sealed class MethodInfoStoreGeneric_CreateTrack_Public_T_TrackAsset_String_0<T>
		{
			// Token: 0x04000191 RID: 401
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TimelineAsset.NativeMethodInfoPtr_CreateTrack_Public_T_TrackAsset_String_0, Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000019 RID: 25
		private sealed class MethodInfoStoreGeneric_CreateTrack_Public_T_String_0<T>
		{
			// Token: 0x04000192 RID: 402
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TimelineAsset.NativeMethodInfoPtr_CreateTrack_Public_T_String_0, Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001A RID: 26
		private sealed class MethodInfoStoreGeneric_CreateTrack_Public_T_0<T>
		{
			// Token: 0x04000193 RID: 403
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TimelineAsset.NativeMethodInfoPtr_CreateTrack_Public_T_0, Il2CppClassPointerStore<TimelineAsset>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
