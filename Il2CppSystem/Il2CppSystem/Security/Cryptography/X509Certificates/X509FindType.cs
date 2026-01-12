using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000145 RID: 325
	[OriginalName("System.dll", "System.Security.Cryptography.X509Certificates", "X509FindType")]
	public enum X509FindType
	{
		// Token: 0x04000F30 RID: 3888
		FindByThumbprint,
		// Token: 0x04000F31 RID: 3889
		FindBySubjectName,
		// Token: 0x04000F32 RID: 3890
		FindBySubjectDistinguishedName,
		// Token: 0x04000F33 RID: 3891
		FindByIssuerName,
		// Token: 0x04000F34 RID: 3892
		FindByIssuerDistinguishedName,
		// Token: 0x04000F35 RID: 3893
		FindBySerialNumber,
		// Token: 0x04000F36 RID: 3894
		FindByTimeValid,
		// Token: 0x04000F37 RID: 3895
		FindByTimeNotYetValid,
		// Token: 0x04000F38 RID: 3896
		FindByTimeExpired,
		// Token: 0x04000F39 RID: 3897
		FindByTemplateName,
		// Token: 0x04000F3A RID: 3898
		FindByApplicationPolicy,
		// Token: 0x04000F3B RID: 3899
		FindByCertificatePolicy,
		// Token: 0x04000F3C RID: 3900
		FindByExtension,
		// Token: 0x04000F3D RID: 3901
		FindByKeyUsage,
		// Token: 0x04000F3E RID: 3902
		FindBySubjectKeyIdentifier
	}
}
