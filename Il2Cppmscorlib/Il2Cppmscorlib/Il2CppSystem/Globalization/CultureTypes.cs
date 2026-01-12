using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200065F RID: 1631
	[OriginalName("mscorlib.dll", "System.Globalization", "CultureTypes")]
	[Flags]
	public enum CultureTypes
	{
		// Token: 0x040040E6 RID: 16614
		NeutralCultures = 1,
		// Token: 0x040040E7 RID: 16615
		SpecificCultures = 2,
		// Token: 0x040040E8 RID: 16616
		InstalledWin32Cultures = 4,
		// Token: 0x040040E9 RID: 16617
		AllCultures = 7,
		// Token: 0x040040EA RID: 16618
		UserCustomCulture = 8,
		// Token: 0x040040EB RID: 16619
		ReplacementCultures = 16,
		// Token: 0x040040EC RID: 16620
		WindowsOnlyCultures = 32,
		// Token: 0x040040ED RID: 16621
		FrameworkCultures = 64
	}
}
