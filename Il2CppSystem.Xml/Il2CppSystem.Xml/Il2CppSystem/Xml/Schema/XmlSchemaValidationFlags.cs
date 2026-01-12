using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000250 RID: 592
	[OriginalName("System.Xml.dll", "System.Xml.Schema", "XmlSchemaValidationFlags")]
	[Flags]
	public enum XmlSchemaValidationFlags
	{
		// Token: 0x040022DE RID: 8926
		None = 0,
		// Token: 0x040022DF RID: 8927
		ProcessInlineSchema = 1,
		// Token: 0x040022E0 RID: 8928
		ProcessSchemaLocation = 2,
		// Token: 0x040022E1 RID: 8929
		ReportValidationWarnings = 4,
		// Token: 0x040022E2 RID: 8930
		ProcessIdentityConstraints = 8,
		// Token: 0x040022E3 RID: 8931
		AllowXmlAttributes = 16
	}
}
