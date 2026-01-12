using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000035 RID: 53
	public class IMediaSubtitles : Il2CppObjectBase
	{
		// Token: 0x06000568 RID: 1384 RVA: 0x0001BE50 File Offset: 0x0001A050
		[CallerCount(0)]
		public unsafe virtual bool LoadSubtitlesSRT(string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaSubtitles.NativeMethodInfoPtr_LoadSubtitlesSRT_Public_Abstract_Virtual_New_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0001BEC4 File Offset: 0x0001A0C4
		[CallerCount(0)]
		public unsafe virtual int GetSubtitleIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaSubtitles.NativeMethodInfoPtr_GetSubtitleIndex_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001BF20 File Offset: 0x0001A120
		[CallerCount(0)]
		public unsafe virtual string GetSubtitleText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaSubtitles.NativeMethodInfoPtr_GetSubtitleText_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001BF78 File Offset: 0x0001A178
		// Note: this type is marked as 'beforefieldinit'.
		static IMediaSubtitles()
		{
			Il2CppClassPointerStore<IMediaSubtitles>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "IMediaSubtitles");
			IMediaSubtitles.NativeMethodInfoPtr_LoadSubtitlesSRT_Public_Abstract_Virtual_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaSubtitles>.NativeClassPtr, 100663956);
			IMediaSubtitles.NativeMethodInfoPtr_GetSubtitleIndex_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaSubtitles>.NativeClassPtr, 100663957);
			IMediaSubtitles.NativeMethodInfoPtr_GetSubtitleText_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaSubtitles>.NativeClassPtr, 100663958);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001BE46 File Offset: 0x0001A046
		public IMediaSubtitles(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000465 RID: 1125
		private static readonly IntPtr NativeMethodInfoPtr_LoadSubtitlesSRT_Public_Abstract_Virtual_New_Boolean_String_0;

		// Token: 0x04000466 RID: 1126
		private static readonly IntPtr NativeMethodInfoPtr_GetSubtitleIndex_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeMethodInfoPtr_GetSubtitleText_Public_Abstract_Virtual_New_String_0;
	}
}
