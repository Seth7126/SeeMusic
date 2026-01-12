using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;

namespace Unity.Services.Core.Configuration
{
	// Token: 0x0200000D RID: 13
	public static class StreamingAssetsUtils : Object
	{
		// Token: 0x06000056 RID: 86 RVA: 0x000035B4 File Offset: 0x000017B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1184442, RefRangeEnd = 1184443, XrefRangeStart = 1184423, XrefRangeEnd = 1184442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<string> GetFileTextFromStreamingAssetsAsync(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamingAssetsUtils.NativeMethodInfoPtr_GetFileTextFromStreamingAssetsAsync_Public_Static_Task_1_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003612 File Offset: 0x00001812
		// Note: this type is marked as 'beforefieldinit'.
		static StreamingAssetsUtils()
		{
			Il2CppClassPointerStore<StreamingAssetsUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Configuration.dll", "Unity.Services.Core.Configuration", "StreamingAssetsUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamingAssetsUtils>.NativeClassPtr);
			StreamingAssetsUtils.NativeMethodInfoPtr_GetFileTextFromStreamingAssetsAsync_Public_Static_Task_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamingAssetsUtils>.NativeClassPtr, 100663328);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002140 File Offset: 0x00000340
		public StreamingAssetsUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_GetFileTextFromStreamingAssetsAsync_Public_Static_Task_1_String_String_0;
	}
}
