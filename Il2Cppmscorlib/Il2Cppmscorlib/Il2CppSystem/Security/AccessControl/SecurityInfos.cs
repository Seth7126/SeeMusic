using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x0200041B RID: 1051
	[OriginalName("mscorlib.dll", "System.Security.AccessControl", "SecurityInfos")]
	[Flags]
	public enum SecurityInfos
	{
		// Token: 0x04002D18 RID: 11544
		Owner = 1,
		// Token: 0x04002D19 RID: 11545
		Group = 2,
		// Token: 0x04002D1A RID: 11546
		DiscretionaryAcl = 4,
		// Token: 0x04002D1B RID: 11547
		SystemAcl = 8
	}
}
