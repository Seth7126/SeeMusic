using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x0200000A RID: 10
	[OriginalName("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "CSharpArgumentInfoFlags")]
	[Flags]
	public enum CSharpArgumentInfoFlags
	{
		// Token: 0x04000032 RID: 50
		None = 0,
		// Token: 0x04000033 RID: 51
		UseCompileTimeType = 1,
		// Token: 0x04000034 RID: 52
		Constant = 2,
		// Token: 0x04000035 RID: 53
		NamedArgument = 4,
		// Token: 0x04000036 RID: 54
		IsRef = 8,
		// Token: 0x04000037 RID: 55
		IsOut = 16,
		// Token: 0x04000038 RID: 56
		IsStaticType = 32
	}
}
