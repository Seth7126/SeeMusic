using System;

namespace UnityEngine.Profiling.Memory.Experimental
{
	// Token: 0x02000C1E RID: 3102
	public enum CaptureFlags : uint
	{
		// Token: 0x0400266A RID: 9834
		ManagedObjects = 1U,
		// Token: 0x0400266B RID: 9835
		NativeObjects,
		// Token: 0x0400266C RID: 9836
		NativeAllocations = 4U,
		// Token: 0x0400266D RID: 9837
		NativeAllocationSites = 8U,
		// Token: 0x0400266E RID: 9838
		NativeStackTraces = 16U
	}
}
