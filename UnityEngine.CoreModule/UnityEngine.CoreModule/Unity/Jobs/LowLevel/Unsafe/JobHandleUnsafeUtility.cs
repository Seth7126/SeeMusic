using System;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x02000A39 RID: 2617
	public static class JobHandleUnsafeUtility
	{
		// Token: 0x06003624 RID: 13860 RVA: 0x000AEDD4 File Offset: 0x000ACFD4
		public unsafe static JobHandle CombineDependencies(JobHandle* jobs, int count)
		{
			return JobHandle.CombineDependenciesInternalPtr((void*)jobs, count);
		}
	}
}
