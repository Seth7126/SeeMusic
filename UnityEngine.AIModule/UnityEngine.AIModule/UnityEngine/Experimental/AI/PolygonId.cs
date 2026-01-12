using System;
using Il2CppSystem;

namespace UnityEngine.Experimental.AI
{
	// Token: 0x0200002A RID: 42
	public struct PolygonId
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000029B8 File Offset: 0x00000BB8
		public bool IsNull()
		{
			return this.polyRef == 0UL;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000029D4 File Offset: 0x00000BD4
		public static bool operator ==(PolygonId x, PolygonId y)
		{
			return x.polyRef == y.polyRef;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000029F4 File Offset: 0x00000BF4
		public static bool operator !=(PolygonId x, PolygonId y)
		{
			return x.polyRef != y.polyRef;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002A18 File Offset: 0x00000C18
		public override int GetHashCode()
		{
			return this.polyRef.GetHashCode();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002A38 File Offset: 0x00000C38
		public bool Equals(PolygonId rhs)
		{
			return rhs == this;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00002A58 File Offset: 0x00000C58
		public override bool Equals(Object obj)
		{
			bool flag = obj == null || !(obj is PolygonId);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				PolygonId polygonId = (PolygonId)obj;
				flag2 = polygonId == this;
			}
			return flag2;
		}

		// Token: 0x04000029 RID: 41
		public ulong polyRef;
	}
}
