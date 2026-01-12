using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000105 RID: 261
	[OriginalName("System.dll", "System.Diagnostics", "SourceLevels")]
	[Flags]
	public enum SourceLevels
	{
		// Token: 0x04000AD6 RID: 2774
		Off = 0,
		// Token: 0x04000AD7 RID: 2775
		Critical = 1,
		// Token: 0x04000AD8 RID: 2776
		Error = 3,
		// Token: 0x04000AD9 RID: 2777
		Warning = 7,
		// Token: 0x04000ADA RID: 2778
		Information = 15,
		// Token: 0x04000ADB RID: 2779
		Verbose = 31,
		// Token: 0x04000ADC RID: 2780
		ActivityTracing = 65280,
		// Token: 0x04000ADD RID: 2781
		All = -1
	}
}
