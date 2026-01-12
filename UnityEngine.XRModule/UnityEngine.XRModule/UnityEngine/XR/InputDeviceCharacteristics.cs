using System;

namespace UnityEngine.XR
{
	// Token: 0x0200007D RID: 125
	public enum InputDeviceCharacteristics : uint
	{
		// Token: 0x04000171 RID: 369
		None,
		// Token: 0x04000172 RID: 370
		HeadMounted,
		// Token: 0x04000173 RID: 371
		Camera,
		// Token: 0x04000174 RID: 372
		HeldInHand = 4U,
		// Token: 0x04000175 RID: 373
		HandTracking = 8U,
		// Token: 0x04000176 RID: 374
		EyeTracking = 16U,
		// Token: 0x04000177 RID: 375
		TrackedDevice = 32U,
		// Token: 0x04000178 RID: 376
		Controller = 64U,
		// Token: 0x04000179 RID: 377
		TrackingReference = 128U,
		// Token: 0x0400017A RID: 378
		Left = 256U,
		// Token: 0x0400017B RID: 379
		Right = 512U,
		// Token: 0x0400017C RID: 380
		Simulated6DOF = 1024U
	}
}
