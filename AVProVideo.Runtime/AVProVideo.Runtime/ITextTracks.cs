using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000081 RID: 129
	public class ITextTracks : Il2CppObjectBase
	{
		// Token: 0x060008E2 RID: 2274 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		[CallerCount(0)]
		public unsafe virtual TextTracks GetTextTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextTracks.NativeMethodInfoPtr_GetTextTracks_Public_Abstract_Virtual_New_TextTracks_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextTracks>(intPtr3) : null;
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0002F254 File Offset: 0x0002D454
		[CallerCount(0)]
		public unsafe virtual TextTrack GetActiveTextTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextTracks.NativeMethodInfoPtr_GetActiveTextTrack_Public_Abstract_Virtual_New_TextTrack_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextTrack>(intPtr3) : null;
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x0002F2B8 File Offset: 0x0002D4B8
		[CallerCount(0)]
		public unsafe virtual void SetActiveTextTrack(TextTrack track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextTracks.NativeMethodInfoPtr_SetActiveTextTrack_Public_Abstract_Virtual_New_Void_TextTrack_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0002F31C File Offset: 0x0002D51C
		[CallerCount(0)]
		public unsafe virtual TextCue GetCurrentTextCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextTracks.NativeMethodInfoPtr_GetCurrentTextCue_Public_Abstract_Virtual_New_TextCue_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextCue>(intPtr3) : null;
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0002F380 File Offset: 0x0002D580
		// Note: this type is marked as 'beforefieldinit'.
		static ITextTracks()
		{
			Il2CppClassPointerStore<ITextTracks>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "ITextTracks");
			ITextTracks.NativeMethodInfoPtr_GetTextTracks_Public_Abstract_Virtual_New_TextTracks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextTracks>.NativeClassPtr, 100664516);
			ITextTracks.NativeMethodInfoPtr_GetActiveTextTrack_Public_Abstract_Virtual_New_TextTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextTracks>.NativeClassPtr, 100664517);
			ITextTracks.NativeMethodInfoPtr_SetActiveTextTrack_Public_Abstract_Virtual_New_Void_TextTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextTracks>.NativeClassPtr, 100664518);
			ITextTracks.NativeMethodInfoPtr_GetCurrentTextCue_Public_Abstract_Virtual_New_TextCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextTracks>.NativeClassPtr, 100664519);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0001BE46 File Offset: 0x0001A046
		public ITextTracks(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000827 RID: 2087
		private static readonly IntPtr NativeMethodInfoPtr_GetTextTracks_Public_Abstract_Virtual_New_TextTracks_0;

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveTextTrack_Public_Abstract_Virtual_New_TextTrack_0;

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveTextTrack_Public_Abstract_Virtual_New_Void_TextTrack_0;

		// Token: 0x0400082A RID: 2090
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTextCue_Public_Abstract_Virtual_New_TextCue_0;
	}
}
