using System;

namespace UnityEngine
{
	// Token: 0x0200063A RID: 1594
	[Flags]
	public enum DrivenTransformProperties
	{
		// Token: 0x04001482 RID: 5250
		None = 0,
		// Token: 0x04001483 RID: 5251
		All = -1,
		// Token: 0x04001484 RID: 5252
		AnchoredPositionX = 2,
		// Token: 0x04001485 RID: 5253
		AnchoredPositionY = 4,
		// Token: 0x04001486 RID: 5254
		AnchoredPositionZ = 8,
		// Token: 0x04001487 RID: 5255
		Rotation = 16,
		// Token: 0x04001488 RID: 5256
		ScaleX = 32,
		// Token: 0x04001489 RID: 5257
		ScaleY = 64,
		// Token: 0x0400148A RID: 5258
		ScaleZ = 128,
		// Token: 0x0400148B RID: 5259
		AnchorMinX = 256,
		// Token: 0x0400148C RID: 5260
		AnchorMinY = 512,
		// Token: 0x0400148D RID: 5261
		AnchorMaxX = 1024,
		// Token: 0x0400148E RID: 5262
		AnchorMaxY = 2048,
		// Token: 0x0400148F RID: 5263
		SizeDeltaX = 4096,
		// Token: 0x04001490 RID: 5264
		SizeDeltaY = 8192,
		// Token: 0x04001491 RID: 5265
		PivotX = 16384,
		// Token: 0x04001492 RID: 5266
		PivotY = 32768,
		// Token: 0x04001493 RID: 5267
		AnchoredPosition = 6,
		// Token: 0x04001494 RID: 5268
		AnchoredPosition3D = 14,
		// Token: 0x04001495 RID: 5269
		Scale = 224,
		// Token: 0x04001496 RID: 5270
		AnchorMin = 768,
		// Token: 0x04001497 RID: 5271
		AnchorMax = 3072,
		// Token: 0x04001498 RID: 5272
		Anchors = 3840,
		// Token: 0x04001499 RID: 5273
		SizeDelta = 12288,
		// Token: 0x0400149A RID: 5274
		Pivot = 49152
	}
}
