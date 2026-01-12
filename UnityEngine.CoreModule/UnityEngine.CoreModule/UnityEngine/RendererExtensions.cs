using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000B0D RID: 2829
	public static class RendererExtensions
	{
		// Token: 0x06003868 RID: 14440 RVA: 0x000B0F64 File Offset: 0x000AF164
		public static void UpdateGIMaterialsForRenderer(Renderer renderer)
		{
			RendererExtensions.UpdateGIMaterialsForRendererDelegateField(IL2CPP.Il2CppObjectBaseToPtr(renderer));
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x000B0F8A File Offset: 0x000AF18A
		public static void UpdateGIMaterials(Renderer renderer)
		{
			RendererExtensions.UpdateGIMaterialsForRenderer(renderer);
		}

		// Token: 0x040024D0 RID: 9424
		private static readonly RendererExtensions.UpdateGIMaterialsForRendererDelegate UpdateGIMaterialsForRendererDelegateField = IL2CPP.ResolveICall<RendererExtensions.UpdateGIMaterialsForRendererDelegate>("UnityEngine.RendererExtensions::UpdateGIMaterialsForRenderer");

		// Token: 0x02000B0E RID: 2830
		// (Invoke) Token: 0x0600386C RID: 14444
		private delegate void UpdateGIMaterialsForRendererDelegate(IntPtr renderer);
	}
}
