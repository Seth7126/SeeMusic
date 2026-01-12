using System;

namespace UnityEngine
{
	// Token: 0x02000B16 RID: 2838
	[Serializable]
	public struct CustomRenderTextureUpdateZone
	{
		// Token: 0x040024D7 RID: 9431
		public Vector3 updateZoneCenter;

		// Token: 0x040024D8 RID: 9432
		public Vector3 updateZoneSize;

		// Token: 0x040024D9 RID: 9433
		public float rotation;

		// Token: 0x040024DA RID: 9434
		public int passIndex;

		// Token: 0x040024DB RID: 9435
		public bool needSwap;
	}
}
