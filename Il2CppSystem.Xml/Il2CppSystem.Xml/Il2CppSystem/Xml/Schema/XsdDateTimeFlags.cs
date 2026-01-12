using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200026D RID: 621
	[OriginalName("System.Xml.dll", "System.Xml.Schema", "XsdDateTimeFlags")]
	[Flags]
	public enum XsdDateTimeFlags
	{
		// Token: 0x04002672 RID: 9842
		DateTime = 1,
		// Token: 0x04002673 RID: 9843
		Time = 2,
		// Token: 0x04002674 RID: 9844
		Date = 4,
		// Token: 0x04002675 RID: 9845
		GYearMonth = 8,
		// Token: 0x04002676 RID: 9846
		GYear = 16,
		// Token: 0x04002677 RID: 9847
		GMonthDay = 32,
		// Token: 0x04002678 RID: 9848
		GDay = 64,
		// Token: 0x04002679 RID: 9849
		GMonth = 128,
		// Token: 0x0400267A RID: 9850
		XdrDateTimeNoTz = 256,
		// Token: 0x0400267B RID: 9851
		XdrDateTime = 512,
		// Token: 0x0400267C RID: 9852
		XdrTimeNoTz = 1024,
		// Token: 0x0400267D RID: 9853
		AllXsd = 255
	}
}
