using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004DC RID: 1244
	[OriginalName("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "BinaryHeaderEnum")]
	public enum BinaryHeaderEnum
	{
		// Token: 0x0400330D RID: 13069
		SerializedStreamHeader,
		// Token: 0x0400330E RID: 13070
		Object,
		// Token: 0x0400330F RID: 13071
		ObjectWithMap,
		// Token: 0x04003310 RID: 13072
		ObjectWithMapAssemId,
		// Token: 0x04003311 RID: 13073
		ObjectWithMapTyped,
		// Token: 0x04003312 RID: 13074
		ObjectWithMapTypedAssemId,
		// Token: 0x04003313 RID: 13075
		ObjectString,
		// Token: 0x04003314 RID: 13076
		Array,
		// Token: 0x04003315 RID: 13077
		MemberPrimitiveTyped,
		// Token: 0x04003316 RID: 13078
		MemberReference,
		// Token: 0x04003317 RID: 13079
		ObjectNull,
		// Token: 0x04003318 RID: 13080
		MessageEnd,
		// Token: 0x04003319 RID: 13081
		Assembly,
		// Token: 0x0400331A RID: 13082
		ObjectNullMultiple256,
		// Token: 0x0400331B RID: 13083
		ObjectNullMultiple,
		// Token: 0x0400331C RID: 13084
		ArraySinglePrimitive,
		// Token: 0x0400331D RID: 13085
		ArraySingleObject,
		// Token: 0x0400331E RID: 13086
		ArraySingleString,
		// Token: 0x0400331F RID: 13087
		CrossAppDomainMap,
		// Token: 0x04003320 RID: 13088
		CrossAppDomainString,
		// Token: 0x04003321 RID: 13089
		CrossAppDomainAssembly,
		// Token: 0x04003322 RID: 13090
		MethodCall,
		// Token: 0x04003323 RID: 13091
		MethodReturn
	}
}
