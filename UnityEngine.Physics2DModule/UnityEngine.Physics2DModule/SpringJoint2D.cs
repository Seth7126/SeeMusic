using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200015D RID: 349
	public sealed class SpringJoint2D : AnchoredJoint2D
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0000C9E7 File Offset: 0x0000ABE7
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x0000CA81 File Offset: 0x0000AC81
		public bool autoConfigureDistance
		{
			get
			{
				return SpringJoint2D.get_autoConfigureDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpringJoint2D.set_autoConfigureDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0000CA97 File Offset: 0x0000AC97
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x0000CAA9 File Offset: 0x0000ACA9
		public float distance
		{
			get
			{
				return SpringJoint2D.get_distanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpringJoint2D.set_distanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0000CABF File Offset: 0x0000ACBF
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x0000CAD1 File Offset: 0x0000ACD1
		public float dampingRatio
		{
			get
			{
				return SpringJoint2D.get_dampingRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpringJoint2D.set_dampingRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0000CAE7 File Offset: 0x0000ACE7
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x0000CAF9 File Offset: 0x0000ACF9
		public float frequency
		{
			get
			{
				return SpringJoint2D.get_frequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpringJoint2D.set_frequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0400021C RID: 540
		private static readonly SpringJoint2D.get_autoConfigureDistanceDelegate get_autoConfigureDistanceDelegateField = IL2CPP.ResolveICall<SpringJoint2D.get_autoConfigureDistanceDelegate>("UnityEngine.SpringJoint2D::get_autoConfigureDistance");

		// Token: 0x0400021D RID: 541
		private static readonly SpringJoint2D.set_autoConfigureDistanceDelegate set_autoConfigureDistanceDelegateField = IL2CPP.ResolveICall<SpringJoint2D.set_autoConfigureDistanceDelegate>("UnityEngine.SpringJoint2D::set_autoConfigureDistance");

		// Token: 0x0400021E RID: 542
		private static readonly SpringJoint2D.get_distanceDelegate get_distanceDelegateField = IL2CPP.ResolveICall<SpringJoint2D.get_distanceDelegate>("UnityEngine.SpringJoint2D::get_distance");

		// Token: 0x0400021F RID: 543
		private static readonly SpringJoint2D.set_distanceDelegate set_distanceDelegateField = IL2CPP.ResolveICall<SpringJoint2D.set_distanceDelegate>("UnityEngine.SpringJoint2D::set_distance");

		// Token: 0x04000220 RID: 544
		private static readonly SpringJoint2D.get_dampingRatioDelegate get_dampingRatioDelegateField = IL2CPP.ResolveICall<SpringJoint2D.get_dampingRatioDelegate>("UnityEngine.SpringJoint2D::get_dampingRatio");

		// Token: 0x04000221 RID: 545
		private static readonly SpringJoint2D.set_dampingRatioDelegate set_dampingRatioDelegateField = IL2CPP.ResolveICall<SpringJoint2D.set_dampingRatioDelegate>("UnityEngine.SpringJoint2D::set_dampingRatio");

		// Token: 0x04000222 RID: 546
		private static readonly SpringJoint2D.get_frequencyDelegate get_frequencyDelegateField = IL2CPP.ResolveICall<SpringJoint2D.get_frequencyDelegate>("UnityEngine.SpringJoint2D::get_frequency");

		// Token: 0x04000223 RID: 547
		private static readonly SpringJoint2D.set_frequencyDelegate set_frequencyDelegateField = IL2CPP.ResolveICall<SpringJoint2D.set_frequencyDelegate>("UnityEngine.SpringJoint2D::set_frequency");

		// Token: 0x0200015E RID: 350
		// (Invoke) Token: 0x06000667 RID: 1639
		private delegate bool get_autoConfigureDistanceDelegate(IntPtr @this);

		// Token: 0x0200015F RID: 351
		// (Invoke) Token: 0x06000669 RID: 1641
		private delegate void set_autoConfigureDistanceDelegate(IntPtr @this, bool value);

		// Token: 0x02000160 RID: 352
		// (Invoke) Token: 0x0600066B RID: 1643
		private delegate float get_distanceDelegate(IntPtr @this);

		// Token: 0x02000161 RID: 353
		// (Invoke) Token: 0x0600066D RID: 1645
		private delegate void set_distanceDelegate(IntPtr @this, float value);

		// Token: 0x02000162 RID: 354
		// (Invoke) Token: 0x0600066F RID: 1647
		private delegate float get_dampingRatioDelegate(IntPtr @this);

		// Token: 0x02000163 RID: 355
		// (Invoke) Token: 0x06000671 RID: 1649
		private delegate void set_dampingRatioDelegate(IntPtr @this, float value);

		// Token: 0x02000164 RID: 356
		// (Invoke) Token: 0x06000673 RID: 1651
		private delegate float get_frequencyDelegate(IntPtr @this);

		// Token: 0x02000165 RID: 357
		// (Invoke) Token: 0x06000675 RID: 1653
		private delegate void set_frequencyDelegate(IntPtr @this, float value);
	}
}
