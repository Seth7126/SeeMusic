using System;

namespace UnityEngine.Android
{
	// Token: 0x02000058 RID: 88
	public enum AndroidAssetPackStatus
	{
		// Token: 0x040001AF RID: 431
		Unknown,
		// Token: 0x040001B0 RID: 432
		Pending,
		// Token: 0x040001B1 RID: 433
		Downloading,
		// Token: 0x040001B2 RID: 434
		Transferring,
		// Token: 0x040001B3 RID: 435
		Completed,
		// Token: 0x040001B4 RID: 436
		Failed,
		// Token: 0x040001B5 RID: 437
		Canceled,
		// Token: 0x040001B6 RID: 438
		WaitingForWifi,
		// Token: 0x040001B7 RID: 439
		NotInstalled
	}
}
