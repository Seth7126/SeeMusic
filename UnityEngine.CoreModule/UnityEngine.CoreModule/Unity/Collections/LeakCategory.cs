using System;

namespace Unity.Collections
{
	// Token: 0x02000A5C RID: 2652
	public enum LeakCategory
	{
		// Token: 0x04002422 RID: 9250
		Invalid,
		// Token: 0x04002423 RID: 9251
		Malloc,
		// Token: 0x04002424 RID: 9252
		TempJob,
		// Token: 0x04002425 RID: 9253
		Persistent,
		// Token: 0x04002426 RID: 9254
		LightProbesQuery,
		// Token: 0x04002427 RID: 9255
		NativeTest,
		// Token: 0x04002428 RID: 9256
		MeshDataArray,
		// Token: 0x04002429 RID: 9257
		TransformAccessArray,
		// Token: 0x0400242A RID: 9258
		NavMeshQuery
	}
}
