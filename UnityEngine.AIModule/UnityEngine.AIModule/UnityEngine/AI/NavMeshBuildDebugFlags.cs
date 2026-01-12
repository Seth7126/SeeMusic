using System;

namespace UnityEngine.AI
{
	// Token: 0x02000039 RID: 57
	public enum NavMeshBuildDebugFlags
	{
		// Token: 0x04000058 RID: 88
		None,
		// Token: 0x04000059 RID: 89
		InputGeometry,
		// Token: 0x0400005A RID: 90
		Voxels,
		// Token: 0x0400005B RID: 91
		Regions = 4,
		// Token: 0x0400005C RID: 92
		RawContours = 8,
		// Token: 0x0400005D RID: 93
		SimplifiedContours = 16,
		// Token: 0x0400005E RID: 94
		PolygonMeshes = 32,
		// Token: 0x0400005F RID: 95
		PolygonMeshesDetail = 64,
		// Token: 0x04000060 RID: 96
		All = 127
	}
}
