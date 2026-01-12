using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200082B RID: 2091
	[Flags]
	public enum RenderTargetFlags
	{
		// Token: 0x040019DA RID: 6618
		None = 0,
		// Token: 0x040019DB RID: 6619
		ReadOnlyDepth = 1,
		// Token: 0x040019DC RID: 6620
		ReadOnlyStencil = 2,
		// Token: 0x040019DD RID: 6621
		ReadOnlyDepthStencil = 3
	}
}
