using System;

namespace UnityEngine.AI
{
	// Token: 0x020000C6 RID: 198
	public struct NavMeshLinkInstance
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00004922 File Offset: 0x00002B22
		public bool valid
		{
			get
			{
				return this.id != 0 && NavMesh.IsValidLinkHandle(this.id);
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000493A File Offset: 0x00002B3A
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x00004942 File Offset: 0x00002B42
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

		// Token: 0x060002B6 RID: 694 RVA: 0x0000494B File Offset: 0x00002B4B
		public void Remove()
		{
			NavMesh.RemoveLinkInternal(this.id);
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000495C File Offset: 0x00002B5C
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000497C File Offset: 0x00002B7C
		public Object owner
		{
			get
			{
				return NavMesh.InternalGetLinkOwner(this.id);
			}
			set
			{
				int num = ((value != null) ? value.GetInstanceID() : 0);
				bool flag = !NavMesh.InternalSetLinkOwner(this.id, num);
				if (flag)
				{
					Debug.LogError("Cannot set 'owner' on an invalid NavMeshLinkInstance");
				}
			}
		}

		// Token: 0x04000111 RID: 273
		public int <id>k__BackingField;
	}
}
