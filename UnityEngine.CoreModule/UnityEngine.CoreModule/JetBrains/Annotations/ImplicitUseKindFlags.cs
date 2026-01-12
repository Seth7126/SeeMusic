using System;

namespace JetBrains.Annotations
{
	// Token: 0x02000A6C RID: 2668
	public enum ImplicitUseKindFlags
	{
		// Token: 0x0400242E RID: 9262
		Default = 7,
		// Token: 0x0400242F RID: 9263
		Access = 1,
		// Token: 0x04002430 RID: 9264
		Assign,
		// Token: 0x04002431 RID: 9265
		InstantiatedWithFixedConstructorSignature = 4,
		// Token: 0x04002432 RID: 9266
		InstantiatedNoFixedConstructorSignature = 8
	}
}
