using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020008FD RID: 2301
	[Flags]
	public enum SortingCriteria
	{
		// Token: 0x04001E7B RID: 7803
		None = 0,
		// Token: 0x04001E7C RID: 7804
		SortingLayer = 1,
		// Token: 0x04001E7D RID: 7805
		RenderQueue = 2,
		// Token: 0x04001E7E RID: 7806
		BackToFront = 4,
		// Token: 0x04001E7F RID: 7807
		QuantizedFrontToBack = 8,
		// Token: 0x04001E80 RID: 7808
		OptimizeStateChanges = 16,
		// Token: 0x04001E81 RID: 7809
		CanvasOrder = 32,
		// Token: 0x04001E82 RID: 7810
		RendererPriority = 64,
		// Token: 0x04001E83 RID: 7811
		CommonOpaque = 59,
		// Token: 0x04001E84 RID: 7812
		CommonTransparent = 23
	}
}
