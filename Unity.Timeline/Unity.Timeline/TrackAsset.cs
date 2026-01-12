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
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class TrackAsset : PlayableAsset
	{
		// Token: 0x060001EC RID: 492 RVA: 0x0000B868 File Offset: 0x00009A68
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeTrackSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_OnBeforeTrackSerialize_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000B8B8 File Offset: 0x00009AB8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterTrackDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_OnAfterTrackDeserialize_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000B908 File Offset: 0x00009B08
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnUpgradeFromVersion(int oldVersion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldVersion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_OnUpgradeFromVersion_Internal_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000B968 File Offset: 0x00009B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134086, XrefRangeEnd = 1134103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000B9AC File Offset: 0x00009BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134103, XrefRangeEnd = 1134127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000B9F0 File Offset: 0x00009BF0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpgradeToLatestVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_UpgradeToLatestVersion_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000BA34 File Offset: 0x00009C34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134127, XrefRangeEnd = 1134140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_OnClipPlayableCreate(Action<TimelineClip, GameObject, Playable> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_add_OnClipPlayableCreate_Internal_Static_add_Void_Action_3_TimelineClip_GameObject_Playable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000BA80 File Offset: 0x00009C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134140, XrefRangeEnd = 1134153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_OnClipPlayableCreate(Action<TimelineClip, GameObject, Playable> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_remove_OnClipPlayableCreate_Internal_Static_rem_Void_Action_3_TimelineClip_GameObject_Playable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000BACC File Offset: 0x00009CCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134153, XrefRangeEnd = 1134166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_OnTrackAnimationPlayableCreate(Action<TrackAsset, GameObject, Playable> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_add_OnTrackAnimationPlayableCreate_Internal_Static_add_Void_Action_3_TrackAsset_GameObject_Playable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000BB18 File Offset: 0x00009D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134166, XrefRangeEnd = 1134179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_OnTrackAnimationPlayableCreate(Action<TrackAsset, GameObject, Playable> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_remove_OnTrackAnimationPlayableCreate_Internal_Static_rem_Void_Action_3_TrackAsset_GameObject_Playable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000BB64 File Offset: 0x00009D64
		public unsafe double start
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134179, XrefRangeEnd = 1134186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_start_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000BBB4 File Offset: 0x00009DB4
		public unsafe double end
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1134193, RefRangeEnd = 1134194, XrefRangeStart = 1134186, XrefRangeEnd = 1134193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_end_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000BC04 File Offset: 0x00009E04
		public unsafe override double duration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134194, XrefRangeEnd = 1134201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_duration_Public_Virtual_Final_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000BC54 File Offset: 0x00009E54
		// (set) Token: 0x060001FA RID: 506 RVA: 0x0000BCA4 File Offset: 0x00009EA4
		public unsafe bool muted
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_muted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_set_muted_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000BCF8 File Offset: 0x00009EF8
		public unsafe bool mutedInHierarchy
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1134218, RefRangeEnd = 1134221, XrefRangeStart = 1134201, XrefRangeEnd = 1134218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_mutedInHierarchy_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000BD48 File Offset: 0x00009F48
		public unsafe TimelineAsset timelineAsset
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1134240, RefRangeEnd = 1134253, XrefRangeStart = 1134221, XrefRangeEnd = 1134240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_timelineAsset_Public_get_TimelineAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineAsset>(intPtr3) : null;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000BDA0 File Offset: 0x00009FA0
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000BDF8 File Offset: 0x00009FF8
		public unsafe PlayableAsset parent
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_parent_Public_get_PlayableAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayableAsset>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_set_parent_Internal_set_Void_PlayableAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000BE54 File Offset: 0x0000A054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134253, XrefRangeEnd = 1134254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<TimelineClip> GetClips()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetClips_Public_IEnumerable_1_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TimelineClip>>(intPtr3) : null;
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000BEAC File Offset: 0x0000A0AC
		public unsafe Il2CppReferenceArray<TimelineClip> clips
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 1134265, RefRangeEnd = 1134288, XrefRangeStart = 1134254, XrefRangeEnd = 1134265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_clips_Internal_get_Il2CppReferenceArray_1_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TimelineClip>>(intPtr3) : null;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000BF04 File Offset: 0x0000A104
		public unsafe virtual bool isEmpty
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134288, XrefRangeEnd = 1134290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_get_isEmpty_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000BF60 File Offset: 0x0000A160
		public unsafe bool hasClips
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134290, XrefRangeEnd = 1134291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_hasClips_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000BFB0 File Offset: 0x0000A1B0
		public unsafe virtual bool hasCurves
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1134295, RefRangeEnd = 1134299, XrefRangeStart = 1134291, XrefRangeEnd = 1134295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_hasCurves_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000C000 File Offset: 0x0000A200
		public unsafe bool isSubTrack
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1134308, RefRangeEnd = 1134316, XrefRangeStart = 1134299, XrefRangeEnd = 1134308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_isSubTrack_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000C050 File Offset: 0x0000A250
		public unsafe override IEnumerable<PlayableBinding> outputs
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134316, XrefRangeEnd = 1134322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<PlayableBinding>>(intPtr3) : null;
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000C0B4 File Offset: 0x0000A2B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134322, XrefRangeEnd = 1134323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<TrackAsset> GetChildTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetChildTracks_Public_IEnumerable_1_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<TrackAsset>>(intPtr3) : null;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000C10C File Offset: 0x0000A30C
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000C158 File Offset: 0x0000A358
		public unsafe string customPlayableTypename
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_customPlayableTypename_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_set_customPlayableTypename_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000C1B4 File Offset: 0x0000A3B4
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000C20C File Offset: 0x0000A40C
		public unsafe virtual AnimationClip curves
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_curves_Public_Virtual_Final_New_get_AnimationClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_set_curves_Internal_set_Void_AnimationClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000C268 File Offset: 0x0000A468
		public unsafe virtual string UnityEngine.Timeline.ICurvesOwner.defaultCurvesName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134323, XrefRangeEnd = 1134325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_defaultCurvesName_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000C2B4 File Offset: 0x0000A4B4
		public unsafe virtual Object UnityEngine.Timeline.ICurvesOwner.asset
		{
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_asset_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000C30C File Offset: 0x0000A50C
		public unsafe virtual Object UnityEngine.Timeline.ICurvesOwner.assetOwner
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134325, XrefRangeEnd = 1134326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_assetOwner_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000C364 File Offset: 0x0000A564
		public unsafe virtual TrackAsset UnityEngine.Timeline.ICurvesOwner.targetTrack
		{
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_targetTrack_Private_Virtual_Final_New_get_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr3) : null;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000C3BC File Offset: 0x0000A5BC
		public unsafe List<ScriptableObject> subTracksObjects
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_subTracksObjects_Internal_get_List_1_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ScriptableObject>>(intPtr3) : null;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000C414 File Offset: 0x0000A614
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000C464 File Offset: 0x0000A664
		public unsafe bool locked
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_locked_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_set_locked_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000C4B8 File Offset: 0x0000A6B8
		public unsafe bool lockedInHierarchy
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1134343, RefRangeEnd = 1134344, XrefRangeStart = 1134326, XrefRangeEnd = 1134343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_lockedInHierarchy_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000C508 File Offset: 0x0000A708
		public unsafe bool supportsNotifications
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1134375, RefRangeEnd = 1134379, XrefRangeStart = 1134344, XrefRangeEnd = 1134375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_get_supportsNotifications_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000C558 File Offset: 0x0000A758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134379, XrefRangeEnd = 1134394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __internalAwake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr___internalAwake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000C59C File Offset: 0x0000A79C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134394, XrefRangeEnd = 1134403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CreateCurves(string curvesClipName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(curvesClipName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreateCurves_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000C5F8 File Offset: 0x0000A7F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134403, XrefRangeEnd = 1134407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_CreateTrackMixer_Public_Virtual_New_Playable_PlayableGraph_GameObject_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000C690 File Offset: 0x0000A890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134407, XrefRangeEnd = 1134411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreatePlayable_Public_Virtual_Final_Playable_PlayableGraph_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000C70C File Offset: 0x0000A90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134411, XrefRangeEnd = 1134439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip CreateDefaultClip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreateDefaultClip_Public_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineClip>(intPtr3) : null;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000C764 File Offset: 0x0000A964
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1134444, RefRangeEnd = 1134446, XrefRangeStart = 1134439, XrefRangeEnd = 1134444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip CreateClip<T>() where T : ScriptableObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.MethodInfoStoreGeneric_CreateClip_Public_TimelineClip_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineClip>(intPtr3) : null;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000C7BC File Offset: 0x0000A9BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134446, XrefRangeEnd = 1134454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeleteClip(TimelineClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_DeleteClip_Public_Boolean_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000C824 File Offset: 0x0000AA24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1134455, RefRangeEnd = 1134456, XrefRangeStart = 1134454, XrefRangeEnd = 1134455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMarker CreateMarker(Type type, double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreateMarker_Public_IMarker_Type_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMarker>(intPtr3) : null;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000C8A4 File Offset: 0x0000AAA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134456, XrefRangeEnd = 1134462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T CreateMarker<T>(double time) where T : ScriptableObject
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.MethodInfoStoreGeneric_CreateMarker_Public_T_Double_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000C904 File Offset: 0x0000AB04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134462, XrefRangeEnd = 1134463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeleteMarker(IMarker marker)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(marker);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_DeleteMarker_Public_Boolean_IMarker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000C96C File Offset: 0x0000AB6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134463, XrefRangeEnd = 1134464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<IMarker> GetMarkers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetMarkers_Public_IEnumerable_1_IMarker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IMarker>>(intPtr3) : null;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000C9C4 File Offset: 0x0000ABC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134464, XrefRangeEnd = 1134466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetMarkerCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetMarkerCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000CA14 File Offset: 0x0000AC14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134466, XrefRangeEnd = 1134471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMarker GetMarker(int idx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetMarker_Public_IMarker_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMarker>(intPtr3) : null;
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000CA7C File Offset: 0x0000AC7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1134474, RefRangeEnd = 1134475, XrefRangeStart = 1134471, XrefRangeEnd = 1134474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip CreateClip(Type requestedType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestedType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreateClip_Internal_TimelineClip_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineClip>(intPtr3) : null;
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000CAEC File Offset: 0x0000ACEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134475, XrefRangeEnd = 1134477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip CreateAndAddNewClipOfType(Type requestedType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestedType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreateAndAddNewClipOfType_Internal_TimelineClip_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineClip>(intPtr3) : null;
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000CB5C File Offset: 0x0000AD5C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1134515, RefRangeEnd = 1134518, XrefRangeStart = 1134477, XrefRangeEnd = 1134515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip CreateClipOfType(Type requestedType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestedType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreateClipOfType_Internal_TimelineClip_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineClip>(intPtr3) : null;
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000CBCC File Offset: 0x0000ADCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134518, XrefRangeEnd = 1134564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip CreateClipFromPlayableAsset(IPlayableAsset asset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreateClipFromPlayableAsset_Internal_TimelineClip_IPlayableAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineClip>(intPtr3) : null;
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000CC3C File Offset: 0x0000AE3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1134585, RefRangeEnd = 1134587, XrefRangeStart = 1134564, XrefRangeEnd = 1134585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip CreateClipFromAsset(ScriptableObject playableAsset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(playableAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreateClipFromAsset_Private_TimelineClip_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineClip>(intPtr3) : null;
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000CCAC File Offset: 0x0000AEAC
		[CallerCount(0)]
		public unsafe IEnumerable<ScriptableObject> GetMarkersRaw()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetMarkersRaw_Internal_IEnumerable_1_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ScriptableObject>>(intPtr3) : null;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000CD04 File Offset: 0x0000AF04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134587, XrefRangeEnd = 1134589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearMarkers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_ClearMarkers_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000CD48 File Offset: 0x0000AF48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134589, XrefRangeEnd = 1134590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddMarker(ScriptableObject e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_AddMarker_Internal_Void_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000CDA4 File Offset: 0x0000AFA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134590, XrefRangeEnd = 1134592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DeleteMarkerRaw(ScriptableObject marker)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(marker);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_DeleteMarkerRaw_Internal_Boolean_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000CE0C File Offset: 0x0000B00C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1134619, RefRangeEnd = 1134621, XrefRangeStart = 1134592, XrefRangeEnd = 1134619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTimeRangeHash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetTimeRangeHash_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000CE5C File Offset: 0x0000B05C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1134628, RefRangeEnd = 1134634, XrefRangeStart = 1134621, XrefRangeEnd = 1134628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddClip(TimelineClip newClip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newClip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_AddClip_Internal_Void_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000CEB8 File Offset: 0x0000B0B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1134680, RefRangeEnd = 1134681, XrefRangeStart = 1134634, XrefRangeEnd = 1134680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Playable CreateNotificationsPlayable(PlayableGraph graph, Playable mixerPlayable, GameObject go, Playable timelinePlayable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mixerPlayable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timelinePlayable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreateNotificationsPlayable_Private_Playable_PlayableGraph_Playable_GameObject_Playable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000CF58 File Offset: 0x0000B158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1134716, RefRangeEnd = 1134717, XrefRangeStart = 1134681, XrefRangeEnd = 1134716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Playable CreatePlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, Playable timelinePlayable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tree);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timelinePlayable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreatePlayableGraph_Internal_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_Playable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000D000 File Offset: 0x0000B200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134717, XrefRangeEnd = 1134776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timelineClips);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tree);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_CompileClips_Internal_Virtual_New_Playable_PlayableGraph_GameObject_IList_1_TimelineClip_IntervalTree_1_RuntimeElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000D0B8 File Offset: 0x0000B2B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1134802, RefRangeEnd = 1134804, XrefRangeStart = 1134776, XrefRangeEnd = 1134802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GatherCompilableTracks(IList<TrackAsset> tracks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tracks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GatherCompilableTracks_Private_Void_IList_1_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000D114 File Offset: 0x0000B314
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1134833, RefRangeEnd = 1134835, XrefRangeStart = 1134804, XrefRangeEnd = 1134833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GatherNotifications(List<IMarker> markers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(markers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GatherNotifications_Private_Void_List_1_IMarker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000D170 File Offset: 0x0000B370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134835, XrefRangeEnd = 1134893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Playable CreateMixerPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tree);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_CreateMixerPlayableGraph_Internal_Virtual_New_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000D210 File Offset: 0x0000B410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134893, XrefRangeEnd = 1134910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConfigureTrackAnimation(IntervalTree<RuntimeElement> tree, GameObject go, Playable blend)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blend;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_ConfigureTrackAnimation_Internal_Void_IntervalTree_1_RuntimeElement_GameObject_Playable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000D294 File Offset: 0x0000B494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1134930, RefRangeEnd = 1134931, XrefRangeStart = 1134910, XrefRangeEnd = 1134930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortClips()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_SortClips_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000D2D8 File Offset: 0x0000B4D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134931, XrefRangeEnd = 1134940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearClipsInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_ClearClipsInternal_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000D31C File Offset: 0x0000B51C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134940, XrefRangeEnd = 1134949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearSubTracksInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_ClearSubTracksInternal_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000D360 File Offset: 0x0000B560
		[CallerCount(0)]
		public unsafe void OnClipMove()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_OnClipMove_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000D3A4 File Offset: 0x0000B5A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1134996, RefRangeEnd = 1134997, XrefRangeStart = 1134949, XrefRangeEnd = 1134996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip CreateNewClipContainerInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CreateNewClipContainerInternal_Internal_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineClip>(intPtr3) : null;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000D3FC File Offset: 0x0000B5FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134997, XrefRangeEnd = 1135006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddChild(TrackAsset child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_AddChild_Internal_Void_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000D458 File Offset: 0x0000B658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135006, XrefRangeEnd = 1135031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveLastTrackBefore(TrackAsset asset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_MoveLastTrackBefore_Internal_Void_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000D4B4 File Offset: 0x0000B6B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135031, XrefRangeEnd = 1135034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RemoveSubTrack(TrackAsset child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_RemoveSubTrack_Internal_Boolean_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000D51C File Offset: 0x0000B71C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1135039, RefRangeEnd = 1135043, XrefRangeStart = 1135034, XrefRangeEnd = 1135039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveClip(TimelineClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_RemoveClip_Internal_Void_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000D578 File Offset: 0x0000B778
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1135067, RefRangeEnd = 1135068, XrefRangeStart = 1135043, XrefRangeEnd = 1135067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetEvaluationTime(out double outStart, out double outDuration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &outStart;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outDuration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_GetEvaluationTime_Internal_Virtual_New_Void_byref_Double_byref_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000D5EC File Offset: 0x0000B7EC
		[CallerCount(0)]
		public unsafe virtual void GetSequenceTime(out double outStart, out double outDuration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &outStart;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outDuration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_GetSequenceTime_Internal_Virtual_New_Void_byref_Double_byref_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000D660 File Offset: 0x0000B860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135068, XrefRangeEnd = 1135139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_GatherProperties_Public_Virtual_New_Void_PlayableDirector_IPropertyCollector_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000D6DC File Offset: 0x0000B8DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135139, XrefRangeEnd = 1135155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameObject GetGameObjectBinding(PlayableDirector director)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetGameObjectBinding_Internal_GameObject_PlayableDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000D74C File Offset: 0x0000B94C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1135168, RefRangeEnd = 1135171, XrefRangeStart = 1135155, XrefRangeEnd = 1135168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateClipType(Type clipType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clipType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_ValidateClipType_Internal_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000D7B4 File Offset: 0x0000B9B4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCreateClip(TimelineClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_OnCreateClip_Protected_Virtual_New_Void_TimelineClip_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000D818 File Offset: 0x0000BA18
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1135186, RefRangeEnd = 1135190, XrefRangeStart = 1135171, XrefRangeEnd = 1135186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_UpdateDuration_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000D85C File Offset: 0x0000BA5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135190, XrefRangeEnd = 1135196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int CalculateItemsHash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_CalculateItemsHash_FamOrAssem_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135196, XrefRangeEnd = 1135223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_CreatePlayable_Protected_Virtual_New_Playable_PlayableGraph_GameObject_TimelineClip_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000D958 File Offset: 0x0000BB58
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1135232, RefRangeEnd = 1135239, XrefRangeStart = 1135223, XrefRangeEnd = 1135232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Invalidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_Invalidate_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000D99C File Offset: 0x0000BB9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1135256, RefRangeEnd = 1135258, XrefRangeStart = 1135239, XrefRangeEnd = 1135256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetNotificationDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetNotificationDuration_Internal_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000D9EC File Offset: 0x0000BBEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135258, XrefRangeEnd = 1135259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CanCompileClips()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_CanCompileClips_Internal_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000DA48 File Offset: 0x0000BC48
		[CallerCount(0)]
		public unsafe virtual bool CanCreateTrackMixer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_CanCreateTrackMixer_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000DAA4 File Offset: 0x0000BCA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1135272, RefRangeEnd = 1135274, XrefRangeStart = 1135259, XrefRangeEnd = 1135272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCompilable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_IsCompilable_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000DAF4 File Offset: 0x0000BCF4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1135298, RefRangeEnd = 1135308, XrefRangeStart = 1135274, XrefRangeEnd = 1135298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateChildTrackCache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_UpdateChildTrackCache_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000DB38 File Offset: 0x0000BD38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135308, XrefRangeEnd = 1135311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Hash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TrackAsset.NativeMethodInfoPtr_Hash_Internal_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000DB94 File Offset: 0x0000BD94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1135331, RefRangeEnd = 1135333, XrefRangeStart = 1135311, XrefRangeEnd = 1135331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetClipsHash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetClipsHash_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000DBE4 File Offset: 0x0000BDE4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1135342, RefRangeEnd = 1135345, XrefRangeStart = 1135333, XrefRangeEnd = 1135342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetAnimationClipHash(AnimationClip clip)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_GetAnimationClipHash_Protected_Static_Int32_AnimationClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000DC3C File Offset: 0x0000BE3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135345, XrefRangeEnd = 1135346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasNotifications()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_HasNotifications_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000DC8C File Offset: 0x0000BE8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135346, XrefRangeEnd = 1135347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanCompileNotifications()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CanCompileNotifications_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000DCDC File Offset: 0x0000BEDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1135367, RefRangeEnd = 1135369, XrefRangeStart = 1135347, XrefRangeEnd = 1135367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanCreateMixerRecursive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr_CanCreateMixerRecursive_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000DD2C File Offset: 0x0000BF2C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1135382, RefRangeEnd = 1135387, XrefRangeStart = 1135369, XrefRangeEnd = 1135382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackAsset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000DD78 File Offset: 0x0000BF78
		// Note: this type is marked as 'beforefieldinit'.
		static TrackAsset()
		{
			Il2CppClassPointerStore<TrackAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TrackAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr);
			TrackAsset.NativeFieldInfoPtr_k_LatestVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "k_LatestVersion");
			TrackAsset.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_Version");
			TrackAsset.NativeFieldInfoPtr_m_AnimClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_AnimClip");
			TrackAsset.NativeFieldInfoPtr_s_BuildData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "s_BuildData");
			TrackAsset.NativeFieldInfoPtr_kDefaultCurvesName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "kDefaultCurvesName");
			TrackAsset.NativeFieldInfoPtr_OnClipPlayableCreate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "OnClipPlayableCreate");
			TrackAsset.NativeFieldInfoPtr_OnTrackAnimationPlayableCreate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "OnTrackAnimationPlayableCreate");
			TrackAsset.NativeFieldInfoPtr_m_Locked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_Locked");
			TrackAsset.NativeFieldInfoPtr_m_Muted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_Muted");
			TrackAsset.NativeFieldInfoPtr_m_CustomPlayableFullTypename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_CustomPlayableFullTypename");
			TrackAsset.NativeFieldInfoPtr_m_Curves = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_Curves");
			TrackAsset.NativeFieldInfoPtr_m_Parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_Parent");
			TrackAsset.NativeFieldInfoPtr_m_Children = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_Children");
			TrackAsset.NativeFieldInfoPtr_m_ItemsHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_ItemsHash");
			TrackAsset.NativeFieldInfoPtr_m_ClipsCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_ClipsCache");
			TrackAsset.NativeFieldInfoPtr_m_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_Start");
			TrackAsset.NativeFieldInfoPtr_m_End = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_End");
			TrackAsset.NativeFieldInfoPtr_m_CacheSorted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_CacheSorted");
			TrackAsset.NativeFieldInfoPtr_m_SupportsNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_SupportsNotifications");
			TrackAsset.NativeFieldInfoPtr_s_EmptyCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "s_EmptyCache");
			TrackAsset.NativeFieldInfoPtr_m_ChildTrackCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_ChildTrackCache");
			TrackAsset.NativeFieldInfoPtr_s_TrackBindingTypeAttributeCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "s_TrackBindingTypeAttributeCache");
			TrackAsset.NativeFieldInfoPtr_m_Clips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_Clips");
			TrackAsset.NativeFieldInfoPtr_m_Markers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "m_Markers");
			TrackAsset.NativeMethodInfoPtr_OnBeforeTrackSerialize_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663562);
			TrackAsset.NativeMethodInfoPtr_OnAfterTrackDeserialize_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663563);
			TrackAsset.NativeMethodInfoPtr_OnUpgradeFromVersion_Internal_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663564);
			TrackAsset.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663565);
			TrackAsset.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663566);
			TrackAsset.NativeMethodInfoPtr_UpgradeToLatestVersion_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663567);
			TrackAsset.NativeMethodInfoPtr_add_OnClipPlayableCreate_Internal_Static_add_Void_Action_3_TimelineClip_GameObject_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663568);
			TrackAsset.NativeMethodInfoPtr_remove_OnClipPlayableCreate_Internal_Static_rem_Void_Action_3_TimelineClip_GameObject_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663569);
			TrackAsset.NativeMethodInfoPtr_add_OnTrackAnimationPlayableCreate_Internal_Static_add_Void_Action_3_TrackAsset_GameObject_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663570);
			TrackAsset.NativeMethodInfoPtr_remove_OnTrackAnimationPlayableCreate_Internal_Static_rem_Void_Action_3_TrackAsset_GameObject_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663571);
			TrackAsset.NativeMethodInfoPtr_get_start_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663572);
			TrackAsset.NativeMethodInfoPtr_get_end_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663573);
			TrackAsset.NativeMethodInfoPtr_get_duration_Public_Virtual_Final_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663574);
			TrackAsset.NativeMethodInfoPtr_get_muted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663575);
			TrackAsset.NativeMethodInfoPtr_set_muted_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663576);
			TrackAsset.NativeMethodInfoPtr_get_mutedInHierarchy_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663577);
			TrackAsset.NativeMethodInfoPtr_get_timelineAsset_Public_get_TimelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663578);
			TrackAsset.NativeMethodInfoPtr_get_parent_Public_get_PlayableAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663579);
			TrackAsset.NativeMethodInfoPtr_set_parent_Internal_set_Void_PlayableAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663580);
			TrackAsset.NativeMethodInfoPtr_GetClips_Public_IEnumerable_1_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663581);
			TrackAsset.NativeMethodInfoPtr_get_clips_Internal_get_Il2CppReferenceArray_1_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663582);
			TrackAsset.NativeMethodInfoPtr_get_isEmpty_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663583);
			TrackAsset.NativeMethodInfoPtr_get_hasClips_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663584);
			TrackAsset.NativeMethodInfoPtr_get_hasCurves_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663585);
			TrackAsset.NativeMethodInfoPtr_get_isSubTrack_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663586);
			TrackAsset.NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663587);
			TrackAsset.NativeMethodInfoPtr_GetChildTracks_Public_IEnumerable_1_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663588);
			TrackAsset.NativeMethodInfoPtr_get_customPlayableTypename_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663589);
			TrackAsset.NativeMethodInfoPtr_set_customPlayableTypename_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663590);
			TrackAsset.NativeMethodInfoPtr_get_curves_Public_Virtual_Final_New_get_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663591);
			TrackAsset.NativeMethodInfoPtr_set_curves_Internal_set_Void_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663592);
			TrackAsset.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_defaultCurvesName_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663593);
			TrackAsset.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_asset_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663594);
			TrackAsset.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_assetOwner_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663595);
			TrackAsset.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_targetTrack_Private_Virtual_Final_New_get_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663596);
			TrackAsset.NativeMethodInfoPtr_get_subTracksObjects_Internal_get_List_1_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663597);
			TrackAsset.NativeMethodInfoPtr_get_locked_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663598);
			TrackAsset.NativeMethodInfoPtr_set_locked_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663599);
			TrackAsset.NativeMethodInfoPtr_get_lockedInHierarchy_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663600);
			TrackAsset.NativeMethodInfoPtr_get_supportsNotifications_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663601);
			TrackAsset.NativeMethodInfoPtr___internalAwake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663602);
			TrackAsset.NativeMethodInfoPtr_CreateCurves_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663603);
			TrackAsset.NativeMethodInfoPtr_CreateTrackMixer_Public_Virtual_New_Playable_PlayableGraph_GameObject_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663604);
			TrackAsset.NativeMethodInfoPtr_CreatePlayable_Public_Virtual_Final_Playable_PlayableGraph_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663605);
			TrackAsset.NativeMethodInfoPtr_CreateDefaultClip_Public_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663606);
			TrackAsset.NativeMethodInfoPtr_CreateClip_Public_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663607);
			TrackAsset.NativeMethodInfoPtr_DeleteClip_Public_Boolean_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663608);
			TrackAsset.NativeMethodInfoPtr_CreateMarker_Public_IMarker_Type_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663609);
			TrackAsset.NativeMethodInfoPtr_CreateMarker_Public_T_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663610);
			TrackAsset.NativeMethodInfoPtr_DeleteMarker_Public_Boolean_IMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663611);
			TrackAsset.NativeMethodInfoPtr_GetMarkers_Public_IEnumerable_1_IMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663612);
			TrackAsset.NativeMethodInfoPtr_GetMarkerCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663613);
			TrackAsset.NativeMethodInfoPtr_GetMarker_Public_IMarker_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663614);
			TrackAsset.NativeMethodInfoPtr_CreateClip_Internal_TimelineClip_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663615);
			TrackAsset.NativeMethodInfoPtr_CreateAndAddNewClipOfType_Internal_TimelineClip_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663616);
			TrackAsset.NativeMethodInfoPtr_CreateClipOfType_Internal_TimelineClip_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663617);
			TrackAsset.NativeMethodInfoPtr_CreateClipFromPlayableAsset_Internal_TimelineClip_IPlayableAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663618);
			TrackAsset.NativeMethodInfoPtr_CreateClipFromAsset_Private_TimelineClip_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663619);
			TrackAsset.NativeMethodInfoPtr_GetMarkersRaw_Internal_IEnumerable_1_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663620);
			TrackAsset.NativeMethodInfoPtr_ClearMarkers_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663621);
			TrackAsset.NativeMethodInfoPtr_AddMarker_Internal_Void_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663622);
			TrackAsset.NativeMethodInfoPtr_DeleteMarkerRaw_Internal_Boolean_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663623);
			TrackAsset.NativeMethodInfoPtr_GetTimeRangeHash_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663624);
			TrackAsset.NativeMethodInfoPtr_AddClip_Internal_Void_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663625);
			TrackAsset.NativeMethodInfoPtr_CreateNotificationsPlayable_Private_Playable_PlayableGraph_Playable_GameObject_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663626);
			TrackAsset.NativeMethodInfoPtr_CreatePlayableGraph_Internal_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663627);
			TrackAsset.NativeMethodInfoPtr_CompileClips_Internal_Virtual_New_Playable_PlayableGraph_GameObject_IList_1_TimelineClip_IntervalTree_1_RuntimeElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663628);
			TrackAsset.NativeMethodInfoPtr_GatherCompilableTracks_Private_Void_IList_1_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663629);
			TrackAsset.NativeMethodInfoPtr_GatherNotifications_Private_Void_List_1_IMarker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663630);
			TrackAsset.NativeMethodInfoPtr_CreateMixerPlayableGraph_Internal_Virtual_New_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663631);
			TrackAsset.NativeMethodInfoPtr_ConfigureTrackAnimation_Internal_Void_IntervalTree_1_RuntimeElement_GameObject_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663632);
			TrackAsset.NativeMethodInfoPtr_SortClips_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663633);
			TrackAsset.NativeMethodInfoPtr_ClearClipsInternal_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663634);
			TrackAsset.NativeMethodInfoPtr_ClearSubTracksInternal_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663635);
			TrackAsset.NativeMethodInfoPtr_OnClipMove_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663636);
			TrackAsset.NativeMethodInfoPtr_CreateNewClipContainerInternal_Internal_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663637);
			TrackAsset.NativeMethodInfoPtr_AddChild_Internal_Void_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663638);
			TrackAsset.NativeMethodInfoPtr_MoveLastTrackBefore_Internal_Void_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663639);
			TrackAsset.NativeMethodInfoPtr_RemoveSubTrack_Internal_Boolean_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663640);
			TrackAsset.NativeMethodInfoPtr_RemoveClip_Internal_Void_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663641);
			TrackAsset.NativeMethodInfoPtr_GetEvaluationTime_Internal_Virtual_New_Void_byref_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663642);
			TrackAsset.NativeMethodInfoPtr_GetSequenceTime_Internal_Virtual_New_Void_byref_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663643);
			TrackAsset.NativeMethodInfoPtr_GatherProperties_Public_Virtual_New_Void_PlayableDirector_IPropertyCollector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663644);
			TrackAsset.NativeMethodInfoPtr_GetGameObjectBinding_Internal_GameObject_PlayableDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663645);
			TrackAsset.NativeMethodInfoPtr_ValidateClipType_Internal_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663646);
			TrackAsset.NativeMethodInfoPtr_OnCreateClip_Protected_Virtual_New_Void_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663647);
			TrackAsset.NativeMethodInfoPtr_UpdateDuration_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663648);
			TrackAsset.NativeMethodInfoPtr_CalculateItemsHash_FamOrAssem_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663649);
			TrackAsset.NativeMethodInfoPtr_CreatePlayable_Protected_Virtual_New_Playable_PlayableGraph_GameObject_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663650);
			TrackAsset.NativeMethodInfoPtr_Invalidate_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663651);
			TrackAsset.NativeMethodInfoPtr_GetNotificationDuration_Internal_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663652);
			TrackAsset.NativeMethodInfoPtr_CanCompileClips_Internal_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663653);
			TrackAsset.NativeMethodInfoPtr_CanCreateTrackMixer_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663654);
			TrackAsset.NativeMethodInfoPtr_IsCompilable_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663655);
			TrackAsset.NativeMethodInfoPtr_UpdateChildTrackCache_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663656);
			TrackAsset.NativeMethodInfoPtr_Hash_Internal_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663657);
			TrackAsset.NativeMethodInfoPtr_GetClipsHash_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663658);
			TrackAsset.NativeMethodInfoPtr_GetAnimationClipHash_Protected_Static_Int32_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663659);
			TrackAsset.NativeMethodInfoPtr_HasNotifications_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663660);
			TrackAsset.NativeMethodInfoPtr_CanCompileNotifications_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663661);
			TrackAsset.NativeMethodInfoPtr_CanCreateMixerRecursive_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663662);
			TrackAsset.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, 100663663);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000033A0 File Offset: 0x000015A0
		public TrackAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000E780 File Offset: 0x0000C980
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0000E79E File Offset: 0x0000C99E
		public unsafe static int k_LatestVersion
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TrackAsset.NativeFieldInfoPtr_k_LatestVersion, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TrackAsset.NativeFieldInfoPtr_k_LatestVersion, (void*)(&value));
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000E7B0 File Offset: 0x0000C9B0
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000E7D8 File Offset: 0x0000C9D8
		public unsafe int m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Version)) = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000E7FC File Offset: 0x0000C9FC
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000E830 File Offset: 0x0000CA30
		public unsafe AnimationClip m_AnimClip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_AnimClip);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_AnimClip), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000E858 File Offset: 0x0000CA58
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000E89B File Offset: 0x0000CA9B
		public unsafe static TrackAsset.TransientBuildData s_BuildData
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TrackAsset.TransientBuildData>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TrackAsset.NativeFieldInfoPtr_s_BuildData, intPtr);
				return new TrackAsset.TransientBuildData(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TrackAsset.TransientBuildData>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TrackAsset.NativeFieldInfoPtr_s_BuildData, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000E8B8 File Offset: 0x0000CAB8
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000E8D8 File Offset: 0x0000CAD8
		public unsafe static string kDefaultCurvesName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TrackAsset.NativeFieldInfoPtr_kDefaultCurvesName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TrackAsset.NativeFieldInfoPtr_kDefaultCurvesName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000E8F0 File Offset: 0x0000CAF0
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000E91B File Offset: 0x0000CB1B
		public unsafe static Action<TimelineClip, GameObject, Playable> OnClipPlayableCreate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TrackAsset.NativeFieldInfoPtr_OnClipPlayableCreate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TimelineClip, GameObject, Playable>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TrackAsset.NativeFieldInfoPtr_OnClipPlayableCreate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000E930 File Offset: 0x0000CB30
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000E95B File Offset: 0x0000CB5B
		public unsafe static Action<TrackAsset, GameObject, Playable> OnTrackAnimationPlayableCreate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TrackAsset.NativeFieldInfoPtr_OnTrackAnimationPlayableCreate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TrackAsset, GameObject, Playable>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TrackAsset.NativeFieldInfoPtr_OnTrackAnimationPlayableCreate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000E970 File Offset: 0x0000CB70
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000E998 File Offset: 0x0000CB98
		public unsafe bool m_Locked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Locked);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Locked)) = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000E9BC File Offset: 0x0000CBBC
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000E9E4 File Offset: 0x0000CBE4
		public unsafe bool m_Muted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Muted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Muted)) = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000EA08 File Offset: 0x0000CC08
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000EA31 File Offset: 0x0000CC31
		public unsafe string m_CustomPlayableFullTypename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_CustomPlayableFullTypename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_CustomPlayableFullTypename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000EA58 File Offset: 0x0000CC58
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000EA8C File Offset: 0x0000CC8C
		public unsafe AnimationClip m_Curves
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Curves);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Curves), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000EAB4 File Offset: 0x0000CCB4
		// (set) Token: 0x0600026B RID: 619 RVA: 0x0000EAE8 File Offset: 0x0000CCE8
		public unsafe PlayableAsset m_Parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayableAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000EB10 File Offset: 0x0000CD10
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000EB44 File Offset: 0x0000CD44
		public unsafe List<ScriptableObject> m_Children
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Children);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ScriptableObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Children), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000EB6C File Offset: 0x0000CD6C
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000EB94 File Offset: 0x0000CD94
		public unsafe int m_ItemsHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_ItemsHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_ItemsHash)) = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000EBB8 File Offset: 0x0000CDB8
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0000EBEC File Offset: 0x0000CDEC
		public unsafe Il2CppReferenceArray<TimelineClip> m_ClipsCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_ClipsCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TimelineClip>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_ClipsCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000EC14 File Offset: 0x0000CE14
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0000EC3C File Offset: 0x0000CE3C
		public unsafe DiscreteTime m_Start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Start)) = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000EC60 File Offset: 0x0000CE60
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0000EC88 File Offset: 0x0000CE88
		public unsafe DiscreteTime m_End
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_End);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_End)) = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000ECAC File Offset: 0x0000CEAC
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000ECD4 File Offset: 0x0000CED4
		public unsafe bool m_CacheSorted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_CacheSorted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_CacheSorted)) = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000ECF8 File Offset: 0x0000CEF8
		// (set) Token: 0x06000279 RID: 633 RVA: 0x0000ED2C File Offset: 0x0000CF2C
		public unsafe Nullable<bool> m_SupportsNotifications
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_SupportsNotifications);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_SupportsNotifications), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000ED54 File Offset: 0x0000CF54
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0000ED7F File Offset: 0x0000CF7F
		public unsafe static Il2CppReferenceArray<TrackAsset> s_EmptyCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TrackAsset.NativeFieldInfoPtr_s_EmptyCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TrackAsset>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TrackAsset.NativeFieldInfoPtr_s_EmptyCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000ED94 File Offset: 0x0000CF94
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000EDC8 File Offset: 0x0000CFC8
		public unsafe IEnumerable<TrackAsset> m_ChildTrackCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_ChildTrackCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<TrackAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_ChildTrackCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000EDF0 File Offset: 0x0000CFF0
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000EE1B File Offset: 0x0000D01B
		public unsafe static Dictionary<Type, TrackBindingTypeAttribute> s_TrackBindingTypeAttributeCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TrackAsset.NativeFieldInfoPtr_s_TrackBindingTypeAttributeCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, TrackBindingTypeAttribute>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TrackAsset.NativeFieldInfoPtr_s_TrackBindingTypeAttributeCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000EE30 File Offset: 0x0000D030
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000EE64 File Offset: 0x0000D064
		public unsafe List<TimelineClip> m_Clips
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Clips);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TimelineClip>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Clips), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000EE8C File Offset: 0x0000D08C
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000EEBE File Offset: 0x0000D0BE
		public MarkerList m_Markers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Markers);
				return new MarkerList(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.NativeFieldInfoPtr_m_Markers), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<MarkerList>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeFieldInfoPtr_k_LatestVersion;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeFieldInfoPtr_m_AnimClip;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeFieldInfoPtr_s_BuildData;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeFieldInfoPtr_kDefaultCurvesName;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr_OnClipPlayableCreate;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_OnTrackAnimationPlayableCreate;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr_m_Locked;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeFieldInfoPtr_m_Muted;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeFieldInfoPtr_m_CustomPlayableFullTypename;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeFieldInfoPtr_m_Curves;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeFieldInfoPtr_m_Parent;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeFieldInfoPtr_m_Children;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemsHash;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeFieldInfoPtr_m_ClipsCache;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeFieldInfoPtr_m_Start;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeFieldInfoPtr_m_End;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeFieldInfoPtr_m_CacheSorted;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeFieldInfoPtr_m_SupportsNotifications;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeFieldInfoPtr_s_EmptyCache;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildTrackCache;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeFieldInfoPtr_s_TrackBindingTypeAttributeCache;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeFieldInfoPtr_m_Clips;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeFieldInfoPtr_m_Markers;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeTrackSerialize_Protected_Virtual_New_Void_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterTrackDeserialize_Protected_Virtual_New_Void_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_OnUpgradeFromVersion_Internal_Virtual_New_Void_Int32_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeToLatestVersion_Private_Void_0;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr_add_OnClipPlayableCreate_Internal_Static_add_Void_Action_3_TimelineClip_GameObject_Playable_0;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnClipPlayableCreate_Internal_Static_rem_Void_Action_3_TimelineClip_GameObject_Playable_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_add_OnTrackAnimationPlayableCreate_Internal_Static_add_Void_Action_3_TrackAsset_GameObject_Playable_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnTrackAnimationPlayableCreate_Internal_Static_rem_Void_Action_3_TrackAsset_GameObject_Playable_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_get_start_Public_get_Double_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_get_end_Public_get_Double_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_get_duration_Public_Virtual_Final_get_Double_0;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_get_muted_Public_get_Boolean_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_set_muted_Public_set_Void_Boolean_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_get_mutedInHierarchy_Public_get_Boolean_0;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr_get_timelineAsset_Public_get_TimelineAsset_0;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr_get_parent_Public_get_PlayableAsset_0;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr_set_parent_Internal_set_Void_PlayableAsset_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr_GetClips_Public_IEnumerable_1_TimelineClip_0;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeMethodInfoPtr_get_clips_Internal_get_Il2CppReferenceArray_1_TimelineClip_0;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeMethodInfoPtr_get_isEmpty_Public_Virtual_New_get_Boolean_0;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeMethodInfoPtr_get_hasClips_Public_get_Boolean_0;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_get_hasCurves_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_get_isSubTrack_Public_get_Boolean_0;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_GetChildTracks_Public_IEnumerable_1_TrackAsset_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_get_customPlayableTypename_Internal_get_String_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_set_customPlayableTypename_Internal_set_Void_String_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_get_curves_Public_Virtual_Final_New_get_AnimationClip_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_set_curves_Internal_set_Void_AnimationClip_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_defaultCurvesName_Private_Virtual_Final_New_get_String_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_asset_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_assetOwner_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_targetTrack_Private_Virtual_Final_New_get_TrackAsset_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_get_subTracksObjects_Internal_get_List_1_ScriptableObject_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_get_locked_Public_get_Boolean_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_set_locked_Public_set_Void_Boolean_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_get_lockedInHierarchy_Public_get_Boolean_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsNotifications_Public_get_Boolean_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr___internalAwake_Private_Void_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_CreateCurves_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_CreateTrackMixer_Public_Virtual_New_Playable_PlayableGraph_GameObject_Int32_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_CreatePlayable_Public_Virtual_Final_Playable_PlayableGraph_GameObject_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefaultClip_Public_TimelineClip_0;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr_CreateClip_Public_TimelineClip_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr_DeleteClip_Public_Boolean_TimelineClip_0;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr_CreateMarker_Public_IMarker_Type_Double_0;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr_CreateMarker_Public_T_Double_0;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeMethodInfoPtr_DeleteMarker_Public_Boolean_IMarker_0;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeMethodInfoPtr_GetMarkers_Public_IEnumerable_1_IMarker_0;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeMethodInfoPtr_GetMarkerCount_Public_Int32_0;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr_GetMarker_Public_IMarker_Int32_0;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_CreateClip_Internal_TimelineClip_Type_0;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_CreateAndAddNewClipOfType_Internal_TimelineClip_Type_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_CreateClipOfType_Internal_TimelineClip_Type_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_CreateClipFromPlayableAsset_Internal_TimelineClip_IPlayableAsset_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_CreateClipFromAsset_Private_TimelineClip_ScriptableObject_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_GetMarkersRaw_Internal_IEnumerable_1_ScriptableObject_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_ClearMarkers_Internal_Void_0;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeMethodInfoPtr_AddMarker_Internal_Void_ScriptableObject_0;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeMethodInfoPtr_DeleteMarkerRaw_Internal_Boolean_ScriptableObject_0;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeRangeHash_Private_Int32_0;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeMethodInfoPtr_AddClip_Internal_Void_TimelineClip_0;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeMethodInfoPtr_CreateNotificationsPlayable_Private_Playable_PlayableGraph_Playable_GameObject_Playable_0;

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeMethodInfoPtr_CreatePlayableGraph_Internal_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_Playable_0;

		// Token: 0x040001EE RID: 494
		private static readonly IntPtr NativeMethodInfoPtr_CompileClips_Internal_Virtual_New_Playable_PlayableGraph_GameObject_IList_1_TimelineClip_IntervalTree_1_RuntimeElement_0;

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeMethodInfoPtr_GatherCompilableTracks_Private_Void_IList_1_TrackAsset_0;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeMethodInfoPtr_GatherNotifications_Private_Void_List_1_IMarker_0;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeMethodInfoPtr_CreateMixerPlayableGraph_Internal_Virtual_New_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_0;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureTrackAnimation_Internal_Void_IntervalTree_1_RuntimeElement_GameObject_Playable_0;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeMethodInfoPtr_SortClips_Internal_Void_0;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeMethodInfoPtr_ClearClipsInternal_Internal_Void_0;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeMethodInfoPtr_ClearSubTracksInternal_Internal_Void_0;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeMethodInfoPtr_OnClipMove_Internal_Void_0;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeMethodInfoPtr_CreateNewClipContainerInternal_Internal_TimelineClip_0;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeMethodInfoPtr_AddChild_Internal_Void_TrackAsset_0;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeMethodInfoPtr_MoveLastTrackBefore_Internal_Void_TrackAsset_0;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeMethodInfoPtr_RemoveSubTrack_Internal_Boolean_TrackAsset_0;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeMethodInfoPtr_RemoveClip_Internal_Void_TimelineClip_0;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeMethodInfoPtr_GetEvaluationTime_Internal_Virtual_New_Void_byref_Double_byref_Double_0;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeMethodInfoPtr_GetSequenceTime_Internal_Virtual_New_Void_byref_Double_byref_Double_0;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeMethodInfoPtr_GatherProperties_Public_Virtual_New_Void_PlayableDirector_IPropertyCollector_0;

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeMethodInfoPtr_GetGameObjectBinding_Internal_GameObject_PlayableDirector_0;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeMethodInfoPtr_ValidateClipType_Internal_Boolean_Type_0;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeMethodInfoPtr_OnCreateClip_Protected_Virtual_New_Void_TimelineClip_0;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDuration_Private_Void_0;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeMethodInfoPtr_CalculateItemsHash_FamOrAssem_Virtual_New_Int32_0;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeMethodInfoPtr_CreatePlayable_Protected_Virtual_New_Playable_PlayableGraph_GameObject_TimelineClip_0;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeMethodInfoPtr_Invalidate_Internal_Void_0;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeMethodInfoPtr_GetNotificationDuration_Internal_Double_0;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeMethodInfoPtr_CanCompileClips_Internal_Virtual_New_Boolean_0;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_CanCreateTrackMixer_Public_Virtual_New_Boolean_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_IsCompilable_Internal_Boolean_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr_UpdateChildTrackCache_Private_Void_0;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeMethodInfoPtr_Hash_Internal_Virtual_New_Int32_0;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeMethodInfoPtr_GetClipsHash_Private_Int32_0;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeMethodInfoPtr_GetAnimationClipHash_Protected_Static_Int32_AnimationClip_0;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeMethodInfoPtr_HasNotifications_Private_Boolean_0;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeMethodInfoPtr_CanCompileNotifications_Private_Boolean_0;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeMethodInfoPtr_CanCreateMixerRecursive_Private_Boolean_0;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0200001C RID: 28
		public sealed class TransientBuildData : ValueType
		{
			// Token: 0x06000284 RID: 644 RVA: 0x0000EEF4 File Offset: 0x0000D0F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134015, XrefRangeEnd = 1134036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static TrackAsset.TransientBuildData Create()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.TransientBuildData.NativeMethodInfoPtr_Create_Public_Static_TransientBuildData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new TrackAsset.TransientBuildData(intPtr);
			}

			// Token: 0x06000285 RID: 645 RVA: 0x0000EF30 File Offset: 0x0000D130
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1134042, RefRangeEnd = 1134044, XrefRangeStart = 1134036, XrefRangeEnd = 1134042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.TransientBuildData.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000286 RID: 646 RVA: 0x0000EF78 File Offset: 0x0000D178
			// Note: this type is marked as 'beforefieldinit'.
			static TransientBuildData()
			{
				Il2CppClassPointerStore<TrackAsset.TransientBuildData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "TransientBuildData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackAsset.TransientBuildData>.NativeClassPtr);
				TrackAsset.TransientBuildData.NativeFieldInfoPtr_trackList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset.TransientBuildData>.NativeClassPtr, "trackList");
				TrackAsset.TransientBuildData.NativeFieldInfoPtr_clipList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset.TransientBuildData>.NativeClassPtr, "clipList");
				TrackAsset.TransientBuildData.NativeFieldInfoPtr_markerList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset.TransientBuildData>.NativeClassPtr, "markerList");
				TrackAsset.TransientBuildData.NativeMethodInfoPtr_Create_Public_Static_TransientBuildData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset.TransientBuildData>.NativeClassPtr, 100663665);
				TrackAsset.TransientBuildData.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset.TransientBuildData>.NativeClassPtr, 100663666);
			}

			// Token: 0x06000287 RID: 647 RVA: 0x0000F007 File Offset: 0x0000D207
			public TransientBuildData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000288 RID: 648 RVA: 0x0000F010 File Offset: 0x0000D210
			public TransientBuildData()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackAsset.TransientBuildData>.NativeClassPtr))
			{
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x06000289 RID: 649 RVA: 0x0000F024 File Offset: 0x0000D224
			// (set) Token: 0x0600028A RID: 650 RVA: 0x0000F058 File Offset: 0x0000D258
			public unsafe List<TrackAsset> trackList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.TransientBuildData.NativeFieldInfoPtr_trackList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TrackAsset>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.TransientBuildData.NativeFieldInfoPtr_trackList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x0600028B RID: 651 RVA: 0x0000F080 File Offset: 0x0000D280
			// (set) Token: 0x0600028C RID: 652 RVA: 0x0000F0B4 File Offset: 0x0000D2B4
			public unsafe List<TimelineClip> clipList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.TransientBuildData.NativeFieldInfoPtr_clipList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TimelineClip>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.TransientBuildData.NativeFieldInfoPtr_clipList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x0600028D RID: 653 RVA: 0x0000F0DC File Offset: 0x0000D2DC
			// (set) Token: 0x0600028E RID: 654 RVA: 0x0000F110 File Offset: 0x0000D310
			public unsafe List<IMarker> markerList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.TransientBuildData.NativeFieldInfoPtr_markerList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IMarker>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset.TransientBuildData.NativeFieldInfoPtr_markerList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000212 RID: 530
			private static readonly IntPtr NativeFieldInfoPtr_trackList;

			// Token: 0x04000213 RID: 531
			private static readonly IntPtr NativeFieldInfoPtr_clipList;

			// Token: 0x04000214 RID: 532
			private static readonly IntPtr NativeFieldInfoPtr_markerList;

			// Token: 0x04000215 RID: 533
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_TransientBuildData_0;

			// Token: 0x04000216 RID: 534
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;
		}

		// Token: 0x0200001D RID: 29
		[ObfuscatedName("UnityEngine.Timeline.TrackAsset/<get_outputs>d__65")]
		public sealed class _get_outputs_d__65 : Object
		{
			// Token: 0x0600028F RID: 655 RVA: 0x0000F138 File Offset: 0x0000D338
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _get_outputs_d__65(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset._get_outputs_d__65.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000290 RID: 656 RVA: 0x0000F198 File Offset: 0x0000D398
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000291 RID: 657 RVA: 0x0000F1DC File Offset: 0x0000D3DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134044, XrefRangeEnd = 1134074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x06000292 RID: 658 RVA: 0x0000F22C File Offset: 0x0000D42C
			public unsafe PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Playables_PlayableBinding__get_Current_Private_Virtual_Final_New_get_PlayableBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new PlayableBinding(intPtr);
				}
			}

			// Token: 0x06000293 RID: 659 RVA: 0x0000F278 File Offset: 0x0000D478
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134074, XrefRangeEnd = 1134080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x06000294 RID: 660 RVA: 0x0000F2BC File Offset: 0x0000D4BC
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134080, XrefRangeEnd = 1134083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000295 RID: 661 RVA: 0x0000F314 File Offset: 0x0000D514
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134083, XrefRangeEnd = 1134085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<PlayableBinding> System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_PlayableBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<PlayableBinding>>(intPtr3) : null;
			}

			// Token: 0x06000296 RID: 662 RVA: 0x0000F36C File Offset: 0x0000D56C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000297 RID: 663 RVA: 0x0000F3C4 File Offset: 0x0000D5C4
			// Note: this type is marked as 'beforefieldinit'.
			static _get_outputs_d__65()
			{
				Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "<get_outputs>d__65");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr);
				TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, "<>1__state");
				TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Private_PlayableBinding_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, "<>2__current");
				TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, "<>l__initialThreadId");
				TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Public_TrackAsset_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, "<>4__this");
				TrackAsset._get_outputs_d__65.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, 100663667);
				TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, 100663668);
				TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, 100663669);
				TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Playables_PlayableBinding__get_Current_Private_Virtual_Final_New_get_PlayableBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, 100663670);
				TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, 100663671);
				TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, 100663672);
				TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_PlayableBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, 100663673);
				TrackAsset._get_outputs_d__65.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset._get_outputs_d__65>.NativeClassPtr, 100663674);
			}

			// Token: 0x06000298 RID: 664 RVA: 0x0000225C File Offset: 0x0000045C
			public _get_outputs_d__65(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x06000299 RID: 665 RVA: 0x0000F4E0 File Offset: 0x0000D6E0
			// (set) Token: 0x0600029A RID: 666 RVA: 0x0000F508 File Offset: 0x0000D708
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x0600029B RID: 667 RVA: 0x0000F52C File Offset: 0x0000D72C
			// (set) Token: 0x0600029C RID: 668 RVA: 0x0000F55E File Offset: 0x0000D75E
			public PlayableBinding field_Private_PlayableBinding_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Private_PlayableBinding_0);
					return new PlayableBinding(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Private_PlayableBinding_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x0600029D RID: 669 RVA: 0x0000F594 File Offset: 0x0000D794
			// (set) Token: 0x0600029E RID: 670 RVA: 0x0000F5BC File Offset: 0x0000D7BC
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x0600029F RID: 671 RVA: 0x0000F5E0 File Offset: 0x0000D7E0
			// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000F614 File Offset: 0x0000D814
			public unsafe TrackAsset field_Public_TrackAsset_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Public_TrackAsset_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TrackAsset._get_outputs_d__65.NativeFieldInfoPtr_field_Public_TrackAsset_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000217 RID: 535
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000218 RID: 536
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_PlayableBinding_0;

			// Token: 0x04000219 RID: 537
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x0400021A RID: 538
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TrackAsset_0;

			// Token: 0x0400021B RID: 539
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400021C RID: 540
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400021D RID: 541
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400021E RID: 542
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Playables_PlayableBinding__get_Current_Private_Virtual_Final_New_get_PlayableBinding_0;

			// Token: 0x0400021F RID: 543
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000220 RID: 544
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000221 RID: 545
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_PlayableBinding_0;

			// Token: 0x04000222 RID: 546
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200001E RID: 30
		[ObfuscatedName("UnityEngine.Timeline.TrackAsset/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique : Object
		{
			// Token: 0x060002A1 RID: 673 RVA: 0x0000F63C File Offset: 0x0000D83C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002A2 RID: 674 RVA: 0x0000F688 File Offset: 0x0000D888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1134085, XrefRangeEnd = 1134086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _SortClips_b__121_0(TimelineClip clip1, TimelineClip clip2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeMethodInfoPtr__SortClips_b__121_0_Internal_Int32_TimelineClip_TimelineClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002A3 RID: 675 RVA: 0x0000F708 File Offset: 0x0000D908
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique()
			{
				Il2CppClassPointerStore<TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TrackAsset>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr);
				TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr, "<>9");
				TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9__121_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr, "<>9__121_0");
				TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr, 100663676);
				TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeMethodInfoPtr__SortClips_b__121_0_Internal_Int32_TimelineClip_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>.NativeClassPtr, 100663677);
			}

			// Token: 0x060002A4 RID: 676 RVA: 0x0000225C File Offset: 0x0000045C
			public ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000F784 File Offset: 0x0000D984
			// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000F7AF File Offset: 0x0000D9AF
			public unsafe static TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000F7C4 File Offset: 0x0000D9C4
			// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000F7EF File Offset: 0x0000D9EF
			public unsafe static Comparison<TimelineClip> __9__121_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9__121_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<TimelineClip>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TrackAsset.ObjectCompilerGeneratedNPrivateSealedObCo1TiUnique.NativeFieldInfoPtr___9__121_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000223 RID: 547
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000224 RID: 548
			private static readonly IntPtr NativeFieldInfoPtr___9__121_0;

			// Token: 0x04000225 RID: 549
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000226 RID: 550
			private static readonly IntPtr NativeMethodInfoPtr__SortClips_b__121_0_Internal_Int32_TimelineClip_TimelineClip_0;
		}

		// Token: 0x0200001F RID: 31
		private sealed class MethodInfoStoreGeneric_CreateClip_Public_TimelineClip_0<T>
		{
			// Token: 0x04000227 RID: 551
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TrackAsset.NativeMethodInfoPtr_CreateClip_Public_TimelineClip_0, Il2CppClassPointerStore<TrackAsset>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000020 RID: 32
		private sealed class MethodInfoStoreGeneric_CreateMarker_Public_T_Double_0<T>
		{
			// Token: 0x04000228 RID: 552
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TrackAsset.NativeMethodInfoPtr_CreateMarker_Public_T_Double_0, Il2CppClassPointerStore<TrackAsset>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
