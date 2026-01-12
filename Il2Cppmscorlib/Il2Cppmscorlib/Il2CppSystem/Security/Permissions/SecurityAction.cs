using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Permissions
{
	// Token: 0x0200038D RID: 909
	[OriginalName("mscorlib.dll", "System.Security.Permissions", "SecurityAction")]
	[Serializable]
	public enum SecurityAction
	{
		// Token: 0x04002728 RID: 10024
		Demand = 2,
		// Token: 0x04002729 RID: 10025
		Assert,
		// Token: 0x0400272A RID: 10026
		Deny,
		// Token: 0x0400272B RID: 10027
		PermitOnly,
		// Token: 0x0400272C RID: 10028
		LinkDemand,
		// Token: 0x0400272D RID: 10029
		InheritanceDemand,
		// Token: 0x0400272E RID: 10030
		RequestMinimum,
		// Token: 0x0400272F RID: 10031
		RequestOptional,
		// Token: 0x04002730 RID: 10032
		RequestRefuse
	}
}
