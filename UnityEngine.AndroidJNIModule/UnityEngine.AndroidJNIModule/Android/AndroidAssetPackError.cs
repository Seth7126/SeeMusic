using System;

namespace UnityEngine.Android
{
	// Token: 0x02000059 RID: 89
	public enum AndroidAssetPackError
	{
		// Token: 0x040001B9 RID: 441
		NoError,
		// Token: 0x040001BA RID: 442
		AppUnavailable = -1,
		// Token: 0x040001BB RID: 443
		PackUnavailable = -2,
		// Token: 0x040001BC RID: 444
		InvalidRequest = -3,
		// Token: 0x040001BD RID: 445
		DownloadNotFound = -4,
		// Token: 0x040001BE RID: 446
		ApiNotAvailable = -5,
		// Token: 0x040001BF RID: 447
		NetworkError = -6,
		// Token: 0x040001C0 RID: 448
		AccessDenied = -7,
		// Token: 0x040001C1 RID: 449
		InsufficientStorage = -10,
		// Token: 0x040001C2 RID: 450
		PlayStoreNotFound = -11,
		// Token: 0x040001C3 RID: 451
		NetworkUnrestricted = -12,
		// Token: 0x040001C4 RID: 452
		AppNotOwned = -13,
		// Token: 0x040001C5 RID: 453
		InternalError = -100
	}
}
