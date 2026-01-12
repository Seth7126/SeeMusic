using System;

namespace UnityEngine
{
	// Token: 0x020003B2 RID: 946
	[Flags]
	public enum RenderTextureCreationFlags
	{
		// Token: 0x04000A09 RID: 2569
		MipMap = 1,
		// Token: 0x04000A0A RID: 2570
		AutoGenerateMips = 2,
		// Token: 0x04000A0B RID: 2571
		EnumValue4 = 4,
		// Token: 0x04000A0C RID: 2572
		EyeTexture = 8,
		// Token: 0x04000A0D RID: 2573
		EnableRandomWrite = 16,
		// Token: 0x04000A0E RID: 2574
		CreatedFromScript = 32,
		// Token: 0x04000A0F RID: 2575
		AllowVerticalFlip = 128,
		// Token: 0x04000A10 RID: 2576
		NoResolvedColorSurface = 256,
		// Token: 0x04000A11 RID: 2577
		DynamicallyScalable = 1024,
		// Token: 0x04000A12 RID: 2578
		BindMS = 2048
	}
}
