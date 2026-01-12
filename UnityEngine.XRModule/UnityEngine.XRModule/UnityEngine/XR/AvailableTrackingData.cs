using System;

namespace UnityEngine.XR
{
	// Token: 0x0200000F RID: 15
	[Flags]
	public enum AvailableTrackingData
	{
		// Token: 0x04000021 RID: 33
		None = 0,
		// Token: 0x04000022 RID: 34
		PositionAvailable = 1,
		// Token: 0x04000023 RID: 35
		RotationAvailable = 2,
		// Token: 0x04000024 RID: 36
		VelocityAvailable = 4,
		// Token: 0x04000025 RID: 37
		AngularVelocityAvailable = 8,
		// Token: 0x04000026 RID: 38
		AccelerationAvailable = 16,
		// Token: 0x04000027 RID: 39
		AngularAccelerationAvailable = 32
	}
}
