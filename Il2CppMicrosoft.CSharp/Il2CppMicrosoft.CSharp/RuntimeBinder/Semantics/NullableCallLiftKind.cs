using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000072 RID: 114
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "NullableCallLiftKind")]
	public enum NullableCallLiftKind
	{
		// Token: 0x04000689 RID: 1673
		NotLifted,
		// Token: 0x0400068A RID: 1674
		Operator,
		// Token: 0x0400068B RID: 1675
		EqualityOperator,
		// Token: 0x0400068C RID: 1676
		InequalityOperator,
		// Token: 0x0400068D RID: 1677
		UserDefinedConversion,
		// Token: 0x0400068E RID: 1678
		NullableConversion,
		// Token: 0x0400068F RID: 1679
		NullableConversionConstructor,
		// Token: 0x04000690 RID: 1680
		NullableIntermediateConversion,
		// Token: 0x04000691 RID: 1681
		NotLiftedIntermediateConversion
	}
}
