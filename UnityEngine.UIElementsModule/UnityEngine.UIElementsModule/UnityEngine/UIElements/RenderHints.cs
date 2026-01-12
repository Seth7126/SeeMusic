using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000053 RID: 83
	[Flags]
	public enum RenderHints
	{
		// Token: 0x0400025B RID: 603
		None = 0,
		// Token: 0x0400025C RID: 604
		GroupTransform = 1,
		// Token: 0x0400025D RID: 605
		BoneTransform = 2,
		// Token: 0x0400025E RID: 606
		ClipWithScissors = 4,
		// Token: 0x0400025F RID: 607
		MaskContainer = 8,
		// Token: 0x04000260 RID: 608
		DynamicColor = 16,
		// Token: 0x04000261 RID: 609
		DirtyOffset = 5,
		// Token: 0x04000262 RID: 610
		DirtyGroupTransform = 32,
		// Token: 0x04000263 RID: 611
		DirtyBoneTransform = 64,
		// Token: 0x04000264 RID: 612
		DirtyClipWithScissors = 128,
		// Token: 0x04000265 RID: 613
		DirtyMaskContainer = 256,
		// Token: 0x04000266 RID: 614
		DirtyAll = 480
	}
}
