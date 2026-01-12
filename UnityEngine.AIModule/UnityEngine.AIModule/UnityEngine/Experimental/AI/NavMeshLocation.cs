using System;

namespace UnityEngine.Experimental.AI
{
	// Token: 0x0200002B RID: 43
	public struct NavMeshLocation
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002A97 File Offset: 0x00000C97
		public PolygonId polygon
		{
			get
			{
				return this.<polygon>k__BackingField;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00002A9F File Offset: 0x00000C9F
		public Vector3 position
		{
			get
			{
				return this.<position>k__BackingField;
			}
		}

		// Token: 0x0400002A RID: 42
		public readonly PolygonId <polygon>k__BackingField;

		// Token: 0x0400002B RID: 43
		public readonly Vector3 <position>k__BackingField;
	}
}
