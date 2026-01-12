using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000080 RID: 128
	public class IAudioTracks : Il2CppObjectBase
	{
		// Token: 0x060008DD RID: 2269 RVA: 0x0002F060 File Offset: 0x0002D260
		[CallerCount(0)]
		public unsafe virtual AudioTracks GetAudioTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAudioTracks.NativeMethodInfoPtr_GetAudioTracks_Public_Abstract_Virtual_New_AudioTracks_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioTracks>(intPtr3) : null;
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0002F0C4 File Offset: 0x0002D2C4
		[CallerCount(0)]
		public unsafe virtual AudioTrack GetActiveAudioTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAudioTracks.NativeMethodInfoPtr_GetActiveAudioTrack_Public_Abstract_Virtual_New_AudioTrack_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioTrack>(intPtr3) : null;
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0002F128 File Offset: 0x0002D328
		[CallerCount(0)]
		public unsafe virtual void SetActiveAudioTrack(AudioTrack track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAudioTracks.NativeMethodInfoPtr_SetActiveAudioTrack_Public_Abstract_Virtual_New_Void_AudioTrack_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0002F18C File Offset: 0x0002D38C
		// Note: this type is marked as 'beforefieldinit'.
		static IAudioTracks()
		{
			Il2CppClassPointerStore<IAudioTracks>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "IAudioTracks");
			IAudioTracks.NativeMethodInfoPtr_GetAudioTracks_Public_Abstract_Virtual_New_AudioTracks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAudioTracks>.NativeClassPtr, 100664513);
			IAudioTracks.NativeMethodInfoPtr_GetActiveAudioTrack_Public_Abstract_Virtual_New_AudioTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAudioTracks>.NativeClassPtr, 100664514);
			IAudioTracks.NativeMethodInfoPtr_SetActiveAudioTrack_Public_Abstract_Virtual_New_Void_AudioTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAudioTracks>.NativeClassPtr, 100664515);
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0001BE46 File Offset: 0x0001A046
		public IAudioTracks(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000824 RID: 2084
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioTracks_Public_Abstract_Virtual_New_AudioTracks_0;

		// Token: 0x04000825 RID: 2085
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveAudioTrack_Public_Abstract_Virtual_New_AudioTrack_0;

		// Token: 0x04000826 RID: 2086
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveAudioTrack_Public_Abstract_Virtual_New_Void_AudioTrack_0;
	}
}
