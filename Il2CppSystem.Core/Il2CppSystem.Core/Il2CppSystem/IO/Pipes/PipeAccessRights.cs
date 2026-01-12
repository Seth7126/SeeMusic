using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x0200036C RID: 876
	[OriginalName("System.Core.dll", "System.IO.Pipes", "PipeAccessRights")]
	[Flags]
	public enum PipeAccessRights
	{
		// Token: 0x0400139F RID: 5023
		ReadData = 1,
		// Token: 0x040013A0 RID: 5024
		WriteData = 2,
		// Token: 0x040013A1 RID: 5025
		ReadAttributes = 128,
		// Token: 0x040013A2 RID: 5026
		WriteAttributes = 256,
		// Token: 0x040013A3 RID: 5027
		ReadExtendedAttributes = 8,
		// Token: 0x040013A4 RID: 5028
		WriteExtendedAttributes = 16,
		// Token: 0x040013A5 RID: 5029
		CreateNewInstance = 4,
		// Token: 0x040013A6 RID: 5030
		Delete = 65536,
		// Token: 0x040013A7 RID: 5031
		ReadPermissions = 131072,
		// Token: 0x040013A8 RID: 5032
		ChangePermissions = 262144,
		// Token: 0x040013A9 RID: 5033
		TakeOwnership = 524288,
		// Token: 0x040013AA RID: 5034
		Synchronize = 1048576,
		// Token: 0x040013AB RID: 5035
		FullControl = 2032031,
		// Token: 0x040013AC RID: 5036
		Read = 131209,
		// Token: 0x040013AD RID: 5037
		Write = 274,
		// Token: 0x040013AE RID: 5038
		ReadWrite = 131483,
		// Token: 0x040013AF RID: 5039
		AccessSystemSecurity = 16777216
	}
}
