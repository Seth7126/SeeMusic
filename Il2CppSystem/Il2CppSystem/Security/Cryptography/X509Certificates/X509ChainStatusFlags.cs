using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000144 RID: 324
	[OriginalName("System.dll", "System.Security.Cryptography.X509Certificates", "X509ChainStatusFlags")]
	[Flags]
	public enum X509ChainStatusFlags
	{
		// Token: 0x04000F15 RID: 3861
		NoError = 0,
		// Token: 0x04000F16 RID: 3862
		NotTimeValid = 1,
		// Token: 0x04000F17 RID: 3863
		NotTimeNested = 2,
		// Token: 0x04000F18 RID: 3864
		Revoked = 4,
		// Token: 0x04000F19 RID: 3865
		NotSignatureValid = 8,
		// Token: 0x04000F1A RID: 3866
		NotValidForUsage = 16,
		// Token: 0x04000F1B RID: 3867
		UntrustedRoot = 32,
		// Token: 0x04000F1C RID: 3868
		RevocationStatusUnknown = 64,
		// Token: 0x04000F1D RID: 3869
		Cyclic = 128,
		// Token: 0x04000F1E RID: 3870
		InvalidExtension = 256,
		// Token: 0x04000F1F RID: 3871
		InvalidPolicyConstraints = 512,
		// Token: 0x04000F20 RID: 3872
		InvalidBasicConstraints = 1024,
		// Token: 0x04000F21 RID: 3873
		InvalidNameConstraints = 2048,
		// Token: 0x04000F22 RID: 3874
		HasNotSupportedNameConstraint = 4096,
		// Token: 0x04000F23 RID: 3875
		HasNotDefinedNameConstraint = 8192,
		// Token: 0x04000F24 RID: 3876
		HasNotPermittedNameConstraint = 16384,
		// Token: 0x04000F25 RID: 3877
		HasExcludedNameConstraint = 32768,
		// Token: 0x04000F26 RID: 3878
		PartialChain = 65536,
		// Token: 0x04000F27 RID: 3879
		CtlNotTimeValid = 131072,
		// Token: 0x04000F28 RID: 3880
		CtlNotSignatureValid = 262144,
		// Token: 0x04000F29 RID: 3881
		CtlNotValidForUsage = 524288,
		// Token: 0x04000F2A RID: 3882
		OfflineRevocation = 16777216,
		// Token: 0x04000F2B RID: 3883
		NoIssuanceChainPolicy = 33554432,
		// Token: 0x04000F2C RID: 3884
		ExplicitDistrust = 67108864,
		// Token: 0x04000F2D RID: 3885
		HasNotSupportedCriticalExtension = 134217728,
		// Token: 0x04000F2E RID: 3886
		HasWeakSignature = 1048576
	}
}
