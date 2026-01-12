using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000178 RID: 376
	[OriginalName("System.Xml.dll", "System.Xml.Schema", "RestrictionFlags")]
	[Flags]
	public enum RestrictionFlags
	{
		// Token: 0x0400172F RID: 5935
		Length = 1,
		// Token: 0x04001730 RID: 5936
		MinLength = 2,
		// Token: 0x04001731 RID: 5937
		MaxLength = 4,
		// Token: 0x04001732 RID: 5938
		Pattern = 8,
		// Token: 0x04001733 RID: 5939
		Enumeration = 16,
		// Token: 0x04001734 RID: 5940
		WhiteSpace = 32,
		// Token: 0x04001735 RID: 5941
		MaxInclusive = 64,
		// Token: 0x04001736 RID: 5942
		MaxExclusive = 128,
		// Token: 0x04001737 RID: 5943
		MinInclusive = 256,
		// Token: 0x04001738 RID: 5944
		MinExclusive = 512,
		// Token: 0x04001739 RID: 5945
		TotalDigits = 1024,
		// Token: 0x0400173A RID: 5946
		FractionDigits = 2048
	}
}
