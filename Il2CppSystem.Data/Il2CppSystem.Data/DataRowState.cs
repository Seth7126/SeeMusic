using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Data
{
	// Token: 0x0200003E RID: 62
	[OriginalName("System.Data.dll", "System.Data", "DataRowState")]
	[Flags]
	public enum DataRowState
	{
		// Token: 0x040003DB RID: 987
		Detached = 1,
		// Token: 0x040003DC RID: 988
		Unchanged = 2,
		// Token: 0x040003DD RID: 989
		Added = 4,
		// Token: 0x040003DE RID: 990
		Deleted = 8,
		// Token: 0x040003DF RID: 991
		Modified = 16
	}
}
