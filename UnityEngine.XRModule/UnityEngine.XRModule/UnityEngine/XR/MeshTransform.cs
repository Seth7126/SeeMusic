using System;
using Il2CppSystem;

namespace UnityEngine.XR
{
	// Token: 0x02000087 RID: 135
	public struct MeshTransform
	{
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00007CB2 File Offset: 0x00005EB2
		public MeshId MeshId
		{
			get
			{
				return this.<MeshId>k__BackingField;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00007CBA File Offset: 0x00005EBA
		public ulong Timestamp
		{
			get
			{
				return this.<Timestamp>k__BackingField;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00007CC2 File Offset: 0x00005EC2
		public Vector3 Position
		{
			get
			{
				return this.<Position>k__BackingField;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00007CCA File Offset: 0x00005ECA
		public Quaternion Rotation
		{
			get
			{
				return this.<Rotation>k__BackingField;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00007CD2 File Offset: 0x00005ED2
		public Vector3 Scale
		{
			get
			{
				return this.<Scale>k__BackingField;
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00007CDC File Offset: 0x00005EDC
		public override bool Equals(Object obj)
		{
			bool flag;
			if (obj is MeshTransform)
			{
				MeshTransform meshTransform = (MeshTransform)obj;
				flag = this.Equals(meshTransform);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00007D04 File Offset: 0x00005F04
		public bool Equals(MeshTransform other)
		{
			return this.MeshId.Equals(other.MeshId) && this.Timestamp == other.Timestamp && this.Position.Equals(other.Position) && this.Rotation.Equals(other.Rotation) && this.Scale.Equals(other.Scale);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00007D7D File Offset: 0x00005F7D
		public static bool operator ==(MeshTransform lhs, MeshTransform rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00007D87 File Offset: 0x00005F87
		public static bool operator !=(MeshTransform lhs, MeshTransform rhs)
		{
			return !lhs.Equals(rhs);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00007D94 File Offset: 0x00005F94
		public override int GetHashCode()
		{
			return HashCodeHelper.Combine(this.MeshId.GetHashCode(), this.Timestamp.GetHashCode(), this.Position.GetHashCode(), this.Rotation.GetHashCode(), this.Scale.GetHashCode());
		}

		// Token: 0x040001A0 RID: 416
		public readonly MeshId <MeshId>k__BackingField;

		// Token: 0x040001A1 RID: 417
		public readonly ulong <Timestamp>k__BackingField;

		// Token: 0x040001A2 RID: 418
		public readonly Vector3 <Position>k__BackingField;

		// Token: 0x040001A3 RID: 419
		public readonly Quaternion <Rotation>k__BackingField;

		// Token: 0x040001A4 RID: 420
		public readonly Vector3 <Scale>k__BackingField;
	}
}
