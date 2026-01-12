using System;

namespace UnityEngine
{
	// Token: 0x0200000C RID: 12
	[Flags]
	public enum EventModifiers
	{
		// Token: 0x04000068 RID: 104
		None = 0,
		// Token: 0x04000069 RID: 105
		Shift = 1,
		// Token: 0x0400006A RID: 106
		Control = 2,
		// Token: 0x0400006B RID: 107
		Alt = 4,
		// Token: 0x0400006C RID: 108
		Command = 8,
		// Token: 0x0400006D RID: 109
		Numeric = 16,
		// Token: 0x0400006E RID: 110
		CapsLock = 32,
		// Token: 0x0400006F RID: 111
		FunctionKey = 64
	}
}
