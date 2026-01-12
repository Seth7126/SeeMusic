using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem
{
	// Token: 0x020000C4 RID: 196
	[OriginalName("System.dll", "System", "ParsingError")]
	public enum ParsingError
	{
		// Token: 0x040006B3 RID: 1715
		None,
		// Token: 0x040006B4 RID: 1716
		BadFormat,
		// Token: 0x040006B5 RID: 1717
		BadScheme,
		// Token: 0x040006B6 RID: 1718
		BadAuthority,
		// Token: 0x040006B7 RID: 1719
		EmptyUriString,
		// Token: 0x040006B8 RID: 1720
		LastRelativeUriOkErrIndex = 4,
		// Token: 0x040006B9 RID: 1721
		SchemeLimit,
		// Token: 0x040006BA RID: 1722
		SizeLimit,
		// Token: 0x040006BB RID: 1723
		MustRootedPath,
		// Token: 0x040006BC RID: 1724
		BadHostName,
		// Token: 0x040006BD RID: 1725
		NonEmptyHost,
		// Token: 0x040006BE RID: 1726
		BadPort,
		// Token: 0x040006BF RID: 1727
		BadAuthorityTerminator,
		// Token: 0x040006C0 RID: 1728
		CannotCreateRelative
	}
}
