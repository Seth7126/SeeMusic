using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem
{
	// Token: 0x020000F1 RID: 241
	[OriginalName("mscorlib.dll", "System", "ParseFailureKind")]
	public enum ParseFailureKind
	{
		// Token: 0x04000BC0 RID: 3008
		None,
		// Token: 0x04000BC1 RID: 3009
		ArgumentNull,
		// Token: 0x04000BC2 RID: 3010
		Format,
		// Token: 0x04000BC3 RID: 3011
		FormatWithParameter,
		// Token: 0x04000BC4 RID: 3012
		FormatWithOriginalDateTime,
		// Token: 0x04000BC5 RID: 3013
		FormatWithFormatSpecifier,
		// Token: 0x04000BC6 RID: 3014
		FormatWithOriginalDateTimeAndParameter,
		// Token: 0x04000BC7 RID: 3015
		FormatBadDateTimeCalendar
	}
}
