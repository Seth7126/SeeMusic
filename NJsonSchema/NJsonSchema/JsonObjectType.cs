using System;

namespace NJsonSchema
{
	// Token: 0x02000011 RID: 17
	[Flags]
	public enum JsonObjectType
	{
		// Token: 0x04000032 RID: 50
		None = 0,
		// Token: 0x04000033 RID: 51
		Array = 1,
		// Token: 0x04000034 RID: 52
		Boolean = 2,
		// Token: 0x04000035 RID: 53
		Integer = 4,
		// Token: 0x04000036 RID: 54
		Null = 8,
		// Token: 0x04000037 RID: 55
		Number = 16,
		// Token: 0x04000038 RID: 56
		Object = 32,
		// Token: 0x04000039 RID: 57
		String = 64,
		// Token: 0x0400003A RID: 58
		File = 128
	}
}
