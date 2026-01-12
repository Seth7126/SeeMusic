using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x0200014B RID: 331
	[OriginalName("System.dll", "System.Security.Cryptography.X509Certificates", "X509VerificationFlags")]
	[Flags]
	public enum X509VerificationFlags
	{
		// Token: 0x04000F5E RID: 3934
		NoFlag = 0,
		// Token: 0x04000F5F RID: 3935
		IgnoreNotTimeValid = 1,
		// Token: 0x04000F60 RID: 3936
		IgnoreCtlNotTimeValid = 2,
		// Token: 0x04000F61 RID: 3937
		IgnoreNotTimeNested = 4,
		// Token: 0x04000F62 RID: 3938
		IgnoreInvalidBasicConstraints = 8,
		// Token: 0x04000F63 RID: 3939
		AllowUnknownCertificateAuthority = 16,
		// Token: 0x04000F64 RID: 3940
		IgnoreWrongUsage = 32,
		// Token: 0x04000F65 RID: 3941
		IgnoreInvalidName = 64,
		// Token: 0x04000F66 RID: 3942
		IgnoreInvalidPolicy = 128,
		// Token: 0x04000F67 RID: 3943
		IgnoreEndRevocationUnknown = 256,
		// Token: 0x04000F68 RID: 3944
		IgnoreCtlSignerRevocationUnknown = 512,
		// Token: 0x04000F69 RID: 3945
		IgnoreCertificateAuthorityRevocationUnknown = 1024,
		// Token: 0x04000F6A RID: 3946
		IgnoreRootRevocationUnknown = 2048,
		// Token: 0x04000F6B RID: 3947
		AllFlags = 4095
	}
}
