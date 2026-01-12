using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Data
{
	// Token: 0x02000037 RID: 55
	[OriginalName("System.Data.dll", "System.Data", "DataRowAction")]
	[Flags]
	public enum DataRowAction
	{
		// Token: 0x040003B5 RID: 949
		Nothing = 0,
		// Token: 0x040003B6 RID: 950
		Delete = 1,
		// Token: 0x040003B7 RID: 951
		Change = 2,
		// Token: 0x040003B8 RID: 952
		Rollback = 4,
		// Token: 0x040003B9 RID: 953
		Commit = 8,
		// Token: 0x040003BA RID: 954
		Add = 16,
		// Token: 0x040003BB RID: 955
		ChangeOriginal = 32,
		// Token: 0x040003BC RID: 956
		ChangeCurrentAndOriginal = 64
	}
}
