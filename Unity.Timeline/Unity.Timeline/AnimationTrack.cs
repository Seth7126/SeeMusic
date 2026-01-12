using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class AnimationTrack : TrackAsset
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003DF4 File Offset: 0x00001FF4
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00003E44 File Offset: 0x00002044
		public unsafe Vector3 position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_position_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003E98 File Offset: 0x00002098
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00003EE8 File Offset: 0x000020E8
		public unsafe Quaternion rotation
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132323, XrefRangeEnd = 1132324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_rotation_Public_get_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132324, XrefRangeEnd = 1132326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_rotation_Public_set_Void_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003F3C File Offset: 0x0000213C
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003F8C File Offset: 0x0000218C
		public unsafe Vector3 eulerAngles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_eulerAngles_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_eulerAngles_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003FE0 File Offset: 0x000021E0
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00004030 File Offset: 0x00002230
		public unsafe bool applyOffsets
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_applyOffsets_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_applyOffsets_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00004084 File Offset: 0x00002284
		// (set) Token: 0x06000072 RID: 114 RVA: 0x000040D4 File Offset: 0x000022D4
		public unsafe TrackOffset trackOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_trackOffset_Public_get_TrackOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_trackOffset_Public_set_Void_TrackOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00004128 File Offset: 0x00002328
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00004178 File Offset: 0x00002378
		public unsafe MatchTargetFields matchTargetFields
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_matchTargetFields_Public_get_MatchTargetFields_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132326, XrefRangeEnd = 1132330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_matchTargetFields_Public_set_Void_MatchTargetFields_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000075 RID: 117 RVA: 0x000041CC File Offset: 0x000023CC
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00004224 File Offset: 0x00002424
		public unsafe AnimationClip infiniteClip
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_infiniteClip_Public_get_AnimationClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_infiniteClip_Internal_set_Void_AnimationClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00004280 File Offset: 0x00002480
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000042D0 File Offset: 0x000024D0
		public unsafe bool infiniteClipRemoveOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_infiniteClipRemoveOffset_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_infiniteClipRemoveOffset_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00004324 File Offset: 0x00002524
		// (set) Token: 0x0600007A RID: 122 RVA: 0x0000437C File Offset: 0x0000257C
		public unsafe AvatarMask avatarMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_avatarMask_Public_get_AvatarMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AvatarMask>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_avatarMask_Public_set_Void_AvatarMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000043D8 File Offset: 0x000025D8
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00004428 File Offset: 0x00002628
		public unsafe bool applyAvatarMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_applyAvatarMask_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_applyAvatarMask_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000447C File Offset: 0x0000267C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132330, XrefRangeEnd = 1132332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanCompileClips()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimationTrack.NativeMethodInfoPtr_CanCompileClips_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000044D8 File Offset: 0x000026D8
		public unsafe override IEnumerable<PlayableBinding> outputs
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132332, XrefRangeEnd = 1132338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimationTrack.NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<PlayableBinding>>(intPtr3) : null;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600007F RID: 127 RVA: 0x0000453C File Offset: 0x0000273C
		public unsafe bool inClipMode
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1132339, RefRangeEnd = 1132341, XrefRangeStart = 1132338, XrefRangeEnd = 1132339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_inClipMode_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000080 RID: 128 RVA: 0x0000458C File Offset: 0x0000278C
		// (set) Token: 0x06000081 RID: 129 RVA: 0x000045DC File Offset: 0x000027DC
		public unsafe Vector3 infiniteClipOffsetPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_infiniteClipOffsetPosition_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_infiniteClipOffsetPosition_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00004630 File Offset: 0x00002830
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00004680 File Offset: 0x00002880
		public unsafe Quaternion infiniteClipOffsetRotation
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132341, XrefRangeEnd = 1132342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_infiniteClipOffsetRotation_Public_get_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132342, XrefRangeEnd = 1132344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_infiniteClipOffsetRotation_Public_set_Void_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000046D4 File Offset: 0x000028D4
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00004724 File Offset: 0x00002924
		public unsafe Vector3 infiniteClipOffsetEulerAngles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_infiniteClipOffsetEulerAngles_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_infiniteClipOffsetEulerAngles_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004778 File Offset: 0x00002978
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000047C8 File Offset: 0x000029C8
		public unsafe bool infiniteClipApplyFootIK
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_infiniteClipApplyFootIK_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_infiniteClipApplyFootIK_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000088 RID: 136 RVA: 0x0000481C File Offset: 0x00002A1C
		// (set) Token: 0x06000089 RID: 137 RVA: 0x0000486C File Offset: 0x00002A6C
		public unsafe double infiniteClipTimeOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_infiniteClipTimeOffset_Internal_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_infiniteClipTimeOffset_Internal_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000048C0 File Offset: 0x00002AC0
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00004910 File Offset: 0x00002B10
		public unsafe TimelineClip.ClipExtrapolation infiniteClipPreExtrapolation
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 325682, RefRangeEnd = 325683, XrefRangeStart = 325682, XrefRangeEnd = 325683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_infiniteClipPreExtrapolation_Public_get_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_infiniteClipPreExtrapolation_Public_set_Void_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004964 File Offset: 0x00002B64
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000049B4 File Offset: 0x00002BB4
		public unsafe TimelineClip.ClipExtrapolation infiniteClipPostExtrapolation
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 512841, RefRangeEnd = 512842, XrefRangeStart = 512841, XrefRangeEnd = 512842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_infiniteClipPostExtrapolation_Public_get_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_infiniteClipPostExtrapolation_Public_set_Void_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004A08 File Offset: 0x00002C08
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00004A58 File Offset: 0x00002C58
		public unsafe AnimationPlayableAsset.LoopMode infiniteClipLoop
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_infiniteClipLoop_Internal_get_LoopMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_infiniteClipLoop_Internal_set_Void_LoopMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004AAC File Offset: 0x00002CAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132344, XrefRangeEnd = 1132348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetOffsets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_ResetOffsets_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004AF0 File Offset: 0x00002CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132348, XrefRangeEnd = 1132356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip CreateClip(AnimationClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_CreateClip_Public_TimelineClip_AnimationClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineClip>(intPtr3) : null;
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004B60 File Offset: 0x00002D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132356, XrefRangeEnd = 1132373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateInfiniteClip(string infiniteClipName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(infiniteClipName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_CreateInfiniteClip_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004BBC File Offset: 0x00002DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132373, XrefRangeEnd = 1132396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip CreateRecordableClip(string animClipName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(animClipName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_CreateRecordableClip_Public_TimelineClip_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineClip>(intPtr3) : null;
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004C2C File Offset: 0x00002E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132396, XrefRangeEnd = 1132399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCreateClip(TimelineClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimationTrack.NativeMethodInfoPtr_OnCreateClip_Protected_Virtual_Void_TimelineClip_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004C90 File Offset: 0x00002E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132399, XrefRangeEnd = 1132409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int CalculateItemsHash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimationTrack.NativeMethodInfoPtr_CalculateItemsHash_FamOrAssem_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004CEC File Offset: 0x00002EEC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateClipOffsets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_UpdateClipOffsets_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004D30 File Offset: 0x00002F30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1132460, RefRangeEnd = 1132461, XrefRangeStart = 1132409, XrefRangeEnd = 1132460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Playable CompileTrackPlayable(PlayableGraph graph, AnimationTrack track, GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode)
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
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tree);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_CompileTrackPlayable_Private_Playable_PlayableGraph_AnimationTrack_GameObject_IntervalTree_1_RuntimeElement_AppliedOffsetMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004DF0 File Offset: 0x00002FF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132461, XrefRangeEnd = 1132465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Playable UnityEngine_Timeline_ILayerable_CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_UnityEngine_Timeline_ILayerable_CreateLayerMixer_Private_Virtual_Final_New_Playable_PlayableGraph_GameObject_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004E80 File Offset: 0x00003080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132465, XrefRangeEnd = 1132575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Playable CreateMixerPlayableGraph(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimationTrack.NativeMethodInfoPtr_CreateMixerPlayableGraph_Internal_Virtual_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004F20 File Offset: 0x00003120
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDefaultBlendCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_GetDefaultBlendCount_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004F70 File Offset: 0x00003170
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttachDefaultBlend(PlayableGraph graph, AnimationLayerMixerPlayable mixer, bool requireOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mixer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requireOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_AttachDefaultBlend_Private_Void_PlayableGraph_AnimationLayerMixerPlayable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004FEC File Offset: 0x000031EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132575, XrefRangeEnd = 1132586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Playable AttachOffsetPlayable(PlayableGraph graph, Playable playable, Vector3 pos, Quaternion rot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_AttachOffsetPlayable_Private_Playable_PlayableGraph_Playable_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005088 File Offset: 0x00003288
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1132588, RefRangeEnd = 1132589, XrefRangeStart = 1132586, XrefRangeEnd = 1132588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RequiresMotionXPlayable(AppliedOffsetMode mode, GameObject gameObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_RequiresMotionXPlayable_Private_Boolean_AppliedOffsetMode_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005104 File Offset: 0x00003304
		[CallerCount(0)]
		public unsafe static bool UsesAbsoluteMotion(AppliedOffsetMode mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_UsesAbsoluteMotion_Private_Static_Boolean_AppliedOffsetMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005158 File Offset: 0x00003358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132589, XrefRangeEnd = 1132601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasController(GameObject gameObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_HasController_Private_Boolean_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000051C0 File Offset: 0x000033C0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1132626, RefRangeEnd = 1132630, XrefRangeStart = 1132601, XrefRangeEnd = 1132626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Animator GetBinding(PlayableDirector director)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_GetBinding_Internal_Animator_PlayableDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr3) : null;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005230 File Offset: 0x00003430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132630, XrefRangeEnd = 1132634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnimationLayerMixerPlayable CreateGroupMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inputCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_CreateGroupMixer_Private_Static_AnimationLayerMixerPlayable_PlayableGraph_GameObject_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000052B0 File Offset: 0x000034B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1132671, RefRangeEnd = 1132672, XrefRangeStart = 1132634, XrefRangeEnd = 1132671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Playable CreateInfiniteTrackPlayable(PlayableGraph graph, GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode)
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
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_CreateInfiniteTrackPlayable_Private_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_AppliedOffsetMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005358 File Offset: 0x00003558
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1132685, RefRangeEnd = 1132687, XrefRangeStart = 1132672, XrefRangeEnd = 1132685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Playable ApplyTrackOffset(PlayableGraph graph, Playable root, GameObject go, AppliedOffsetMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref root;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(go);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_ApplyTrackOffset_Private_Playable_PlayableGraph_Playable_GameObject_AppliedOffsetMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000053F8 File Offset: 0x000035F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132687, XrefRangeEnd = 1132694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetEvaluationTime(out double outStart, out double outDuration)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimationTrack.NativeMethodInfoPtr_GetEvaluationTime_Internal_Virtual_Void_byref_Double_byref_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000546C File Offset: 0x0000366C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132694, XrefRangeEnd = 1132705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetSequenceTime(out double outStart, out double outDuration)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimationTrack.NativeMethodInfoPtr_GetSequenceTime_Internal_Virtual_Void_byref_Double_byref_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000054E0 File Offset: 0x000036E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1132739, RefRangeEnd = 1132741, XrefRangeStart = 1132705, XrefRangeEnd = 1132739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignAnimationClip(TimelineClip clip, AnimationClip animClip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(animClip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_AssignAnimationClip_Private_Void_TimelineClip_AnimationClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005554 File Offset: 0x00003754
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimationTrack.NativeMethodInfoPtr_GatherProperties_Public_Virtual_Void_PlayableDirector_IPropertyCollector_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000055D0 File Offset: 0x000037D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1132789, RefRangeEnd = 1132790, XrefRangeStart = 1132741, XrefRangeEnd = 1132789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetAnimationClips(List<AnimationClip> animClips)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(animClips);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_GetAnimationClips_Private_Void_List_1_AnimationClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000562C File Offset: 0x0000382C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1132807, RefRangeEnd = 1132808, XrefRangeStart = 1132790, XrefRangeEnd = 1132807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppliedOffsetMode GetOffsetMode(GameObject go, bool animatesRootTransform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(go);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref animatesRootTransform;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_GetOffsetMode_Private_AppliedOffsetMode_GameObject_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000056A8 File Offset: 0x000038A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1132844, RefRangeEnd = 1132847, XrefRangeStart = 1132808, XrefRangeEnd = 1132844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRootTransformDisabledByMask(GameObject gameObject, Transform genericRootNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericRootNode);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_IsRootTransformDisabledByMask_Private_Boolean_GameObject_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005728 File Offset: 0x00003928
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1132903, RefRangeEnd = 1132904, XrefRangeStart = 1132847, XrefRangeEnd = 1132903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Transform GetGenericRootNode(GameObject gameObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_GetGenericRootNode_Private_Transform_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005798 File Offset: 0x00003998
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1132936, RefRangeEnd = 1132941, XrefRangeStart = 1132904, XrefRangeEnd = 1132936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AnimatesRootTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_AnimatesRootTransform_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000057E8 File Offset: 0x000039E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132941, XrefRangeEnd = 1132971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Transform FindInHierarchyBreadthFirst(Transform t, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_FindInHierarchyBreadthFirst_Private_Static_Transform_Transform_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00005860 File Offset: 0x00003A60
		// (set) Token: 0x060000AF RID: 175 RVA: 0x000058B0 File Offset: 0x00003AB0
		public unsafe Vector3 openClipOffsetPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_openClipOffsetPosition_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_openClipOffsetPosition_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00005904 File Offset: 0x00003B04
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00005954 File Offset: 0x00003B54
		public unsafe Quaternion openClipOffsetRotation
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_openClipOffsetRotation_Public_get_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_openClipOffsetRotation_Public_set_Void_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x000059A8 File Offset: 0x00003BA8
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x000059F8 File Offset: 0x00003BF8
		public unsafe Vector3 openClipOffsetEulerAngles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_openClipOffsetEulerAngles_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_openClipOffsetEulerAngles_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00005A4C File Offset: 0x00003C4C
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00005A9C File Offset: 0x00003C9C
		public unsafe TimelineClip.ClipExtrapolation openClipPreExtrapolation
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 325682, RefRangeEnd = 325683, XrefRangeStart = 325682, XrefRangeEnd = 325683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_openClipPreExtrapolation_Public_get_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_openClipPreExtrapolation_Public_set_Void_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00005AF0 File Offset: 0x00003CF0
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00005B40 File Offset: 0x00003D40
		public unsafe TimelineClip.ClipExtrapolation openClipPostExtrapolation
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 512841, RefRangeEnd = 512842, XrefRangeStart = 512841, XrefRangeEnd = 512842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_get_openClipPostExtrapolation_Public_get_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr_set_openClipPostExtrapolation_Public_set_Void_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005B94 File Offset: 0x00003D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132971, XrefRangeEnd = 1132983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnUpgradeFromVersion(int oldVersion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldVersion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AnimationTrack.NativeMethodInfoPtr_OnUpgradeFromVersion_Internal_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005BF4 File Offset: 0x00003DF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132983, XrefRangeEnd = 1133003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnimationTrack()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005C40 File Offset: 0x00003E40
		// Note: this type is marked as 'beforefieldinit'.
		static AnimationTrack()
		{
			Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "AnimationTrack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr);
			AnimationTrack.NativeFieldInfoPtr_k_DefaultInfiniteClipName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "k_DefaultInfiniteClipName");
			AnimationTrack.NativeFieldInfoPtr_k_DefaultRecordableClipName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "k_DefaultRecordableClipName");
			AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipPreExtrapolation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_InfiniteClipPreExtrapolation");
			AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipPostExtrapolation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_InfiniteClipPostExtrapolation");
			AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipOffsetPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_InfiniteClipOffsetPosition");
			AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipOffsetEulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_InfiniteClipOffsetEulerAngles");
			AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_InfiniteClipTimeOffset");
			AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipRemoveOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_InfiniteClipRemoveOffset");
			AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipApplyFootIK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_InfiniteClipApplyFootIK");
			AnimationTrack.NativeFieldInfoPtr_mInfiniteClipLoop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "mInfiniteClipLoop");
			AnimationTrack.NativeFieldInfoPtr_m_MatchTargetFields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_MatchTargetFields");
			AnimationTrack.NativeFieldInfoPtr_m_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_Position");
			AnimationTrack.NativeFieldInfoPtr_m_EulerAngles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_EulerAngles");
			AnimationTrack.NativeFieldInfoPtr_m_AvatarMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_AvatarMask");
			AnimationTrack.NativeFieldInfoPtr_m_ApplyAvatarMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_ApplyAvatarMask");
			AnimationTrack.NativeFieldInfoPtr_m_TrackOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_TrackOffset");
			AnimationTrack.NativeFieldInfoPtr_m_InfiniteClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_InfiniteClip");
			AnimationTrack.NativeFieldInfoPtr_s_CachedQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "s_CachedQueue");
			AnimationTrack.NativeFieldInfoPtr_m_OpenClipOffsetRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_OpenClipOffsetRotation");
			AnimationTrack.NativeFieldInfoPtr_m_Rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_Rotation");
			AnimationTrack.NativeFieldInfoPtr_m_ApplyOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "m_ApplyOffsets");
			AnimationTrack.NativeMethodInfoPtr_get_position_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663347);
			AnimationTrack.NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663348);
			AnimationTrack.NativeMethodInfoPtr_get_rotation_Public_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663349);
			AnimationTrack.NativeMethodInfoPtr_set_rotation_Public_set_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663350);
			AnimationTrack.NativeMethodInfoPtr_get_eulerAngles_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663351);
			AnimationTrack.NativeMethodInfoPtr_set_eulerAngles_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663352);
			AnimationTrack.NativeMethodInfoPtr_get_applyOffsets_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663353);
			AnimationTrack.NativeMethodInfoPtr_set_applyOffsets_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663354);
			AnimationTrack.NativeMethodInfoPtr_get_trackOffset_Public_get_TrackOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663355);
			AnimationTrack.NativeMethodInfoPtr_set_trackOffset_Public_set_Void_TrackOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663356);
			AnimationTrack.NativeMethodInfoPtr_get_matchTargetFields_Public_get_MatchTargetFields_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663357);
			AnimationTrack.NativeMethodInfoPtr_set_matchTargetFields_Public_set_Void_MatchTargetFields_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663358);
			AnimationTrack.NativeMethodInfoPtr_get_infiniteClip_Public_get_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663359);
			AnimationTrack.NativeMethodInfoPtr_set_infiniteClip_Internal_set_Void_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663360);
			AnimationTrack.NativeMethodInfoPtr_get_infiniteClipRemoveOffset_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663361);
			AnimationTrack.NativeMethodInfoPtr_set_infiniteClipRemoveOffset_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663362);
			AnimationTrack.NativeMethodInfoPtr_get_avatarMask_Public_get_AvatarMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663363);
			AnimationTrack.NativeMethodInfoPtr_set_avatarMask_Public_set_Void_AvatarMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663364);
			AnimationTrack.NativeMethodInfoPtr_get_applyAvatarMask_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663365);
			AnimationTrack.NativeMethodInfoPtr_set_applyAvatarMask_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663366);
			AnimationTrack.NativeMethodInfoPtr_CanCompileClips_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663367);
			AnimationTrack.NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663368);
			AnimationTrack.NativeMethodInfoPtr_get_inClipMode_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663369);
			AnimationTrack.NativeMethodInfoPtr_get_infiniteClipOffsetPosition_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663370);
			AnimationTrack.NativeMethodInfoPtr_set_infiniteClipOffsetPosition_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663371);
			AnimationTrack.NativeMethodInfoPtr_get_infiniteClipOffsetRotation_Public_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663372);
			AnimationTrack.NativeMethodInfoPtr_set_infiniteClipOffsetRotation_Public_set_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663373);
			AnimationTrack.NativeMethodInfoPtr_get_infiniteClipOffsetEulerAngles_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663374);
			AnimationTrack.NativeMethodInfoPtr_set_infiniteClipOffsetEulerAngles_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663375);
			AnimationTrack.NativeMethodInfoPtr_get_infiniteClipApplyFootIK_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663376);
			AnimationTrack.NativeMethodInfoPtr_set_infiniteClipApplyFootIK_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663377);
			AnimationTrack.NativeMethodInfoPtr_get_infiniteClipTimeOffset_Internal_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663378);
			AnimationTrack.NativeMethodInfoPtr_set_infiniteClipTimeOffset_Internal_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663379);
			AnimationTrack.NativeMethodInfoPtr_get_infiniteClipPreExtrapolation_Public_get_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663380);
			AnimationTrack.NativeMethodInfoPtr_set_infiniteClipPreExtrapolation_Public_set_Void_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663381);
			AnimationTrack.NativeMethodInfoPtr_get_infiniteClipPostExtrapolation_Public_get_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663382);
			AnimationTrack.NativeMethodInfoPtr_set_infiniteClipPostExtrapolation_Public_set_Void_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663383);
			AnimationTrack.NativeMethodInfoPtr_get_infiniteClipLoop_Internal_get_LoopMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663384);
			AnimationTrack.NativeMethodInfoPtr_set_infiniteClipLoop_Internal_set_Void_LoopMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663385);
			AnimationTrack.NativeMethodInfoPtr_ResetOffsets_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663386);
			AnimationTrack.NativeMethodInfoPtr_CreateClip_Public_TimelineClip_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663387);
			AnimationTrack.NativeMethodInfoPtr_CreateInfiniteClip_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663388);
			AnimationTrack.NativeMethodInfoPtr_CreateRecordableClip_Public_TimelineClip_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663389);
			AnimationTrack.NativeMethodInfoPtr_OnCreateClip_Protected_Virtual_Void_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663390);
			AnimationTrack.NativeMethodInfoPtr_CalculateItemsHash_FamOrAssem_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663391);
			AnimationTrack.NativeMethodInfoPtr_UpdateClipOffsets_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663392);
			AnimationTrack.NativeMethodInfoPtr_CompileTrackPlayable_Private_Playable_PlayableGraph_AnimationTrack_GameObject_IntervalTree_1_RuntimeElement_AppliedOffsetMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663393);
			AnimationTrack.NativeMethodInfoPtr_UnityEngine_Timeline_ILayerable_CreateLayerMixer_Private_Virtual_Final_New_Playable_PlayableGraph_GameObject_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663394);
			AnimationTrack.NativeMethodInfoPtr_CreateMixerPlayableGraph_Internal_Virtual_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663395);
			AnimationTrack.NativeMethodInfoPtr_GetDefaultBlendCount_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663396);
			AnimationTrack.NativeMethodInfoPtr_AttachDefaultBlend_Private_Void_PlayableGraph_AnimationLayerMixerPlayable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663397);
			AnimationTrack.NativeMethodInfoPtr_AttachOffsetPlayable_Private_Playable_PlayableGraph_Playable_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663398);
			AnimationTrack.NativeMethodInfoPtr_RequiresMotionXPlayable_Private_Boolean_AppliedOffsetMode_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663399);
			AnimationTrack.NativeMethodInfoPtr_UsesAbsoluteMotion_Private_Static_Boolean_AppliedOffsetMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663400);
			AnimationTrack.NativeMethodInfoPtr_HasController_Private_Boolean_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663401);
			AnimationTrack.NativeMethodInfoPtr_GetBinding_Internal_Animator_PlayableDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663402);
			AnimationTrack.NativeMethodInfoPtr_CreateGroupMixer_Private_Static_AnimationLayerMixerPlayable_PlayableGraph_GameObject_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663403);
			AnimationTrack.NativeMethodInfoPtr_CreateInfiniteTrackPlayable_Private_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_AppliedOffsetMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663404);
			AnimationTrack.NativeMethodInfoPtr_ApplyTrackOffset_Private_Playable_PlayableGraph_Playable_GameObject_AppliedOffsetMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663405);
			AnimationTrack.NativeMethodInfoPtr_GetEvaluationTime_Internal_Virtual_Void_byref_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663406);
			AnimationTrack.NativeMethodInfoPtr_GetSequenceTime_Internal_Virtual_Void_byref_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663407);
			AnimationTrack.NativeMethodInfoPtr_AssignAnimationClip_Private_Void_TimelineClip_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663408);
			AnimationTrack.NativeMethodInfoPtr_GatherProperties_Public_Virtual_Void_PlayableDirector_IPropertyCollector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663409);
			AnimationTrack.NativeMethodInfoPtr_GetAnimationClips_Private_Void_List_1_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663410);
			AnimationTrack.NativeMethodInfoPtr_GetOffsetMode_Private_AppliedOffsetMode_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663411);
			AnimationTrack.NativeMethodInfoPtr_IsRootTransformDisabledByMask_Private_Boolean_GameObject_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663412);
			AnimationTrack.NativeMethodInfoPtr_GetGenericRootNode_Private_Transform_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663413);
			AnimationTrack.NativeMethodInfoPtr_AnimatesRootTransform_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663414);
			AnimationTrack.NativeMethodInfoPtr_FindInHierarchyBreadthFirst_Private_Static_Transform_Transform_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663415);
			AnimationTrack.NativeMethodInfoPtr_get_openClipOffsetPosition_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663416);
			AnimationTrack.NativeMethodInfoPtr_set_openClipOffsetPosition_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663417);
			AnimationTrack.NativeMethodInfoPtr_get_openClipOffsetRotation_Public_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663418);
			AnimationTrack.NativeMethodInfoPtr_set_openClipOffsetRotation_Public_set_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663419);
			AnimationTrack.NativeMethodInfoPtr_get_openClipOffsetEulerAngles_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663420);
			AnimationTrack.NativeMethodInfoPtr_set_openClipOffsetEulerAngles_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663421);
			AnimationTrack.NativeMethodInfoPtr_get_openClipPreExtrapolation_Public_get_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663422);
			AnimationTrack.NativeMethodInfoPtr_set_openClipPreExtrapolation_Public_set_Void_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663423);
			AnimationTrack.NativeMethodInfoPtr_get_openClipPostExtrapolation_Public_get_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663424);
			AnimationTrack.NativeMethodInfoPtr_set_openClipPostExtrapolation_Public_set_Void_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663425);
			AnimationTrack.NativeMethodInfoPtr_OnUpgradeFromVersion_Internal_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663426);
			AnimationTrack.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, 100663427);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00006468 File Offset: 0x00004668
		public AnimationTrack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00006474 File Offset: 0x00004674
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00006494 File Offset: 0x00004694
		public unsafe static string k_DefaultInfiniteClipName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AnimationTrack.NativeFieldInfoPtr_k_DefaultInfiniteClipName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnimationTrack.NativeFieldInfoPtr_k_DefaultInfiniteClipName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000064AC File Offset: 0x000046AC
		// (set) Token: 0x060000BF RID: 191 RVA: 0x000064CC File Offset: 0x000046CC
		public unsafe static string k_DefaultRecordableClipName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AnimationTrack.NativeFieldInfoPtr_k_DefaultRecordableClipName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnimationTrack.NativeFieldInfoPtr_k_DefaultRecordableClipName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000064E4 File Offset: 0x000046E4
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x0000650C File Offset: 0x0000470C
		public unsafe TimelineClip.ClipExtrapolation m_InfiniteClipPreExtrapolation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipPreExtrapolation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipPreExtrapolation)) = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00006530 File Offset: 0x00004730
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00006558 File Offset: 0x00004758
		public unsafe TimelineClip.ClipExtrapolation m_InfiniteClipPostExtrapolation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipPostExtrapolation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipPostExtrapolation)) = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x0000657C File Offset: 0x0000477C
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x000065A4 File Offset: 0x000047A4
		public unsafe Vector3 m_InfiniteClipOffsetPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipOffsetPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipOffsetPosition)) = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000065C8 File Offset: 0x000047C8
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x000065F0 File Offset: 0x000047F0
		public unsafe Vector3 m_InfiniteClipOffsetEulerAngles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipOffsetEulerAngles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipOffsetEulerAngles)) = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00006614 File Offset: 0x00004814
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000663C File Offset: 0x0000483C
		public unsafe double m_InfiniteClipTimeOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipTimeOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipTimeOffset)) = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00006660 File Offset: 0x00004860
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00006688 File Offset: 0x00004888
		public unsafe bool m_InfiniteClipRemoveOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipRemoveOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipRemoveOffset)) = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000066AC File Offset: 0x000048AC
		// (set) Token: 0x060000CD RID: 205 RVA: 0x000066D4 File Offset: 0x000048D4
		public unsafe bool m_InfiniteClipApplyFootIK
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipApplyFootIK);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClipApplyFootIK)) = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000CE RID: 206 RVA: 0x000066F8 File Offset: 0x000048F8
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00006720 File Offset: 0x00004920
		public unsafe AnimationPlayableAsset.LoopMode mInfiniteClipLoop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_mInfiniteClipLoop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_mInfiniteClipLoop)) = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00006744 File Offset: 0x00004944
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x0000676C File Offset: 0x0000496C
		public unsafe MatchTargetFields m_MatchTargetFields
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_MatchTargetFields);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_MatchTargetFields)) = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00006790 File Offset: 0x00004990
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x000067B8 File Offset: 0x000049B8
		public unsafe Vector3 m_Position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_Position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_Position)) = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000067DC File Offset: 0x000049DC
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00006804 File Offset: 0x00004A04
		public unsafe Vector3 m_EulerAngles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_EulerAngles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_EulerAngles)) = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00006828 File Offset: 0x00004A28
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x0000685C File Offset: 0x00004A5C
		public unsafe AvatarMask m_AvatarMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_AvatarMask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AvatarMask>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_AvatarMask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00006884 File Offset: 0x00004A84
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x000068AC File Offset: 0x00004AAC
		public unsafe bool m_ApplyAvatarMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_ApplyAvatarMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_ApplyAvatarMask)) = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000068D0 File Offset: 0x00004AD0
		// (set) Token: 0x060000DB RID: 219 RVA: 0x000068F8 File Offset: 0x00004AF8
		public unsafe TrackOffset m_TrackOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_TrackOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_TrackOffset)) = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000DC RID: 220 RVA: 0x0000691C File Offset: 0x00004B1C
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00006950 File Offset: 0x00004B50
		public unsafe AnimationClip m_InfiniteClip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClip);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_InfiniteClip), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00006978 File Offset: 0x00004B78
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000069A3 File Offset: 0x00004BA3
		public unsafe static Queue<Transform> s_CachedQueue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AnimationTrack.NativeFieldInfoPtr_s_CachedQueue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<Transform>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnimationTrack.NativeFieldInfoPtr_s_CachedQueue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000069B8 File Offset: 0x00004BB8
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x000069E0 File Offset: 0x00004BE0
		public unsafe Quaternion m_OpenClipOffsetRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_OpenClipOffsetRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_OpenClipOffsetRotation)) = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00006A04 File Offset: 0x00004C04
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00006A2C File Offset: 0x00004C2C
		public unsafe Quaternion m_Rotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_Rotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_Rotation)) = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00006A50 File Offset: 0x00004C50
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00006A78 File Offset: 0x00004C78
		public unsafe bool m_ApplyOffsets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_ApplyOffsets);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack.NativeFieldInfoPtr_m_ApplyOffsets)) = value;
			}
		}

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultInfiniteClipName;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultRecordableClipName;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr_m_InfiniteClipPreExtrapolation;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr_m_InfiniteClipPostExtrapolation;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr_m_InfiniteClipOffsetPosition;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_m_InfiniteClipOffsetEulerAngles;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_m_InfiniteClipTimeOffset;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr_m_InfiniteClipRemoveOffset;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr_m_InfiniteClipApplyFootIK;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr_mInfiniteClipLoop;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr_m_MatchTargetFields;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr_m_Position;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_m_EulerAngles;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_m_AvatarMask;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_m_ApplyAvatarMask;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_m_TrackOffset;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_m_InfiniteClip;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_s_CachedQueue;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_m_OpenClipOffsetRotation;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_m_Rotation;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr_m_ApplyOffsets;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_get_position_Public_get_Vector3_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_set_position_Public_set_Void_Vector3_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_get_rotation_Public_get_Quaternion_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_set_rotation_Public_set_Void_Quaternion_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_get_eulerAngles_Public_get_Vector3_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_set_eulerAngles_Public_set_Void_Vector3_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_get_applyOffsets_Public_get_Boolean_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_set_applyOffsets_Public_set_Void_Boolean_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_get_trackOffset_Public_get_TrackOffset_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_set_trackOffset_Public_set_Void_TrackOffset_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_get_matchTargetFields_Public_get_MatchTargetFields_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_set_matchTargetFields_Public_set_Void_MatchTargetFields_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_get_infiniteClip_Public_get_AnimationClip_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_set_infiniteClip_Internal_set_Void_AnimationClip_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_get_infiniteClipRemoveOffset_Internal_get_Boolean_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_set_infiniteClipRemoveOffset_Internal_set_Void_Boolean_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_get_avatarMask_Public_get_AvatarMask_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_set_avatarMask_Public_set_Void_AvatarMask_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_get_applyAvatarMask_Public_get_Boolean_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_set_applyAvatarMask_Public_set_Void_Boolean_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_CanCompileClips_Internal_Virtual_Boolean_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_get_inClipMode_Public_get_Boolean_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_get_infiniteClipOffsetPosition_Public_get_Vector3_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_set_infiniteClipOffsetPosition_Public_set_Void_Vector3_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_get_infiniteClipOffsetRotation_Public_get_Quaternion_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_set_infiniteClipOffsetRotation_Public_set_Void_Quaternion_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_get_infiniteClipOffsetEulerAngles_Public_get_Vector3_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_set_infiniteClipOffsetEulerAngles_Public_set_Void_Vector3_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_get_infiniteClipApplyFootIK_Internal_get_Boolean_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_set_infiniteClipApplyFootIK_Internal_set_Void_Boolean_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_get_infiniteClipTimeOffset_Internal_get_Double_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_set_infiniteClipTimeOffset_Internal_set_Void_Double_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_get_infiniteClipPreExtrapolation_Public_get_ClipExtrapolation_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_set_infiniteClipPreExtrapolation_Public_set_Void_ClipExtrapolation_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_get_infiniteClipPostExtrapolation_Public_get_ClipExtrapolation_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_set_infiniteClipPostExtrapolation_Public_set_Void_ClipExtrapolation_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_get_infiniteClipLoop_Internal_get_LoopMode_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_set_infiniteClipLoop_Internal_set_Void_LoopMode_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_ResetOffsets_Private_Void_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_CreateClip_Public_TimelineClip_AnimationClip_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_CreateInfiniteClip_Public_Void_String_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_CreateRecordableClip_Public_TimelineClip_String_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_OnCreateClip_Protected_Virtual_Void_TimelineClip_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_CalculateItemsHash_FamOrAssem_Virtual_Int32_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_UpdateClipOffsets_Internal_Void_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_CompileTrackPlayable_Private_Playable_PlayableGraph_AnimationTrack_GameObject_IntervalTree_1_RuntimeElement_AppliedOffsetMode_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Timeline_ILayerable_CreateLayerMixer_Private_Virtual_Final_New_Playable_PlayableGraph_GameObject_Int32_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_CreateMixerPlayableGraph_Internal_Virtual_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultBlendCount_Private_Int32_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_AttachDefaultBlend_Private_Void_PlayableGraph_AnimationLayerMixerPlayable_Boolean_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_AttachOffsetPlayable_Private_Playable_PlayableGraph_Playable_Vector3_Quaternion_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_RequiresMotionXPlayable_Private_Boolean_AppliedOffsetMode_GameObject_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_UsesAbsoluteMotion_Private_Static_Boolean_AppliedOffsetMode_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_HasController_Private_Boolean_GameObject_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_GetBinding_Internal_Animator_PlayableDirector_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_CreateGroupMixer_Private_Static_AnimationLayerMixerPlayable_PlayableGraph_GameObject_Int32_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_CreateInfiniteTrackPlayable_Private_Playable_PlayableGraph_GameObject_IntervalTree_1_RuntimeElement_AppliedOffsetMode_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTrackOffset_Private_Playable_PlayableGraph_Playable_GameObject_AppliedOffsetMode_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_GetEvaluationTime_Internal_Virtual_Void_byref_Double_byref_Double_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_GetSequenceTime_Internal_Virtual_Void_byref_Double_byref_Double_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_AssignAnimationClip_Private_Void_TimelineClip_AnimationClip_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_GatherProperties_Public_Virtual_Void_PlayableDirector_IPropertyCollector_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_GetAnimationClips_Private_Void_List_1_AnimationClip_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_GetOffsetMode_Private_AppliedOffsetMode_GameObject_Boolean_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_IsRootTransformDisabledByMask_Private_Boolean_GameObject_Transform_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_GetGenericRootNode_Private_Transform_GameObject_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_AnimatesRootTransform_Internal_Boolean_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_FindInHierarchyBreadthFirst_Private_Static_Transform_Transform_String_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_get_openClipOffsetPosition_Public_get_Vector3_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_set_openClipOffsetPosition_Public_set_Void_Vector3_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_get_openClipOffsetRotation_Public_get_Quaternion_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_set_openClipOffsetRotation_Public_set_Void_Quaternion_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_get_openClipOffsetEulerAngles_Public_get_Vector3_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_set_openClipOffsetEulerAngles_Public_set_Void_Vector3_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_get_openClipPreExtrapolation_Public_get_ClipExtrapolation_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_set_openClipPreExtrapolation_Public_set_Void_ClipExtrapolation_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_get_openClipPostExtrapolation_Public_get_ClipExtrapolation_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_set_openClipPostExtrapolation_Public_set_Void_ClipExtrapolation_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_OnUpgradeFromVersion_Internal_Virtual_Void_Int32_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000D RID: 13
		public static class AnimationTrackUpgrade : Object
		{
			// Token: 0x060000E6 RID: 230 RVA: 0x00006A9C File Offset: 0x00004C9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132301, XrefRangeEnd = 1132305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ConvertRotationsToEuler(AnimationTrack track)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.AnimationTrackUpgrade.NativeMethodInfoPtr_ConvertRotationsToEuler_Public_Static_Void_AnimationTrack_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000E7 RID: 231 RVA: 0x00006AE8 File Offset: 0x00004CE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132305, XrefRangeEnd = 1132309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ConvertRootMotion(AnimationTrack track)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.AnimationTrackUpgrade.NativeMethodInfoPtr_ConvertRootMotion_Public_Static_Void_AnimationTrack_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000E8 RID: 232 RVA: 0x00006B34 File Offset: 0x00004D34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132309, XrefRangeEnd = 1132312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ConvertInfiniteTrack(AnimationTrack track)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack.AnimationTrackUpgrade.NativeMethodInfoPtr_ConvertInfiniteTrack_Public_Static_Void_AnimationTrack_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000E9 RID: 233 RVA: 0x00006B80 File Offset: 0x00004D80
			// Note: this type is marked as 'beforefieldinit'.
			static AnimationTrackUpgrade()
			{
				Il2CppClassPointerStore<AnimationTrack.AnimationTrackUpgrade>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "AnimationTrackUpgrade");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationTrack.AnimationTrackUpgrade>.NativeClassPtr);
				AnimationTrack.AnimationTrackUpgrade.NativeMethodInfoPtr_ConvertRotationsToEuler_Public_Static_Void_AnimationTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack.AnimationTrackUpgrade>.NativeClassPtr, 100663429);
				AnimationTrack.AnimationTrackUpgrade.NativeMethodInfoPtr_ConvertRootMotion_Public_Static_Void_AnimationTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack.AnimationTrackUpgrade>.NativeClassPtr, 100663430);
				AnimationTrack.AnimationTrackUpgrade.NativeMethodInfoPtr_ConvertInfiniteTrack_Public_Static_Void_AnimationTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack.AnimationTrackUpgrade>.NativeClassPtr, 100663431);
			}

			// Token: 0x060000EA RID: 234 RVA: 0x0000225C File Offset: 0x0000045C
			public AnimationTrackUpgrade(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040000CA RID: 202
			private static readonly IntPtr NativeMethodInfoPtr_ConvertRotationsToEuler_Public_Static_Void_AnimationTrack_0;

			// Token: 0x040000CB RID: 203
			private static readonly IntPtr NativeMethodInfoPtr_ConvertRootMotion_Public_Static_Void_AnimationTrack_0;

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeMethodInfoPtr_ConvertInfiniteTrack_Public_Static_Void_AnimationTrack_0;
		}

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("UnityEngine.Timeline.AnimationTrack/<get_outputs>d__49")]
		public sealed class _get_outputs_d__49 : Object
		{
			// Token: 0x060000EB RID: 235 RVA: 0x00006BE8 File Offset: 0x00004DE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _get_outputs_d__49(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000EC RID: 236 RVA: 0x00006C48 File Offset: 0x00004E48
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000ED RID: 237 RVA: 0x00006C8C File Offset: 0x00004E8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x060000EE RID: 238 RVA: 0x00006CDC File Offset: 0x00004EDC
			public unsafe PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Playables_PlayableBinding__get_Current_Private_Virtual_Final_New_get_PlayableBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new PlayableBinding(intPtr);
				}
			}

			// Token: 0x060000EF RID: 239 RVA: 0x00006D28 File Offset: 0x00004F28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132312, XrefRangeEnd = 1132318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x060000F0 RID: 240 RVA: 0x00006D6C File Offset: 0x00004F6C
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132318, XrefRangeEnd = 1132321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x00006DC4 File Offset: 0x00004FC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1132321, XrefRangeEnd = 1132323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<PlayableBinding> System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_PlayableBinding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<PlayableBinding>>(intPtr3) : null;
			}

			// Token: 0x060000F2 RID: 242 RVA: 0x00006E1C File Offset: 0x0000501C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060000F3 RID: 243 RVA: 0x00006E74 File Offset: 0x00005074
			// Note: this type is marked as 'beforefieldinit'.
			static _get_outputs_d__49()
			{
				Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AnimationTrack>.NativeClassPtr, "<get_outputs>d__49");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr);
				AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, "<>1__state");
				AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Private_PlayableBinding_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, "<>2__current");
				AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, "<>l__initialThreadId");
				AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Public_AnimationTrack_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, "<>4__this");
				AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, 100663432);
				AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, 100663433);
				AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, 100663434);
				AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Playables_PlayableBinding__get_Current_Private_Virtual_Final_New_get_PlayableBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, 100663435);
				AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, 100663436);
				AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, 100663437);
				AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_PlayableBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, 100663438);
				AnimationTrack._get_outputs_d__49.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimationTrack._get_outputs_d__49>.NativeClassPtr, 100663439);
			}

			// Token: 0x060000F4 RID: 244 RVA: 0x0000225C File Offset: 0x0000045C
			public _get_outputs_d__49(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060000F5 RID: 245 RVA: 0x00006F90 File Offset: 0x00005190
			// (set) Token: 0x060000F6 RID: 246 RVA: 0x00006FB8 File Offset: 0x000051B8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x060000F7 RID: 247 RVA: 0x00006FDC File Offset: 0x000051DC
			// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000700E File Offset: 0x0000520E
			public PlayableBinding field_Private_PlayableBinding_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Private_PlayableBinding_0);
					return new PlayableBinding(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Private_PlayableBinding_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<PlayableBinding>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060000F9 RID: 249 RVA: 0x00007044 File Offset: 0x00005244
			// (set) Token: 0x060000FA RID: 250 RVA: 0x0000706C File Offset: 0x0000526C
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x060000FB RID: 251 RVA: 0x00007090 File Offset: 0x00005290
			// (set) Token: 0x060000FC RID: 252 RVA: 0x000070C4 File Offset: 0x000052C4
			public unsafe AnimationTrack field_Public_AnimationTrack_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Public_AnimationTrack_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationTrack>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimationTrack._get_outputs_d__49.NativeFieldInfoPtr_field_Public_AnimationTrack_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_PlayableBinding_0;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040000D0 RID: 208
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_AnimationTrack_0;

			// Token: 0x040000D1 RID: 209
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040000D2 RID: 210
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000D3 RID: 211
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_Playables_PlayableBinding__get_Current_Private_Virtual_Final_New_get_PlayableBinding_0;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_Playables_PlayableBinding__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_PlayableBinding_0;

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
