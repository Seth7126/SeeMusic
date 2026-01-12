using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x02000261 RID: 609
	[OriginalName("System.dll", "System.Net.Sockets", "SocketOptionName")]
	public enum SocketOptionName
	{
		// Token: 0x04001D4E RID: 7502
		Debug = 1,
		// Token: 0x04001D4F RID: 7503
		AcceptConnection,
		// Token: 0x04001D50 RID: 7504
		ReuseAddress = 4,
		// Token: 0x04001D51 RID: 7505
		KeepAlive = 8,
		// Token: 0x04001D52 RID: 7506
		DontRoute = 16,
		// Token: 0x04001D53 RID: 7507
		Broadcast = 32,
		// Token: 0x04001D54 RID: 7508
		UseLoopback = 64,
		// Token: 0x04001D55 RID: 7509
		Linger = 128,
		// Token: 0x04001D56 RID: 7510
		OutOfBandInline = 256,
		// Token: 0x04001D57 RID: 7511
		DontLinger = -129,
		// Token: 0x04001D58 RID: 7512
		ExclusiveAddressUse = -5,
		// Token: 0x04001D59 RID: 7513
		SendBuffer = 4097,
		// Token: 0x04001D5A RID: 7514
		ReceiveBuffer,
		// Token: 0x04001D5B RID: 7515
		SendLowWater,
		// Token: 0x04001D5C RID: 7516
		ReceiveLowWater,
		// Token: 0x04001D5D RID: 7517
		SendTimeout,
		// Token: 0x04001D5E RID: 7518
		ReceiveTimeout,
		// Token: 0x04001D5F RID: 7519
		Error,
		// Token: 0x04001D60 RID: 7520
		Type,
		// Token: 0x04001D61 RID: 7521
		ReuseUnicastPort = 12295,
		// Token: 0x04001D62 RID: 7522
		MaxConnections = 2147483647,
		// Token: 0x04001D63 RID: 7523
		IPOptions = 1,
		// Token: 0x04001D64 RID: 7524
		HeaderIncluded,
		// Token: 0x04001D65 RID: 7525
		TypeOfService,
		// Token: 0x04001D66 RID: 7526
		IpTimeToLive,
		// Token: 0x04001D67 RID: 7527
		MulticastInterface = 9,
		// Token: 0x04001D68 RID: 7528
		MulticastTimeToLive,
		// Token: 0x04001D69 RID: 7529
		MulticastLoopback,
		// Token: 0x04001D6A RID: 7530
		AddMembership,
		// Token: 0x04001D6B RID: 7531
		DropMembership,
		// Token: 0x04001D6C RID: 7532
		DontFragment,
		// Token: 0x04001D6D RID: 7533
		AddSourceMembership,
		// Token: 0x04001D6E RID: 7534
		DropSourceMembership,
		// Token: 0x04001D6F RID: 7535
		BlockSource,
		// Token: 0x04001D70 RID: 7536
		UnblockSource,
		// Token: 0x04001D71 RID: 7537
		PacketInformation,
		// Token: 0x04001D72 RID: 7538
		HopLimit = 21,
		// Token: 0x04001D73 RID: 7539
		IPProtectionLevel = 23,
		// Token: 0x04001D74 RID: 7540
		IPv6Only = 27,
		// Token: 0x04001D75 RID: 7541
		NoDelay = 1,
		// Token: 0x04001D76 RID: 7542
		BsdUrgent,
		// Token: 0x04001D77 RID: 7543
		Expedited = 2,
		// Token: 0x04001D78 RID: 7544
		NoChecksum = 1,
		// Token: 0x04001D79 RID: 7545
		ChecksumCoverage = 20,
		// Token: 0x04001D7A RID: 7546
		UpdateAcceptContext = 28683,
		// Token: 0x04001D7B RID: 7547
		UpdateConnectContext = 28688
	}
}
