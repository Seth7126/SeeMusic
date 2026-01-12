using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200007F RID: 127
	public class IVideoTracks : Il2CppObjectBase
	{
		// Token: 0x060008D8 RID: 2264 RVA: 0x0002EED0 File Offset: 0x0002D0D0
		[CallerCount(0)]
		public unsafe virtual VideoTracks GetVideoTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVideoTracks.NativeMethodInfoPtr_GetVideoTracks_Public_Abstract_Virtual_New_VideoTracks_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VideoTracks>(intPtr3) : null;
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0002EF34 File Offset: 0x0002D134
		[CallerCount(0)]
		public unsafe virtual VideoTrack GetActiveVideoTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVideoTracks.NativeMethodInfoPtr_GetActiveVideoTrack_Public_Abstract_Virtual_New_VideoTrack_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VideoTrack>(intPtr3) : null;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0002EF98 File Offset: 0x0002D198
		[CallerCount(0)]
		public unsafe virtual void SetActiveVideoTrack(VideoTrack track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVideoTracks.NativeMethodInfoPtr_SetActiveVideoTrack_Public_Abstract_Virtual_New_Void_VideoTrack_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0002EFFC File Offset: 0x0002D1FC
		// Note: this type is marked as 'beforefieldinit'.
		static IVideoTracks()
		{
			Il2CppClassPointerStore<IVideoTracks>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "IVideoTracks");
			IVideoTracks.NativeMethodInfoPtr_GetVideoTracks_Public_Abstract_Virtual_New_VideoTracks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVideoTracks>.NativeClassPtr, 100664510);
			IVideoTracks.NativeMethodInfoPtr_GetActiveVideoTrack_Public_Abstract_Virtual_New_VideoTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVideoTracks>.NativeClassPtr, 100664511);
			IVideoTracks.NativeMethodInfoPtr_SetActiveVideoTrack_Public_Abstract_Virtual_New_Void_VideoTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVideoTracks>.NativeClassPtr, 100664512);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0001BE46 File Offset: 0x0001A046
		public IVideoTracks(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000821 RID: 2081
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoTracks_Public_Abstract_Virtual_New_VideoTracks_0;

		// Token: 0x04000822 RID: 2082
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveVideoTrack_Public_Abstract_Virtual_New_VideoTrack_0;

		// Token: 0x04000823 RID: 2083
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveVideoTrack_Public_Abstract_Virtual_New_Void_VideoTrack_0;
	}
}
