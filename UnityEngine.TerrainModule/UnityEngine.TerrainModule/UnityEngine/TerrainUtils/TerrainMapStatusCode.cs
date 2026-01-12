using System;

namespace UnityEngine.TerrainUtils
{
	// Token: 0x020000A3 RID: 163
	public enum TerrainMapStatusCode
	{
		// Token: 0x040000CE RID: 206
		OK,
		// Token: 0x040000CF RID: 207
		Overlapping,
		// Token: 0x040000D0 RID: 208
		SizeMismatch = 4,
		// Token: 0x040000D1 RID: 209
		EdgeAlignmentMismatch = 8
	}
}
