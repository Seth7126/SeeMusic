using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000C8F RID: 3215
	public struct SpotLightPyramidShape
	{
		// Token: 0x0400277B RID: 10107
		public int instanceID;

		// Token: 0x0400277C RID: 10108
		public bool shadow;

		// Token: 0x0400277D RID: 10109
		public LightMode mode;

		// Token: 0x0400277E RID: 10110
		public Vector3 position;

		// Token: 0x0400277F RID: 10111
		public Quaternion orientation;

		// Token: 0x04002780 RID: 10112
		public LinearColor color;

		// Token: 0x04002781 RID: 10113
		public LinearColor indirectColor;

		// Token: 0x04002782 RID: 10114
		public float range;

		// Token: 0x04002783 RID: 10115
		public float angle;

		// Token: 0x04002784 RID: 10116
		public float aspectRatio;

		// Token: 0x04002785 RID: 10117
		public FalloffType falloff;
	}
}
