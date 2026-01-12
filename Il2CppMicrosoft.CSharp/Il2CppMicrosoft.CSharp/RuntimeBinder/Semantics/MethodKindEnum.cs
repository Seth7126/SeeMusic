using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200006E RID: 110
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MethodKindEnum")]
	public enum MethodKindEnum
	{
		// Token: 0x0400062E RID: 1582
		None,
		// Token: 0x0400062F RID: 1583
		Constructor,
		// Token: 0x04000630 RID: 1584
		Destructor,
		// Token: 0x04000631 RID: 1585
		PropAccessor,
		// Token: 0x04000632 RID: 1586
		EventAccessor,
		// Token: 0x04000633 RID: 1587
		ExplicitConv,
		// Token: 0x04000634 RID: 1588
		ImplicitConv,
		// Token: 0x04000635 RID: 1589
		Anonymous,
		// Token: 0x04000636 RID: 1590
		Invoke,
		// Token: 0x04000637 RID: 1591
		BeginInvoke,
		// Token: 0x04000638 RID: 1592
		EndInvoke,
		// Token: 0x04000639 RID: 1593
		AnonymousTypeToString,
		// Token: 0x0400063A RID: 1594
		AnonymousTypeEquals,
		// Token: 0x0400063B RID: 1595
		AnonymousTypeGetHashCode,
		// Token: 0x0400063C RID: 1596
		IteratorDispose,
		// Token: 0x0400063D RID: 1597
		IteratorReset,
		// Token: 0x0400063E RID: 1598
		IteratorGetEnumerator,
		// Token: 0x0400063F RID: 1599
		IteratorGetEnumeratorDelegating,
		// Token: 0x04000640 RID: 1600
		IteratorMoveNext,
		// Token: 0x04000641 RID: 1601
		Latent,
		// Token: 0x04000642 RID: 1602
		Actual,
		// Token: 0x04000643 RID: 1603
		IteratorFinally
	}
}
