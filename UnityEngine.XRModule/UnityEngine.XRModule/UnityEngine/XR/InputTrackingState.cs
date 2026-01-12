using System;

namespace UnityEngine.XR
{
	// Token: 0x0200007E RID: 126
	public enum InputTrackingState : uint
	{
		// Token: 0x0400017E RID: 382
		None,
		// Token: 0x0400017F RID: 383
		Position,
		// Token: 0x04000180 RID: 384
		Rotation,
		// Token: 0x04000181 RID: 385
		Velocity = 4U,
		// Token: 0x04000182 RID: 386
		AngularVelocity = 8U,
		// Token: 0x04000183 RID: 387
		Acceleration = 16U,
		// Token: 0x04000184 RID: 388
		AngularAcceleration = 32U,
		// Token: 0x04000185 RID: 389
		All = 63U
	}
}
