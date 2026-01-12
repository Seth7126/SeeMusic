using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200007B RID: 123
	public class TextTracks : TrackCollection<TextTrack>
	{
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x0002E668 File Offset: 0x0002C868
		public unsafe override TrackType TrackType
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextTracks.NativeMethodInfoPtr_get_TrackType_Public_Virtual_get_TrackType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0002E6C4 File Offset: 0x0002C8C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060605, RefRangeEnd = 1060606, XrefRangeStart = 1060602, XrefRangeEnd = 1060605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextTracks()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextTracks>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextTracks.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0002E710 File Offset: 0x0002C910
		// Note: this type is marked as 'beforefieldinit'.
		static TextTracks()
		{
			Il2CppClassPointerStore<TextTracks>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "TextTracks");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextTracks>.NativeClassPtr);
			TextTracks.NativeMethodInfoPtr_get_TrackType_Public_Virtual_get_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextTracks>.NativeClassPtr, 100664496);
			TextTracks.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextTracks>.NativeClassPtr, 100664497);
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0002E768 File Offset: 0x0002C968
		public TextTracks(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000810 RID: 2064
		private static readonly IntPtr NativeMethodInfoPtr_get_TrackType_Public_Virtual_get_TrackType_0;

		// Token: 0x04000811 RID: 2065
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
