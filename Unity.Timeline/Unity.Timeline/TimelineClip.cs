using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Timeline
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class TimelineClip : Object
	{
		// Token: 0x06000103 RID: 259 RVA: 0x000072F0 File Offset: 0x000054F0
		[CallerCount(0)]
		public unsafe void UpgradeToLatestVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_UpgradeToLatestVersion_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00007334 File Offset: 0x00005534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133003, XrefRangeEnd = 1133017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineClip(TrackAsset parent)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr__ctor_Internal_Void_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00007398 File Offset: 0x00005598
		public unsafe double timeScale
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1133027, RefRangeEnd = 1133029, XrefRangeStart = 1133017, XrefRangeEnd = 1133027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_timeScale_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000106 RID: 262 RVA: 0x000073E8 File Offset: 0x000055E8
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00007438 File Offset: 0x00005638
		public unsafe double start
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_start_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1133041, RefRangeEnd = 1133043, XrefRangeStart = 1133029, XrefRangeEnd = 1133041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_set_start_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000748C File Offset: 0x0000568C
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000074DC File Offset: 0x000056DC
		public unsafe virtual double duration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_duration_Public_Virtual_Final_New_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1133051, RefRangeEnd = 1133055, XrefRangeStart = 1133043, XrefRangeEnd = 1133051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_set_duration_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00007530 File Offset: 0x00005730
		public unsafe double end
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_end_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00007580 File Offset: 0x00005780
		public unsafe double clipIn
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133055, XrefRangeEnd = 1133056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_clipIn_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000075D0 File Offset: 0x000057D0
		// (set) Token: 0x0600010D RID: 269 RVA: 0x0000761C File Offset: 0x0000581C
		public unsafe string displayName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_displayName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_set_displayName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00007678 File Offset: 0x00005878
		public unsafe virtual AnimationClip curves
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_curves_Public_Virtual_Final_New_get_AnimationClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr3) : null;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000076D0 File Offset: 0x000058D0
		public unsafe virtual string UnityEngine.Timeline.ICurvesOwner.defaultCurvesName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133056, XrefRangeEnd = 1133060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_defaultCurvesName_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000110 RID: 272 RVA: 0x0000771C File Offset: 0x0000591C
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00007774 File Offset: 0x00005974
		public unsafe virtual Object asset
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_asset_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_set_asset_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000112 RID: 274 RVA: 0x000077D0 File Offset: 0x000059D0
		public unsafe virtual Object UnityEngine.Timeline.ICurvesOwner.assetOwner
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_assetOwner_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00007828 File Offset: 0x00005A28
		public unsafe virtual TrackAsset UnityEngine.Timeline.ICurvesOwner.targetTrack
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_targetTrack_Private_Virtual_Final_New_get_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr3) : null;
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00007880 File Offset: 0x00005A80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TrackAsset GetParentTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_GetParentTrack_Public_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr3) : null;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000078D8 File Offset: 0x00005AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133060, XrefRangeEnd = 1133073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParentTrack_Internal(TrackAsset newParentTrack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newParentTrack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_SetParentTrack_Internal_Internal_Void_TrackAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00007934 File Offset: 0x00005B34
		public unsafe double easeInDuration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133073, XrefRangeEnd = 1133080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_easeInDuration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00007984 File Offset: 0x00005B84
		public unsafe double easeOutDuration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133080, XrefRangeEnd = 1133087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_easeOutDuration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000079D4 File Offset: 0x00005BD4
		public unsafe double blendInDuration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133087, XrefRangeEnd = 1133088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_blendInDuration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00007A24 File Offset: 0x00005C24
		public unsafe double blendOutDuration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133088, XrefRangeEnd = 1133089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_blendOutDuration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00007A74 File Offset: 0x00005C74
		public unsafe bool hasBlendIn
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133089, XrefRangeEnd = 1133090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_hasBlendIn_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00007AC4 File Offset: 0x00005CC4
		public unsafe bool hasBlendOut
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133090, XrefRangeEnd = 1133091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_hasBlendOut_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00007B14 File Offset: 0x00005D14
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00007B6C File Offset: 0x00005D6C
		public unsafe AnimationCurve mixInCurve
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133091, XrefRangeEnd = 1133097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_mixInCurve_Public_get_AnimationCurve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_set_mixInCurve_Public_set_Void_AnimationCurve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00007BC8 File Offset: 0x00005DC8
		public unsafe double mixInDuration
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1133099, RefRangeEnd = 1133100, XrefRangeStart = 1133097, XrefRangeEnd = 1133099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_mixInDuration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00007C18 File Offset: 0x00005E18
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00007C70 File Offset: 0x00005E70
		public unsafe AnimationCurve mixOutCurve
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133100, XrefRangeEnd = 1133106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_mixOutCurve_Public_get_AnimationCurve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_set_mixOutCurve_Public_set_Void_AnimationCurve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00007CCC File Offset: 0x00005ECC
		public unsafe double mixOutTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133106, XrefRangeEnd = 1133107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_mixOutTime_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00007D1C File Offset: 0x00005F1C
		public unsafe double mixOutDuration
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1133109, RefRangeEnd = 1133111, XrefRangeStart = 1133107, XrefRangeEnd = 1133109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_mixOutDuration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00007D6C File Offset: 0x00005F6C
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00007DBC File Offset: 0x00005FBC
		public unsafe bool recordable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_recordable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_set_recordable_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00007E10 File Offset: 0x00006010
		public unsafe ClipCaps clipCaps
		{
			[CallerCount(36)]
			[CachedScanResults(RefRangeStart = 1133120, RefRangeEnd = 1133156, XrefRangeStart = 1133111, XrefRangeEnd = 1133120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_clipCaps_Public_get_ClipCaps_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00007E60 File Offset: 0x00006060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133156, XrefRangeEnd = 1133162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Hash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_Hash_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00007EB0 File Offset: 0x000060B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1133166, RefRangeEnd = 1133168, XrefRangeStart = 1133162, XrefRangeEnd = 1133166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float EvaluateMixOut(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_EvaluateMixOut_Public_Single_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00007F14 File Offset: 0x00006114
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1133172, RefRangeEnd = 1133174, XrefRangeStart = 1133168, XrefRangeEnd = 1133172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float EvaluateMixIn(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_EvaluateMixIn_Public_Single_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007F78 File Offset: 0x00006178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133174, XrefRangeEnd = 1133175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnimationCurve GetDefaultMixInCurve()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_GetDefaultMixInCurve_Private_Static_AnimationCurve_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr3) : null;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00007FC0 File Offset: 0x000061C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133175, XrefRangeEnd = 1133176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnimationCurve GetDefaultMixOutCurve()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_GetDefaultMixOutCurve_Private_Static_AnimationCurve_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr3) : null;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00008008 File Offset: 0x00006208
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1133189, RefRangeEnd = 1133191, XrefRangeStart = 1133176, XrefRangeEnd = 1133189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double ToLocalTime(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_ToLocalTime_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000806C File Offset: 0x0000626C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1133213, RefRangeEnd = 1133215, XrefRangeStart = 1133191, XrefRangeEnd = 1133213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double SanitizeTimeValue(double value, double defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_SanitizeTimeValue_Private_Static_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000080D4 File Offset: 0x000062D4
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00008124 File Offset: 0x00006324
		public unsafe TimelineClip.ClipExtrapolation postExtrapolationMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133215, XrefRangeEnd = 1133216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_postExtrapolationMode_Public_get_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133216, XrefRangeEnd = 1133217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_set_postExtrapolationMode_Internal_set_Void_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00008178 File Offset: 0x00006378
		// (set) Token: 0x06000130 RID: 304 RVA: 0x000081C8 File Offset: 0x000063C8
		public unsafe TimelineClip.ClipExtrapolation preExtrapolationMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133217, XrefRangeEnd = 1133218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_preExtrapolationMode_Public_get_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133218, XrefRangeEnd = 1133219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_set_preExtrapolationMode_Internal_set_Void_ClipExtrapolation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000821C File Offset: 0x0000641C
		[CallerCount(0)]
		public unsafe void SetPostExtrapolationTime(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_SetPostExtrapolationTime_Internal_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00008270 File Offset: 0x00006470
		[CallerCount(0)]
		public unsafe void SetPreExtrapolationTime(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_SetPreExtrapolationTime_Internal_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000082C4 File Offset: 0x000064C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133219, XrefRangeEnd = 1133220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPreExtrapolatedTime(double sequenceTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sequenceTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_IsPreExtrapolatedTime_Public_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00008328 File Offset: 0x00006528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133220, XrefRangeEnd = 1133221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPostExtrapolatedTime(double sequenceTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sequenceTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_IsPostExtrapolatedTime_Public_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000838C File Offset: 0x0000658C
		public unsafe double extrapolatedStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_extrapolatedStart_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000136 RID: 310 RVA: 0x000083DC File Offset: 0x000065DC
		public unsafe double extrapolatedDuration
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1133229, RefRangeEnd = 1133231, XrefRangeStart = 1133221, XrefRangeEnd = 1133229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_get_extrapolatedDuration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000842C File Offset: 0x0000662C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1133235, RefRangeEnd = 1133237, XrefRangeStart = 1133231, XrefRangeEnd = 1133235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double GetExtrapolatedTime(double time, TimelineClip.ClipExtrapolation mode, double duration)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_GetExtrapolatedTime_Private_Static_Double_Double_ClipExtrapolation_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000084A8 File Offset: 0x000066A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54146, RefRangeEnd = 54147, XrefRangeStart = 54146, XrefRangeEnd = 54147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000084EC File Offset: 0x000066EC
		[CallerCount(0)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00008530 File Offset: 0x00006730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1133237, XrefRangeEnd = 1133262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimelineClip.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00008588 File Offset: 0x00006788
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDirty(double oldValue, double newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.NativeMethodInfoPtr_UpdateDirty_Private_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000085F0 File Offset: 0x000067F0
		// Note: this type is marked as 'beforefieldinit'.
		static TimelineClip()
		{
			Il2CppClassPointerStore<TimelineClip>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "TimelineClip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr);
			TimelineClip.NativeFieldInfoPtr_k_LatestVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "k_LatestVersion");
			TimelineClip.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_Version");
			TimelineClip.NativeFieldInfoPtr_kDefaultClipCaps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "kDefaultClipCaps");
			TimelineClip.NativeFieldInfoPtr_kDefaultClipDurationInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "kDefaultClipDurationInSeconds");
			TimelineClip.NativeFieldInfoPtr_kTimeScaleMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "kTimeScaleMin");
			TimelineClip.NativeFieldInfoPtr_kTimeScaleMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "kTimeScaleMax");
			TimelineClip.NativeFieldInfoPtr_kDefaultCurvesName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "kDefaultCurvesName");
			TimelineClip.NativeFieldInfoPtr_kMinDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "kMinDuration");
			TimelineClip.NativeFieldInfoPtr_kMaxTimeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "kMaxTimeValue");
			TimelineClip.NativeFieldInfoPtr_m_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_Start");
			TimelineClip.NativeFieldInfoPtr_m_ClipIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_ClipIn");
			TimelineClip.NativeFieldInfoPtr_m_Asset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_Asset");
			TimelineClip.NativeFieldInfoPtr_m_Duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_Duration");
			TimelineClip.NativeFieldInfoPtr_m_TimeScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_TimeScale");
			TimelineClip.NativeFieldInfoPtr_m_ParentTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_ParentTrack");
			TimelineClip.NativeFieldInfoPtr_m_EaseInDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_EaseInDuration");
			TimelineClip.NativeFieldInfoPtr_m_EaseOutDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_EaseOutDuration");
			TimelineClip.NativeFieldInfoPtr_m_BlendInDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_BlendInDuration");
			TimelineClip.NativeFieldInfoPtr_m_BlendOutDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_BlendOutDuration");
			TimelineClip.NativeFieldInfoPtr_m_MixInCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_MixInCurve");
			TimelineClip.NativeFieldInfoPtr_m_MixOutCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_MixOutCurve");
			TimelineClip.NativeFieldInfoPtr_m_BlendInCurveMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_BlendInCurveMode");
			TimelineClip.NativeFieldInfoPtr_m_BlendOutCurveMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_BlendOutCurveMode");
			TimelineClip.NativeFieldInfoPtr_m_ExposedParameterNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_ExposedParameterNames");
			TimelineClip.NativeFieldInfoPtr_m_AnimationCurves = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_AnimationCurves");
			TimelineClip.NativeFieldInfoPtr_m_Recordable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_Recordable");
			TimelineClip.NativeFieldInfoPtr_m_PostExtrapolationMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_PostExtrapolationMode");
			TimelineClip.NativeFieldInfoPtr_m_PreExtrapolationMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_PreExtrapolationMode");
			TimelineClip.NativeFieldInfoPtr_m_PostExtrapolationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_PostExtrapolationTime");
			TimelineClip.NativeFieldInfoPtr_m_PreExtrapolationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_PreExtrapolationTime");
			TimelineClip.NativeFieldInfoPtr_m_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "m_DisplayName");
			TimelineClip.NativeMethodInfoPtr_UpgradeToLatestVersion_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663444);
			TimelineClip.NativeMethodInfoPtr__ctor_Internal_Void_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663445);
			TimelineClip.NativeMethodInfoPtr_get_timeScale_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663446);
			TimelineClip.NativeMethodInfoPtr_get_start_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663447);
			TimelineClip.NativeMethodInfoPtr_set_start_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663448);
			TimelineClip.NativeMethodInfoPtr_get_duration_Public_Virtual_Final_New_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663449);
			TimelineClip.NativeMethodInfoPtr_set_duration_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663450);
			TimelineClip.NativeMethodInfoPtr_get_end_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663451);
			TimelineClip.NativeMethodInfoPtr_get_clipIn_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663452);
			TimelineClip.NativeMethodInfoPtr_get_displayName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663453);
			TimelineClip.NativeMethodInfoPtr_set_displayName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663454);
			TimelineClip.NativeMethodInfoPtr_get_curves_Public_Virtual_Final_New_get_AnimationClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663455);
			TimelineClip.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_defaultCurvesName_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663456);
			TimelineClip.NativeMethodInfoPtr_get_asset_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663457);
			TimelineClip.NativeMethodInfoPtr_set_asset_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663458);
			TimelineClip.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_assetOwner_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663459);
			TimelineClip.NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_targetTrack_Private_Virtual_Final_New_get_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663460);
			TimelineClip.NativeMethodInfoPtr_GetParentTrack_Public_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663461);
			TimelineClip.NativeMethodInfoPtr_SetParentTrack_Internal_Internal_Void_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663462);
			TimelineClip.NativeMethodInfoPtr_get_easeInDuration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663463);
			TimelineClip.NativeMethodInfoPtr_get_easeOutDuration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663464);
			TimelineClip.NativeMethodInfoPtr_get_blendInDuration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663465);
			TimelineClip.NativeMethodInfoPtr_get_blendOutDuration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663466);
			TimelineClip.NativeMethodInfoPtr_get_hasBlendIn_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663467);
			TimelineClip.NativeMethodInfoPtr_get_hasBlendOut_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663468);
			TimelineClip.NativeMethodInfoPtr_get_mixInCurve_Public_get_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663469);
			TimelineClip.NativeMethodInfoPtr_set_mixInCurve_Public_set_Void_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663470);
			TimelineClip.NativeMethodInfoPtr_get_mixInDuration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663471);
			TimelineClip.NativeMethodInfoPtr_get_mixOutCurve_Public_get_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663472);
			TimelineClip.NativeMethodInfoPtr_set_mixOutCurve_Public_set_Void_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663473);
			TimelineClip.NativeMethodInfoPtr_get_mixOutTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663474);
			TimelineClip.NativeMethodInfoPtr_get_mixOutDuration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663475);
			TimelineClip.NativeMethodInfoPtr_get_recordable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663476);
			TimelineClip.NativeMethodInfoPtr_set_recordable_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663477);
			TimelineClip.NativeMethodInfoPtr_get_clipCaps_Public_get_ClipCaps_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663478);
			TimelineClip.NativeMethodInfoPtr_Hash_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663479);
			TimelineClip.NativeMethodInfoPtr_EvaluateMixOut_Public_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663480);
			TimelineClip.NativeMethodInfoPtr_EvaluateMixIn_Public_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663481);
			TimelineClip.NativeMethodInfoPtr_GetDefaultMixInCurve_Private_Static_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663482);
			TimelineClip.NativeMethodInfoPtr_GetDefaultMixOutCurve_Private_Static_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663483);
			TimelineClip.NativeMethodInfoPtr_ToLocalTime_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663484);
			TimelineClip.NativeMethodInfoPtr_SanitizeTimeValue_Private_Static_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663485);
			TimelineClip.NativeMethodInfoPtr_get_postExtrapolationMode_Public_get_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663486);
			TimelineClip.NativeMethodInfoPtr_set_postExtrapolationMode_Internal_set_Void_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663487);
			TimelineClip.NativeMethodInfoPtr_get_preExtrapolationMode_Public_get_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663488);
			TimelineClip.NativeMethodInfoPtr_set_preExtrapolationMode_Internal_set_Void_ClipExtrapolation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663489);
			TimelineClip.NativeMethodInfoPtr_SetPostExtrapolationTime_Internal_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663490);
			TimelineClip.NativeMethodInfoPtr_SetPreExtrapolationTime_Internal_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663491);
			TimelineClip.NativeMethodInfoPtr_IsPreExtrapolatedTime_Public_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663492);
			TimelineClip.NativeMethodInfoPtr_IsPostExtrapolatedTime_Public_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663493);
			TimelineClip.NativeMethodInfoPtr_get_extrapolatedStart_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663494);
			TimelineClip.NativeMethodInfoPtr_get_extrapolatedDuration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663495);
			TimelineClip.NativeMethodInfoPtr_GetExtrapolatedTime_Private_Static_Double_Double_ClipExtrapolation_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663496);
			TimelineClip.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663497);
			TimelineClip.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663498);
			TimelineClip.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663499);
			TimelineClip.NativeMethodInfoPtr_UpdateDirty_Private_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, 100663500);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000225C File Offset: 0x0000045C
		public TimelineClip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00008D00 File Offset: 0x00006F00
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00008D1E File Offset: 0x00006F1E
		public unsafe static int k_LatestVersion
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TimelineClip.NativeFieldInfoPtr_k_LatestVersion, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimelineClip.NativeFieldInfoPtr_k_LatestVersion, (void*)(&value));
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00008D30 File Offset: 0x00006F30
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00008D58 File Offset: 0x00006F58
		public unsafe int m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_Version)) = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00008D7C File Offset: 0x00006F7C
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00008D9A File Offset: 0x00006F9A
		public unsafe static ClipCaps kDefaultClipCaps
		{
			get
			{
				ClipCaps clipCaps;
				IL2CPP.il2cpp_field_static_get_value(TimelineClip.NativeFieldInfoPtr_kDefaultClipCaps, (void*)(&clipCaps));
				return clipCaps;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimelineClip.NativeFieldInfoPtr_kDefaultClipCaps, (void*)(&value));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00008DAC File Offset: 0x00006FAC
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00008DCA File Offset: 0x00006FCA
		public unsafe static float kDefaultClipDurationInSeconds
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(TimelineClip.NativeFieldInfoPtr_kDefaultClipDurationInSeconds, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimelineClip.NativeFieldInfoPtr_kDefaultClipDurationInSeconds, (void*)(&value));
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00008DDC File Offset: 0x00006FDC
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00008DFA File Offset: 0x00006FFA
		public unsafe static double kTimeScaleMin
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimelineClip.NativeFieldInfoPtr_kTimeScaleMin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimelineClip.NativeFieldInfoPtr_kTimeScaleMin, (void*)(&value));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00008E0C File Offset: 0x0000700C
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00008E2A File Offset: 0x0000702A
		public unsafe static double kTimeScaleMax
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimelineClip.NativeFieldInfoPtr_kTimeScaleMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimelineClip.NativeFieldInfoPtr_kTimeScaleMax, (void*)(&value));
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00008E3C File Offset: 0x0000703C
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00008E5C File Offset: 0x0000705C
		public unsafe static string kDefaultCurvesName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimelineClip.NativeFieldInfoPtr_kDefaultCurvesName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimelineClip.NativeFieldInfoPtr_kDefaultCurvesName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00008E74 File Offset: 0x00007074
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00008E92 File Offset: 0x00007092
		public unsafe static double kMinDuration
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimelineClip.NativeFieldInfoPtr_kMinDuration, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimelineClip.NativeFieldInfoPtr_kMinDuration, (void*)(&value));
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00008EA4 File Offset: 0x000070A4
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00008EC2 File Offset: 0x000070C2
		public unsafe static double kMaxTimeValue
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(TimelineClip.NativeFieldInfoPtr_kMaxTimeValue, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimelineClip.NativeFieldInfoPtr_kMaxTimeValue, (void*)(&value));
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00008ED4 File Offset: 0x000070D4
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00008EFC File Offset: 0x000070FC
		public unsafe double m_Start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_Start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_Start)) = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00008F20 File Offset: 0x00007120
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00008F48 File Offset: 0x00007148
		public unsafe double m_ClipIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_ClipIn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_ClipIn)) = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00008F6C File Offset: 0x0000716C
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00008FA0 File Offset: 0x000071A0
		public unsafe Object m_Asset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_Asset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_Asset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00008FC8 File Offset: 0x000071C8
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00008FF0 File Offset: 0x000071F0
		public unsafe double m_Duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_Duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_Duration)) = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00009014 File Offset: 0x00007214
		// (set) Token: 0x06000159 RID: 345 RVA: 0x0000903C File Offset: 0x0000723C
		public unsafe double m_TimeScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_TimeScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_TimeScale)) = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00009060 File Offset: 0x00007260
		// (set) Token: 0x0600015B RID: 347 RVA: 0x00009094 File Offset: 0x00007294
		public unsafe TrackAsset m_ParentTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_ParentTrack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_ParentTrack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600015C RID: 348 RVA: 0x000090BC File Offset: 0x000072BC
		// (set) Token: 0x0600015D RID: 349 RVA: 0x000090E4 File Offset: 0x000072E4
		public unsafe double m_EaseInDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_EaseInDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_EaseInDuration)) = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00009108 File Offset: 0x00007308
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00009130 File Offset: 0x00007330
		public unsafe double m_EaseOutDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_EaseOutDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_EaseOutDuration)) = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00009154 File Offset: 0x00007354
		// (set) Token: 0x06000161 RID: 353 RVA: 0x0000917C File Offset: 0x0000737C
		public unsafe double m_BlendInDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_BlendInDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_BlendInDuration)) = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000162 RID: 354 RVA: 0x000091A0 File Offset: 0x000073A0
		// (set) Token: 0x06000163 RID: 355 RVA: 0x000091C8 File Offset: 0x000073C8
		public unsafe double m_BlendOutDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_BlendOutDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_BlendOutDuration)) = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000164 RID: 356 RVA: 0x000091EC File Offset: 0x000073EC
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00009220 File Offset: 0x00007420
		public unsafe AnimationCurve m_MixInCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_MixInCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_MixInCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00009248 File Offset: 0x00007448
		// (set) Token: 0x06000167 RID: 359 RVA: 0x0000927C File Offset: 0x0000747C
		public unsafe AnimationCurve m_MixOutCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_MixOutCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_MixOutCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000168 RID: 360 RVA: 0x000092A4 File Offset: 0x000074A4
		// (set) Token: 0x06000169 RID: 361 RVA: 0x000092CC File Offset: 0x000074CC
		public unsafe TimelineClip.BlendCurveMode m_BlendInCurveMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_BlendInCurveMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_BlendInCurveMode)) = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000092F0 File Offset: 0x000074F0
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00009318 File Offset: 0x00007518
		public unsafe TimelineClip.BlendCurveMode m_BlendOutCurveMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_BlendOutCurveMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_BlendOutCurveMode)) = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000933C File Offset: 0x0000753C
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00009370 File Offset: 0x00007570
		public unsafe List<string> m_ExposedParameterNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_ExposedParameterNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_ExposedParameterNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00009398 File Offset: 0x00007598
		// (set) Token: 0x0600016F RID: 367 RVA: 0x000093CC File Offset: 0x000075CC
		public unsafe AnimationClip m_AnimationCurves
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_AnimationCurves);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_AnimationCurves), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000170 RID: 368 RVA: 0x000093F4 File Offset: 0x000075F4
		// (set) Token: 0x06000171 RID: 369 RVA: 0x0000941C File Offset: 0x0000761C
		public unsafe bool m_Recordable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_Recordable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_Recordable)) = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00009440 File Offset: 0x00007640
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00009468 File Offset: 0x00007668
		public unsafe TimelineClip.ClipExtrapolation m_PostExtrapolationMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_PostExtrapolationMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_PostExtrapolationMode)) = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000948C File Offset: 0x0000768C
		// (set) Token: 0x06000175 RID: 373 RVA: 0x000094B4 File Offset: 0x000076B4
		public unsafe TimelineClip.ClipExtrapolation m_PreExtrapolationMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_PreExtrapolationMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_PreExtrapolationMode)) = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000094D8 File Offset: 0x000076D8
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00009500 File Offset: 0x00007700
		public unsafe double m_PostExtrapolationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_PostExtrapolationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_PostExtrapolationTime)) = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00009524 File Offset: 0x00007724
		// (set) Token: 0x06000179 RID: 377 RVA: 0x0000954C File Offset: 0x0000774C
		public unsafe double m_PreExtrapolationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_PreExtrapolationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_PreExtrapolationTime)) = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00009570 File Offset: 0x00007770
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00009599 File Offset: 0x00007799
		public unsafe string m_DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineClip.NativeFieldInfoPtr_m_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_k_LatestVersion;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr_kDefaultClipCaps;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeFieldInfoPtr_kDefaultClipDurationInSeconds;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeFieldInfoPtr_kTimeScaleMin;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeFieldInfoPtr_kTimeScaleMax;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeFieldInfoPtr_kDefaultCurvesName;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeFieldInfoPtr_kMinDuration;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeFieldInfoPtr_kMaxTimeValue;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeFieldInfoPtr_m_Start;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeFieldInfoPtr_m_ClipIn;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeFieldInfoPtr_m_Asset;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeFieldInfoPtr_m_Duration;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeFieldInfoPtr_m_TimeScale;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeFieldInfoPtr_m_ParentTrack;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeFieldInfoPtr_m_EaseInDuration;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeFieldInfoPtr_m_EaseOutDuration;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendInDuration;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendOutDuration;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeFieldInfoPtr_m_MixInCurve;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeFieldInfoPtr_m_MixOutCurve;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendInCurveMode;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendOutCurveMode;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeFieldInfoPtr_m_ExposedParameterNames;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeFieldInfoPtr_m_AnimationCurves;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeFieldInfoPtr_m_Recordable;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeFieldInfoPtr_m_PostExtrapolationMode;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeFieldInfoPtr_m_PreExtrapolationMode;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeFieldInfoPtr_m_PostExtrapolationTime;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeFieldInfoPtr_m_PreExtrapolationTime;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeFieldInfoPtr_m_DisplayName;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeToLatestVersion_Private_Void_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TrackAsset_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_get_timeScale_Public_get_Double_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_get_start_Public_get_Double_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_set_start_Public_set_Void_Double_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_get_duration_Public_Virtual_Final_New_get_Double_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_set_duration_Public_set_Void_Double_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_get_end_Public_get_Double_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_get_clipIn_Public_get_Double_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_get_displayName_Public_get_String_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_set_displayName_Public_set_Void_String_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_get_curves_Public_Virtual_Final_New_get_AnimationClip_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_defaultCurvesName_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_get_asset_Public_Virtual_Final_New_get_Object_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_set_asset_Public_set_Void_Object_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_assetOwner_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_Timeline_ICurvesOwner_get_targetTrack_Private_Virtual_Final_New_get_TrackAsset_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_GetParentTrack_Public_TrackAsset_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_SetParentTrack_Internal_Internal_Void_TrackAsset_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_get_easeInDuration_Public_get_Double_0;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_get_easeOutDuration_Public_get_Double_0;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeMethodInfoPtr_get_blendInDuration_Public_get_Double_0;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeMethodInfoPtr_get_blendOutDuration_Public_get_Double_0;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_get_hasBlendIn_Public_get_Boolean_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_get_hasBlendOut_Public_get_Boolean_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_get_mixInCurve_Public_get_AnimationCurve_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_set_mixInCurve_Public_set_Void_AnimationCurve_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_get_mixInDuration_Public_get_Double_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_get_mixOutCurve_Public_get_AnimationCurve_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_set_mixOutCurve_Public_set_Void_AnimationCurve_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_get_mixOutTime_Public_get_Double_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_get_mixOutDuration_Public_get_Double_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_get_recordable_Public_get_Boolean_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_set_recordable_Internal_set_Void_Boolean_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_get_clipCaps_Public_get_ClipCaps_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_Hash_Internal_Int32_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateMixOut_Public_Single_Double_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateMixIn_Public_Single_Double_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultMixInCurve_Private_Static_AnimationCurve_0;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultMixOutCurve_Private_Static_AnimationCurve_0;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeMethodInfoPtr_ToLocalTime_Public_Double_Double_0;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeMethodInfoPtr_SanitizeTimeValue_Private_Static_Double_Double_Double_0;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeMethodInfoPtr_get_postExtrapolationMode_Public_get_ClipExtrapolation_0;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_set_postExtrapolationMode_Internal_set_Void_ClipExtrapolation_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_get_preExtrapolationMode_Public_get_ClipExtrapolation_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_set_preExtrapolationMode_Internal_set_Void_ClipExtrapolation_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_SetPostExtrapolationTime_Internal_Void_Double_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_SetPreExtrapolationTime_Internal_Void_Double_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_IsPreExtrapolatedTime_Public_Boolean_Double_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_IsPostExtrapolatedTime_Public_Boolean_Double_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_get_extrapolatedStart_Public_get_Double_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_get_extrapolatedDuration_Public_get_Double_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_GetExtrapolatedTime_Private_Static_Double_Double_ClipExtrapolation_Double_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDirty_Private_Void_Double_Double_0;

		// Token: 0x02000011 RID: 17
		public static class TimelineClipUpgrade : Object
		{
			// Token: 0x0600017C RID: 380 RVA: 0x000095C0 File Offset: 0x000077C0
			[CallerCount(0)]
			public unsafe static void UpgradeClipInFromGlobalToLocal(TimelineClip clip)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineClip.TimelineClipUpgrade.NativeMethodInfoPtr_UpgradeClipInFromGlobalToLocal_Public_Static_Void_TimelineClip_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600017D RID: 381 RVA: 0x0000960A File Offset: 0x0000780A
			// Note: this type is marked as 'beforefieldinit'.
			static TimelineClipUpgrade()
			{
				Il2CppClassPointerStore<TimelineClip.TimelineClipUpgrade>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimelineClip>.NativeClassPtr, "TimelineClipUpgrade");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineClip.TimelineClipUpgrade>.NativeClassPtr);
				TimelineClip.TimelineClipUpgrade.NativeMethodInfoPtr_UpgradeClipInFromGlobalToLocal_Public_Static_Void_TimelineClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineClip.TimelineClipUpgrade>.NativeClassPtr, 100663502);
			}

			// Token: 0x0600017E RID: 382 RVA: 0x0000225C File Offset: 0x0000045C
			public TimelineClipUpgrade(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000135 RID: 309
			private static readonly IntPtr NativeMethodInfoPtr_UpgradeClipInFromGlobalToLocal_Public_Static_Void_TimelineClip_0;
		}

		// Token: 0x02000012 RID: 18
		public enum ClipExtrapolation
		{
			// Token: 0x04000137 RID: 311
			None,
			// Token: 0x04000138 RID: 312
			Hold,
			// Token: 0x04000139 RID: 313
			Loop,
			// Token: 0x0400013A RID: 314
			PingPong,
			// Token: 0x0400013B RID: 315
			Continue
		}

		// Token: 0x02000013 RID: 19
		public enum BlendCurveMode
		{
			// Token: 0x0400013D RID: 317
			Auto,
			// Token: 0x0400013E RID: 318
			Manual
		}
	}
}
