using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200090E RID: 2318
	[Flags]
	public enum ShaderPropertyFlags
	{
		// Token: 0x04001F5F RID: 8031
		None = 0,
		// Token: 0x04001F60 RID: 8032
		HideInInspector = 1,
		// Token: 0x04001F61 RID: 8033
		PerRendererData = 2,
		// Token: 0x04001F62 RID: 8034
		NoScaleOffset = 4,
		// Token: 0x04001F63 RID: 8035
		Normal = 8,
		// Token: 0x04001F64 RID: 8036
		EnumValue16 = 16,
		// Token: 0x04001F65 RID: 8037
		Gamma = 32,
		// Token: 0x04001F66 RID: 8038
		NonModifiableTextureData = 64,
		// Token: 0x04001F67 RID: 8039
		MainTexture = 128,
		// Token: 0x04001F68 RID: 8040
		MainColor = 256
	}
}
