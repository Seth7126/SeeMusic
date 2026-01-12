using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200010D RID: 269
	[OriginalName("System.dll", "System.Diagnostics", "TraceEventType")]
	public enum TraceEventType
	{
		// Token: 0x04000B64 RID: 2916
		Critical = 1,
		// Token: 0x04000B65 RID: 2917
		Error,
		// Token: 0x04000B66 RID: 2918
		Warning = 4,
		// Token: 0x04000B67 RID: 2919
		Information = 8,
		// Token: 0x04000B68 RID: 2920
		Verbose = 16,
		// Token: 0x04000B69 RID: 2921
		Start = 256,
		// Token: 0x04000B6A RID: 2922
		Stop = 512,
		// Token: 0x04000B6B RID: 2923
		Suspend = 1024,
		// Token: 0x04000B6C RID: 2924
		Resume = 2048,
		// Token: 0x04000B6D RID: 2925
		Transfer = 4096
	}
}
