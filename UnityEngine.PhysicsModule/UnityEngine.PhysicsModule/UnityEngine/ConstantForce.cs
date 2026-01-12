using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200016A RID: 362
	public class ConstantForce : Behaviour
	{
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0000BA30 File Offset: 0x00009C30
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x0000BA46 File Offset: 0x00009C46
		public Vector3 force
		{
			get
			{
				Vector3 vector;
				this.get_force_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_force_Injected(ref value);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0000BA50 File Offset: 0x00009C50
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x0000BA66 File Offset: 0x00009C66
		public Vector3 relativeForce
		{
			get
			{
				Vector3 vector;
				this.get_relativeForce_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_relativeForce_Injected(ref value);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0000BA70 File Offset: 0x00009C70
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x0000BA86 File Offset: 0x00009C86
		public Vector3 torque
		{
			get
			{
				Vector3 vector;
				this.get_torque_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_torque_Injected(ref value);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0000BA90 File Offset: 0x00009C90
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x0000BAA6 File Offset: 0x00009CA6
		public Vector3 relativeTorque
		{
			get
			{
				Vector3 vector;
				this.get_relativeTorque_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_relativeTorque_Injected(ref value);
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0000BAB0 File Offset: 0x00009CB0
		public void get_force_Injected(out Vector3 ret)
		{
			ConstantForce.get_force_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0000BB4D File Offset: 0x00009D4D
		public void set_force_Injected(ref Vector3 value)
		{
			ConstantForce.set_force_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0000BB63 File Offset: 0x00009D63
		public void get_relativeForce_Injected(out Vector3 ret)
		{
			ConstantForce.get_relativeForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0000BB79 File Offset: 0x00009D79
		public void set_relativeForce_Injected(ref Vector3 value)
		{
			ConstantForce.set_relativeForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0000BB8F File Offset: 0x00009D8F
		public void get_torque_Injected(out Vector3 ret)
		{
			ConstantForce.get_torque_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0000BBA5 File Offset: 0x00009DA5
		public void set_torque_Injected(ref Vector3 value)
		{
			ConstantForce.set_torque_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0000BBBB File Offset: 0x00009DBB
		public void get_relativeTorque_Injected(out Vector3 ret)
		{
			ConstantForce.get_relativeTorque_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0000BBD1 File Offset: 0x00009DD1
		public void set_relativeTorque_Injected(ref Vector3 value)
		{
			ConstantForce.set_relativeTorque_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000246 RID: 582
		private static readonly ConstantForce.get_force_InjectedDelegate get_force_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce.get_force_InjectedDelegate>("UnityEngine.ConstantForce::get_force_Injected");

		// Token: 0x04000247 RID: 583
		private static readonly ConstantForce.set_force_InjectedDelegate set_force_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce.set_force_InjectedDelegate>("UnityEngine.ConstantForce::set_force_Injected");

		// Token: 0x04000248 RID: 584
		private static readonly ConstantForce.get_relativeForce_InjectedDelegate get_relativeForce_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce.get_relativeForce_InjectedDelegate>("UnityEngine.ConstantForce::get_relativeForce_Injected");

		// Token: 0x04000249 RID: 585
		private static readonly ConstantForce.set_relativeForce_InjectedDelegate set_relativeForce_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce.set_relativeForce_InjectedDelegate>("UnityEngine.ConstantForce::set_relativeForce_Injected");

		// Token: 0x0400024A RID: 586
		private static readonly ConstantForce.get_torque_InjectedDelegate get_torque_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce.get_torque_InjectedDelegate>("UnityEngine.ConstantForce::get_torque_Injected");

		// Token: 0x0400024B RID: 587
		private static readonly ConstantForce.set_torque_InjectedDelegate set_torque_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce.set_torque_InjectedDelegate>("UnityEngine.ConstantForce::set_torque_Injected");

		// Token: 0x0400024C RID: 588
		private static readonly ConstantForce.get_relativeTorque_InjectedDelegate get_relativeTorque_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce.get_relativeTorque_InjectedDelegate>("UnityEngine.ConstantForce::get_relativeTorque_Injected");

		// Token: 0x0400024D RID: 589
		private static readonly ConstantForce.set_relativeTorque_InjectedDelegate set_relativeTorque_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce.set_relativeTorque_InjectedDelegate>("UnityEngine.ConstantForce::set_relativeTorque_Injected");

		// Token: 0x0200016B RID: 363
		// (Invoke) Token: 0x06000659 RID: 1625
		private delegate void get_force_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200016C RID: 364
		// (Invoke) Token: 0x0600065B RID: 1627
		private delegate void set_force_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200016D RID: 365
		// (Invoke) Token: 0x0600065D RID: 1629
		private delegate void get_relativeForce_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200016E RID: 366
		// (Invoke) Token: 0x0600065F RID: 1631
		private delegate void set_relativeForce_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200016F RID: 367
		// (Invoke) Token: 0x06000661 RID: 1633
		private delegate void get_torque_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000170 RID: 368
		// (Invoke) Token: 0x06000663 RID: 1635
		private delegate void set_torque_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000171 RID: 369
		// (Invoke) Token: 0x06000665 RID: 1637
		private delegate void get_relativeTorque_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000172 RID: 370
		// (Invoke) Token: 0x06000667 RID: 1639
		private delegate void set_relativeTorque_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
