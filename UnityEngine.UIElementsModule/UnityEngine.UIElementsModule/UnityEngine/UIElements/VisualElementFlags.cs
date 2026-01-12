using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000E8 RID: 232
	[Flags]
	public enum VisualElementFlags
	{
		// Token: 0x04000806 RID: 2054
		WorldTransformDirty = 1,
		// Token: 0x04000807 RID: 2055
		WorldTransformInverseDirty = 2,
		// Token: 0x04000808 RID: 2056
		WorldClipDirty = 4,
		// Token: 0x04000809 RID: 2057
		BoundingBoxDirty = 8,
		// Token: 0x0400080A RID: 2058
		WorldBoundingBoxDirty = 16,
		// Token: 0x0400080B RID: 2059
		LayoutManual = 32,
		// Token: 0x0400080C RID: 2060
		CompositeRoot = 64,
		// Token: 0x0400080D RID: 2061
		RequireMeasureFunction = 128,
		// Token: 0x0400080E RID: 2062
		EnableViewDataPersistence = 256,
		// Token: 0x0400080F RID: 2063
		DisableClipping = 512,
		// Token: 0x04000810 RID: 2064
		NeedsAttachToPanelEvent = 1024,
		// Token: 0x04000811 RID: 2065
		HierarchyDisplayed = 2048,
		// Token: 0x04000812 RID: 2066
		StyleInitialized = 4096,
		// Token: 0x04000813 RID: 2067
		Init = 2079
	}
}
