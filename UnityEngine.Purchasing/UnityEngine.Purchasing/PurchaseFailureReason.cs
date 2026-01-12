using System;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000023 RID: 35
	public enum PurchaseFailureReason
	{
		// Token: 0x040000BA RID: 186
		PurchasingUnavailable,
		// Token: 0x040000BB RID: 187
		ExistingPurchasePending,
		// Token: 0x040000BC RID: 188
		ProductUnavailable,
		// Token: 0x040000BD RID: 189
		SignatureInvalid,
		// Token: 0x040000BE RID: 190
		UserCancelled,
		// Token: 0x040000BF RID: 191
		PaymentDeclined,
		// Token: 0x040000C0 RID: 192
		DuplicateTransaction,
		// Token: 0x040000C1 RID: 193
		Unknown
	}
}
