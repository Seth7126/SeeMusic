using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000833 RID: 2099
	[Flags]
	public enum CopyTextureSupport
	{
		// Token: 0x04001A20 RID: 6688
		None = 0,
		// Token: 0x04001A21 RID: 6689
		Basic = 1,
		// Token: 0x04001A22 RID: 6690
		Copy3D = 2,
		// Token: 0x04001A23 RID: 6691
		DifferentTypes = 4,
		// Token: 0x04001A24 RID: 6692
		TextureToRT = 8,
		// Token: 0x04001A25 RID: 6693
		RTToTexture = 16
	}
}
