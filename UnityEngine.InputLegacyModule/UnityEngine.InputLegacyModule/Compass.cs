using System;

namespace UnityEngine
{
	// Token: 0x02000040 RID: 64
	public class Compass
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00003B9D File Offset: 0x00001D9D
		public float magneticHeading
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00003B9D File Offset: 0x00001D9D
		public float trueHeading
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00003B9D File Offset: 0x00001D9D
		public float headingAccuracy
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00003B9D File Offset: 0x00001D9D
		public Vector3 rawVector
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00003B9D File Offset: 0x00001D9D
		public double timestamp
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000126 RID: 294 RVA: 0x000047AC File Offset: 0x000029AC
		// (set) Token: 0x06000127 RID: 295 RVA: 0x000047C3 File Offset: 0x000029C3
		public bool enabled
		{
			get
			{
				return LocationService.IsHeadingUpdatesEnabled();
			}
			set
			{
				LocationService.SetHeadingUpdatesEnabled(value);
			}
		}
	}
}
