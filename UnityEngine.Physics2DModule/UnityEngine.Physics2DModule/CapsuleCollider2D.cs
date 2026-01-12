using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000145 RID: 325
	public sealed class CapsuleCollider2D : Collider2D
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0000C5B8 File Offset: 0x0000A7B8
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x0000C5CE File Offset: 0x0000A7CE
		public Vector2 size
		{
			get
			{
				Vector2 vector;
				this.get_size_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_size_Injected(ref value);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0000C5D8 File Offset: 0x0000A7D8
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0000C628 File Offset: 0x0000A828
		public CapsuleDirection2D direction
		{
			get
			{
				return CapsuleCollider2D.get_directionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CapsuleCollider2D.set_directionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0000C63E File Offset: 0x0000A83E
		public void get_size_Injected(out Vector2 ret)
		{
			CapsuleCollider2D.get_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0000C654 File Offset: 0x0000A854
		public void set_size_Injected(ref Vector2 value)
		{
			CapsuleCollider2D.set_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000202 RID: 514
		private static readonly CapsuleCollider2D.get_directionDelegate get_directionDelegateField = IL2CPP.ResolveICall<CapsuleCollider2D.get_directionDelegate>("UnityEngine.CapsuleCollider2D::get_direction");

		// Token: 0x04000203 RID: 515
		private static readonly CapsuleCollider2D.set_directionDelegate set_directionDelegateField = IL2CPP.ResolveICall<CapsuleCollider2D.set_directionDelegate>("UnityEngine.CapsuleCollider2D::set_direction");

		// Token: 0x04000204 RID: 516
		private static readonly CapsuleCollider2D.get_size_InjectedDelegate get_size_InjectedDelegateField = IL2CPP.ResolveICall<CapsuleCollider2D.get_size_InjectedDelegate>("UnityEngine.CapsuleCollider2D::get_size_Injected");

		// Token: 0x04000205 RID: 517
		private static readonly CapsuleCollider2D.set_size_InjectedDelegate set_size_InjectedDelegateField = IL2CPP.ResolveICall<CapsuleCollider2D.set_size_InjectedDelegate>("UnityEngine.CapsuleCollider2D::set_size_Injected");

		// Token: 0x02000146 RID: 326
		// (Invoke) Token: 0x06000622 RID: 1570
		private delegate CapsuleDirection2D get_directionDelegate(IntPtr @this);

		// Token: 0x02000147 RID: 327
		// (Invoke) Token: 0x06000624 RID: 1572
		private delegate void set_directionDelegate(IntPtr @this, CapsuleDirection2D value);

		// Token: 0x02000148 RID: 328
		// (Invoke) Token: 0x06000626 RID: 1574
		private delegate void get_size_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000149 RID: 329
		// (Invoke) Token: 0x06000628 RID: 1576
		private delegate void set_size_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
