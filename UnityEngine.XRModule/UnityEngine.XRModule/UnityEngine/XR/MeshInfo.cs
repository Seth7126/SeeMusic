using System;
using Il2CppSystem;

namespace UnityEngine.XR
{
	// Token: 0x02000086 RID: 134
	public struct MeshInfo
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00007B67 File Offset: 0x00005D67
		// (set) Token: 0x06000261 RID: 609 RVA: 0x00007B6F File Offset: 0x00005D6F
		public MeshId MeshId
		{
			get
			{
				return this.<MeshId>k__BackingField;
			}
			set
			{
				this.<MeshId>k__BackingField = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00007B78 File Offset: 0x00005D78
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00007B80 File Offset: 0x00005D80
		public MeshChangeState ChangeState
		{
			get
			{
				return this.<ChangeState>k__BackingField;
			}
			set
			{
				this.<ChangeState>k__BackingField = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00007B89 File Offset: 0x00005D89
		// (set) Token: 0x06000265 RID: 613 RVA: 0x00007B91 File Offset: 0x00005D91
		public int PriorityHint
		{
			get
			{
				return this.<PriorityHint>k__BackingField;
			}
			set
			{
				this.<PriorityHint>k__BackingField = value;
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00007B9C File Offset: 0x00005D9C
		public override bool Equals(Object obj)
		{
			bool flag = !(obj is MeshInfo);
			return !flag && this.Equals((MeshInfo)obj);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00007BD0 File Offset: 0x00005DD0
		public bool Equals(MeshInfo other)
		{
			return this.MeshId.Equals(other.MeshId) && this.ChangeState.Equals(other.ChangeState) && this.PriorityHint.Equals(other.PriorityHint);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00007C34 File Offset: 0x00005E34
		public static bool operator ==(MeshInfo lhs, MeshInfo rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00007C50 File Offset: 0x00005E50
		public static bool operator !=(MeshInfo lhs, MeshInfo rhs)
		{
			return !lhs.Equals(rhs);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00007C70 File Offset: 0x00005E70
		public override int GetHashCode()
		{
			return HashCodeHelper.Combine(this.MeshId.GetHashCode(), ((int)this.ChangeState).GetHashCode(), this.PriorityHint.GetHashCode());
		}

		// Token: 0x0400019D RID: 413
		public MeshId <MeshId>k__BackingField;

		// Token: 0x0400019E RID: 414
		public MeshChangeState <ChangeState>k__BackingField;

		// Token: 0x0400019F RID: 415
		public int <PriorityHint>k__BackingField;
	}
}
