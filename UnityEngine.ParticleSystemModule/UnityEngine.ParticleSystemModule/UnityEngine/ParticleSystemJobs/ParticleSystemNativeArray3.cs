using System;
using Unity.Collections;

namespace UnityEngine.ParticleSystemJobs
{
	// Token: 0x020000CA RID: 202
	public struct ParticleSystemNativeArray3
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000310B File Offset: 0x0000130B
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000310B File Offset: 0x0000130B
		public Vector3 Item
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0400024C RID: 588
		public NativeArray<float> x;

		// Token: 0x0400024D RID: 589
		public NativeArray<float> y;

		// Token: 0x0400024E RID: 590
		public NativeArray<float> z;
	}
}
