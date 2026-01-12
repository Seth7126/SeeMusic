using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020001AD RID: 429
	public sealed class FixedJoint2D : AnchoredJoint2D
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x0000D54F File Offset: 0x0000B74F
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		public float dampingRatio
		{
			get
			{
				return FixedJoint2D.get_dampingRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				FixedJoint2D.set_dampingRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x0000D5D2 File Offset: 0x0000B7D2
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x0000D5E4 File Offset: 0x0000B7E4
		public float frequency
		{
			get
			{
				return FixedJoint2D.get_frequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				FixedJoint2D.set_frequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x0000D5FA File Offset: 0x0000B7FA
		public float referenceAngle
		{
			get
			{
				return FixedJoint2D.get_referenceAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x04000265 RID: 613
		private static readonly FixedJoint2D.get_dampingRatioDelegate get_dampingRatioDelegateField = IL2CPP.ResolveICall<FixedJoint2D.get_dampingRatioDelegate>("UnityEngine.FixedJoint2D::get_dampingRatio");

		// Token: 0x04000266 RID: 614
		private static readonly FixedJoint2D.set_dampingRatioDelegate set_dampingRatioDelegateField = IL2CPP.ResolveICall<FixedJoint2D.set_dampingRatioDelegate>("UnityEngine.FixedJoint2D::set_dampingRatio");

		// Token: 0x04000267 RID: 615
		private static readonly FixedJoint2D.get_frequencyDelegate get_frequencyDelegateField = IL2CPP.ResolveICall<FixedJoint2D.get_frequencyDelegate>("UnityEngine.FixedJoint2D::get_frequency");

		// Token: 0x04000268 RID: 616
		private static readonly FixedJoint2D.set_frequencyDelegate set_frequencyDelegateField = IL2CPP.ResolveICall<FixedJoint2D.set_frequencyDelegate>("UnityEngine.FixedJoint2D::set_frequency");

		// Token: 0x04000269 RID: 617
		private static readonly FixedJoint2D.get_referenceAngleDelegate get_referenceAngleDelegateField = IL2CPP.ResolveICall<FixedJoint2D.get_referenceAngleDelegate>("UnityEngine.FixedJoint2D::get_referenceAngle");

		// Token: 0x020001AE RID: 430
		// (Invoke) Token: 0x06000755 RID: 1877
		private delegate float get_dampingRatioDelegate(IntPtr @this);

		// Token: 0x020001AF RID: 431
		// (Invoke) Token: 0x06000757 RID: 1879
		private delegate void set_dampingRatioDelegate(IntPtr @this, float value);

		// Token: 0x020001B0 RID: 432
		// (Invoke) Token: 0x06000759 RID: 1881
		private delegate float get_frequencyDelegate(IntPtr @this);

		// Token: 0x020001B1 RID: 433
		// (Invoke) Token: 0x0600075B RID: 1883
		private delegate void set_frequencyDelegate(IntPtr @this, float value);

		// Token: 0x020001B2 RID: 434
		// (Invoke) Token: 0x0600075D RID: 1885
		private delegate float get_referenceAngleDelegate(IntPtr @this);
	}
}
