using System;

namespace Unity.Profiling.LowLevel
{
	// Token: 0x0200001C RID: 28
	public enum ProfilerMarkerDataType : byte
	{
		// Token: 0x0400006F RID: 111
		Int32 = 2,
		// Token: 0x04000070 RID: 112
		UInt32,
		// Token: 0x04000071 RID: 113
		Int64,
		// Token: 0x04000072 RID: 114
		UInt64,
		// Token: 0x04000073 RID: 115
		Float,
		// Token: 0x04000074 RID: 116
		Double,
		// Token: 0x04000075 RID: 117
		String16 = 9,
		// Token: 0x04000076 RID: 118
		Blob8 = 11
	}
}
