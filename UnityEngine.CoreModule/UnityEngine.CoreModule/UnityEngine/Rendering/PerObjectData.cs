using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020008E6 RID: 2278
	[Flags]
	public enum PerObjectData
	{
		// Token: 0x04001D51 RID: 7505
		None = 0,
		// Token: 0x04001D52 RID: 7506
		LightProbe = 1,
		// Token: 0x04001D53 RID: 7507
		ReflectionProbes = 2,
		// Token: 0x04001D54 RID: 7508
		LightProbeProxyVolume = 4,
		// Token: 0x04001D55 RID: 7509
		Lightmaps = 8,
		// Token: 0x04001D56 RID: 7510
		LightData = 16,
		// Token: 0x04001D57 RID: 7511
		MotionVectors = 32,
		// Token: 0x04001D58 RID: 7512
		LightIndices = 64,
		// Token: 0x04001D59 RID: 7513
		ReflectionProbeData = 128,
		// Token: 0x04001D5A RID: 7514
		OcclusionProbe = 256,
		// Token: 0x04001D5B RID: 7515
		OcclusionProbeProxyVolume = 512,
		// Token: 0x04001D5C RID: 7516
		ShadowMask = 1024
	}
}
