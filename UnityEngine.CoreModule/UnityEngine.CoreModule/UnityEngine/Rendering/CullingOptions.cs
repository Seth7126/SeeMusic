using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020008D1 RID: 2257
	[Flags]
	public enum CullingOptions
	{
		// Token: 0x04001C7F RID: 7295
		None = 0,
		// Token: 0x04001C80 RID: 7296
		ForceEvenIfCameraIsNotActive = 1,
		// Token: 0x04001C81 RID: 7297
		OcclusionCull = 2,
		// Token: 0x04001C82 RID: 7298
		NeedsLighting = 4,
		// Token: 0x04001C83 RID: 7299
		NeedsReflectionProbes = 8,
		// Token: 0x04001C84 RID: 7300
		Stereo = 16,
		// Token: 0x04001C85 RID: 7301
		DisablePerObjectCulling = 32,
		// Token: 0x04001C86 RID: 7302
		ShadowCasters = 64
	}
}
