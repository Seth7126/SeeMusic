using System;

namespace JetBrains.Annotations
{
	// Token: 0x02000A6E RID: 2670
	public sealed class PublicAPIAttribute : Attribute
	{
		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x0600369B RID: 13979 RVA: 0x0000386C File Offset: 0x00001A6C
		public string Comment
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
