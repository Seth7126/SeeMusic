using System;

namespace UnityEngine.Experimental.AI
{
	// Token: 0x0200002C RID: 44
	public enum PathQueryStatus
	{
		// Token: 0x0400002D RID: 45
		Failure = -2147483648,
		// Token: 0x0400002E RID: 46
		Success = 1073741824,
		// Token: 0x0400002F RID: 47
		InProgress = 536870912,
		// Token: 0x04000030 RID: 48
		StatusDetailMask = 16777215,
		// Token: 0x04000031 RID: 49
		WrongMagic = 1,
		// Token: 0x04000032 RID: 50
		WrongVersion,
		// Token: 0x04000033 RID: 51
		OutOfMemory = 4,
		// Token: 0x04000034 RID: 52
		InvalidParam = 8,
		// Token: 0x04000035 RID: 53
		BufferTooSmall = 16,
		// Token: 0x04000036 RID: 54
		OutOfNodes = 32,
		// Token: 0x04000037 RID: 55
		PartialResult = 64
	}
}
