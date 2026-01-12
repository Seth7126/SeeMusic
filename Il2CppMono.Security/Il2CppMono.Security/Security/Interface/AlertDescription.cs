using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMono.Security.Interface
{
	// Token: 0x02000039 RID: 57
	[OriginalName("Mono.Security.dll", "Mono.Security.Interface", "AlertDescription")]
	public enum AlertDescription : byte
	{
		// Token: 0x040001EC RID: 492
		CloseNotify,
		// Token: 0x040001ED RID: 493
		UnexpectedMessage = 10,
		// Token: 0x040001EE RID: 494
		BadRecordMAC = 20,
		// Token: 0x040001EF RID: 495
		DecryptionFailed_RESERVED,
		// Token: 0x040001F0 RID: 496
		RecordOverflow,
		// Token: 0x040001F1 RID: 497
		DecompressionFailure = 30,
		// Token: 0x040001F2 RID: 498
		HandshakeFailure = 40,
		// Token: 0x040001F3 RID: 499
		NoCertificate_RESERVED,
		// Token: 0x040001F4 RID: 500
		BadCertificate,
		// Token: 0x040001F5 RID: 501
		UnsupportedCertificate,
		// Token: 0x040001F6 RID: 502
		CertificateRevoked,
		// Token: 0x040001F7 RID: 503
		CertificateExpired,
		// Token: 0x040001F8 RID: 504
		CertificateUnknown,
		// Token: 0x040001F9 RID: 505
		IlegalParameter,
		// Token: 0x040001FA RID: 506
		UnknownCA,
		// Token: 0x040001FB RID: 507
		AccessDenied,
		// Token: 0x040001FC RID: 508
		DecodeError,
		// Token: 0x040001FD RID: 509
		DecryptError,
		// Token: 0x040001FE RID: 510
		ExportRestriction = 60,
		// Token: 0x040001FF RID: 511
		ProtocolVersion = 70,
		// Token: 0x04000200 RID: 512
		InsuficientSecurity,
		// Token: 0x04000201 RID: 513
		InternalError = 80,
		// Token: 0x04000202 RID: 514
		UserCancelled = 90,
		// Token: 0x04000203 RID: 515
		NoRenegotiation = 100,
		// Token: 0x04000204 RID: 516
		UnsupportedExtension = 110
	}
}
