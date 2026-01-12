using System;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200005C RID: 92
	[Flags]
	public enum AudioChannelMaskFlags
	{
		// Token: 0x0400059E RID: 1438
		Unspecified = 0,
		// Token: 0x0400059F RID: 1439
		FrontLeft = 1,
		// Token: 0x040005A0 RID: 1440
		FrontRight = 2,
		// Token: 0x040005A1 RID: 1441
		FrontCenter = 4,
		// Token: 0x040005A2 RID: 1442
		LowFrequency = 8,
		// Token: 0x040005A3 RID: 1443
		BackLeft = 16,
		// Token: 0x040005A4 RID: 1444
		BackRight = 32,
		// Token: 0x040005A5 RID: 1445
		FrontLeftOfCenter = 64,
		// Token: 0x040005A6 RID: 1446
		FrontRightOfCenter = 128,
		// Token: 0x040005A7 RID: 1447
		BackCenter = 256,
		// Token: 0x040005A8 RID: 1448
		SideLeft = 512,
		// Token: 0x040005A9 RID: 1449
		SideRight = 1024,
		// Token: 0x040005AA RID: 1450
		TopCenter = 2048,
		// Token: 0x040005AB RID: 1451
		TopFrontLeft = 4096,
		// Token: 0x040005AC RID: 1452
		TopFrontCenter = 8192,
		// Token: 0x040005AD RID: 1453
		TopFrontRight = 16384,
		// Token: 0x040005AE RID: 1454
		TopBackLeft = 32768,
		// Token: 0x040005AF RID: 1455
		TopBackCenter = 65536,
		// Token: 0x040005B0 RID: 1456
		TopBackRight = 131072
	}
}
