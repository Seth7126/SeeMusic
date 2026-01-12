using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Runtime.Remoting.Lifetime
{
	// Token: 0x0200044B RID: 1099
	[OriginalName("mscorlib.dll", "System.Runtime.Remoting.Lifetime", "LeaseState")]
	[Serializable]
	public enum LeaseState
	{
		// Token: 0x04002EC4 RID: 11972
		Null,
		// Token: 0x04002EC5 RID: 11973
		Initial,
		// Token: 0x04002EC6 RID: 11974
		Active,
		// Token: 0x04002EC7 RID: 11975
		Renewing,
		// Token: 0x04002EC8 RID: 11976
		Expired
	}
}
