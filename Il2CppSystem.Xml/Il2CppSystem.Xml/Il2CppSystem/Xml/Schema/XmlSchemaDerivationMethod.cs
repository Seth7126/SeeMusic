using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000212 RID: 530
	[OriginalName("System.Xml.dll", "System.Xml.Schema", "XmlSchemaDerivationMethod")]
	[Flags]
	public enum XmlSchemaDerivationMethod
	{
		// Token: 0x0400206D RID: 8301
		Empty = 0,
		// Token: 0x0400206E RID: 8302
		Substitution = 1,
		// Token: 0x0400206F RID: 8303
		Extension = 2,
		// Token: 0x04002070 RID: 8304
		Restriction = 4,
		// Token: 0x04002071 RID: 8305
		List = 8,
		// Token: 0x04002072 RID: 8306
		Union = 16,
		// Token: 0x04002073 RID: 8307
		All = 255,
		// Token: 0x04002074 RID: 8308
		None = 256
	}
}
