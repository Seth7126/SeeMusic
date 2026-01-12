using System;

namespace JetBrains.Annotations
{
	// Token: 0x02000A75 RID: 2677
	public sealed class CollectionAccessAttribute : Attribute
	{
		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060036A4 RID: 13988 RVA: 0x0000386C File Offset: 0x00001A6C
		public CollectionAccessType CollectionAccessType
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
