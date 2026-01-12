using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000063 RID: 99
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "LiftFlags")]
	[Flags]
	public enum LiftFlags
	{
		// Token: 0x04000562 RID: 1378
		None = 0,
		// Token: 0x04000563 RID: 1379
		Lift1 = 1,
		// Token: 0x04000564 RID: 1380
		Lift2 = 2,
		// Token: 0x04000565 RID: 1381
		Convert1 = 4,
		// Token: 0x04000566 RID: 1382
		Convert2 = 8
	}
}
