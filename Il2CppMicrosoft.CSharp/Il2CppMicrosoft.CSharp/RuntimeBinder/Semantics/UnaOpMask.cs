using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000061 RID: 97
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "UnaOpMask")]
	[Flags]
	public enum UnaOpMask
	{
		// Token: 0x0400054F RID: 1359
		None = 0,
		// Token: 0x04000550 RID: 1360
		Plus = 1,
		// Token: 0x04000551 RID: 1361
		Minus = 2,
		// Token: 0x04000552 RID: 1362
		Tilde = 4,
		// Token: 0x04000553 RID: 1363
		Bang = 8,
		// Token: 0x04000554 RID: 1364
		IncDec = 16,
		// Token: 0x04000555 RID: 1365
		Signed = 7,
		// Token: 0x04000556 RID: 1366
		Unsigned = 5,
		// Token: 0x04000557 RID: 1367
		Real = 3,
		// Token: 0x04000558 RID: 1368
		Bool = 8
	}
}
