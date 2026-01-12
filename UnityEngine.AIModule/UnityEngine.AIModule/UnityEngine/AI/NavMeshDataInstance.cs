using System;

namespace UnityEngine.AI
{
	// Token: 0x020000C4 RID: 196
	public struct NavMeshDataInstance
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00004786 File Offset: 0x00002986
		public bool valid
		{
			get
			{
				return this.id != 0 && NavMesh.IsValidNavMeshDataHandle(this.id);
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000479E File Offset: 0x0000299E
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x000047A6 File Offset: 0x000029A6
		public int id
		{
			get
			{
				return this.<id>k__BackingField;
			}
			set
			{
				this.<id>k__BackingField = value;
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x000047AF File Offset: 0x000029AF
		public void Remove()
		{
			NavMesh.RemoveNavMeshDataInternal(this.id);
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x000047C0 File Offset: 0x000029C0
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x000047E0 File Offset: 0x000029E0
		public Object owner
		{
			get
			{
				return NavMesh.InternalGetOwner(this.id);
			}
			set
			{
				int num = ((value != null) ? value.GetInstanceID() : 0);
				bool flag = !NavMesh.InternalSetOwner(this.id, num);
				if (flag)
				{
					Debug.LogError("Cannot set 'owner' on an invalid NavMeshDataInstance");
				}
			}
		}

		// Token: 0x04000109 RID: 265
		public int <id>k__BackingField;
	}
}
