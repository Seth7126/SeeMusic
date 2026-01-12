using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x0200003F RID: 63
	public sealed class HttpResponseHeaders : HttpHeaders
	{
		// Token: 0x06000326 RID: 806 RVA: 0x00011794 File Offset: 0x0000F994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1130327, XrefRangeEnd = 1130331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HttpResponseHeaders()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HttpResponseHeaders>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpResponseHeaders.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000117DF File Offset: 0x0000F9DF
		// Note: this type is marked as 'beforefieldinit'.
		static HttpResponseHeaders()
		{
			Il2CppClassPointerStore<HttpResponseHeaders>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "HttpResponseHeaders");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpResponseHeaders>.NativeClassPtr);
			HttpResponseHeaders.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpResponseHeaders>.NativeClassPtr, 100663636);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000EE0C File Offset: 0x0000D00C
		public HttpResponseHeaders(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000219 RID: 537
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
