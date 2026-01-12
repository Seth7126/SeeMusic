using System;

namespace JetBrains.Annotations
{
	// Token: 0x02000A70 RID: 2672
	public sealed class MustUseReturnValueAttribute : Attribute
	{
		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x0600369C RID: 13980 RVA: 0x0000386C File Offset: 0x00001A6C
		public string Justification
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
