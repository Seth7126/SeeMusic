using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000079 RID: 121
	public class VideoTracks : TrackCollection<VideoTrack>
	{
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x0002E450 File Offset: 0x0002C650
		public unsafe override TrackType TrackType
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VideoTracks.NativeMethodInfoPtr_get_TrackType_Public_Virtual_get_TrackType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0002E4AC File Offset: 0x0002C6AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060597, RefRangeEnd = 1060598, XrefRangeStart = 1060594, XrefRangeEnd = 1060597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoTracks()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoTracks>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoTracks.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0002E4F8 File Offset: 0x0002C6F8
		// Note: this type is marked as 'beforefieldinit'.
		static VideoTracks()
		{
			Il2CppClassPointerStore<VideoTracks>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "VideoTracks");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoTracks>.NativeClassPtr);
			VideoTracks.NativeMethodInfoPtr_get_TrackType_Public_Virtual_get_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoTracks>.NativeClassPtr, 100664492);
			VideoTracks.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoTracks>.NativeClassPtr, 100664493);
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0002E550 File Offset: 0x0002C750
		public VideoTracks(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400080C RID: 2060
		private static readonly IntPtr NativeMethodInfoPtr_get_TrackType_Public_Virtual_get_TrackType_0;

		// Token: 0x0400080D RID: 2061
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
