using System;

namespace UnityEngine.VFX
{
	// Token: 0x02000078 RID: 120
	public enum VFXTaskType
	{
		// Token: 0x0400019C RID: 412
		None,
		// Token: 0x0400019D RID: 413
		Spawner = 268435456,
		// Token: 0x0400019E RID: 414
		Initialize = 536870912,
		// Token: 0x0400019F RID: 415
		Update = 805306368,
		// Token: 0x040001A0 RID: 416
		Output = 1073741824,
		// Token: 0x040001A1 RID: 417
		CameraSort = 805306369,
		// Token: 0x040001A2 RID: 418
		PerCameraUpdate,
		// Token: 0x040001A3 RID: 419
		PerCameraSort,
		// Token: 0x040001A4 RID: 420
		ParticlePointOutput = 1073741824,
		// Token: 0x040001A5 RID: 421
		ParticleLineOutput,
		// Token: 0x040001A6 RID: 422
		ParticleQuadOutput,
		// Token: 0x040001A7 RID: 423
		ParticleHexahedronOutput,
		// Token: 0x040001A8 RID: 424
		ParticleMeshOutput,
		// Token: 0x040001A9 RID: 425
		ParticleTriangleOutput,
		// Token: 0x040001AA RID: 426
		ParticleOctagonOutput,
		// Token: 0x040001AB RID: 427
		ConstantRateSpawner = 268435456,
		// Token: 0x040001AC RID: 428
		BurstSpawner,
		// Token: 0x040001AD RID: 429
		PeriodicBurstSpawner,
		// Token: 0x040001AE RID: 430
		VariableRateSpawner,
		// Token: 0x040001AF RID: 431
		CustomCallbackSpawner,
		// Token: 0x040001B0 RID: 432
		SetAttributeSpawner,
		// Token: 0x040001B1 RID: 433
		EvaluateExpressionsSpawner
	}
}
