using System;
using Unity.Collections;

namespace UnityEngine.ParticleSystemJobs
{
	// Token: 0x020000CB RID: 203
	public struct ParticleSystemNativeArray4
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000310B File Offset: 0x0000130B
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000310B File Offset: 0x0000130B
		public Vector4 Item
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

		// Token: 0x0400024F RID: 591
		public NativeArray<float> x;

		// Token: 0x04000250 RID: 592
		public NativeArray<float> y;

		// Token: 0x04000251 RID: 593
		public NativeArray<float> z;

		// Token: 0x04000252 RID: 594
		public NativeArray<float> w;
	}
}
