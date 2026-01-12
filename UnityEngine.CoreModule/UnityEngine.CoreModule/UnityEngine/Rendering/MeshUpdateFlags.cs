using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000815 RID: 2069
	[Flags]
	public enum MeshUpdateFlags
	{
		// Token: 0x040018C7 RID: 6343
		Default = 0,
		// Token: 0x040018C8 RID: 6344
		DontValidateIndices = 1,
		// Token: 0x040018C9 RID: 6345
		DontResetBoneBounds = 2,
		// Token: 0x040018CA RID: 6346
		DontNotifyMeshUsers = 4,
		// Token: 0x040018CB RID: 6347
		DontRecalculateBounds = 8
	}
}
