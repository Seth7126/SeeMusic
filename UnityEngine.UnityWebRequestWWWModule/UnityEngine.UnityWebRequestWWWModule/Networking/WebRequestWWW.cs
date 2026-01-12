using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Networking
{
	// Token: 0x02000003 RID: 3
	public static class WebRequestWWW : Object
	{
		// Token: 0x0600002E RID: 46 RVA: 0x000029D8 File Offset: 0x00000BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183679, XrefRangeEnd = 1183681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip InternalCreateAudioClipUsingDH(DownloadHandler dh, string url, bool stream, bool compressed, AudioType audioType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stream;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compressed;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebRequestWWW.NativeMethodInfoPtr_InternalCreateAudioClipUsingDH_Internal_Static_AudioClip_DownloadHandler_String_Boolean_Boolean_AudioType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002A87 File Offset: 0x00000C87
		// Note: this type is marked as 'beforefieldinit'.
		static WebRequestWWW()
		{
			Il2CppClassPointerStore<WebRequestWWW>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityWebRequestWWWModule.dll", "UnityEngine.Networking", "WebRequestWWW");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebRequestWWW>.NativeClassPtr);
			WebRequestWWW.NativeMethodInfoPtr_InternalCreateAudioClipUsingDH_Internal_Static_AudioClip_DownloadHandler_String_Boolean_Boolean_AudioType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebRequestWWW>.NativeClassPtr, 100663308);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002AC0 File Offset: 0x00000CC0
		public WebRequestWWW(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_InternalCreateAudioClipUsingDH_Internal_Static_AudioClip_DownloadHandler_String_Boolean_Boolean_AudioType_0;
	}
}
