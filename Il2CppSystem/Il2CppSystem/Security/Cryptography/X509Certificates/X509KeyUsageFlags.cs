using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000146 RID: 326
	[OriginalName("System.dll", "System.Security.Cryptography.X509Certificates", "X509KeyUsageFlags")]
	[Flags]
	public enum X509KeyUsageFlags
	{
		// Token: 0x04000F40 RID: 3904
		None = 0,
		// Token: 0x04000F41 RID: 3905
		EncipherOnly = 1,
		// Token: 0x04000F42 RID: 3906
		CrlSign = 2,
		// Token: 0x04000F43 RID: 3907
		KeyCertSign = 4,
		// Token: 0x04000F44 RID: 3908
		KeyAgreement = 8,
		// Token: 0x04000F45 RID: 3909
		DataEncipherment = 16,
		// Token: 0x04000F46 RID: 3910
		KeyEncipherment = 32,
		// Token: 0x04000F47 RID: 3911
		NonRepudiation = 64,
		// Token: 0x04000F48 RID: 3912
		DigitalSignature = 128,
		// Token: 0x04000F49 RID: 3913
		DecipherOnly = 32768
	}
}
