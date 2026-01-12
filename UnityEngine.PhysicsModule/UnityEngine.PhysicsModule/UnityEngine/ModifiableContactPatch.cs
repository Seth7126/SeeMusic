using System;

namespace UnityEngine
{
	// Token: 0x020000CB RID: 203
	public struct ModifiableContactPatch
	{
		// Token: 0x0400016D RID: 365
		public ModifiableMassProperties massProperties;

		// Token: 0x0400016E RID: 366
		public Vector3 normal;

		// Token: 0x0400016F RID: 367
		public float restitution;

		// Token: 0x04000170 RID: 368
		public float dynamicFriction;

		// Token: 0x04000171 RID: 369
		public float staticFriction;

		// Token: 0x04000172 RID: 370
		public byte startContactIndex;

		// Token: 0x04000173 RID: 371
		public byte contactCount;

		// Token: 0x04000174 RID: 372
		public byte materialFlags;

		// Token: 0x04000175 RID: 373
		public byte internalFlags;

		// Token: 0x04000176 RID: 374
		public ushort materialIndex;

		// Token: 0x04000177 RID: 375
		public ushort otherMaterialIndex;

		// Token: 0x020000CC RID: 204
		public enum Flags
		{
			// Token: 0x04000179 RID: 377
			HasFaceIndices = 1,
			// Token: 0x0400017A RID: 378
			HasModifiedMassRatios = 8,
			// Token: 0x0400017B RID: 379
			HasTargetVelocity = 16,
			// Token: 0x0400017C RID: 380
			HasMaxImpulse = 32,
			// Token: 0x0400017D RID: 381
			RegeneratePatches = 64
		}
	}
}
