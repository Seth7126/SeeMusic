using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C56 RID: 3158
	public enum ShadowMapPass
	{
		// Token: 0x040026F0 RID: 9968
		PointlightPositiveX = 1,
		// Token: 0x040026F1 RID: 9969
		PointlightNegativeX,
		// Token: 0x040026F2 RID: 9970
		PointlightPositiveY = 4,
		// Token: 0x040026F3 RID: 9971
		PointlightNegativeY = 8,
		// Token: 0x040026F4 RID: 9972
		PointlightPositiveZ = 16,
		// Token: 0x040026F5 RID: 9973
		PointlightNegativeZ = 32,
		// Token: 0x040026F6 RID: 9974
		DirectionalCascade0 = 64,
		// Token: 0x040026F7 RID: 9975
		DirectionalCascade1 = 128,
		// Token: 0x040026F8 RID: 9976
		DirectionalCascade2 = 256,
		// Token: 0x040026F9 RID: 9977
		DirectionalCascade3 = 512,
		// Token: 0x040026FA RID: 9978
		Spotlight = 1024,
		// Token: 0x040026FB RID: 9979
		Pointlight = 63,
		// Token: 0x040026FC RID: 9980
		Directional = 960,
		// Token: 0x040026FD RID: 9981
		All = 2047
	}
}
