using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem
{
	// Token: 0x020000CD RID: 205
	[OriginalName("System.dll", "System", "UriSyntaxFlags")]
	[Flags]
	public enum UriSyntaxFlags
	{
		// Token: 0x04000730 RID: 1840
		None = 0,
		// Token: 0x04000731 RID: 1841
		MustHaveAuthority = 1,
		// Token: 0x04000732 RID: 1842
		OptionalAuthority = 2,
		// Token: 0x04000733 RID: 1843
		MayHaveUserInfo = 4,
		// Token: 0x04000734 RID: 1844
		MayHavePort = 8,
		// Token: 0x04000735 RID: 1845
		MayHavePath = 16,
		// Token: 0x04000736 RID: 1846
		MayHaveQuery = 32,
		// Token: 0x04000737 RID: 1847
		MayHaveFragment = 64,
		// Token: 0x04000738 RID: 1848
		AllowEmptyHost = 128,
		// Token: 0x04000739 RID: 1849
		AllowUncHost = 256,
		// Token: 0x0400073A RID: 1850
		AllowDnsHost = 512,
		// Token: 0x0400073B RID: 1851
		AllowIPv4Host = 1024,
		// Token: 0x0400073C RID: 1852
		AllowIPv6Host = 2048,
		// Token: 0x0400073D RID: 1853
		AllowAnInternetHost = 3584,
		// Token: 0x0400073E RID: 1854
		AllowAnyOtherHost = 4096,
		// Token: 0x0400073F RID: 1855
		FileLikeUri = 8192,
		// Token: 0x04000740 RID: 1856
		MailToLikeUri = 16384,
		// Token: 0x04000741 RID: 1857
		V1_UnknownUri = 65536,
		// Token: 0x04000742 RID: 1858
		SimpleUserSyntax = 131072,
		// Token: 0x04000743 RID: 1859
		BuiltInSyntax = 262144,
		// Token: 0x04000744 RID: 1860
		ParserSchemeOnly = 524288,
		// Token: 0x04000745 RID: 1861
		AllowDOSPath = 1048576,
		// Token: 0x04000746 RID: 1862
		PathIsRooted = 2097152,
		// Token: 0x04000747 RID: 1863
		ConvertPathSlashes = 4194304,
		// Token: 0x04000748 RID: 1864
		CompressPath = 8388608,
		// Token: 0x04000749 RID: 1865
		CanonicalizeAsFilePath = 16777216,
		// Token: 0x0400074A RID: 1866
		UnEscapeDotsAndSlashes = 33554432,
		// Token: 0x0400074B RID: 1867
		AllowIdn = 67108864,
		// Token: 0x0400074C RID: 1868
		AllowIriParsing = 268435456
	}
}
