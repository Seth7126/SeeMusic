using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005F4 RID: 1524
	[OriginalName("mscorlib.dll", "System.Reflection", "GenericParameterAttributes")]
	[Flags]
	public enum GenericParameterAttributes
	{
		// Token: 0x04003AB2 RID: 15026
		None = 0,
		// Token: 0x04003AB3 RID: 15027
		VarianceMask = 3,
		// Token: 0x04003AB4 RID: 15028
		Covariant = 1,
		// Token: 0x04003AB5 RID: 15029
		Contravariant = 2,
		// Token: 0x04003AB6 RID: 15030
		SpecialConstraintMask = 28,
		// Token: 0x04003AB7 RID: 15031
		ReferenceTypeConstraint = 4,
		// Token: 0x04003AB8 RID: 15032
		NotNullableValueTypeConstraint = 8,
		// Token: 0x04003AB9 RID: 15033
		DefaultConstructorConstraint = 16
	}
}
