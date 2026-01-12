using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x0200025F RID: 607
	[OriginalName("System.dll", "System.Net.Sockets", "SocketFlags")]
	[Flags]
	public enum SocketFlags
	{
		// Token: 0x04001D3D RID: 7485
		None = 0,
		// Token: 0x04001D3E RID: 7486
		OutOfBand = 1,
		// Token: 0x04001D3F RID: 7487
		Peek = 2,
		// Token: 0x04001D40 RID: 7488
		DontRoute = 4,
		// Token: 0x04001D41 RID: 7489
		MaxIOVectorLength = 16,
		// Token: 0x04001D42 RID: 7490
		Truncated = 256,
		// Token: 0x04001D43 RID: 7491
		ControlDataTruncated = 512,
		// Token: 0x04001D44 RID: 7492
		Broadcast = 1024,
		// Token: 0x04001D45 RID: 7493
		Multicast = 2048,
		// Token: 0x04001D46 RID: 7494
		Partial = 32768
	}
}
