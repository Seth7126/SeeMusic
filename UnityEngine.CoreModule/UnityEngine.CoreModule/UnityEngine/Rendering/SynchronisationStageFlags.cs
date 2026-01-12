using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200083B RID: 2107
	public enum SynchronisationStageFlags
	{
		// Token: 0x04001A4D RID: 6733
		VertexProcessing = 1,
		// Token: 0x04001A4E RID: 6734
		PixelProcessing,
		// Token: 0x04001A4F RID: 6735
		ComputeProcessing = 4,
		// Token: 0x04001A50 RID: 6736
		AllGPUOperations = 7
	}
}
