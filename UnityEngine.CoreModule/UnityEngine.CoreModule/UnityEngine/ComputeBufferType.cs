using System;

namespace UnityEngine
{
	// Token: 0x0200039E RID: 926
	[Flags]
	public enum ComputeBufferType
	{
		// Token: 0x04000947 RID: 2375
		Default = 0,
		// Token: 0x04000948 RID: 2376
		Raw = 1,
		// Token: 0x04000949 RID: 2377
		Append = 2,
		// Token: 0x0400094A RID: 2378
		Counter = 4,
		// Token: 0x0400094B RID: 2379
		Constant = 8,
		// Token: 0x0400094C RID: 2380
		Structured = 16,
		// Token: 0x0400094D RID: 2381
		DrawIndirect = 256,
		// Token: 0x0400094E RID: 2382
		IndirectArguments = 256,
		// Token: 0x0400094F RID: 2383
		GPUMemory = 512
	}
}
