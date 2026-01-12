using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000173 RID: 371
	public class Joint : Component
	{
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0000BBE8 File Offset: 0x00009DE8
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x0000BDA4 File Offset: 0x00009FA4
		public Rigidbody connectedBody
		{
			get
			{
				IntPtr intPtr = Joint.get_connectedBodyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				Joint.set_connectedBodyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0000BDC0 File Offset: 0x00009FC0
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x0000BDF5 File Offset: 0x00009FF5
		public ArticulationBody connectedArticulationBody
		{
			get
			{
				IntPtr intPtr = Joint.get_connectedArticulationBodyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArticulationBody>(intPtr2) : null;
			}
			set
			{
				Joint.set_connectedArticulationBodyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0000BE10 File Offset: 0x0000A010
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0000BE26 File Offset: 0x0000A026
		public Vector3 axis
		{
			get
			{
				Vector3 vector;
				this.get_axis_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_axis_Injected(ref value);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0000BE30 File Offset: 0x0000A030
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x0000BE46 File Offset: 0x0000A046
		public Vector3 anchor
		{
			get
			{
				Vector3 vector;
				this.get_anchor_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_anchor_Injected(ref value);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0000BE50 File Offset: 0x0000A050
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x0000BE66 File Offset: 0x0000A066
		public Vector3 connectedAnchor
		{
			get
			{
				Vector3 vector;
				this.get_connectedAnchor_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_connectedAnchor_Injected(ref value);
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x0000BE70 File Offset: 0x0000A070
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x0000BE82 File Offset: 0x0000A082
		public bool autoConfigureConnectedAnchor
		{
			get
			{
				return Joint.get_autoConfigureConnectedAnchorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Joint.set_autoConfigureConnectedAnchorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0000BE98 File Offset: 0x0000A098
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x0000BEAA File Offset: 0x0000A0AA
		public float breakForce
		{
			get
			{
				return Joint.get_breakForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Joint.set_breakForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x0000BED2 File Offset: 0x0000A0D2
		public float breakTorque
		{
			get
			{
				return Joint.get_breakTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Joint.set_breakTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0000BEE8 File Offset: 0x0000A0E8
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x0000BEFA File Offset: 0x0000A0FA
		public bool enableCollision
		{
			get
			{
				return Joint.get_enableCollisionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Joint.set_enableCollisionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0000BF10 File Offset: 0x0000A110
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x0000BF22 File Offset: 0x0000A122
		public bool enablePreprocessing
		{
			get
			{
				return Joint.get_enablePreprocessingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Joint.set_enablePreprocessingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0000BF38 File Offset: 0x0000A138
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x0000BF4A File Offset: 0x0000A14A
		public float massScale
		{
			get
			{
				return Joint.get_massScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Joint.set_massScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0000BF60 File Offset: 0x0000A160
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x0000BF72 File Offset: 0x0000A172
		public float connectedMassScale
		{
			get
			{
				return Joint.get_connectedMassScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Joint.set_connectedMassScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0000BF88 File Offset: 0x0000A188
		public void GetCurrentForces(ref Vector3 linearForce, ref Vector3 angularForce)
		{
			Joint.GetCurrentForcesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref linearForce, ref angularForce);
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0000BFA4 File Offset: 0x0000A1A4
		public Vector3 currentForce
		{
			get
			{
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				this.GetCurrentForces(ref zero, ref zero2);
				return zero;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0000BFD0 File Offset: 0x0000A1D0
		public Vector3 currentTorque
		{
			get
			{
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				this.GetCurrentForces(ref zero, ref zero2);
				return zero2;
			}
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0000BFFA File Offset: 0x0000A1FA
		public void get_axis_Injected(out Vector3 ret)
		{
			Joint.get_axis_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0000C010 File Offset: 0x0000A210
		public void set_axis_Injected(ref Vector3 value)
		{
			Joint.set_axis_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0000C026 File Offset: 0x0000A226
		public void get_anchor_Injected(out Vector3 ret)
		{
			Joint.get_anchor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0000C03C File Offset: 0x0000A23C
		public void set_anchor_Injected(ref Vector3 value)
		{
			Joint.set_anchor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0000C052 File Offset: 0x0000A252
		public void get_connectedAnchor_Injected(out Vector3 ret)
		{
			Joint.get_connectedAnchor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0000C068 File Offset: 0x0000A268
		public void set_connectedAnchor_Injected(ref Vector3 value)
		{
			Joint.set_connectedAnchor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0400024E RID: 590
		private static readonly Joint.get_connectedBodyDelegate get_connectedBodyDelegateField = IL2CPP.ResolveICall<Joint.get_connectedBodyDelegate>("UnityEngine.Joint::get_connectedBody");

		// Token: 0x0400024F RID: 591
		private static readonly Joint.set_connectedBodyDelegate set_connectedBodyDelegateField = IL2CPP.ResolveICall<Joint.set_connectedBodyDelegate>("UnityEngine.Joint::set_connectedBody");

		// Token: 0x04000250 RID: 592
		private static readonly Joint.get_connectedArticulationBodyDelegate get_connectedArticulationBodyDelegateField = IL2CPP.ResolveICall<Joint.get_connectedArticulationBodyDelegate>("UnityEngine.Joint::get_connectedArticulationBody");

		// Token: 0x04000251 RID: 593
		private static readonly Joint.set_connectedArticulationBodyDelegate set_connectedArticulationBodyDelegateField = IL2CPP.ResolveICall<Joint.set_connectedArticulationBodyDelegate>("UnityEngine.Joint::set_connectedArticulationBody");

		// Token: 0x04000252 RID: 594
		private static readonly Joint.get_autoConfigureConnectedAnchorDelegate get_autoConfigureConnectedAnchorDelegateField = IL2CPP.ResolveICall<Joint.get_autoConfigureConnectedAnchorDelegate>("UnityEngine.Joint::get_autoConfigureConnectedAnchor");

		// Token: 0x04000253 RID: 595
		private static readonly Joint.set_autoConfigureConnectedAnchorDelegate set_autoConfigureConnectedAnchorDelegateField = IL2CPP.ResolveICall<Joint.set_autoConfigureConnectedAnchorDelegate>("UnityEngine.Joint::set_autoConfigureConnectedAnchor");

		// Token: 0x04000254 RID: 596
		private static readonly Joint.get_breakForceDelegate get_breakForceDelegateField = IL2CPP.ResolveICall<Joint.get_breakForceDelegate>("UnityEngine.Joint::get_breakForce");

		// Token: 0x04000255 RID: 597
		private static readonly Joint.set_breakForceDelegate set_breakForceDelegateField = IL2CPP.ResolveICall<Joint.set_breakForceDelegate>("UnityEngine.Joint::set_breakForce");

		// Token: 0x04000256 RID: 598
		private static readonly Joint.get_breakTorqueDelegate get_breakTorqueDelegateField = IL2CPP.ResolveICall<Joint.get_breakTorqueDelegate>("UnityEngine.Joint::get_breakTorque");

		// Token: 0x04000257 RID: 599
		private static readonly Joint.set_breakTorqueDelegate set_breakTorqueDelegateField = IL2CPP.ResolveICall<Joint.set_breakTorqueDelegate>("UnityEngine.Joint::set_breakTorque");

		// Token: 0x04000258 RID: 600
		private static readonly Joint.get_enableCollisionDelegate get_enableCollisionDelegateField = IL2CPP.ResolveICall<Joint.get_enableCollisionDelegate>("UnityEngine.Joint::get_enableCollision");

		// Token: 0x04000259 RID: 601
		private static readonly Joint.set_enableCollisionDelegate set_enableCollisionDelegateField = IL2CPP.ResolveICall<Joint.set_enableCollisionDelegate>("UnityEngine.Joint::set_enableCollision");

		// Token: 0x0400025A RID: 602
		private static readonly Joint.get_enablePreprocessingDelegate get_enablePreprocessingDelegateField = IL2CPP.ResolveICall<Joint.get_enablePreprocessingDelegate>("UnityEngine.Joint::get_enablePreprocessing");

		// Token: 0x0400025B RID: 603
		private static readonly Joint.set_enablePreprocessingDelegate set_enablePreprocessingDelegateField = IL2CPP.ResolveICall<Joint.set_enablePreprocessingDelegate>("UnityEngine.Joint::set_enablePreprocessing");

		// Token: 0x0400025C RID: 604
		private static readonly Joint.get_massScaleDelegate get_massScaleDelegateField = IL2CPP.ResolveICall<Joint.get_massScaleDelegate>("UnityEngine.Joint::get_massScale");

		// Token: 0x0400025D RID: 605
		private static readonly Joint.set_massScaleDelegate set_massScaleDelegateField = IL2CPP.ResolveICall<Joint.set_massScaleDelegate>("UnityEngine.Joint::set_massScale");

		// Token: 0x0400025E RID: 606
		private static readonly Joint.get_connectedMassScaleDelegate get_connectedMassScaleDelegateField = IL2CPP.ResolveICall<Joint.get_connectedMassScaleDelegate>("UnityEngine.Joint::get_connectedMassScale");

		// Token: 0x0400025F RID: 607
		private static readonly Joint.set_connectedMassScaleDelegate set_connectedMassScaleDelegateField = IL2CPP.ResolveICall<Joint.set_connectedMassScaleDelegate>("UnityEngine.Joint::set_connectedMassScale");

		// Token: 0x04000260 RID: 608
		private static readonly Joint.GetCurrentForcesDelegate GetCurrentForcesDelegateField = IL2CPP.ResolveICall<Joint.GetCurrentForcesDelegate>("UnityEngine.Joint::GetCurrentForces");

		// Token: 0x04000261 RID: 609
		private static readonly Joint.get_axis_InjectedDelegate get_axis_InjectedDelegateField = IL2CPP.ResolveICall<Joint.get_axis_InjectedDelegate>("UnityEngine.Joint::get_axis_Injected");

		// Token: 0x04000262 RID: 610
		private static readonly Joint.set_axis_InjectedDelegate set_axis_InjectedDelegateField = IL2CPP.ResolveICall<Joint.set_axis_InjectedDelegate>("UnityEngine.Joint::set_axis_Injected");

		// Token: 0x04000263 RID: 611
		private static readonly Joint.get_anchor_InjectedDelegate get_anchor_InjectedDelegateField = IL2CPP.ResolveICall<Joint.get_anchor_InjectedDelegate>("UnityEngine.Joint::get_anchor_Injected");

		// Token: 0x04000264 RID: 612
		private static readonly Joint.set_anchor_InjectedDelegate set_anchor_InjectedDelegateField = IL2CPP.ResolveICall<Joint.set_anchor_InjectedDelegate>("UnityEngine.Joint::set_anchor_Injected");

		// Token: 0x04000265 RID: 613
		private static readonly Joint.get_connectedAnchor_InjectedDelegate get_connectedAnchor_InjectedDelegateField = IL2CPP.ResolveICall<Joint.get_connectedAnchor_InjectedDelegate>("UnityEngine.Joint::get_connectedAnchor_Injected");

		// Token: 0x04000266 RID: 614
		private static readonly Joint.set_connectedAnchor_InjectedDelegate set_connectedAnchor_InjectedDelegateField = IL2CPP.ResolveICall<Joint.set_connectedAnchor_InjectedDelegate>("UnityEngine.Joint::set_connectedAnchor_Injected");

		// Token: 0x02000174 RID: 372
		// (Invoke) Token: 0x0600068B RID: 1675
		private delegate IntPtr get_connectedBodyDelegate(IntPtr @this);

		// Token: 0x02000175 RID: 373
		// (Invoke) Token: 0x0600068D RID: 1677
		private delegate void set_connectedBodyDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000176 RID: 374
		// (Invoke) Token: 0x0600068F RID: 1679
		private delegate IntPtr get_connectedArticulationBodyDelegate(IntPtr @this);

		// Token: 0x02000177 RID: 375
		// (Invoke) Token: 0x06000691 RID: 1681
		private delegate void set_connectedArticulationBodyDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000178 RID: 376
		// (Invoke) Token: 0x06000693 RID: 1683
		private delegate bool get_autoConfigureConnectedAnchorDelegate(IntPtr @this);

		// Token: 0x02000179 RID: 377
		// (Invoke) Token: 0x06000695 RID: 1685
		private delegate void set_autoConfigureConnectedAnchorDelegate(IntPtr @this, bool value);

		// Token: 0x0200017A RID: 378
		// (Invoke) Token: 0x06000697 RID: 1687
		private delegate float get_breakForceDelegate(IntPtr @this);

		// Token: 0x0200017B RID: 379
		// (Invoke) Token: 0x06000699 RID: 1689
		private delegate void set_breakForceDelegate(IntPtr @this, float value);

		// Token: 0x0200017C RID: 380
		// (Invoke) Token: 0x0600069B RID: 1691
		private delegate float get_breakTorqueDelegate(IntPtr @this);

		// Token: 0x0200017D RID: 381
		// (Invoke) Token: 0x0600069D RID: 1693
		private delegate void set_breakTorqueDelegate(IntPtr @this, float value);

		// Token: 0x0200017E RID: 382
		// (Invoke) Token: 0x0600069F RID: 1695
		private delegate bool get_enableCollisionDelegate(IntPtr @this);

		// Token: 0x0200017F RID: 383
		// (Invoke) Token: 0x060006A1 RID: 1697
		private delegate void set_enableCollisionDelegate(IntPtr @this, bool value);

		// Token: 0x02000180 RID: 384
		// (Invoke) Token: 0x060006A3 RID: 1699
		private delegate bool get_enablePreprocessingDelegate(IntPtr @this);

		// Token: 0x02000181 RID: 385
		// (Invoke) Token: 0x060006A5 RID: 1701
		private delegate void set_enablePreprocessingDelegate(IntPtr @this, bool value);

		// Token: 0x02000182 RID: 386
		// (Invoke) Token: 0x060006A7 RID: 1703
		private delegate float get_massScaleDelegate(IntPtr @this);

		// Token: 0x02000183 RID: 387
		// (Invoke) Token: 0x060006A9 RID: 1705
		private delegate void set_massScaleDelegate(IntPtr @this, float value);

		// Token: 0x02000184 RID: 388
		// (Invoke) Token: 0x060006AB RID: 1707
		private delegate float get_connectedMassScaleDelegate(IntPtr @this);

		// Token: 0x02000185 RID: 389
		// (Invoke) Token: 0x060006AD RID: 1709
		private delegate void set_connectedMassScaleDelegate(IntPtr @this, float value);

		// Token: 0x02000186 RID: 390
		// (Invoke) Token: 0x060006AF RID: 1711
		private delegate void GetCurrentForcesDelegate(IntPtr @this, IntPtr linearForce, IntPtr angularForce);

		// Token: 0x02000187 RID: 391
		// (Invoke) Token: 0x060006B1 RID: 1713
		private delegate void get_axis_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000188 RID: 392
		// (Invoke) Token: 0x060006B3 RID: 1715
		private delegate void set_axis_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000189 RID: 393
		// (Invoke) Token: 0x060006B5 RID: 1717
		private delegate void get_anchor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200018A RID: 394
		// (Invoke) Token: 0x060006B7 RID: 1719
		private delegate void set_anchor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200018B RID: 395
		// (Invoke) Token: 0x060006B9 RID: 1721
		private delegate void get_connectedAnchor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200018C RID: 396
		// (Invoke) Token: 0x060006BB RID: 1723
		private delegate void set_connectedAnchor_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
