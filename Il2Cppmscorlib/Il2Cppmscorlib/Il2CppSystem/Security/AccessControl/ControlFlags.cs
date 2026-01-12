using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x02000408 RID: 1032
	[OriginalName("mscorlib.dll", "System.Security.AccessControl", "ControlFlags")]
	[Flags]
	public enum ControlFlags
	{
		// Token: 0x04002C35 RID: 11317
		None = 0,
		// Token: 0x04002C36 RID: 11318
		OwnerDefaulted = 1,
		// Token: 0x04002C37 RID: 11319
		GroupDefaulted = 2,
		// Token: 0x04002C38 RID: 11320
		DiscretionaryAclPresent = 4,
		// Token: 0x04002C39 RID: 11321
		DiscretionaryAclDefaulted = 8,
		// Token: 0x04002C3A RID: 11322
		SystemAclPresent = 16,
		// Token: 0x04002C3B RID: 11323
		SystemAclDefaulted = 32,
		// Token: 0x04002C3C RID: 11324
		DiscretionaryAclUntrusted = 64,
		// Token: 0x04002C3D RID: 11325
		ServerSecurity = 128,
		// Token: 0x04002C3E RID: 11326
		DiscretionaryAclAutoInheritRequired = 256,
		// Token: 0x04002C3F RID: 11327
		SystemAclAutoInheritRequired = 512,
		// Token: 0x04002C40 RID: 11328
		DiscretionaryAclAutoInherited = 1024,
		// Token: 0x04002C41 RID: 11329
		SystemAclAutoInherited = 2048,
		// Token: 0x04002C42 RID: 11330
		DiscretionaryAclProtected = 4096,
		// Token: 0x04002C43 RID: 11331
		SystemAclProtected = 8192,
		// Token: 0x04002C44 RID: 11332
		RMControlValid = 16384,
		// Token: 0x04002C45 RID: 11333
		SelfRelative = 32768
	}
}
