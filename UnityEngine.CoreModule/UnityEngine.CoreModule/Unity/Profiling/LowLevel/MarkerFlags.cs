using System;

namespace Unity.Profiling.LowLevel
{
	// Token: 0x0200001B RID: 27
	[Flags]
	public enum MarkerFlags : ushort
	{
		// Token: 0x04000065 RID: 101
		Default = 0,
		// Token: 0x04000066 RID: 102
		Script = 2,
		// Token: 0x04000067 RID: 103
		ScriptInvoke = 32,
		// Token: 0x04000068 RID: 104
		ScriptDeepProfiler = 64,
		// Token: 0x04000069 RID: 105
		AvailabilityEditor = 4,
		// Token: 0x0400006A RID: 106
		AvailabilityNonDevelopment = 8,
		// Token: 0x0400006B RID: 107
		Warning = 16,
		// Token: 0x0400006C RID: 108
		Counter = 128,
		// Token: 0x0400006D RID: 109
		SampleGPU = 256
	}
}
