using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000166 RID: 358
	public sealed class DistanceJoint2D : AnchoredJoint2D
	{
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0000CB0F File Offset: 0x0000AD0F
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x0000CB8B File Offset: 0x0000AD8B
		public bool autoConfigureDistance
		{
			get
			{
				return DistanceJoint2D.get_autoConfigureDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				DistanceJoint2D.set_autoConfigureDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0000CBA1 File Offset: 0x0000ADA1
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x0000CBB3 File Offset: 0x0000ADB3
		public float distance
		{
			get
			{
				return DistanceJoint2D.get_distanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				DistanceJoint2D.set_distanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0000CBC9 File Offset: 0x0000ADC9
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x0000CBDB File Offset: 0x0000ADDB
		public bool maxDistanceOnly
		{
			get
			{
				return DistanceJoint2D.get_maxDistanceOnlyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				DistanceJoint2D.set_maxDistanceOnlyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x04000224 RID: 548
		private static readonly DistanceJoint2D.get_autoConfigureDistanceDelegate get_autoConfigureDistanceDelegateField = IL2CPP.ResolveICall<DistanceJoint2D.get_autoConfigureDistanceDelegate>("UnityEngine.DistanceJoint2D::get_autoConfigureDistance");

		// Token: 0x04000225 RID: 549
		private static readonly DistanceJoint2D.set_autoConfigureDistanceDelegate set_autoConfigureDistanceDelegateField = IL2CPP.ResolveICall<DistanceJoint2D.set_autoConfigureDistanceDelegate>("UnityEngine.DistanceJoint2D::set_autoConfigureDistance");

		// Token: 0x04000226 RID: 550
		private static readonly DistanceJoint2D.get_distanceDelegate get_distanceDelegateField = IL2CPP.ResolveICall<DistanceJoint2D.get_distanceDelegate>("UnityEngine.DistanceJoint2D::get_distance");

		// Token: 0x04000227 RID: 551
		private static readonly DistanceJoint2D.set_distanceDelegate set_distanceDelegateField = IL2CPP.ResolveICall<DistanceJoint2D.set_distanceDelegate>("UnityEngine.DistanceJoint2D::set_distance");

		// Token: 0x04000228 RID: 552
		private static readonly DistanceJoint2D.get_maxDistanceOnlyDelegate get_maxDistanceOnlyDelegateField = IL2CPP.ResolveICall<DistanceJoint2D.get_maxDistanceOnlyDelegate>("UnityEngine.DistanceJoint2D::get_maxDistanceOnly");

		// Token: 0x04000229 RID: 553
		private static readonly DistanceJoint2D.set_maxDistanceOnlyDelegate set_maxDistanceOnlyDelegateField = IL2CPP.ResolveICall<DistanceJoint2D.set_maxDistanceOnlyDelegate>("UnityEngine.DistanceJoint2D::set_maxDistanceOnly");

		// Token: 0x02000167 RID: 359
		// (Invoke) Token: 0x0600067E RID: 1662
		private delegate bool get_autoConfigureDistanceDelegate(IntPtr @this);

		// Token: 0x02000168 RID: 360
		// (Invoke) Token: 0x06000680 RID: 1664
		private delegate void set_autoConfigureDistanceDelegate(IntPtr @this, bool value);

		// Token: 0x02000169 RID: 361
		// (Invoke) Token: 0x06000682 RID: 1666
		private delegate float get_distanceDelegate(IntPtr @this);

		// Token: 0x0200016A RID: 362
		// (Invoke) Token: 0x06000684 RID: 1668
		private delegate void set_distanceDelegate(IntPtr @this, float value);

		// Token: 0x0200016B RID: 363
		// (Invoke) Token: 0x06000686 RID: 1670
		private delegate bool get_maxDistanceOnlyDelegate(IntPtr @this);

		// Token: 0x0200016C RID: 364
		// (Invoke) Token: 0x06000688 RID: 1672
		private delegate void set_maxDistanceOnlyDelegate(IntPtr @this, bool value);
	}
}
