using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000059 RID: 89
	public static class WebGL : Object
	{
		// Token: 0x0600061A RID: 1562 RVA: 0x0001FF22 File Offset: 0x0001E122
		// Note: this type is marked as 'beforefieldinit'.
		static WebGL()
		{
			Il2CppClassPointerStore<WebGL>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "WebGL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebGL>.NativeClassPtr);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public WebGL(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0200005A RID: 90
		public enum ExternalLibrary
		{
			// Token: 0x04000579 RID: 1401
			None,
			// Token: 0x0400057A RID: 1402
			DashJs,
			// Token: 0x0400057B RID: 1403
			HlsJs,
			// Token: 0x0400057C RID: 1404
			Custom
		}
	}
}
