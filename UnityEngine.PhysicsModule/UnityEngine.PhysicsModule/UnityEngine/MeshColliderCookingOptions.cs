using System;

namespace UnityEngine
{
	// Token: 0x020001EB RID: 491
	public enum MeshColliderCookingOptions
	{
		// Token: 0x040002CE RID: 718
		None,
		// Token: 0x040002CF RID: 719
		InflateConvexMesh,
		// Token: 0x040002D0 RID: 720
		CookForFasterSimulation,
		// Token: 0x040002D1 RID: 721
		EnableMeshCleaning = 4,
		// Token: 0x040002D2 RID: 722
		WeldColocatedVertices = 8,
		// Token: 0x040002D3 RID: 723
		UseFastMidphase = 16
	}
}
