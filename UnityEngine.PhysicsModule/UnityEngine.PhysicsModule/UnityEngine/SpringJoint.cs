using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200019C RID: 412
	public class SpringJoint : Joint
	{
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x0000C2E1 File Offset: 0x0000A4E1
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x0000C397 File Offset: 0x0000A597
		public float spring
		{
			get
			{
				return SpringJoint.get_springDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpringJoint.set_springDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0000C3AD File Offset: 0x0000A5AD
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x0000C3BF File Offset: 0x0000A5BF
		public float damper
		{
			get
			{
				return SpringJoint.get_damperDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpringJoint.set_damperDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0000C3D5 File Offset: 0x0000A5D5
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x0000C3E7 File Offset: 0x0000A5E7
		public float minDistance
		{
			get
			{
				return SpringJoint.get_minDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpringJoint.set_minDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0000C3FD File Offset: 0x0000A5FD
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0000C40F File Offset: 0x0000A60F
		public float maxDistance
		{
			get
			{
				return SpringJoint.get_maxDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpringJoint.set_maxDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0000C425 File Offset: 0x0000A625
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0000C437 File Offset: 0x0000A637
		public float tolerance
		{
			get
			{
				return SpringJoint.get_toleranceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpringJoint.set_toleranceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x04000275 RID: 629
		private static readonly SpringJoint.get_springDelegate get_springDelegateField = IL2CPP.ResolveICall<SpringJoint.get_springDelegate>("UnityEngine.SpringJoint::get_spring");

		// Token: 0x04000276 RID: 630
		private static readonly SpringJoint.set_springDelegate set_springDelegateField = IL2CPP.ResolveICall<SpringJoint.set_springDelegate>("UnityEngine.SpringJoint::set_spring");

		// Token: 0x04000277 RID: 631
		private static readonly SpringJoint.get_damperDelegate get_damperDelegateField = IL2CPP.ResolveICall<SpringJoint.get_damperDelegate>("UnityEngine.SpringJoint::get_damper");

		// Token: 0x04000278 RID: 632
		private static readonly SpringJoint.set_damperDelegate set_damperDelegateField = IL2CPP.ResolveICall<SpringJoint.set_damperDelegate>("UnityEngine.SpringJoint::set_damper");

		// Token: 0x04000279 RID: 633
		private static readonly SpringJoint.get_minDistanceDelegate get_minDistanceDelegateField = IL2CPP.ResolveICall<SpringJoint.get_minDistanceDelegate>("UnityEngine.SpringJoint::get_minDistance");

		// Token: 0x0400027A RID: 634
		private static readonly SpringJoint.set_minDistanceDelegate set_minDistanceDelegateField = IL2CPP.ResolveICall<SpringJoint.set_minDistanceDelegate>("UnityEngine.SpringJoint::set_minDistance");

		// Token: 0x0400027B RID: 635
		private static readonly SpringJoint.get_maxDistanceDelegate get_maxDistanceDelegateField = IL2CPP.ResolveICall<SpringJoint.get_maxDistanceDelegate>("UnityEngine.SpringJoint::get_maxDistance");

		// Token: 0x0400027C RID: 636
		private static readonly SpringJoint.set_maxDistanceDelegate set_maxDistanceDelegateField = IL2CPP.ResolveICall<SpringJoint.set_maxDistanceDelegate>("UnityEngine.SpringJoint::set_maxDistance");

		// Token: 0x0400027D RID: 637
		private static readonly SpringJoint.get_toleranceDelegate get_toleranceDelegateField = IL2CPP.ResolveICall<SpringJoint.get_toleranceDelegate>("UnityEngine.SpringJoint::get_tolerance");

		// Token: 0x0400027E RID: 638
		private static readonly SpringJoint.set_toleranceDelegate set_toleranceDelegateField = IL2CPP.ResolveICall<SpringJoint.set_toleranceDelegate>("UnityEngine.SpringJoint::set_tolerance");

		// Token: 0x0200019D RID: 413
		// (Invoke) Token: 0x060006F9 RID: 1785
		private delegate float get_springDelegate(IntPtr @this);

		// Token: 0x0200019E RID: 414
		// (Invoke) Token: 0x060006FB RID: 1787
		private delegate void set_springDelegate(IntPtr @this, float value);

		// Token: 0x0200019F RID: 415
		// (Invoke) Token: 0x060006FD RID: 1789
		private delegate float get_damperDelegate(IntPtr @this);

		// Token: 0x020001A0 RID: 416
		// (Invoke) Token: 0x060006FF RID: 1791
		private delegate void set_damperDelegate(IntPtr @this, float value);

		// Token: 0x020001A1 RID: 417
		// (Invoke) Token: 0x06000701 RID: 1793
		private delegate float get_minDistanceDelegate(IntPtr @this);

		// Token: 0x020001A2 RID: 418
		// (Invoke) Token: 0x06000703 RID: 1795
		private delegate void set_minDistanceDelegate(IntPtr @this, float value);

		// Token: 0x020001A3 RID: 419
		// (Invoke) Token: 0x06000705 RID: 1797
		private delegate float get_maxDistanceDelegate(IntPtr @this);

		// Token: 0x020001A4 RID: 420
		// (Invoke) Token: 0x06000707 RID: 1799
		private delegate void set_maxDistanceDelegate(IntPtr @this, float value);

		// Token: 0x020001A5 RID: 421
		// (Invoke) Token: 0x06000709 RID: 1801
		private delegate float get_toleranceDelegate(IntPtr @this);

		// Token: 0x020001A6 RID: 422
		// (Invoke) Token: 0x0600070B RID: 1803
		private delegate void set_toleranceDelegate(IntPtr @this, float value);
	}
}
