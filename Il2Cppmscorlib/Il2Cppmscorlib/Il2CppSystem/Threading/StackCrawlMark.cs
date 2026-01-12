using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000293 RID: 659
	[OriginalName("mscorlib.dll", "System.Threading", "StackCrawlMark")]
	[Serializable]
	public enum StackCrawlMark
	{
		// Token: 0x04001EE8 RID: 7912
		LookForMe,
		// Token: 0x04001EE9 RID: 7913
		LookForMyCaller,
		// Token: 0x04001EEA RID: 7914
		LookForMyCallersCaller,
		// Token: 0x04001EEB RID: 7915
		LookForThread
	}
}
