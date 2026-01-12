using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Networking
{
	// Token: 0x02000002 RID: 2
	public static class UnityWebRequestMultimedia : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1184004, RefRangeEnd = 1184010, XrefRangeStart = 1183992, XrefRangeEnd = 1184004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityWebRequest GetAudioClip(string uri, AudioType audioType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityWebRequestMultimedia.NativeMethodInfoPtr_GetAudioClip_Public_Static_UnityWebRequest_String_AudioType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr3) : null;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020C1 File Offset: 0x000002C1
		// Note: this type is marked as 'beforefieldinit'.
		static UnityWebRequestMultimedia()
		{
			Il2CppClassPointerStore<UnityWebRequestMultimedia>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityWebRequestAudioModule.dll", "UnityEngine.Networking", "UnityWebRequestMultimedia");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityWebRequestMultimedia>.NativeClassPtr);
			UnityWebRequestMultimedia.NativeMethodInfoPtr_GetAudioClip_Public_Static_UnityWebRequest_String_AudioType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityWebRequestMultimedia>.NativeClassPtr, 100663297);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020FA File Offset: 0x000002FA
		public UnityWebRequestMultimedia(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002104 File Offset: 0x00000304
		public static UnityWebRequest GetAudioClip(Uri uri, AudioType audioType)
		{
			return new UnityWebRequest(uri, "GET", new DownloadHandlerAudioClip(uri, audioType), null);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000212C File Offset: 0x0000032C
		public static UnityWebRequest GetMovieTexture(string uri)
		{
			return null;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002140 File Offset: 0x00000340
		public static UnityWebRequest GetMovieTexture(Uri uri)
		{
			return null;
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioClip_Public_Static_UnityWebRequest_String_AudioType_0;
	}
}
