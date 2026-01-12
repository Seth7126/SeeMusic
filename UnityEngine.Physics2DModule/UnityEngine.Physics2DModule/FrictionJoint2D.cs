using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200016D RID: 365
	public sealed class FrictionJoint2D : AnchoredJoint2D
	{
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x0000CBF1 File Offset: 0x0000ADF1
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x0000CC41 File Offset: 0x0000AE41
		public float maxForce
		{
			get
			{
				return FrictionJoint2D.get_maxForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				FrictionJoint2D.set_maxForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0000CC57 File Offset: 0x0000AE57
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0000CC69 File Offset: 0x0000AE69
		public float maxTorque
		{
			get
			{
				return FrictionJoint2D.get_maxTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				FrictionJoint2D.set_maxTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0400022A RID: 554
		private static readonly FrictionJoint2D.get_maxForceDelegate get_maxForceDelegateField = IL2CPP.ResolveICall<FrictionJoint2D.get_maxForceDelegate>("UnityEngine.FrictionJoint2D::get_maxForce");

		// Token: 0x0400022B RID: 555
		private static readonly FrictionJoint2D.set_maxForceDelegate set_maxForceDelegateField = IL2CPP.ResolveICall<FrictionJoint2D.set_maxForceDelegate>("UnityEngine.FrictionJoint2D::set_maxForce");

		// Token: 0x0400022C RID: 556
		private static readonly FrictionJoint2D.get_maxTorqueDelegate get_maxTorqueDelegateField = IL2CPP.ResolveICall<FrictionJoint2D.get_maxTorqueDelegate>("UnityEngine.FrictionJoint2D::get_maxTorque");

		// Token: 0x0400022D RID: 557
		private static readonly FrictionJoint2D.set_maxTorqueDelegate set_maxTorqueDelegateField = IL2CPP.ResolveICall<FrictionJoint2D.set_maxTorqueDelegate>("UnityEngine.FrictionJoint2D::set_maxTorque");

		// Token: 0x0200016E RID: 366
		// (Invoke) Token: 0x0600068F RID: 1679
		private delegate float get_maxForceDelegate(IntPtr @this);

		// Token: 0x0200016F RID: 367
		// (Invoke) Token: 0x06000691 RID: 1681
		private delegate void set_maxForceDelegate(IntPtr @this, float value);

		// Token: 0x02000170 RID: 368
		// (Invoke) Token: 0x06000693 RID: 1683
		private delegate float get_maxTorqueDelegate(IntPtr @this);

		// Token: 0x02000171 RID: 369
		// (Invoke) Token: 0x06000695 RID: 1685
		private delegate void set_maxTorqueDelegate(IntPtr @this, float value);
	}
}
