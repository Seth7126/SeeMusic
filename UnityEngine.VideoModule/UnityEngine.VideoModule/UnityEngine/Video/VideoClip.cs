using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Video
{
	// Token: 0x0200000E RID: 14
	public sealed class VideoClip : Object
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00002608 File Offset: 0x00000808
		// Note: this type is marked as 'beforefieldinit'.
		static VideoClip()
		{
			Il2CppClassPointerStore<VideoClip>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VideoModule.dll", "UnityEngine.Video", "VideoClip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoClip>.NativeClassPtr);
			VideoClip.get_originalPathDelegateField = IL2CPP.ResolveICall<VideoClip.get_originalPathDelegate>("UnityEngine.Video.VideoClip::get_originalPath");
			VideoClip.get_frameCountDelegateField = IL2CPP.ResolveICall<VideoClip.get_frameCountDelegate>("UnityEngine.Video.VideoClip::get_frameCount");
			VideoClip.get_frameRateDelegateField = IL2CPP.ResolveICall<VideoClip.get_frameRateDelegate>("UnityEngine.Video.VideoClip::get_frameRate");
			VideoClip.get_lengthDelegateField = IL2CPP.ResolveICall<VideoClip.get_lengthDelegate>("UnityEngine.Video.VideoClip::get_length");
			VideoClip.get_widthDelegateField = IL2CPP.ResolveICall<VideoClip.get_widthDelegate>("UnityEngine.Video.VideoClip::get_width");
			VideoClip.get_heightDelegateField = IL2CPP.ResolveICall<VideoClip.get_heightDelegate>("UnityEngine.Video.VideoClip::get_height");
			VideoClip.get_pixelAspectRatioNumeratorDelegateField = IL2CPP.ResolveICall<VideoClip.get_pixelAspectRatioNumeratorDelegate>("UnityEngine.Video.VideoClip::get_pixelAspectRatioNumerator");
			VideoClip.get_pixelAspectRatioDenominatorDelegateField = IL2CPP.ResolveICall<VideoClip.get_pixelAspectRatioDenominatorDelegate>("UnityEngine.Video.VideoClip::get_pixelAspectRatioDenominator");
			VideoClip.get_sRGBDelegateField = IL2CPP.ResolveICall<VideoClip.get_sRGBDelegate>("UnityEngine.Video.VideoClip::get_sRGB");
			VideoClip.get_audioTrackCountDelegateField = IL2CPP.ResolveICall<VideoClip.get_audioTrackCountDelegate>("UnityEngine.Video.VideoClip::get_audioTrackCount");
			VideoClip.GetAudioChannelCountDelegateField = IL2CPP.ResolveICall<VideoClip.GetAudioChannelCountDelegate>("UnityEngine.Video.VideoClip::GetAudioChannelCount");
			VideoClip.GetAudioSampleRateDelegateField = IL2CPP.ResolveICall<VideoClip.GetAudioSampleRateDelegate>("UnityEngine.Video.VideoClip::GetAudioSampleRate");
			VideoClip.GetAudioLanguageDelegateField = IL2CPP.ResolveICall<VideoClip.GetAudioLanguageDelegate>("UnityEngine.Video.VideoClip::GetAudioLanguage");
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000026FB File Offset: 0x000008FB
		public VideoClip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002704 File Offset: 0x00000904
		public string originalPath
		{
			get
			{
				IntPtr intPtr = VideoClip.get_originalPathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000272E File Offset: 0x0000092E
		public ulong frameCount
		{
			get
			{
				return VideoClip.get_frameCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002740 File Offset: 0x00000940
		public double frameRate
		{
			get
			{
				return VideoClip.get_frameRateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002752 File Offset: 0x00000952
		public double length
		{
			get
			{
				return VideoClip.get_lengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002764 File Offset: 0x00000964
		public uint width
		{
			get
			{
				return VideoClip.get_widthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002776 File Offset: 0x00000976
		public uint height
		{
			get
			{
				return VideoClip.get_heightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002788 File Offset: 0x00000988
		public uint pixelAspectRatioNumerator
		{
			get
			{
				return VideoClip.get_pixelAspectRatioNumeratorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003F RID: 63 RVA: 0x0000279A File Offset: 0x0000099A
		public uint pixelAspectRatioDenominator
		{
			get
			{
				return VideoClip.get_pixelAspectRatioDenominatorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000027AC File Offset: 0x000009AC
		public bool sRGB
		{
			get
			{
				return VideoClip.get_sRGBDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000027BE File Offset: 0x000009BE
		public ushort audioTrackCount
		{
			get
			{
				return VideoClip.get_audioTrackCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000027D0 File Offset: 0x000009D0
		public ushort GetAudioChannelCount(ushort audioTrackIdx)
		{
			return VideoClip.GetAudioChannelCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), audioTrackIdx);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000027E6 File Offset: 0x000009E6
		public uint GetAudioSampleRate(ushort audioTrackIdx)
		{
			return VideoClip.GetAudioSampleRateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), audioTrackIdx);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000027FC File Offset: 0x000009FC
		public string GetAudioLanguage(ushort audioTrackIdx)
		{
			IntPtr intPtr = VideoClip.GetAudioLanguageDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), audioTrackIdx);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x04000010 RID: 16
		private static readonly VideoClip.get_originalPathDelegate get_originalPathDelegateField;

		// Token: 0x04000011 RID: 17
		private static readonly VideoClip.get_frameCountDelegate get_frameCountDelegateField;

		// Token: 0x04000012 RID: 18
		private static readonly VideoClip.get_frameRateDelegate get_frameRateDelegateField;

		// Token: 0x04000013 RID: 19
		private static readonly VideoClip.get_lengthDelegate get_lengthDelegateField;

		// Token: 0x04000014 RID: 20
		private static readonly VideoClip.get_widthDelegate get_widthDelegateField;

		// Token: 0x04000015 RID: 21
		private static readonly VideoClip.get_heightDelegate get_heightDelegateField;

		// Token: 0x04000016 RID: 22
		private static readonly VideoClip.get_pixelAspectRatioNumeratorDelegate get_pixelAspectRatioNumeratorDelegateField;

		// Token: 0x04000017 RID: 23
		private static readonly VideoClip.get_pixelAspectRatioDenominatorDelegate get_pixelAspectRatioDenominatorDelegateField;

		// Token: 0x04000018 RID: 24
		private static readonly VideoClip.get_sRGBDelegate get_sRGBDelegateField;

		// Token: 0x04000019 RID: 25
		private static readonly VideoClip.get_audioTrackCountDelegate get_audioTrackCountDelegateField;

		// Token: 0x0400001A RID: 26
		private static readonly VideoClip.GetAudioChannelCountDelegate GetAudioChannelCountDelegateField;

		// Token: 0x0400001B RID: 27
		private static readonly VideoClip.GetAudioSampleRateDelegate GetAudioSampleRateDelegateField;

		// Token: 0x0400001C RID: 28
		private static readonly VideoClip.GetAudioLanguageDelegate GetAudioLanguageDelegateField;

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000046 RID: 70
		private delegate IntPtr get_originalPathDelegate(IntPtr @this);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000048 RID: 72
		private delegate ulong get_frameCountDelegate(IntPtr @this);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x0600004A RID: 74
		private delegate double get_frameRateDelegate(IntPtr @this);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x0600004C RID: 76
		private delegate double get_lengthDelegate(IntPtr @this);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x0600004E RID: 78
		private delegate uint get_widthDelegate(IntPtr @this);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000050 RID: 80
		private delegate uint get_heightDelegate(IntPtr @this);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000052 RID: 82
		private delegate uint get_pixelAspectRatioNumeratorDelegate(IntPtr @this);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000054 RID: 84
		private delegate uint get_pixelAspectRatioDenominatorDelegate(IntPtr @this);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000056 RID: 86
		private delegate bool get_sRGBDelegate(IntPtr @this);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000058 RID: 88
		private delegate ushort get_audioTrackCountDelegate(IntPtr @this);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x0600005A RID: 90
		private delegate ushort GetAudioChannelCountDelegate(IntPtr @this, ushort audioTrackIdx);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x0600005C RID: 92
		private delegate uint GetAudioSampleRateDelegate(IntPtr @this, ushort audioTrackIdx);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x0600005E RID: 94
		private delegate IntPtr GetAudioLanguageDelegate(IntPtr @this, ushort audioTrackIdx);
	}
}
