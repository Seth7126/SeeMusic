using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine.AI
{
	// Token: 0x020000BD RID: 189
	public sealed class NavMeshData : Object
	{
		// Token: 0x06000287 RID: 647 RVA: 0x0000463F File Offset: 0x0000283F
		public static void Internal_Create(NavMeshData mono, int agentTypeID)
		{
			NavMeshData.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mono), agentTypeID);
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000289 RID: 649 RVA: 0x000046C0 File Offset: 0x000028C0
		public Bounds sourceBounds
		{
			get
			{
				Bounds bounds;
				this.get_sourceBounds_Injected(out bounds);
				return bounds;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600028A RID: 650 RVA: 0x000046D8 File Offset: 0x000028D8
		// (set) Token: 0x0600028B RID: 651 RVA: 0x000046EE File Offset: 0x000028EE
		public Vector3 position
		{
			get
			{
				Vector3 vector;
				this.get_position_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_position_Injected(ref value);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600028C RID: 652 RVA: 0x000046F8 File Offset: 0x000028F8
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0000470E File Offset: 0x0000290E
		public Quaternion rotation
		{
			get
			{
				Quaternion quaternion;
				this.get_rotation_Injected(out quaternion);
				return quaternion;
			}
			set
			{
				this.set_rotation_Injected(ref value);
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00004718 File Offset: 0x00002918
		public void get_sourceBounds_Injected(out Bounds ret)
		{
			NavMeshData.get_sourceBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000472E File Offset: 0x0000292E
		public void get_position_Injected(out Vector3 ret)
		{
			NavMeshData.get_position_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00004744 File Offset: 0x00002944
		public void set_position_Injected(ref Vector3 value)
		{
			NavMeshData.set_position_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000475A File Offset: 0x0000295A
		public void get_rotation_Injected(out Quaternion ret)
		{
			NavMeshData.get_rotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00004770 File Offset: 0x00002970
		public void set_rotation_Injected(ref Quaternion value)
		{
			NavMeshData.set_rotation_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000103 RID: 259
		private static readonly NavMeshData.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<NavMeshData.Internal_CreateDelegate>("UnityEngine.AI.NavMeshData::Internal_Create");

		// Token: 0x04000104 RID: 260
		private static readonly NavMeshData.get_sourceBounds_InjectedDelegate get_sourceBounds_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshData.get_sourceBounds_InjectedDelegate>("UnityEngine.AI.NavMeshData::get_sourceBounds_Injected");

		// Token: 0x04000105 RID: 261
		private static readonly NavMeshData.get_position_InjectedDelegate get_position_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshData.get_position_InjectedDelegate>("UnityEngine.AI.NavMeshData::get_position_Injected");

		// Token: 0x04000106 RID: 262
		private static readonly NavMeshData.set_position_InjectedDelegate set_position_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshData.set_position_InjectedDelegate>("UnityEngine.AI.NavMeshData::set_position_Injected");

		// Token: 0x04000107 RID: 263
		private static readonly NavMeshData.get_rotation_InjectedDelegate get_rotation_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshData.get_rotation_InjectedDelegate>("UnityEngine.AI.NavMeshData::get_rotation_Injected");

		// Token: 0x04000108 RID: 264
		private static readonly NavMeshData.set_rotation_InjectedDelegate set_rotation_InjectedDelegateField = IL2CPP.ResolveICall<NavMeshData.set_rotation_InjectedDelegate>("UnityEngine.AI.NavMeshData::set_rotation_Injected");

		// Token: 0x020000BE RID: 190
		// (Invoke) Token: 0x06000294 RID: 660
		private delegate void Internal_CreateDelegate(IntPtr mono, int agentTypeID);

		// Token: 0x020000BF RID: 191
		// (Invoke) Token: 0x06000296 RID: 662
		private delegate void get_sourceBounds_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000C0 RID: 192
		// (Invoke) Token: 0x06000298 RID: 664
		private delegate void get_position_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000C1 RID: 193
		// (Invoke) Token: 0x0600029A RID: 666
		private delegate void set_position_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020000C2 RID: 194
		// (Invoke) Token: 0x0600029C RID: 668
		private delegate void get_rotation_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020000C3 RID: 195
		// (Invoke) Token: 0x0600029E RID: 670
		private delegate void set_rotation_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
