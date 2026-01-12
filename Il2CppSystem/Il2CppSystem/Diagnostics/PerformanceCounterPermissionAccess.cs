using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200039E RID: 926
	[OriginalName("System.dll", "System.Diagnostics", "PerformanceCounterPermissionAccess")]
	[Flags]
	public enum PerformanceCounterPermissionAccess
	{
		// Token: 0x04002837 RID: 10295
		Administer = 7,
		// Token: 0x04002838 RID: 10296
		Browse = 1,
		// Token: 0x04002839 RID: 10297
		Instrument = 3,
		// Token: 0x0400283A RID: 10298
		None = 0,
		// Token: 0x0400283B RID: 10299
		Read = 1,
		// Token: 0x0400283C RID: 10300
		Write = 2
	}
}
