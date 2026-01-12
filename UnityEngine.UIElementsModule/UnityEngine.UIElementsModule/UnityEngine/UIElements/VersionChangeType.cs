using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000051 RID: 81
	[Flags]
	public enum VersionChangeType
	{
		// Token: 0x04000244 RID: 580
		Bindings = 1,
		// Token: 0x04000245 RID: 581
		ViewData = 2,
		// Token: 0x04000246 RID: 582
		Hierarchy = 4,
		// Token: 0x04000247 RID: 583
		Layout = 8,
		// Token: 0x04000248 RID: 584
		StyleSheet = 16,
		// Token: 0x04000249 RID: 585
		Styles = 32,
		// Token: 0x0400024A RID: 586
		Overflow = 64,
		// Token: 0x0400024B RID: 587
		BorderRadius = 128,
		// Token: 0x0400024C RID: 588
		BorderWidth = 256,
		// Token: 0x0400024D RID: 589
		Transform = 512,
		// Token: 0x0400024E RID: 590
		Size = 1024,
		// Token: 0x0400024F RID: 591
		Repaint = 2048,
		// Token: 0x04000250 RID: 592
		Opacity = 4096,
		// Token: 0x04000251 RID: 593
		Color = 8192,
		// Token: 0x04000252 RID: 594
		RenderHints = 16384,
		// Token: 0x04000253 RID: 595
		TransitionProperty = 32768
	}
}
