using System;

namespace JetBrains.Annotations
{
	// Token: 0x02000A6A RID: 2666
	public sealed class UsedImplicitlyAttribute : Attribute
	{
		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06003697 RID: 13975 RVA: 0x0000386C File Offset: 0x00001A6C
		public ImplicitUseKindFlags UseKindFlags
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06003698 RID: 13976 RVA: 0x0000386C File Offset: 0x00001A6C
		public ImplicitUseTargetFlags TargetFlags
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
