using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200066B RID: 1643
	[OriginalName("mscorlib.dll", "System.Globalization", "HebrewNumberParsingState")]
	public enum HebrewNumberParsingState
	{
		// Token: 0x04004203 RID: 16899
		InvalidHebrewNumber,
		// Token: 0x04004204 RID: 16900
		NotHebrewDigit,
		// Token: 0x04004205 RID: 16901
		FoundEndOfHebrewNumber,
		// Token: 0x04004206 RID: 16902
		ContinueParsing
	}
}
