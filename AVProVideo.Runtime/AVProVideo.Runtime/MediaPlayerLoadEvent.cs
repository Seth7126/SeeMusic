using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.Events;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class MediaPlayerLoadEvent : UnityEvent<string>
	{
		// Token: 0x0600051F RID: 1311 RVA: 0x0001A9FC File Offset: 0x00018BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058279, XrefRangeEnd = 1058282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaPlayerLoadEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayerLoadEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayerLoadEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001AA47 File Offset: 0x00018C47
		// Note: this type is marked as 'beforefieldinit'.
		static MediaPlayerLoadEvent()
		{
			Il2CppClassPointerStore<MediaPlayerLoadEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "MediaPlayerLoadEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayerLoadEvent>.NativeClassPtr);
			MediaPlayerLoadEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayerLoadEvent>.NativeClassPtr, 100663920);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001AA80 File Offset: 0x00018C80
		public MediaPlayerLoadEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
