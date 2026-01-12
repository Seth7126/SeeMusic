using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000337 RID: 823
	[OriginalName("mscorlib.dll", "System.Threading.Tasks", "CausalityRelation")]
	public enum CausalityRelation
	{
		// Token: 0x04002339 RID: 9017
		AssignDelegate,
		// Token: 0x0400233A RID: 9018
		Join,
		// Token: 0x0400233B RID: 9019
		Choice,
		// Token: 0x0400233C RID: 9020
		Cancel,
		// Token: 0x0400233D RID: 9021
		Error
	}
}
