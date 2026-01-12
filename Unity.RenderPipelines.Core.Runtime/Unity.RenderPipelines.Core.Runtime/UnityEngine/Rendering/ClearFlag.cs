using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200007C RID: 124
	[Flags]
	public enum ClearFlag
	{
		// Token: 0x04000525 RID: 1317
		None = 0,
		// Token: 0x04000526 RID: 1318
		Color = 1,
		// Token: 0x04000527 RID: 1319
		Depth = 2,
		// Token: 0x04000528 RID: 1320
		Stencil = 4,
		// Token: 0x04000529 RID: 1321
		DepthStencil = 6,
		// Token: 0x0400052A RID: 1322
		ColorStencil = 5,
		// Token: 0x0400052B RID: 1323
		All = 7
	}
}
