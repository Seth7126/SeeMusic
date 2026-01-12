using System;

namespace UnityEngine
{
	// Token: 0x020005B1 RID: 1457
	[Flags]
	public enum HideFlags
	{
		// Token: 0x040012D1 RID: 4817
		None = 0,
		// Token: 0x040012D2 RID: 4818
		HideInHierarchy = 1,
		// Token: 0x040012D3 RID: 4819
		HideInInspector = 2,
		// Token: 0x040012D4 RID: 4820
		DontSaveInEditor = 4,
		// Token: 0x040012D5 RID: 4821
		NotEditable = 8,
		// Token: 0x040012D6 RID: 4822
		DontSaveInBuild = 16,
		// Token: 0x040012D7 RID: 4823
		DontUnloadUnusedAsset = 32,
		// Token: 0x040012D8 RID: 4824
		DontSave = 52,
		// Token: 0x040012D9 RID: 4825
		HideAndDontSave = 61
	}
}
