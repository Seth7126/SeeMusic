using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200021A RID: 538
	public sealed class PhysicsMaterial2D : Object
	{
		// Token: 0x06000888 RID: 2184 RVA: 0x0000E3DD File Offset: 0x0000C5DD
		public static void Create_Internal(PhysicsMaterial2D scriptMaterial, string name)
		{
			PhysicsMaterial2D.Create_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(scriptMaterial), IL2CPP.ManagedStringToIl2Cpp(name));
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0000E454 File Offset: 0x0000C654
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x0000E466 File Offset: 0x0000C666
		public float bounciness
		{
			get
			{
				return PhysicsMaterial2D.get_bouncinessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PhysicsMaterial2D.set_bouncinessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0000E47C File Offset: 0x0000C67C
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x0000E48E File Offset: 0x0000C68E
		public float friction
		{
			get
			{
				return PhysicsMaterial2D.get_frictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PhysicsMaterial2D.set_frictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x040002C8 RID: 712
		private static readonly PhysicsMaterial2D.Create_InternalDelegate Create_InternalDelegateField = IL2CPP.ResolveICall<PhysicsMaterial2D.Create_InternalDelegate>("UnityEngine.PhysicsMaterial2D::Create_Internal");

		// Token: 0x040002C9 RID: 713
		private static readonly PhysicsMaterial2D.get_bouncinessDelegate get_bouncinessDelegateField = IL2CPP.ResolveICall<PhysicsMaterial2D.get_bouncinessDelegate>("UnityEngine.PhysicsMaterial2D::get_bounciness");

		// Token: 0x040002CA RID: 714
		private static readonly PhysicsMaterial2D.set_bouncinessDelegate set_bouncinessDelegateField = IL2CPP.ResolveICall<PhysicsMaterial2D.set_bouncinessDelegate>("UnityEngine.PhysicsMaterial2D::set_bounciness");

		// Token: 0x040002CB RID: 715
		private static readonly PhysicsMaterial2D.get_frictionDelegate get_frictionDelegateField = IL2CPP.ResolveICall<PhysicsMaterial2D.get_frictionDelegate>("UnityEngine.PhysicsMaterial2D::get_friction");

		// Token: 0x040002CC RID: 716
		private static readonly PhysicsMaterial2D.set_frictionDelegate set_frictionDelegateField = IL2CPP.ResolveICall<PhysicsMaterial2D.set_frictionDelegate>("UnityEngine.PhysicsMaterial2D::set_friction");

		// Token: 0x0200021B RID: 539
		// (Invoke) Token: 0x0600088F RID: 2191
		private delegate void Create_InternalDelegate(IntPtr scriptMaterial, IntPtr name);

		// Token: 0x0200021C RID: 540
		// (Invoke) Token: 0x06000891 RID: 2193
		private delegate float get_bouncinessDelegate(IntPtr @this);

		// Token: 0x0200021D RID: 541
		// (Invoke) Token: 0x06000893 RID: 2195
		private delegate void set_bouncinessDelegate(IntPtr @this, float value);

		// Token: 0x0200021E RID: 542
		// (Invoke) Token: 0x06000895 RID: 2197
		private delegate float get_frictionDelegate(IntPtr @this);

		// Token: 0x0200021F RID: 543
		// (Invoke) Token: 0x06000897 RID: 2199
		private delegate void set_frictionDelegate(IntPtr @this, float value);
	}
}
