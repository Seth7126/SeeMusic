using System;

namespace UnityEngine
{
	// Token: 0x02000032 RID: 50
	public struct LocationInfo
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00004514 File Offset: 0x00002714
		public float latitude
		{
			get
			{
				return this.m_Latitude;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0000452C File Offset: 0x0000272C
		public float longitude
		{
			get
			{
				return this.m_Longitude;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00004544 File Offset: 0x00002744
		public float altitude
		{
			get
			{
				return this.m_Altitude;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000455C File Offset: 0x0000275C
		public float horizontalAccuracy
		{
			get
			{
				return this.m_HorizontalAccuracy;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00004574 File Offset: 0x00002774
		public float verticalAccuracy
		{
			get
			{
				return this.m_VerticalAccuracy;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x0000458C File Offset: 0x0000278C
		public double timestamp
		{
			get
			{
				return this.m_Timestamp;
			}
		}

		// Token: 0x040000A8 RID: 168
		public double m_Timestamp;

		// Token: 0x040000A9 RID: 169
		public float m_Latitude;

		// Token: 0x040000AA RID: 170
		public float m_Longitude;

		// Token: 0x040000AB RID: 171
		public float m_Altitude;

		// Token: 0x040000AC RID: 172
		public float m_HorizontalAccuracy;

		// Token: 0x040000AD RID: 173
		public float m_VerticalAccuracy;
	}
}
