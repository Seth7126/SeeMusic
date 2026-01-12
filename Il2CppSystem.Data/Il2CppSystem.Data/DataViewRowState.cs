using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Data
{
	// Token: 0x02000051 RID: 81
	[OriginalName("System.Data.dll", "System.Data", "DataViewRowState")]
	[Flags]
	public enum DataViewRowState
	{
		// Token: 0x04000634 RID: 1588
		None = 0,
		// Token: 0x04000635 RID: 1589
		Unchanged = 2,
		// Token: 0x04000636 RID: 1590
		Added = 4,
		// Token: 0x04000637 RID: 1591
		Deleted = 8,
		// Token: 0x04000638 RID: 1592
		ModifiedCurrent = 16,
		// Token: 0x04000639 RID: 1593
		ModifiedOriginal = 32,
		// Token: 0x0400063A RID: 1594
		OriginalRows = 42,
		// Token: 0x0400063B RID: 1595
		CurrentRows = 22
	}
}
