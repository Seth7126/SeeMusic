using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x0200030F RID: 783
	[Flags]
	public enum RenderDataDirtyTypes
	{
		// Token: 0x04001CEE RID: 7406
		None = 0,
		// Token: 0x04001CEF RID: 7407
		Transform = 1,
		// Token: 0x04001CF0 RID: 7408
		ClipRectSize = 2,
		// Token: 0x04001CF1 RID: 7409
		Clipping = 4,
		// Token: 0x04001CF2 RID: 7410
		ClippingHierarchy = 8,
		// Token: 0x04001CF3 RID: 7411
		Visuals = 16,
		// Token: 0x04001CF4 RID: 7412
		VisualsHierarchy = 32,
		// Token: 0x04001CF5 RID: 7413
		Opacity = 64,
		// Token: 0x04001CF6 RID: 7414
		OpacityHierarchy = 128,
		// Token: 0x04001CF7 RID: 7415
		Color = 256
	}
}
