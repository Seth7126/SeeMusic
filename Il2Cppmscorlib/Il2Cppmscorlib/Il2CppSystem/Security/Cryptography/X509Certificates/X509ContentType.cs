using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x020003E0 RID: 992
	[OriginalName("mscorlib.dll", "System.Security.Cryptography.X509Certificates", "X509ContentType")]
	public enum X509ContentType
	{
		// Token: 0x04002A17 RID: 10775
		Unknown,
		// Token: 0x04002A18 RID: 10776
		Cert,
		// Token: 0x04002A19 RID: 10777
		SerializedCert,
		// Token: 0x04002A1A RID: 10778
		Pfx,
		// Token: 0x04002A1B RID: 10779
		Pkcs12 = 3,
		// Token: 0x04002A1C RID: 10780
		SerializedStore,
		// Token: 0x04002A1D RID: 10781
		Pkcs7,
		// Token: 0x04002A1E RID: 10782
		Authenticode
	}
}
