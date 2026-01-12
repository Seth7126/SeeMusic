using System;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200015D RID: 349
	[Flags]
	public enum LightLayerEnum
	{
		// Token: 0x04000E18 RID: 3608
		Nothing = 0,
		// Token: 0x04000E19 RID: 3609
		LightLayerDefault = 1,
		// Token: 0x04000E1A RID: 3610
		LightLayer1 = 2,
		// Token: 0x04000E1B RID: 3611
		LightLayer2 = 4,
		// Token: 0x04000E1C RID: 3612
		LightLayer3 = 8,
		// Token: 0x04000E1D RID: 3613
		LightLayer4 = 16,
		// Token: 0x04000E1E RID: 3614
		LightLayer5 = 32,
		// Token: 0x04000E1F RID: 3615
		LightLayer6 = 64,
		// Token: 0x04000E20 RID: 3616
		LightLayer7 = 128,
		// Token: 0x04000E21 RID: 3617
		Everything = 255
	}
}
