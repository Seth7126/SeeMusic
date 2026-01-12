using System;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000BE6 RID: 3046
	public struct SnapAxisFilter
	{
		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06003ABE RID: 15038 RVA: 0x000B3294 File Offset: 0x000B1494
		public float x
		{
			get
			{
				return ((this.m_Mask & SnapAxis.X) == SnapAxis.X) ? 1f : 0f;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06003ABF RID: 15039 RVA: 0x000B32C0 File Offset: 0x000B14C0
		public float y
		{
			get
			{
				return ((this.m_Mask & SnapAxis.Y) == SnapAxis.Y) ? 1f : 0f;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06003AC0 RID: 15040 RVA: 0x000B32EC File Offset: 0x000B14EC
		public float z
		{
			get
			{
				return ((this.m_Mask & SnapAxis.Z) == SnapAxis.Z) ? 1f : 0f;
			}
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x000B3318 File Offset: 0x000B1518
		public override string ToString()
		{
			return string.Format("{{{0}, {1}, {2}}}", this.x, this.y, this.z);
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06003AC2 RID: 15042 RVA: 0x000B3358 File Offset: 0x000B1558
		public int active
		{
			get
			{
				int num = 0;
				bool flag = (this.m_Mask & SnapAxis.X) > SnapAxis.None;
				if (flag)
				{
					num++;
				}
				bool flag2 = (this.m_Mask & SnapAxis.Y) > SnapAxis.None;
				if (flag2)
				{
					num++;
				}
				bool flag3 = (this.m_Mask & SnapAxis.Z) > SnapAxis.None;
				if (flag3)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x06003AC3 RID: 15043 RVA: 0x000B33A8 File Offset: 0x000B15A8
		public static implicit operator Vector3(SnapAxisFilter mask)
		{
			return new Vector3(mask.x, mask.y, mask.z);
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x000B33D4 File Offset: 0x000B15D4
		public static explicit operator SnapAxisFilter(Vector3 v)
		{
			return new SnapAxisFilter(v);
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x000B33EC File Offset: 0x000B15EC
		public static explicit operator SnapAxis(SnapAxisFilter mask)
		{
			return mask.m_Mask;
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x000B3404 File Offset: 0x000B1604
		public static SnapAxisFilter operator |(SnapAxisFilter left, SnapAxisFilter right)
		{
			return new SnapAxisFilter(left.m_Mask | right.m_Mask);
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x000B3428 File Offset: 0x000B1628
		public static SnapAxisFilter operator &(SnapAxisFilter left, SnapAxisFilter right)
		{
			return new SnapAxisFilter(left.m_Mask & right.m_Mask);
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x000B344C File Offset: 0x000B164C
		public static SnapAxisFilter operator ^(SnapAxisFilter left, SnapAxisFilter right)
		{
			return new SnapAxisFilter(left.m_Mask ^ right.m_Mask);
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x000B3470 File Offset: 0x000B1670
		public static SnapAxisFilter operator ~(SnapAxisFilter left)
		{
			return new SnapAxisFilter(~left.m_Mask);
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x000B3490 File Offset: 0x000B1690
		public static Vector3 operator *(SnapAxisFilter mask, float value)
		{
			return new Vector3(mask.x * value, mask.y * value, mask.z * value);
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x000B34C4 File Offset: 0x000B16C4
		public static Vector3 operator *(SnapAxisFilter mask, Vector3 right)
		{
			return new Vector3(mask.x * right.x, mask.y * right.y, mask.z * right.z);
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x000B3508 File Offset: 0x000B1708
		public static Vector3 operator *(Quaternion rotation, SnapAxisFilter mask)
		{
			int active = mask.active;
			bool flag = active > 2;
			Vector3 vector;
			if (flag)
			{
				vector = mask;
			}
			else
			{
				Vector3 vector2 = rotation * mask;
				vector2 = new Vector3(Mathf.Abs(vector2.x), Mathf.Abs(vector2.y), Mathf.Abs(vector2.z));
				bool flag2 = active > 1;
				if (flag2)
				{
					vector = new Vector3((float)((vector2.x > vector2.y || vector2.x > vector2.z) ? 1 : 0), (float)((vector2.y > vector2.x || vector2.y > vector2.z) ? 1 : 0), (float)((vector2.z > vector2.x || vector2.z > vector2.y) ? 1 : 0));
				}
				else
				{
					vector = new Vector3((float)((vector2.x > vector2.y && vector2.x > vector2.z) ? 1 : 0), (float)((vector2.y > vector2.z && vector2.y > vector2.x) ? 1 : 0), (float)((vector2.z > vector2.x && vector2.z > vector2.y) ? 1 : 0));
				}
			}
			return vector;
		}

		// Token: 0x06003ACD RID: 15053 RVA: 0x000B364C File Offset: 0x000B184C
		public static bool operator ==(SnapAxisFilter left, SnapAxisFilter right)
		{
			return left.m_Mask == right.m_Mask;
		}

		// Token: 0x06003ACE RID: 15054 RVA: 0x000B366C File Offset: 0x000B186C
		public static bool operator !=(SnapAxisFilter left, SnapAxisFilter right)
		{
			return !(left == right);
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06003ACF RID: 15055 RVA: 0x000B3688 File Offset: 0x000B1888
		// (set) Token: 0x06003AD0 RID: 15056 RVA: 0x000B36C4 File Offset: 0x000B18C4
		public float Item
		{
			get
			{
				bool flag = i < 0 || i > 2;
				if (flag)
				{
					throw new IndexOutOfRangeException();
				}
				return (float)(SnapAxis.X & (this.m_Mask >> (i & 31))) * 1f;
			}
			set
			{
				bool flag = i < 0 || i > 2;
				if (flag)
				{
					throw new IndexOutOfRangeException();
				}
				this.m_Mask &= (SnapAxis)(~(SnapAxis)(1 << i));
				this.m_Mask |= (SnapAxis)(((value > 0f) ? 1 : 0) << (i & 31));
			}
		}

		// Token: 0x06003AD1 RID: 15057 RVA: 0x000B371C File Offset: 0x000B191C
		public bool Equals(SnapAxisFilter other)
		{
			return this.m_Mask == other.m_Mask;
		}

		// Token: 0x06003AD2 RID: 15058 RVA: 0x000B373C File Offset: 0x000B193C
		public override bool Equals(Object obj)
		{
			bool flag = obj == null;
			return !flag && obj is SnapAxisFilter && this.Equals((SnapAxisFilter)obj);
		}

		// Token: 0x06003AD3 RID: 15059 RVA: 0x000B3774 File Offset: 0x000B1974
		public override int GetHashCode()
		{
			return this.m_Mask.GetHashCode();
		}

		// Token: 0x04002606 RID: 9734
		public const SnapAxis X = SnapAxis.X;

		// Token: 0x04002607 RID: 9735
		public const SnapAxis Y = SnapAxis.Y;

		// Token: 0x04002608 RID: 9736
		public const SnapAxis Z = SnapAxis.Z;

		// Token: 0x04002609 RID: 9737
		public SnapAxis m_Mask;
	}
}
