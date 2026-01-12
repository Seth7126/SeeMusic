using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000390 RID: 912
	[OriginalName("System.dll", "System.Diagnostics", "EventLogPermissionAccess")]
	[Flags]
	public enum EventLogPermissionAccess
	{
		// Token: 0x040027BA RID: 10170
		Administer = 48,
		// Token: 0x040027BB RID: 10171
		Audit = 10,
		// Token: 0x040027BC RID: 10172
		Browse = 2,
		// Token: 0x040027BD RID: 10173
		Instrument = 6,
		// Token: 0x040027BE RID: 10174
		None = 0,
		// Token: 0x040027BF RID: 10175
		Write = 16
	}
}
