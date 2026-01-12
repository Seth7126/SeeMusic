using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000152 RID: 338
	public class CharacterJoint : Joint
	{
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0000B534 File Offset: 0x00009734
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x0000B54A File Offset: 0x0000974A
		public Vector3 swingAxis
		{
			get
			{
				Vector3 vector;
				this.get_swingAxis_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_swingAxis_Injected(ref value);
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0000B554 File Offset: 0x00009754
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x0000B56A File Offset: 0x0000976A
		public SoftJointLimitSpring twistLimitSpring
		{
			get
			{
				SoftJointLimitSpring softJointLimitSpring;
				this.get_twistLimitSpring_Injected(out softJointLimitSpring);
				return softJointLimitSpring;
			}
			set
			{
				this.set_twistLimitSpring_Injected(ref value);
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0000B574 File Offset: 0x00009774
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x0000B58A File Offset: 0x0000978A
		public SoftJointLimitSpring swingLimitSpring
		{
			get
			{
				SoftJointLimitSpring softJointLimitSpring;
				this.get_swingLimitSpring_Injected(out softJointLimitSpring);
				return softJointLimitSpring;
			}
			set
			{
				this.set_swingLimitSpring_Injected(ref value);
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0000B594 File Offset: 0x00009794
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x0000B5AA File Offset: 0x000097AA
		public SoftJointLimit lowTwistLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_lowTwistLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_lowTwistLimit_Injected(ref value);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0000B5B4 File Offset: 0x000097B4
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x0000B5CA File Offset: 0x000097CA
		public SoftJointLimit highTwistLimit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_highTwistLimit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_highTwistLimit_Injected(ref value);
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0000B5D4 File Offset: 0x000097D4
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x0000B5EA File Offset: 0x000097EA
		public SoftJointLimit swing1Limit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_swing1Limit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_swing1Limit_Injected(ref value);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0000B5F4 File Offset: 0x000097F4
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x0000B60A File Offset: 0x0000980A
		public SoftJointLimit swing2Limit
		{
			get
			{
				SoftJointLimit softJointLimit;
				this.get_swing2Limit_Injected(out softJointLimit);
				return softJointLimit;
			}
			set
			{
				this.set_swing2Limit_Injected(ref value);
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0000B614 File Offset: 0x00009814
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0000B761 File Offset: 0x00009961
		public bool enableProjection
		{
			get
			{
				return CharacterJoint.get_enableProjectionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterJoint.set_enableProjectionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0000B777 File Offset: 0x00009977
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0000B789 File Offset: 0x00009989
		public float projectionDistance
		{
			get
			{
				return CharacterJoint.get_projectionDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterJoint.set_projectionDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0000B79F File Offset: 0x0000999F
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x0000B7B1 File Offset: 0x000099B1
		public float projectionAngle
		{
			get
			{
				return CharacterJoint.get_projectionAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CharacterJoint.set_projectionAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0000B7C7 File Offset: 0x000099C7
		public void get_swingAxis_Injected(out Vector3 ret)
		{
			CharacterJoint.get_swingAxis_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0000B7DD File Offset: 0x000099DD
		public void set_swingAxis_Injected(ref Vector3 value)
		{
			CharacterJoint.set_swingAxis_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0000B7F3 File Offset: 0x000099F3
		public void get_twistLimitSpring_Injected(out SoftJointLimitSpring ret)
		{
			CharacterJoint.get_twistLimitSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0000B809 File Offset: 0x00009A09
		public void set_twistLimitSpring_Injected(ref SoftJointLimitSpring value)
		{
			CharacterJoint.set_twistLimitSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0000B81F File Offset: 0x00009A1F
		public void get_swingLimitSpring_Injected(out SoftJointLimitSpring ret)
		{
			CharacterJoint.get_swingLimitSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0000B835 File Offset: 0x00009A35
		public void set_swingLimitSpring_Injected(ref SoftJointLimitSpring value)
		{
			CharacterJoint.set_swingLimitSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0000B84B File Offset: 0x00009A4B
		public void get_lowTwistLimit_Injected(out SoftJointLimit ret)
		{
			CharacterJoint.get_lowTwistLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0000B861 File Offset: 0x00009A61
		public void set_lowTwistLimit_Injected(ref SoftJointLimit value)
		{
			CharacterJoint.set_lowTwistLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0000B877 File Offset: 0x00009A77
		public void get_highTwistLimit_Injected(out SoftJointLimit ret)
		{
			CharacterJoint.get_highTwistLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0000B88D File Offset: 0x00009A8D
		public void set_highTwistLimit_Injected(ref SoftJointLimit value)
		{
			CharacterJoint.set_highTwistLimit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0000B8A3 File Offset: 0x00009AA3
		public void get_swing1Limit_Injected(out SoftJointLimit ret)
		{
			CharacterJoint.get_swing1Limit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0000B8B9 File Offset: 0x00009AB9
		public void set_swing1Limit_Injected(ref SoftJointLimit value)
		{
			CharacterJoint.set_swing1Limit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0000B8CF File Offset: 0x00009ACF
		public void get_swing2Limit_Injected(out SoftJointLimit ret)
		{
			CharacterJoint.get_swing2Limit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0000B8E5 File Offset: 0x00009AE5
		public void set_swing2Limit_Injected(ref SoftJointLimit value)
		{
			CharacterJoint.set_swing2Limit_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000227 RID: 551
		private static readonly CharacterJoint.get_enableProjectionDelegate get_enableProjectionDelegateField = IL2CPP.ResolveICall<CharacterJoint.get_enableProjectionDelegate>("UnityEngine.CharacterJoint::get_enableProjection");

		// Token: 0x04000228 RID: 552
		private static readonly CharacterJoint.set_enableProjectionDelegate set_enableProjectionDelegateField = IL2CPP.ResolveICall<CharacterJoint.set_enableProjectionDelegate>("UnityEngine.CharacterJoint::set_enableProjection");

		// Token: 0x04000229 RID: 553
		private static readonly CharacterJoint.get_projectionDistanceDelegate get_projectionDistanceDelegateField = IL2CPP.ResolveICall<CharacterJoint.get_projectionDistanceDelegate>("UnityEngine.CharacterJoint::get_projectionDistance");

		// Token: 0x0400022A RID: 554
		private static readonly CharacterJoint.set_projectionDistanceDelegate set_projectionDistanceDelegateField = IL2CPP.ResolveICall<CharacterJoint.set_projectionDistanceDelegate>("UnityEngine.CharacterJoint::set_projectionDistance");

		// Token: 0x0400022B RID: 555
		private static readonly CharacterJoint.get_projectionAngleDelegate get_projectionAngleDelegateField = IL2CPP.ResolveICall<CharacterJoint.get_projectionAngleDelegate>("UnityEngine.CharacterJoint::get_projectionAngle");

		// Token: 0x0400022C RID: 556
		private static readonly CharacterJoint.set_projectionAngleDelegate set_projectionAngleDelegateField = IL2CPP.ResolveICall<CharacterJoint.set_projectionAngleDelegate>("UnityEngine.CharacterJoint::set_projectionAngle");

		// Token: 0x0400022D RID: 557
		private static readonly CharacterJoint.get_swingAxis_InjectedDelegate get_swingAxis_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.get_swingAxis_InjectedDelegate>("UnityEngine.CharacterJoint::get_swingAxis_Injected");

		// Token: 0x0400022E RID: 558
		private static readonly CharacterJoint.set_swingAxis_InjectedDelegate set_swingAxis_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.set_swingAxis_InjectedDelegate>("UnityEngine.CharacterJoint::set_swingAxis_Injected");

		// Token: 0x0400022F RID: 559
		private static readonly CharacterJoint.get_twistLimitSpring_InjectedDelegate get_twistLimitSpring_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.get_twistLimitSpring_InjectedDelegate>("UnityEngine.CharacterJoint::get_twistLimitSpring_Injected");

		// Token: 0x04000230 RID: 560
		private static readonly CharacterJoint.set_twistLimitSpring_InjectedDelegate set_twistLimitSpring_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.set_twistLimitSpring_InjectedDelegate>("UnityEngine.CharacterJoint::set_twistLimitSpring_Injected");

		// Token: 0x04000231 RID: 561
		private static readonly CharacterJoint.get_swingLimitSpring_InjectedDelegate get_swingLimitSpring_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.get_swingLimitSpring_InjectedDelegate>("UnityEngine.CharacterJoint::get_swingLimitSpring_Injected");

		// Token: 0x04000232 RID: 562
		private static readonly CharacterJoint.set_swingLimitSpring_InjectedDelegate set_swingLimitSpring_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.set_swingLimitSpring_InjectedDelegate>("UnityEngine.CharacterJoint::set_swingLimitSpring_Injected");

		// Token: 0x04000233 RID: 563
		private static readonly CharacterJoint.get_lowTwistLimit_InjectedDelegate get_lowTwistLimit_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.get_lowTwistLimit_InjectedDelegate>("UnityEngine.CharacterJoint::get_lowTwistLimit_Injected");

		// Token: 0x04000234 RID: 564
		private static readonly CharacterJoint.set_lowTwistLimit_InjectedDelegate set_lowTwistLimit_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.set_lowTwistLimit_InjectedDelegate>("UnityEngine.CharacterJoint::set_lowTwistLimit_Injected");

		// Token: 0x04000235 RID: 565
		private static readonly CharacterJoint.get_highTwistLimit_InjectedDelegate get_highTwistLimit_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.get_highTwistLimit_InjectedDelegate>("UnityEngine.CharacterJoint::get_highTwistLimit_Injected");

		// Token: 0x04000236 RID: 566
		private static readonly CharacterJoint.set_highTwistLimit_InjectedDelegate set_highTwistLimit_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.set_highTwistLimit_InjectedDelegate>("UnityEngine.CharacterJoint::set_highTwistLimit_Injected");

		// Token: 0x04000237 RID: 567
		private static readonly CharacterJoint.get_swing1Limit_InjectedDelegate get_swing1Limit_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.get_swing1Limit_InjectedDelegate>("UnityEngine.CharacterJoint::get_swing1Limit_Injected");

		// Token: 0x04000238 RID: 568
		private static readonly CharacterJoint.set_swing1Limit_InjectedDelegate set_swing1Limit_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.set_swing1Limit_InjectedDelegate>("UnityEngine.CharacterJoint::set_swing1Limit_Injected");

		// Token: 0x04000239 RID: 569
		private static readonly CharacterJoint.get_swing2Limit_InjectedDelegate get_swing2Limit_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.get_swing2Limit_InjectedDelegate>("UnityEngine.CharacterJoint::get_swing2Limit_Injected");

		// Token: 0x0400023A RID: 570
		private static readonly CharacterJoint.set_swing2Limit_InjectedDelegate set_swing2Limit_InjectedDelegateField = IL2CPP.ResolveICall<CharacterJoint.set_swing2Limit_InjectedDelegate>("UnityEngine.CharacterJoint::set_swing2Limit_Injected");

		// Token: 0x02000153 RID: 339
		// (Invoke) Token: 0x0600060C RID: 1548
		private delegate bool get_enableProjectionDelegate(IntPtr @this);

		// Token: 0x02000154 RID: 340
		// (Invoke) Token: 0x0600060E RID: 1550
		private delegate void set_enableProjectionDelegate(IntPtr @this, bool value);

		// Token: 0x02000155 RID: 341
		// (Invoke) Token: 0x06000610 RID: 1552
		private delegate float get_projectionDistanceDelegate(IntPtr @this);

		// Token: 0x02000156 RID: 342
		// (Invoke) Token: 0x06000612 RID: 1554
		private delegate void set_projectionDistanceDelegate(IntPtr @this, float value);

		// Token: 0x02000157 RID: 343
		// (Invoke) Token: 0x06000614 RID: 1556
		private delegate float get_projectionAngleDelegate(IntPtr @this);

		// Token: 0x02000158 RID: 344
		// (Invoke) Token: 0x06000616 RID: 1558
		private delegate void set_projectionAngleDelegate(IntPtr @this, float value);

		// Token: 0x02000159 RID: 345
		// (Invoke) Token: 0x06000618 RID: 1560
		private delegate void get_swingAxis_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200015A RID: 346
		// (Invoke) Token: 0x0600061A RID: 1562
		private delegate void set_swingAxis_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200015B RID: 347
		// (Invoke) Token: 0x0600061C RID: 1564
		private delegate void get_twistLimitSpring_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200015C RID: 348
		// (Invoke) Token: 0x0600061E RID: 1566
		private delegate void set_twistLimitSpring_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200015D RID: 349
		// (Invoke) Token: 0x06000620 RID: 1568
		private delegate void get_swingLimitSpring_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200015E RID: 350
		// (Invoke) Token: 0x06000622 RID: 1570
		private delegate void set_swingLimitSpring_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200015F RID: 351
		// (Invoke) Token: 0x06000624 RID: 1572
		private delegate void get_lowTwistLimit_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000160 RID: 352
		// (Invoke) Token: 0x06000626 RID: 1574
		private delegate void set_lowTwistLimit_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000161 RID: 353
		// (Invoke) Token: 0x06000628 RID: 1576
		private delegate void get_highTwistLimit_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000162 RID: 354
		// (Invoke) Token: 0x0600062A RID: 1578
		private delegate void set_highTwistLimit_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000163 RID: 355
		// (Invoke) Token: 0x0600062C RID: 1580
		private delegate void get_swing1Limit_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000164 RID: 356
		// (Invoke) Token: 0x0600062E RID: 1582
		private delegate void set_swing1Limit_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000165 RID: 357
		// (Invoke) Token: 0x06000630 RID: 1584
		private delegate void get_swing2Limit_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000166 RID: 358
		// (Invoke) Token: 0x06000632 RID: 1586
		private delegate void set_swing2Limit_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
