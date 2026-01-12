using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000213 RID: 531
	public sealed class ConstantForce2D : PhysicsUpdateBehaviour2D
	{
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x0000E2B4 File Offset: 0x0000C4B4
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x0000E2CA File Offset: 0x0000C4CA
		public Vector2 force
		{
			get
			{
				Vector2 vector;
				this.get_force_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_force_Injected(ref value);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x0000E2D4 File Offset: 0x0000C4D4
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x0000E2EA File Offset: 0x0000C4EA
		public Vector2 relativeForce
		{
			get
			{
				Vector2 vector;
				this.get_relativeForce_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_relativeForce_Injected(ref value);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x0000E2F4 File Offset: 0x0000C4F4
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x0000E36F File Offset: 0x0000C56F
		public float torque
		{
			get
			{
				return ConstantForce2D.get_torqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ConstantForce2D.set_torqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0000E385 File Offset: 0x0000C585
		public void get_force_Injected(out Vector2 ret)
		{
			ConstantForce2D.get_force_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0000E39B File Offset: 0x0000C59B
		public void set_force_Injected(ref Vector2 value)
		{
			ConstantForce2D.set_force_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0000E3B1 File Offset: 0x0000C5B1
		public void get_relativeForce_Injected(out Vector2 ret)
		{
			ConstantForce2D.get_relativeForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0000E3C7 File Offset: 0x0000C5C7
		public void set_relativeForce_Injected(ref Vector2 value)
		{
			ConstantForce2D.set_relativeForce_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x040002C2 RID: 706
		private static readonly ConstantForce2D.get_torqueDelegate get_torqueDelegateField = IL2CPP.ResolveICall<ConstantForce2D.get_torqueDelegate>("UnityEngine.ConstantForce2D::get_torque");

		// Token: 0x040002C3 RID: 707
		private static readonly ConstantForce2D.set_torqueDelegate set_torqueDelegateField = IL2CPP.ResolveICall<ConstantForce2D.set_torqueDelegate>("UnityEngine.ConstantForce2D::set_torque");

		// Token: 0x040002C4 RID: 708
		private static readonly ConstantForce2D.get_force_InjectedDelegate get_force_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce2D.get_force_InjectedDelegate>("UnityEngine.ConstantForce2D::get_force_Injected");

		// Token: 0x040002C5 RID: 709
		private static readonly ConstantForce2D.set_force_InjectedDelegate set_force_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce2D.set_force_InjectedDelegate>("UnityEngine.ConstantForce2D::set_force_Injected");

		// Token: 0x040002C6 RID: 710
		private static readonly ConstantForce2D.get_relativeForce_InjectedDelegate get_relativeForce_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce2D.get_relativeForce_InjectedDelegate>("UnityEngine.ConstantForce2D::get_relativeForce_Injected");

		// Token: 0x040002C7 RID: 711
		private static readonly ConstantForce2D.set_relativeForce_InjectedDelegate set_relativeForce_InjectedDelegateField = IL2CPP.ResolveICall<ConstantForce2D.set_relativeForce_InjectedDelegate>("UnityEngine.ConstantForce2D::set_relativeForce_Injected");

		// Token: 0x02000214 RID: 532
		// (Invoke) Token: 0x0600087D RID: 2173
		private delegate float get_torqueDelegate(IntPtr @this);

		// Token: 0x02000215 RID: 533
		// (Invoke) Token: 0x0600087F RID: 2175
		private delegate void set_torqueDelegate(IntPtr @this, float value);

		// Token: 0x02000216 RID: 534
		// (Invoke) Token: 0x06000881 RID: 2177
		private delegate void get_force_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000217 RID: 535
		// (Invoke) Token: 0x06000883 RID: 2179
		private delegate void set_force_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000218 RID: 536
		// (Invoke) Token: 0x06000885 RID: 2181
		private delegate void get_relativeForce_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000219 RID: 537
		// (Invoke) Token: 0x06000887 RID: 2183
		private delegate void set_relativeForce_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
