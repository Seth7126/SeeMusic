using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000F5 RID: 245
	[OriginalName("System.dll", "System.Text.RegularExpressions", "RegexOptions")]
	[Flags]
	public enum RegexOptions
	{
		// Token: 0x040009B5 RID: 2485
		None = 0,
		// Token: 0x040009B6 RID: 2486
		IgnoreCase = 1,
		// Token: 0x040009B7 RID: 2487
		Multiline = 2,
		// Token: 0x040009B8 RID: 2488
		ExplicitCapture = 4,
		// Token: 0x040009B9 RID: 2489
		Compiled = 8,
		// Token: 0x040009BA RID: 2490
		Singleline = 16,
		// Token: 0x040009BB RID: 2491
		IgnorePatternWhitespace = 32,
		// Token: 0x040009BC RID: 2492
		RightToLeft = 64,
		// Token: 0x040009BD RID: 2493
		ECMAScript = 256,
		// Token: 0x040009BE RID: 2494
		CultureInvariant = 512
	}
}
