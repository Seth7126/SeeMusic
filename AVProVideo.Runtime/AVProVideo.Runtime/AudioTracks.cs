using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200007A RID: 122
	public class AudioTracks : TrackCollection<AudioTrack>
	{
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x0002E55C File Offset: 0x0002C75C
		public unsafe override TrackType TrackType
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AudioTracks.NativeMethodInfoPtr_get_TrackType_Public_Virtual_get_TrackType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0002E5B8 File Offset: 0x0002C7B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060601, RefRangeEnd = 1060602, XrefRangeStart = 1060598, XrefRangeEnd = 1060601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioTracks()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioTracks>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioTracks.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0002E604 File Offset: 0x0002C804
		// Note: this type is marked as 'beforefieldinit'.
		static AudioTracks()
		{
			Il2CppClassPointerStore<AudioTracks>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "AudioTracks");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioTracks>.NativeClassPtr);
			AudioTracks.NativeMethodInfoPtr_get_TrackType_Public_Virtual_get_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioTracks>.NativeClassPtr, 100664494);
			AudioTracks.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioTracks>.NativeClassPtr, 100664495);
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0002E65C File Offset: 0x0002C85C
		public AudioTracks(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400080E RID: 2062
		private static readonly IntPtr NativeMethodInfoPtr_get_TrackType_Public_Virtual_get_TrackType_0;

		// Token: 0x0400080F RID: 2063
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
