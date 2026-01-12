using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000837 RID: 2103
	[Flags]
	public enum RTClearFlags
	{
		// Token: 0x04001A33 RID: 6707
		None = 0,
		// Token: 0x04001A34 RID: 6708
		Color = 1,
		// Token: 0x04001A35 RID: 6709
		Depth = 2,
		// Token: 0x04001A36 RID: 6710
		Stencil = 4,
		// Token: 0x04001A37 RID: 6711
		All = 7,
		// Token: 0x04001A38 RID: 6712
		DepthStencil = 6,
		// Token: 0x04001A39 RID: 6713
		ColorDepth = 3,
		// Token: 0x04001A3A RID: 6714
		ColorStencil = 5
	}
}
