using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020008EF RID: 2287
	[Flags]
	public enum RenderStateMask
	{
		// Token: 0x04001DE9 RID: 7657
		Nothing = 0,
		// Token: 0x04001DEA RID: 7658
		Blend = 1,
		// Token: 0x04001DEB RID: 7659
		Raster = 2,
		// Token: 0x04001DEC RID: 7660
		Depth = 4,
		// Token: 0x04001DED RID: 7661
		Stencil = 8,
		// Token: 0x04001DEE RID: 7662
		Everything = 15
	}
}
