using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C4F RID: 3151
	public enum RenderQueue
	{
		// Token: 0x040026BC RID: 9916
		Background = 1000,
		// Token: 0x040026BD RID: 9917
		Geometry = 2000,
		// Token: 0x040026BE RID: 9918
		AlphaTest = 2450,
		// Token: 0x040026BF RID: 9919
		GeometryLast = 2500,
		// Token: 0x040026C0 RID: 9920
		Transparent = 3000,
		// Token: 0x040026C1 RID: 9921
		Overlay = 4000
	}
}
