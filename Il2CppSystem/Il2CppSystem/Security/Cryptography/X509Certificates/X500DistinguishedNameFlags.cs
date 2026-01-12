using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000143 RID: 323
	[OriginalName("System.dll", "System.Security.Cryptography.X509Certificates", "X500DistinguishedNameFlags")]
	[Flags]
	public enum X500DistinguishedNameFlags
	{
		// Token: 0x04000F0A RID: 3850
		None = 0,
		// Token: 0x04000F0B RID: 3851
		Reversed = 1,
		// Token: 0x04000F0C RID: 3852
		UseSemicolons = 16,
		// Token: 0x04000F0D RID: 3853
		DoNotUsePlusSign = 32,
		// Token: 0x04000F0E RID: 3854
		DoNotUseQuotes = 64,
		// Token: 0x04000F0F RID: 3855
		UseCommas = 128,
		// Token: 0x04000F10 RID: 3856
		UseNewLines = 256,
		// Token: 0x04000F11 RID: 3857
		UseUTF8Encoding = 4096,
		// Token: 0x04000F12 RID: 3858
		UseT61Encoding = 8192,
		// Token: 0x04000F13 RID: 3859
		ForceUTF8Encoding = 16384
	}
}
