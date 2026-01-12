using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C54 RID: 3156
	public static class CameraEventUtils
	{
		// Token: 0x06003C69 RID: 15465 RVA: 0x000B4F08 File Offset: 0x000B3108
		public static bool IsValid(CameraEvent value)
		{
			return value >= CameraEvent.BeforeDepthTexture && value <= CameraEvent.AfterHaloAndLensFlares;
		}
	}
}
