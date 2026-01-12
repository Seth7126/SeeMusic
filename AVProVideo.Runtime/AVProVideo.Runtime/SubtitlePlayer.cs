using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000089 RID: 137
	public class SubtitlePlayer : Object
	{
		// Token: 0x0600096E RID: 2414 RVA: 0x00031754 File Offset: 0x0002F954
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubtitlePlayer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubtitlePlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubtitlePlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0003179F File Offset: 0x0002F99F
		// Note: this type is marked as 'beforefieldinit'.
		static SubtitlePlayer()
		{
			Il2CppClassPointerStore<SubtitlePlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "SubtitlePlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SubtitlePlayer>.NativeClassPtr);
			SubtitlePlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubtitlePlayer>.NativeClassPtr, 100664569);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public SubtitlePlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
