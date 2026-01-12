using System;

namespace UnityEngine.Tilemaps
{
	// Token: 0x02000043 RID: 67
	[Flags]
	public enum TileFlags
	{
		// Token: 0x04000073 RID: 115
		None = 0,
		// Token: 0x04000074 RID: 116
		LockColor = 1,
		// Token: 0x04000075 RID: 117
		LockTransform = 2,
		// Token: 0x04000076 RID: 118
		InstantiateGameObjectRuntimeOnly = 4,
		// Token: 0x04000077 RID: 119
		KeepGameObjectRuntimeOnly = 8,
		// Token: 0x04000078 RID: 120
		LockAll = 3
	}
}
