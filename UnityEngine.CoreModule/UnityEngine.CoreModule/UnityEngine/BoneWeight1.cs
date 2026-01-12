using System;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000BA8 RID: 2984
	[Serializable]
	public struct BoneWeight1
	{
		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x060039D9 RID: 14809 RVA: 0x000B22C0 File Offset: 0x000B04C0
		// (set) Token: 0x060039DA RID: 14810 RVA: 0x000B22D8 File Offset: 0x000B04D8
		public float weight
		{
			get
			{
				return this.m_Weight;
			}
			set
			{
				this.m_Weight = value;
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x060039DB RID: 14811 RVA: 0x000B22E4 File Offset: 0x000B04E4
		// (set) Token: 0x060039DC RID: 14812 RVA: 0x000B22FC File Offset: 0x000B04FC
		public int boneIndex
		{
			get
			{
				return this.m_BoneIndex;
			}
			set
			{
				this.m_BoneIndex = value;
			}
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x000B2308 File Offset: 0x000B0508
		public override bool Equals(Object other)
		{
			return other is BoneWeight1 && this.Equals((BoneWeight1)other);
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x000B2334 File Offset: 0x000B0534
		public bool Equals(BoneWeight1 other)
		{
			return this.boneIndex.Equals(other.boneIndex) && this.weight.Equals(other.weight);
		}

		// Token: 0x060039DF RID: 14815 RVA: 0x000B2378 File Offset: 0x000B0578
		public override int GetHashCode()
		{
			return this.boneIndex.GetHashCode() ^ this.weight.GetHashCode();
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x000B23A8 File Offset: 0x000B05A8
		public static bool operator ==(BoneWeight1 lhs, BoneWeight1 rhs)
		{
			return lhs.boneIndex == rhs.boneIndex && lhs.weight == rhs.weight;
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x000B23E0 File Offset: 0x000B05E0
		public static bool operator !=(BoneWeight1 lhs, BoneWeight1 rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x040025C1 RID: 9665
		public float m_Weight;

		// Token: 0x040025C2 RID: 9666
		public int m_BoneIndex;
	}
}
