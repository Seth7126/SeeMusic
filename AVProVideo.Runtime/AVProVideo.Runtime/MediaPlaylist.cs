using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class MediaPlaylist : global::Il2CppSystem.Object
	{
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00010B58 File Offset: 0x0000ED58
		public unsafe List<MediaPlaylist.MediaItem> Items
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlaylist.NativeMethodInfoPtr_get_Items_Public_get_List_1_MediaItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MediaPlaylist.MediaItem>>(intPtr3) : null;
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00010BB0 File Offset: 0x0000EDB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057179, XrefRangeEnd = 1057180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasItemAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlaylist.NativeMethodInfoPtr_HasItemAt_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00010C14 File Offset: 0x0000EE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057180, XrefRangeEnd = 1057189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaPlaylist()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlaylist>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlaylist.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00010C60 File Offset: 0x0000EE60
		// Note: this type is marked as 'beforefieldinit'.
		static MediaPlaylist()
		{
			Il2CppClassPointerStore<MediaPlaylist>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "MediaPlaylist");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlaylist>.NativeClassPtr);
			MediaPlaylist.NativeFieldInfoPtr__items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist>.NativeClassPtr, "_items");
			MediaPlaylist.NativeMethodInfoPtr_get_Items_Public_get_List_1_MediaItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlaylist>.NativeClassPtr, 100663643);
			MediaPlaylist.NativeMethodInfoPtr_HasItemAt_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlaylist>.NativeClassPtr, 100663644);
			MediaPlaylist.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlaylist>.NativeClassPtr, 100663645);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public MediaPlaylist(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000343 RID: 835 RVA: 0x00010CE0 File Offset: 0x0000EEE0
		// (set) Token: 0x06000344 RID: 836 RVA: 0x00010D14 File Offset: 0x0000EF14
		public unsafe List<MediaPlaylist.MediaItem> _items
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.NativeFieldInfoPtr__items);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MediaPlaylist.MediaItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.NativeFieldInfoPtr__items), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeFieldInfoPtr__items;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeMethodInfoPtr_get_Items_Public_get_List_1_MediaItem_0;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeMethodInfoPtr_HasItemAt_Public_Boolean_Int32_0;

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000020 RID: 32
		[Serializable]
		public class MediaItem : global::Il2CppSystem.Object
		{
			// Token: 0x06000345 RID: 837 RVA: 0x00010D3C File Offset: 0x0000EF3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057169, XrefRangeEnd = 1057179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MediaItem()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlaylist.MediaItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000346 RID: 838 RVA: 0x00010D88 File Offset: 0x0000EF88
			// Note: this type is marked as 'beforefieldinit'.
			static MediaItem()
			{
				Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlaylist>.NativeClassPtr, "MediaItem");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr);
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "name");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_sourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "sourceType");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_mediaPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "mediaPath");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "texture");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_textureDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "textureDuration");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_loop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "loop");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_startMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "startMode");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_progressMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "progressMode");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_progressTimeSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "progressTimeSeconds");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_isOverrideTransition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "isOverrideTransition");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_overrideTransition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "overrideTransition");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_overrideTransitionDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "overrideTransitionDuration");
				MediaPlaylist.MediaItem.NativeFieldInfoPtr_overrideTransitionEasing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, "overrideTransitionEasing");
				MediaPlaylist.MediaItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlaylist.MediaItem>.NativeClassPtr, 100663646);
			}

			// Token: 0x06000347 RID: 839 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
			public MediaItem(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000146 RID: 326
			// (get) Token: 0x06000348 RID: 840 RVA: 0x00010ECC File Offset: 0x0000F0CC
			// (set) Token: 0x06000349 RID: 841 RVA: 0x00010EF5 File Offset: 0x0000F0F5
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000147 RID: 327
			// (get) Token: 0x0600034A RID: 842 RVA: 0x00010F1C File Offset: 0x0000F11C
			// (set) Token: 0x0600034B RID: 843 RVA: 0x00010F44 File Offset: 0x0000F144
			public unsafe MediaPlaylist.MediaItem.SourceType sourceType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_sourceType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_sourceType)) = value;
				}
			}

			// Token: 0x17000148 RID: 328
			// (get) Token: 0x0600034C RID: 844 RVA: 0x00010F68 File Offset: 0x0000F168
			// (set) Token: 0x0600034D RID: 845 RVA: 0x00010F9C File Offset: 0x0000F19C
			public unsafe MediaPath mediaPath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_mediaPath);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPath>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_mediaPath), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000149 RID: 329
			// (get) Token: 0x0600034E RID: 846 RVA: 0x00010FC4 File Offset: 0x0000F1C4
			// (set) Token: 0x0600034F RID: 847 RVA: 0x00010FF8 File Offset: 0x0000F1F8
			public unsafe Texture2D texture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_texture);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700014A RID: 330
			// (get) Token: 0x06000350 RID: 848 RVA: 0x00011020 File Offset: 0x0000F220
			// (set) Token: 0x06000351 RID: 849 RVA: 0x00011048 File Offset: 0x0000F248
			public unsafe float textureDuration
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_textureDuration);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_textureDuration)) = value;
				}
			}

			// Token: 0x1700014B RID: 331
			// (get) Token: 0x06000352 RID: 850 RVA: 0x0001106C File Offset: 0x0000F26C
			// (set) Token: 0x06000353 RID: 851 RVA: 0x00011094 File Offset: 0x0000F294
			public unsafe bool loop
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_loop);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_loop)) = value;
				}
			}

			// Token: 0x1700014C RID: 332
			// (get) Token: 0x06000354 RID: 852 RVA: 0x000110B8 File Offset: 0x0000F2B8
			// (set) Token: 0x06000355 RID: 853 RVA: 0x000110E0 File Offset: 0x0000F2E0
			public unsafe PlaylistMediaPlayer.StartMode startMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_startMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_startMode)) = value;
				}
			}

			// Token: 0x1700014D RID: 333
			// (get) Token: 0x06000356 RID: 854 RVA: 0x00011104 File Offset: 0x0000F304
			// (set) Token: 0x06000357 RID: 855 RVA: 0x0001112C File Offset: 0x0000F32C
			public unsafe PlaylistMediaPlayer.ProgressMode progressMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_progressMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_progressMode)) = value;
				}
			}

			// Token: 0x1700014E RID: 334
			// (get) Token: 0x06000358 RID: 856 RVA: 0x00011150 File Offset: 0x0000F350
			// (set) Token: 0x06000359 RID: 857 RVA: 0x00011178 File Offset: 0x0000F378
			public unsafe float progressTimeSeconds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_progressTimeSeconds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_progressTimeSeconds)) = value;
				}
			}

			// Token: 0x1700014F RID: 335
			// (get) Token: 0x0600035A RID: 858 RVA: 0x0001119C File Offset: 0x0000F39C
			// (set) Token: 0x0600035B RID: 859 RVA: 0x000111C4 File Offset: 0x0000F3C4
			public unsafe bool isOverrideTransition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_isOverrideTransition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_isOverrideTransition)) = value;
				}
			}

			// Token: 0x17000150 RID: 336
			// (get) Token: 0x0600035C RID: 860 RVA: 0x000111E8 File Offset: 0x0000F3E8
			// (set) Token: 0x0600035D RID: 861 RVA: 0x00011210 File Offset: 0x0000F410
			public unsafe PlaylistMediaPlayer.Transition overrideTransition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_overrideTransition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_overrideTransition)) = value;
				}
			}

			// Token: 0x17000151 RID: 337
			// (get) Token: 0x0600035E RID: 862 RVA: 0x00011234 File Offset: 0x0000F434
			// (set) Token: 0x0600035F RID: 863 RVA: 0x0001125C File Offset: 0x0000F45C
			public unsafe float overrideTransitionDuration
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_overrideTransitionDuration);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_overrideTransitionDuration)) = value;
				}
			}

			// Token: 0x17000152 RID: 338
			// (get) Token: 0x06000360 RID: 864 RVA: 0x00011280 File Offset: 0x0000F480
			// (set) Token: 0x06000361 RID: 865 RVA: 0x000112A8 File Offset: 0x0000F4A8
			public unsafe PlaylistMediaPlayer.Easing.Preset overrideTransitionEasing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_overrideTransitionEasing);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlaylist.MediaItem.NativeFieldInfoPtr_overrideTransitionEasing)) = value;
				}
			}

			// Token: 0x0400027A RID: 634
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x0400027B RID: 635
			private static readonly IntPtr NativeFieldInfoPtr_sourceType;

			// Token: 0x0400027C RID: 636
			private static readonly IntPtr NativeFieldInfoPtr_mediaPath;

			// Token: 0x0400027D RID: 637
			private static readonly IntPtr NativeFieldInfoPtr_texture;

			// Token: 0x0400027E RID: 638
			private static readonly IntPtr NativeFieldInfoPtr_textureDuration;

			// Token: 0x0400027F RID: 639
			private static readonly IntPtr NativeFieldInfoPtr_loop;

			// Token: 0x04000280 RID: 640
			private static readonly IntPtr NativeFieldInfoPtr_startMode;

			// Token: 0x04000281 RID: 641
			private static readonly IntPtr NativeFieldInfoPtr_progressMode;

			// Token: 0x04000282 RID: 642
			private static readonly IntPtr NativeFieldInfoPtr_progressTimeSeconds;

			// Token: 0x04000283 RID: 643
			private static readonly IntPtr NativeFieldInfoPtr_isOverrideTransition;

			// Token: 0x04000284 RID: 644
			private static readonly IntPtr NativeFieldInfoPtr_overrideTransition;

			// Token: 0x04000285 RID: 645
			private static readonly IntPtr NativeFieldInfoPtr_overrideTransitionDuration;

			// Token: 0x04000286 RID: 646
			private static readonly IntPtr NativeFieldInfoPtr_overrideTransitionEasing;

			// Token: 0x04000287 RID: 647
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000021 RID: 33
			public enum SourceType
			{
				// Token: 0x04000289 RID: 649
				AVProVideoPlayer
			}
		}
	}
}
