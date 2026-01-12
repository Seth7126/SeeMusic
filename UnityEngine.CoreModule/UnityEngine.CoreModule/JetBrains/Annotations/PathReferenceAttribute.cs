using System;

namespace JetBrains.Annotations
{
	// Token: 0x02000A72 RID: 2674
	public sealed class PathReferenceAttribute : Attribute
	{
		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x0600369D RID: 13981 RVA: 0x0000386C File Offset: 0x00001A6C
		public string BasePath
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
