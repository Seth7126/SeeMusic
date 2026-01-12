using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x0200025E RID: 606
	[OriginalName("System.dll", "System.Net.Sockets", "SocketError")]
	public enum SocketError
	{
		// Token: 0x04001D0D RID: 7437
		Success,
		// Token: 0x04001D0E RID: 7438
		SocketError = -1,
		// Token: 0x04001D0F RID: 7439
		Interrupted = 10004,
		// Token: 0x04001D10 RID: 7440
		AccessDenied = 10013,
		// Token: 0x04001D11 RID: 7441
		Fault,
		// Token: 0x04001D12 RID: 7442
		InvalidArgument = 10022,
		// Token: 0x04001D13 RID: 7443
		TooManyOpenSockets = 10024,
		// Token: 0x04001D14 RID: 7444
		WouldBlock = 10035,
		// Token: 0x04001D15 RID: 7445
		InProgress,
		// Token: 0x04001D16 RID: 7446
		AlreadyInProgress,
		// Token: 0x04001D17 RID: 7447
		NotSocket,
		// Token: 0x04001D18 RID: 7448
		DestinationAddressRequired,
		// Token: 0x04001D19 RID: 7449
		MessageSize,
		// Token: 0x04001D1A RID: 7450
		ProtocolType,
		// Token: 0x04001D1B RID: 7451
		ProtocolOption,
		// Token: 0x04001D1C RID: 7452
		ProtocolNotSupported,
		// Token: 0x04001D1D RID: 7453
		SocketNotSupported,
		// Token: 0x04001D1E RID: 7454
		OperationNotSupported,
		// Token: 0x04001D1F RID: 7455
		ProtocolFamilyNotSupported,
		// Token: 0x04001D20 RID: 7456
		AddressFamilyNotSupported,
		// Token: 0x04001D21 RID: 7457
		AddressAlreadyInUse,
		// Token: 0x04001D22 RID: 7458
		AddressNotAvailable,
		// Token: 0x04001D23 RID: 7459
		NetworkDown,
		// Token: 0x04001D24 RID: 7460
		NetworkUnreachable,
		// Token: 0x04001D25 RID: 7461
		NetworkReset,
		// Token: 0x04001D26 RID: 7462
		ConnectionAborted,
		// Token: 0x04001D27 RID: 7463
		ConnectionReset,
		// Token: 0x04001D28 RID: 7464
		NoBufferSpaceAvailable,
		// Token: 0x04001D29 RID: 7465
		IsConnected,
		// Token: 0x04001D2A RID: 7466
		NotConnected,
		// Token: 0x04001D2B RID: 7467
		Shutdown,
		// Token: 0x04001D2C RID: 7468
		TimedOut = 10060,
		// Token: 0x04001D2D RID: 7469
		ConnectionRefused,
		// Token: 0x04001D2E RID: 7470
		HostDown = 10064,
		// Token: 0x04001D2F RID: 7471
		HostUnreachable,
		// Token: 0x04001D30 RID: 7472
		ProcessLimit = 10067,
		// Token: 0x04001D31 RID: 7473
		SystemNotReady = 10091,
		// Token: 0x04001D32 RID: 7474
		VersionNotSupported,
		// Token: 0x04001D33 RID: 7475
		NotInitialized,
		// Token: 0x04001D34 RID: 7476
		Disconnecting = 10101,
		// Token: 0x04001D35 RID: 7477
		TypeNotFound = 10109,
		// Token: 0x04001D36 RID: 7478
		HostNotFound = 11001,
		// Token: 0x04001D37 RID: 7479
		TryAgain,
		// Token: 0x04001D38 RID: 7480
		NoRecovery,
		// Token: 0x04001D39 RID: 7481
		NoData,
		// Token: 0x04001D3A RID: 7482
		IOPending = 997,
		// Token: 0x04001D3B RID: 7483
		OperationAborted = 995
	}
}
