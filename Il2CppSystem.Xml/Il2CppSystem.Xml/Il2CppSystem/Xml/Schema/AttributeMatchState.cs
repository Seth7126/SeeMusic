using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001DF RID: 479
	[OriginalName("System.Xml.dll", "System.Xml.Schema", "AttributeMatchState")]
	public enum AttributeMatchState
	{
		// Token: 0x04001BFB RID: 7163
		AttributeFound,
		// Token: 0x04001BFC RID: 7164
		AnyIdAttributeFound,
		// Token: 0x04001BFD RID: 7165
		UndeclaredElementAndAttribute,
		// Token: 0x04001BFE RID: 7166
		UndeclaredAttribute,
		// Token: 0x04001BFF RID: 7167
		AnyAttributeLax,
		// Token: 0x04001C00 RID: 7168
		AnyAttributeSkip,
		// Token: 0x04001C01 RID: 7169
		ProhibitedAnyAttribute,
		// Token: 0x04001C02 RID: 7170
		ProhibitedAttribute,
		// Token: 0x04001C03 RID: 7171
		AttributeNameMismatch,
		// Token: 0x04001C04 RID: 7172
		ValidateAttributeInvalidCall
	}
}
