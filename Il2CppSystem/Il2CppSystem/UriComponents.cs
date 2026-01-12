using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem
{
	// Token: 0x020000C1 RID: 193
	[OriginalName("System.dll", "System", "UriComponents")]
	[Flags]
	public enum UriComponents
	{
		// Token: 0x04000699 RID: 1689
		Scheme = 1,
		// Token: 0x0400069A RID: 1690
		UserInfo = 2,
		// Token: 0x0400069B RID: 1691
		Host = 4,
		// Token: 0x0400069C RID: 1692
		Port = 8,
		// Token: 0x0400069D RID: 1693
		Path = 16,
		// Token: 0x0400069E RID: 1694
		Query = 32,
		// Token: 0x0400069F RID: 1695
		Fragment = 64,
		// Token: 0x040006A0 RID: 1696
		StrongPort = 128,
		// Token: 0x040006A1 RID: 1697
		NormalizedHost = 256,
		// Token: 0x040006A2 RID: 1698
		KeepDelimiter = 1073741824,
		// Token: 0x040006A3 RID: 1699
		SerializationInfoString = -2147483648,
		// Token: 0x040006A4 RID: 1700
		AbsoluteUri = 127,
		// Token: 0x040006A5 RID: 1701
		HostAndPort = 132,
		// Token: 0x040006A6 RID: 1702
		StrongAuthority = 134,
		// Token: 0x040006A7 RID: 1703
		SchemeAndServer = 13,
		// Token: 0x040006A8 RID: 1704
		HttpRequestUrl = 61,
		// Token: 0x040006A9 RID: 1705
		PathAndQuery = 48
	}
}
