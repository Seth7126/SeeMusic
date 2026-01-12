using System;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000FB RID: 251
	public enum GoogleBillingResponseCode
	{
		// Token: 0x040005D2 RID: 1490
		ServiceTimeout = -3,
		// Token: 0x040005D3 RID: 1491
		FeatureNotSupported,
		// Token: 0x040005D4 RID: 1492
		ServiceDisconnected,
		// Token: 0x040005D5 RID: 1493
		Ok,
		// Token: 0x040005D6 RID: 1494
		UserCanceled,
		// Token: 0x040005D7 RID: 1495
		ServiceUnavailable,
		// Token: 0x040005D8 RID: 1496
		BillingUnavailable,
		// Token: 0x040005D9 RID: 1497
		ItemUnavailable,
		// Token: 0x040005DA RID: 1498
		DeveloperError,
		// Token: 0x040005DB RID: 1499
		FatalError,
		// Token: 0x040005DC RID: 1500
		ItemAlreadyOwned,
		// Token: 0x040005DD RID: 1501
		ItemNotOwned
	}
}
