using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Net
{
	// Token: 0x0200017D RID: 381
	[OriginalName("System.dll", "System.Net", "FtpLoginState")]
	public enum FtpLoginState : byte
	{
		// Token: 0x04001210 RID: 4624
		NotLoggedIn,
		// Token: 0x04001211 RID: 4625
		LoggedIn,
		// Token: 0x04001212 RID: 4626
		LoggedInButNeedsRelogin,
		// Token: 0x04001213 RID: 4627
		ReloginFailed
	}
}
