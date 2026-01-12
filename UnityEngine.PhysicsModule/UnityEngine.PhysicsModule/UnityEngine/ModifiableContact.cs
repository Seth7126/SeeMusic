using System;

namespace UnityEngine
{
	// Token: 0x020000CA RID: 202
	public struct ModifiableContact
	{
		// Token: 0x04000162 RID: 354
		public Vector3 contact;

		// Token: 0x04000163 RID: 355
		public float separation;

		// Token: 0x04000164 RID: 356
		public Vector3 targetVelocity;

		// Token: 0x04000165 RID: 357
		public float maxImpulse;

		// Token: 0x04000166 RID: 358
		public Vector3 normal;

		// Token: 0x04000167 RID: 359
		public float restitution;

		// Token: 0x04000168 RID: 360
		public uint materialFlags;

		// Token: 0x04000169 RID: 361
		public ushort materialIndex;

		// Token: 0x0400016A RID: 362
		public ushort otherMaterialIndex;

		// Token: 0x0400016B RID: 363
		public float staticFriction;

		// Token: 0x0400016C RID: 364
		public float dynamicFriction;
	}
}
