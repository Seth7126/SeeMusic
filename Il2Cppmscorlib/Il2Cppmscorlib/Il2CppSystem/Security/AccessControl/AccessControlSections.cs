using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x020003F6 RID: 1014
	[OriginalName("mscorlib.dll", "System.Security.AccessControl", "AccessControlSections")]
	[Flags]
	public enum AccessControlSections
	{
		// Token: 0x04002B92 RID: 11154
		None = 0,
		// Token: 0x04002B93 RID: 11155
		Audit = 1,
		// Token: 0x04002B94 RID: 11156
		Access = 2,
		// Token: 0x04002B95 RID: 11157
		Owner = 4,
		// Token: 0x04002B96 RID: 11158
		Group = 8,
		// Token: 0x04002B97 RID: 11159
		All = 15
	}
}
