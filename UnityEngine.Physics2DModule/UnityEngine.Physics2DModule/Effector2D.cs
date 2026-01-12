using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020001BF RID: 447
	public class Effector2D : Behaviour
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x0000D7DE File Offset: 0x0000B9DE
		// (set) Token: 0x06000786 RID: 1926 RVA: 0x0000D866 File Offset: 0x0000BA66
		public bool useColliderMask
		{
			get
			{
				return Effector2D.get_useColliderMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Effector2D.set_useColliderMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x0000D87C File Offset: 0x0000BA7C
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x0000D88E File Offset: 0x0000BA8E
		public int colliderMask
		{
			get
			{
				return Effector2D.get_colliderMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Effector2D.set_colliderMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x0000D8A4 File Offset: 0x0000BAA4
		public bool requiresCollider
		{
			get
			{
				return Effector2D.get_requiresColliderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0000D8B6 File Offset: 0x0000BAB6
		public bool designedForTrigger
		{
			get
			{
				return Effector2D.get_designedForTriggerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0000D8C8 File Offset: 0x0000BAC8
		public bool designedForNonTrigger
		{
			get
			{
				return Effector2D.get_designedForNonTriggerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x04000275 RID: 629
		private static readonly Effector2D.get_useColliderMaskDelegate get_useColliderMaskDelegateField = IL2CPP.ResolveICall<Effector2D.get_useColliderMaskDelegate>("UnityEngine.Effector2D::get_useColliderMask");

		// Token: 0x04000276 RID: 630
		private static readonly Effector2D.set_useColliderMaskDelegate set_useColliderMaskDelegateField = IL2CPP.ResolveICall<Effector2D.set_useColliderMaskDelegate>("UnityEngine.Effector2D::set_useColliderMask");

		// Token: 0x04000277 RID: 631
		private static readonly Effector2D.get_colliderMaskDelegate get_colliderMaskDelegateField = IL2CPP.ResolveICall<Effector2D.get_colliderMaskDelegate>("UnityEngine.Effector2D::get_colliderMask");

		// Token: 0x04000278 RID: 632
		private static readonly Effector2D.set_colliderMaskDelegate set_colliderMaskDelegateField = IL2CPP.ResolveICall<Effector2D.set_colliderMaskDelegate>("UnityEngine.Effector2D::set_colliderMask");

		// Token: 0x04000279 RID: 633
		private static readonly Effector2D.get_requiresColliderDelegate get_requiresColliderDelegateField = IL2CPP.ResolveICall<Effector2D.get_requiresColliderDelegate>("UnityEngine.Effector2D::get_requiresCollider");

		// Token: 0x0400027A RID: 634
		private static readonly Effector2D.get_designedForTriggerDelegate get_designedForTriggerDelegateField = IL2CPP.ResolveICall<Effector2D.get_designedForTriggerDelegate>("UnityEngine.Effector2D::get_designedForTrigger");

		// Token: 0x0400027B RID: 635
		private static readonly Effector2D.get_designedForNonTriggerDelegate get_designedForNonTriggerDelegateField = IL2CPP.ResolveICall<Effector2D.get_designedForNonTriggerDelegate>("UnityEngine.Effector2D::get_designedForNonTrigger");

		// Token: 0x020001C0 RID: 448
		// (Invoke) Token: 0x0600078D RID: 1933
		private delegate bool get_useColliderMaskDelegate(IntPtr @this);

		// Token: 0x020001C1 RID: 449
		// (Invoke) Token: 0x0600078F RID: 1935
		private delegate void set_useColliderMaskDelegate(IntPtr @this, bool value);

		// Token: 0x020001C2 RID: 450
		// (Invoke) Token: 0x06000791 RID: 1937
		private delegate int get_colliderMaskDelegate(IntPtr @this);

		// Token: 0x020001C3 RID: 451
		// (Invoke) Token: 0x06000793 RID: 1939
		private delegate void set_colliderMaskDelegate(IntPtr @this, int value);

		// Token: 0x020001C4 RID: 452
		// (Invoke) Token: 0x06000795 RID: 1941
		private delegate bool get_requiresColliderDelegate(IntPtr @this);

		// Token: 0x020001C5 RID: 453
		// (Invoke) Token: 0x06000797 RID: 1943
		private delegate bool get_designedForTriggerDelegate(IntPtr @this);

		// Token: 0x020001C6 RID: 454
		// (Invoke) Token: 0x06000799 RID: 1945
		private delegate bool get_designedForNonTriggerDelegate(IntPtr @this);
	}
}
