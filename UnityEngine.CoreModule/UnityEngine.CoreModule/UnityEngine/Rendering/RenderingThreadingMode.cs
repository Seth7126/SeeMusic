using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C60 RID: 3168
	public enum RenderingThreadingMode
	{
		// Token: 0x04002732 RID: 10034
		Direct,
		// Token: 0x04002733 RID: 10035
		SingleThreaded,
		// Token: 0x04002734 RID: 10036
		MultiThreaded,
		// Token: 0x04002735 RID: 10037
		LegacyJobified,
		// Token: 0x04002736 RID: 10038
		NativeGraphicsJobs,
		// Token: 0x04002737 RID: 10039
		NativeGraphicsJobsWithoutRenderThread
	}
}
