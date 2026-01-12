using System;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200003B RID: 59
	public enum GooglePlayProrationMode
	{
		// Token: 0x04000161 RID: 353
		UnknownSubscriptionUpgradeDowngradePolicy,
		// Token: 0x04000162 RID: 354
		ImmediateWithTimeProration,
		// Token: 0x04000163 RID: 355
		ImmediateAndChargeProratedPrice,
		// Token: 0x04000164 RID: 356
		ImmediateWithoutProration,
		// Token: 0x04000165 RID: 357
		Deferred,
		// Token: 0x04000166 RID: 358
		ImmediateAndChargeFullPrice
	}
}
