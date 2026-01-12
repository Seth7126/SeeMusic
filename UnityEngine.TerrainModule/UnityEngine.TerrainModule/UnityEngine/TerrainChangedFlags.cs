using System;

namespace UnityEngine
{
	// Token: 0x020000D3 RID: 211
	public enum TerrainChangedFlags
	{
		// Token: 0x04000126 RID: 294
		Heightmap = 1,
		// Token: 0x04000127 RID: 295
		TreeInstances,
		// Token: 0x04000128 RID: 296
		DelayedHeightmapUpdate = 4,
		// Token: 0x04000129 RID: 297
		FlushEverythingImmediately = 8,
		// Token: 0x0400012A RID: 298
		RemoveDirtyDetailsImmediately = 16,
		// Token: 0x0400012B RID: 299
		HeightmapResolution = 32,
		// Token: 0x0400012C RID: 300
		Holes = 64,
		// Token: 0x0400012D RID: 301
		DelayedHolesUpdate = 128,
		// Token: 0x0400012E RID: 302
		WillBeDestroyed = 256
	}
}
