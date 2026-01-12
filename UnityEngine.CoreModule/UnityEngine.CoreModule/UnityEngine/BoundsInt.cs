using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Globalization;

namespace UnityEngine
{
	// Token: 0x02000BE8 RID: 3048
	public struct BoundsInt
	{
		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06003ADC RID: 15068 RVA: 0x000B38B0 File Offset: 0x000B1AB0
		// (set) Token: 0x06003ADD RID: 15069 RVA: 0x000B38CD File Offset: 0x000B1ACD
		public int x
		{
			get
			{
				return this.m_Position.x;
			}
			set
			{
				this.m_Position.x = value;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06003ADE RID: 15070 RVA: 0x000B38E0 File Offset: 0x000B1AE0
		// (set) Token: 0x06003ADF RID: 15071 RVA: 0x000B38FD File Offset: 0x000B1AFD
		public int y
		{
			get
			{
				return this.m_Position.y;
			}
			set
			{
				this.m_Position.y = value;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06003AE0 RID: 15072 RVA: 0x000B3910 File Offset: 0x000B1B10
		// (set) Token: 0x06003AE1 RID: 15073 RVA: 0x000B392D File Offset: 0x000B1B2D
		public int z
		{
			get
			{
				return this.m_Position.z;
			}
			set
			{
				this.m_Position.z = value;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06003AE2 RID: 15074 RVA: 0x000B3940 File Offset: 0x000B1B40
		public Vector3 center
		{
			get
			{
				return new Vector3((float)this.x + (float)this.m_Size.x / 2f, (float)this.y + (float)this.m_Size.y / 2f, (float)this.z + (float)this.m_Size.z / 2f);
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06003AE3 RID: 15075 RVA: 0x000B39A8 File Offset: 0x000B1BA8
		// (set) Token: 0x06003AE4 RID: 15076 RVA: 0x000B39D1 File Offset: 0x000B1BD1
		public Vector3Int min
		{
			get
			{
				return new Vector3Int(this.xMin, this.yMin, this.zMin);
			}
			set
			{
				this.xMin = value.x;
				this.yMin = value.y;
				this.zMin = value.z;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06003AE5 RID: 15077 RVA: 0x000B3A00 File Offset: 0x000B1C00
		// (set) Token: 0x06003AE6 RID: 15078 RVA: 0x000B3A29 File Offset: 0x000B1C29
		public Vector3Int max
		{
			get
			{
				return new Vector3Int(this.xMax, this.yMax, this.zMax);
			}
			set
			{
				this.xMax = value.x;
				this.yMax = value.y;
				this.zMax = value.z;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06003AE7 RID: 15079 RVA: 0x000B3A58 File Offset: 0x000B1C58
		// (set) Token: 0x06003AE8 RID: 15080 RVA: 0x000B3A94 File Offset: 0x000B1C94
		public int xMin
		{
			get
			{
				return Math.Min(this.m_Position.x, this.m_Position.x + this.m_Size.x);
			}
			set
			{
				int xMax = this.xMax;
				this.m_Position.x = value;
				this.m_Size.x = xMax - this.m_Position.x;
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06003AE9 RID: 15081 RVA: 0x000B3AD0 File Offset: 0x000B1CD0
		// (set) Token: 0x06003AEA RID: 15082 RVA: 0x000B3B0C File Offset: 0x000B1D0C
		public int yMin
		{
			get
			{
				return Math.Min(this.m_Position.y, this.m_Position.y + this.m_Size.y);
			}
			set
			{
				int yMax = this.yMax;
				this.m_Position.y = value;
				this.m_Size.y = yMax - this.m_Position.y;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06003AEB RID: 15083 RVA: 0x000B3B48 File Offset: 0x000B1D48
		// (set) Token: 0x06003AEC RID: 15084 RVA: 0x000B3B84 File Offset: 0x000B1D84
		public int zMin
		{
			get
			{
				return Math.Min(this.m_Position.z, this.m_Position.z + this.m_Size.z);
			}
			set
			{
				int zMax = this.zMax;
				this.m_Position.z = value;
				this.m_Size.z = zMax - this.m_Position.z;
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06003AED RID: 15085 RVA: 0x000B3BC0 File Offset: 0x000B1DC0
		// (set) Token: 0x06003AEE RID: 15086 RVA: 0x000B3BF9 File Offset: 0x000B1DF9
		public int xMax
		{
			get
			{
				return Math.Max(this.m_Position.x, this.m_Position.x + this.m_Size.x);
			}
			set
			{
				this.m_Size.x = value - this.m_Position.x;
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06003AEF RID: 15087 RVA: 0x000B3C18 File Offset: 0x000B1E18
		// (set) Token: 0x06003AF0 RID: 15088 RVA: 0x000B3C51 File Offset: 0x000B1E51
		public int yMax
		{
			get
			{
				return Math.Max(this.m_Position.y, this.m_Position.y + this.m_Size.y);
			}
			set
			{
				this.m_Size.y = value - this.m_Position.y;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06003AF1 RID: 15089 RVA: 0x000B3C70 File Offset: 0x000B1E70
		// (set) Token: 0x06003AF2 RID: 15090 RVA: 0x000B3CA9 File Offset: 0x000B1EA9
		public int zMax
		{
			get
			{
				return Math.Max(this.m_Position.z, this.m_Position.z + this.m_Size.z);
			}
			set
			{
				this.m_Size.z = value - this.m_Position.z;
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06003AF3 RID: 15091 RVA: 0x000B3CC8 File Offset: 0x000B1EC8
		// (set) Token: 0x06003AF4 RID: 15092 RVA: 0x000B3CE0 File Offset: 0x000B1EE0
		public Vector3Int position
		{
			get
			{
				return this.m_Position;
			}
			set
			{
				this.m_Position = value;
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06003AF5 RID: 15093 RVA: 0x000B3CEC File Offset: 0x000B1EEC
		// (set) Token: 0x06003AF6 RID: 15094 RVA: 0x000B3D04 File Offset: 0x000B1F04
		public Vector3Int size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x06003AF7 RID: 15095 RVA: 0x000B3D0E File Offset: 0x000B1F0E
		public void SetMinMax(Vector3Int minPosition, Vector3Int maxPosition)
		{
			this.min = minPosition;
			this.max = maxPosition;
		}

		// Token: 0x06003AF8 RID: 15096 RVA: 0x000B3D24 File Offset: 0x000B1F24
		public void ClampToBounds(BoundsInt bounds)
		{
			this.position = new Vector3Int(Math.Max(Math.Min(bounds.xMax, this.position.x), bounds.xMin), Math.Max(Math.Min(bounds.yMax, this.position.y), bounds.yMin), Math.Max(Math.Min(bounds.zMax, this.position.z), bounds.zMin));
			this.size = new Vector3Int(Math.Min(bounds.xMax - this.position.x, this.size.x), Math.Min(bounds.yMax - this.position.y, this.size.y), Math.Min(bounds.zMax - this.position.z, this.size.z));
		}

		// Token: 0x06003AF9 RID: 15097 RVA: 0x000B3E38 File Offset: 0x000B2038
		public bool Contains(Vector3Int position)
		{
			return position.x >= this.xMin && position.y >= this.yMin && position.z >= this.zMin && position.x < this.xMax && position.y < this.yMax && position.z < this.zMax;
		}

		// Token: 0x06003AFA RID: 15098 RVA: 0x000B3EA8 File Offset: 0x000B20A8
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x06003AFB RID: 15099 RVA: 0x000B3EC4 File Offset: 0x000B20C4
		public string ToString(string format)
		{
			return this.ToString(format, null);
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x000B3EE0 File Offset: 0x000B20E0
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = formatProvider == null;
			if (flag)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			string text = "Position: {0}, Size: {1}";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(2L);
			il2CppReferenceArray[0] = this.m_Position.ToString(format, formatProvider);
			il2CppReferenceArray[1] = this.m_Size.ToString(format, formatProvider);
			return UnityString.Format(text, il2CppReferenceArray);
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x000B3F38 File Offset: 0x000B2138
		public static bool operator ==(BoundsInt lhs, BoundsInt rhs)
		{
			return lhs.m_Position == rhs.m_Position && lhs.m_Size == rhs.m_Size;
		}

		// Token: 0x06003AFE RID: 15102 RVA: 0x000B3F74 File Offset: 0x000B2174
		public static bool operator !=(BoundsInt lhs, BoundsInt rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06003AFF RID: 15103 RVA: 0x000B3F90 File Offset: 0x000B2190
		public override bool Equals(Object other)
		{
			bool flag = !(other is BoundsInt);
			return !flag && this.Equals((BoundsInt)other);
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x000B3FC4 File Offset: 0x000B21C4
		public bool Equals(BoundsInt other)
		{
			return this.m_Position.Equals(other.m_Position) && this.m_Size.Equals(other.m_Size);
		}

		// Token: 0x06003B01 RID: 15105 RVA: 0x000B4000 File Offset: 0x000B2200
		public override int GetHashCode()
		{
			return this.m_Position.GetHashCode() ^ (this.m_Size.GetHashCode() << 2);
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06003B02 RID: 15106 RVA: 0x000B4038 File Offset: 0x000B2238
		public BoundsInt.PositionEnumerator allPositionsWithin
		{
			get
			{
				return new BoundsInt.PositionEnumerator(this.min, this.max);
			}
		}

		// Token: 0x0400260C RID: 9740
		public Vector3Int m_Position;

		// Token: 0x0400260D RID: 9741
		public Vector3Int m_Size;

		// Token: 0x02000BE9 RID: 3049
		public struct PositionEnumerator
		{
		}
	}
}
