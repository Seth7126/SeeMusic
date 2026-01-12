using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x02000215 RID: 533
	public class WebCompletionSource : WebCompletionSource<Object>
	{
		// Token: 0x06001F72 RID: 8050 RVA: 0x0009E934 File Offset: 0x0009CB34
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 599574, RefRangeEnd = 599578, XrefRangeStart = 599571, XrefRangeEnd = 599574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebCompletionSource()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebCompletionSource>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F73 RID: 8051 RVA: 0x0009E97F File Offset: 0x0009CB7F
		// Note: this type is marked as 'beforefieldinit'.
		static WebCompletionSource()
		{
			Il2CppClassPointerStore<WebCompletionSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebCompletionSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebCompletionSource>.NativeClassPtr);
			WebCompletionSource.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource>.NativeClassPtr, 100667165);
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x0009E9B8 File Offset: 0x0009CBB8
		public WebCompletionSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001918 RID: 6424
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
