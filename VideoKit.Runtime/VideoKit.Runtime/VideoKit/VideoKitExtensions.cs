using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace VideoKit
{
	// Token: 0x0200001A RID: 26
	public static class VideoKitExtensions : Object
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x00005F00 File Offset: 0x00004100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109507, XrefRangeEnd = 1109516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsVideo(this MediaFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExtensions.NativeMethodInfoPtr_SupportsVideo_Public_Static_Boolean_MediaFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005F54 File Offset: 0x00004154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109516, XrefRangeEnd = 1109525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SupportsAudio(this MediaFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitExtensions.NativeMethodInfoPtr_SupportsAudio_Public_Static_Boolean_MediaFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005FA8 File Offset: 0x000041A8
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKitExtensions()
		{
			Il2CppClassPointerStore<VideoKitExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit", "VideoKitExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitExtensions>.NativeClassPtr);
			VideoKitExtensions.NativeMethodInfoPtr_SupportsVideo_Public_Static_Boolean_MediaFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExtensions>.NativeClassPtr, 100663374);
			VideoKitExtensions.NativeMethodInfoPtr_SupportsAudio_Public_Static_Boolean_MediaFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitExtensions>.NativeClassPtr, 100663375);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000030C0 File Offset: 0x000012C0
		public VideoKitExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_SupportsVideo_Public_Static_Boolean_MediaFormat_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_SupportsAudio_Public_Static_Boolean_MediaFormat_0;
	}
}
