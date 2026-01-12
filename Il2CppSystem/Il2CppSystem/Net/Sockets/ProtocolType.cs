using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x0200025B RID: 603
	[OriginalName("System.dll", "System.Net.Sockets", "ProtocolType")]
	public enum ProtocolType
	{
		// Token: 0x04001CE4 RID: 7396
		IP,
		// Token: 0x04001CE5 RID: 7397
		IPv6HopByHopOptions = 0,
		// Token: 0x04001CE6 RID: 7398
		Icmp,
		// Token: 0x04001CE7 RID: 7399
		Igmp,
		// Token: 0x04001CE8 RID: 7400
		Ggp,
		// Token: 0x04001CE9 RID: 7401
		IPv4,
		// Token: 0x04001CEA RID: 7402
		Tcp = 6,
		// Token: 0x04001CEB RID: 7403
		Pup = 12,
		// Token: 0x04001CEC RID: 7404
		Udp = 17,
		// Token: 0x04001CED RID: 7405
		Idp = 22,
		// Token: 0x04001CEE RID: 7406
		IPv6 = 41,
		// Token: 0x04001CEF RID: 7407
		IPv6RoutingHeader = 43,
		// Token: 0x04001CF0 RID: 7408
		IPv6FragmentHeader,
		// Token: 0x04001CF1 RID: 7409
		IPSecEncapsulatingSecurityPayload = 50,
		// Token: 0x04001CF2 RID: 7410
		IPSecAuthenticationHeader,
		// Token: 0x04001CF3 RID: 7411
		IcmpV6 = 58,
		// Token: 0x04001CF4 RID: 7412
		IPv6NoNextHeader,
		// Token: 0x04001CF5 RID: 7413
		IPv6DestinationOptions,
		// Token: 0x04001CF6 RID: 7414
		ND = 77,
		// Token: 0x04001CF7 RID: 7415
		Raw = 255,
		// Token: 0x04001CF8 RID: 7416
		Unspecified = 0,
		// Token: 0x04001CF9 RID: 7417
		Ipx = 1000,
		// Token: 0x04001CFA RID: 7418
		Spx = 1256,
		// Token: 0x04001CFB RID: 7419
		SpxII,
		// Token: 0x04001CFC RID: 7420
		Unknown = -1
	}
}
