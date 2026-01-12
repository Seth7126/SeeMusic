using System;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200011C RID: 284
	[Flags]
	public enum ScriptableRenderPassInput
	{
		// Token: 0x04000BBA RID: 3002
		None = 0,
		// Token: 0x04000BBB RID: 3003
		Depth = 1,
		// Token: 0x04000BBC RID: 3004
		Normal = 2,
		// Token: 0x04000BBD RID: 3005
		Color = 4,
		// Token: 0x04000BBE RID: 3006
		Motion = 8
	}
}
