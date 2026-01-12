using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005E9 RID: 1513
	[OriginalName("mscorlib.dll", "System.Reflection", "BindingFlags")]
	[Flags]
	public enum BindingFlags
	{
		// Token: 0x04003A38 RID: 14904
		Default = 0,
		// Token: 0x04003A39 RID: 14905
		IgnoreCase = 1,
		// Token: 0x04003A3A RID: 14906
		DeclaredOnly = 2,
		// Token: 0x04003A3B RID: 14907
		Instance = 4,
		// Token: 0x04003A3C RID: 14908
		Static = 8,
		// Token: 0x04003A3D RID: 14909
		Public = 16,
		// Token: 0x04003A3E RID: 14910
		NonPublic = 32,
		// Token: 0x04003A3F RID: 14911
		FlattenHierarchy = 64,
		// Token: 0x04003A40 RID: 14912
		InvokeMethod = 256,
		// Token: 0x04003A41 RID: 14913
		CreateInstance = 512,
		// Token: 0x04003A42 RID: 14914
		GetField = 1024,
		// Token: 0x04003A43 RID: 14915
		SetField = 2048,
		// Token: 0x04003A44 RID: 14916
		GetProperty = 4096,
		// Token: 0x04003A45 RID: 14917
		SetProperty = 8192,
		// Token: 0x04003A46 RID: 14918
		PutDispProperty = 16384,
		// Token: 0x04003A47 RID: 14919
		PutRefDispProperty = 32768,
		// Token: 0x04003A48 RID: 14920
		ExactBinding = 65536,
		// Token: 0x04003A49 RID: 14921
		SuppressChangeType = 131072,
		// Token: 0x04003A4A RID: 14922
		OptionalParamBinding = 262144,
		// Token: 0x04003A4B RID: 14923
		IgnoreReturn = 16777216,
		// Token: 0x04003A4C RID: 14924
		DoNotWrapExceptions = 33554432
	}
}
