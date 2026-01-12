using System;
using Il2CppInterop.Runtime;

namespace UnityEngineInternal.Video
{
	// Token: 0x0200007C RID: 124
	public class VideoPlaybackMgr
	{
		// Token: 0x060001BB RID: 443 RVA: 0x0000220B File Offset: 0x0000040B
		public void Dispose()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00005266 File Offset: 0x00003466
		public static IntPtr Internal_Create()
		{
			return VideoPlaybackMgr.Internal_CreateDelegateField();
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000052DB File Offset: 0x000034DB
		public static void Internal_Destroy(IntPtr ptr)
		{
			VideoPlaybackMgr.Internal_DestroyDelegateField(ptr);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000052EB File Offset: 0x000034EB
		public void ReleaseVideoPlayback(VideoPlayback playback)
		{
			VideoPlaybackMgr.ReleaseVideoPlaybackDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(playback));
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00005306 File Offset: 0x00003506
		public ulong videoPlaybackCount
		{
			get
			{
				return VideoPlaybackMgr.get_videoPlaybackCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00005318 File Offset: 0x00003518
		public void Update()
		{
			VideoPlaybackMgr.UpdateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000532A File Offset: 0x0000352A
		public static void ProcessOSMainLoopMessagesForTesting()
		{
			VideoPlaybackMgr.ProcessOSMainLoopMessagesForTestingDelegateField();
		}

		// Token: 0x040000E3 RID: 227
		private static readonly VideoPlaybackMgr.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<VideoPlaybackMgr.Internal_CreateDelegate>("UnityEngineInternal.Video.VideoPlaybackMgr::Internal_Create");

		// Token: 0x040000E4 RID: 228
		private static readonly VideoPlaybackMgr.Internal_DestroyDelegate Internal_DestroyDelegateField = IL2CPP.ResolveICall<VideoPlaybackMgr.Internal_DestroyDelegate>("UnityEngineInternal.Video.VideoPlaybackMgr::Internal_Destroy");

		// Token: 0x040000E5 RID: 229
		private static readonly VideoPlaybackMgr.ReleaseVideoPlaybackDelegate ReleaseVideoPlaybackDelegateField = IL2CPP.ResolveICall<VideoPlaybackMgr.ReleaseVideoPlaybackDelegate>("UnityEngineInternal.Video.VideoPlaybackMgr::ReleaseVideoPlayback");

		// Token: 0x040000E6 RID: 230
		private static readonly VideoPlaybackMgr.get_videoPlaybackCountDelegate get_videoPlaybackCountDelegateField = IL2CPP.ResolveICall<VideoPlaybackMgr.get_videoPlaybackCountDelegate>("UnityEngineInternal.Video.VideoPlaybackMgr::get_videoPlaybackCount");

		// Token: 0x040000E7 RID: 231
		private static readonly VideoPlaybackMgr.UpdateDelegate UpdateDelegateField = IL2CPP.ResolveICall<VideoPlaybackMgr.UpdateDelegate>("UnityEngineInternal.Video.VideoPlaybackMgr::Update");

		// Token: 0x040000E8 RID: 232
		private static readonly VideoPlaybackMgr.ProcessOSMainLoopMessagesForTestingDelegate ProcessOSMainLoopMessagesForTestingDelegateField = IL2CPP.ResolveICall<VideoPlaybackMgr.ProcessOSMainLoopMessagesForTestingDelegate>("UnityEngineInternal.Video.VideoPlaybackMgr::ProcessOSMainLoopMessagesForTesting");

		// Token: 0x0200007D RID: 125
		// (Invoke) Token: 0x060001C4 RID: 452
		private delegate IntPtr Internal_CreateDelegate();

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x060001C6 RID: 454
		private delegate void Internal_DestroyDelegate(IntPtr ptr);

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x060001C8 RID: 456
		private delegate void ReleaseVideoPlaybackDelegate(IntPtr @this, IntPtr playback);

		// Token: 0x02000080 RID: 128
		// (Invoke) Token: 0x060001CA RID: 458
		private delegate ulong get_videoPlaybackCountDelegate(IntPtr @this);

		// Token: 0x02000081 RID: 129
		// (Invoke) Token: 0x060001CC RID: 460
		private delegate void UpdateDelegate(IntPtr @this);

		// Token: 0x02000082 RID: 130
		// (Invoke) Token: 0x060001CE RID: 462
		private delegate void ProcessOSMainLoopMessagesForTestingDelegate();
	}
}
