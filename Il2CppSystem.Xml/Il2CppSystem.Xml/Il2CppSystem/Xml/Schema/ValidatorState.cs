using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000251 RID: 593
	[OriginalName("System.Xml.dll", "System.Xml.Schema", "ValidatorState")]
	public enum ValidatorState
	{
		// Token: 0x040022E5 RID: 8933
		None,
		// Token: 0x040022E6 RID: 8934
		Start,
		// Token: 0x040022E7 RID: 8935
		TopLevelAttribute,
		// Token: 0x040022E8 RID: 8936
		TopLevelTextOrWS,
		// Token: 0x040022E9 RID: 8937
		Element,
		// Token: 0x040022EA RID: 8938
		Attribute,
		// Token: 0x040022EB RID: 8939
		EndOfAttributes,
		// Token: 0x040022EC RID: 8940
		Text,
		// Token: 0x040022ED RID: 8941
		Whitespace,
		// Token: 0x040022EE RID: 8942
		EndElement,
		// Token: 0x040022EF RID: 8943
		SkipToEndElement,
		// Token: 0x040022F0 RID: 8944
		Finish
	}
}
