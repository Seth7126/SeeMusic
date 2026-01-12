using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200003A RID: 58
	public class MediaCachingOptions : global::Il2CppSystem.Object
	{
		// Token: 0x060005C5 RID: 1477 RVA: 0x0001E700 File Offset: 0x0001C900
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaCachingOptions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaCachingOptions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaCachingOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001E74C File Offset: 0x0001C94C
		// Note: this type is marked as 'beforefieldinit'.
		static MediaCachingOptions()
		{
			Il2CppClassPointerStore<MediaCachingOptions>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "MediaCachingOptions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaCachingOptions>.NativeClassPtr);
			MediaCachingOptions.NativeFieldInfoPtr_minimumRequiredBitRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaCachingOptions>.NativeClassPtr, "minimumRequiredBitRate");
			MediaCachingOptions.NativeFieldInfoPtr_minimumRequiredResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaCachingOptions>.NativeClassPtr, "minimumRequiredResolution");
			MediaCachingOptions.NativeFieldInfoPtr_maximumRequiredBitRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaCachingOptions>.NativeClassPtr, "maximumRequiredBitRate");
			MediaCachingOptions.NativeFieldInfoPtr_maximumRequiredResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaCachingOptions>.NativeClassPtr, "maximumRequiredResolution");
			MediaCachingOptions.NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaCachingOptions>.NativeClassPtr, "title");
			MediaCachingOptions.NativeFieldInfoPtr_artwork = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaCachingOptions>.NativeClassPtr, "artwork");
			MediaCachingOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaCachingOptions>.NativeClassPtr, 100664041);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public MediaCachingOptions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0001E808 File Offset: 0x0001CA08
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0001E830 File Offset: 0x0001CA30
		public unsafe double minimumRequiredBitRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_minimumRequiredBitRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_minimumRequiredBitRate)) = value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0001E854 File Offset: 0x0001CA54
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0001E87C File Offset: 0x0001CA7C
		public unsafe Vector2 minimumRequiredResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_minimumRequiredResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_minimumRequiredResolution)) = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001E8A0 File Offset: 0x0001CAA0
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x0001E8C8 File Offset: 0x0001CAC8
		public unsafe double maximumRequiredBitRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_maximumRequiredBitRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_maximumRequiredBitRate)) = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001E8EC File Offset: 0x0001CAEC
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0001E914 File Offset: 0x0001CB14
		public unsafe Vector2 maximumRequiredResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_maximumRequiredResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_maximumRequiredResolution)) = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0001E938 File Offset: 0x0001CB38
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0001E961 File Offset: 0x0001CB61
		public unsafe string title
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_title);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_title), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0001E988 File Offset: 0x0001CB88
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x0001E9BC File Offset: 0x0001CBBC
		public unsafe Il2CppStructArray<byte> artwork
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_artwork);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaCachingOptions.NativeFieldInfoPtr_artwork), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeFieldInfoPtr_minimumRequiredBitRate;

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeFieldInfoPtr_minimumRequiredResolution;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeFieldInfoPtr_maximumRequiredBitRate;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeFieldInfoPtr_maximumRequiredResolution;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeFieldInfoPtr_title;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeFieldInfoPtr_artwork;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
