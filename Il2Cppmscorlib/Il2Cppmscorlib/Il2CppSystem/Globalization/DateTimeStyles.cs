using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000668 RID: 1640
	[OriginalName("mscorlib.dll", "System.Globalization", "DateTimeStyles")]
	[Flags]
	public enum DateTimeStyles
	{
		// Token: 0x040041EC RID: 16876
		None = 0,
		// Token: 0x040041ED RID: 16877
		AllowLeadingWhite = 1,
		// Token: 0x040041EE RID: 16878
		AllowTrailingWhite = 2,
		// Token: 0x040041EF RID: 16879
		AllowInnerWhite = 4,
		// Token: 0x040041F0 RID: 16880
		AllowWhiteSpaces = 7,
		// Token: 0x040041F1 RID: 16881
		NoCurrentDateDefault = 8,
		// Token: 0x040041F2 RID: 16882
		AdjustToUniversal = 16,
		// Token: 0x040041F3 RID: 16883
		AssumeLocal = 32,
		// Token: 0x040041F4 RID: 16884
		AssumeUniversal = 64,
		// Token: 0x040041F5 RID: 16885
		RoundtripKind = 128
	}
}
