using System;

namespace VLB
{
	// Token: 0x02000017 RID: 23
	public enum RenderQueue
	{
		// Token: 0x04000127 RID: 295
		Custom,
		// Token: 0x04000128 RID: 296
		Background = 1000,
		// Token: 0x04000129 RID: 297
		Geometry = 2000,
		// Token: 0x0400012A RID: 298
		AlphaTest = 2450,
		// Token: 0x0400012B RID: 299
		GeometryLast = 2500,
		// Token: 0x0400012C RID: 300
		Transparent = 3000,
		// Token: 0x0400012D RID: 301
		Overlay = 4000
	}
}
