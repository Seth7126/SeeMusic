using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000394 RID: 916
	public class UxmlValueBounds : UxmlTypeRestriction
	{
		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x060030D8 RID: 12504 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060030D9 RID: 12505 RVA: 0x00003789 File Offset: 0x00001989
		public string min
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x060030DA RID: 12506 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060030DB RID: 12507 RVA: 0x00003789 File Offset: 0x00001989
		public string max
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x060030DC RID: 12508 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060030DD RID: 12509 RVA: 0x00003789 File Offset: 0x00001989
		public bool excludeMin
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x060030DE RID: 12510 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060030DF RID: 12511 RVA: 0x00003789 File Offset: 0x00001989
		public bool excludeMax
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x000E4A00 File Offset: 0x000E2C00
		public override bool Equals(UxmlTypeRestriction other)
		{
			UxmlValueBounds uxmlValueBounds = other.TryCast<UxmlValueBounds>();
			bool flag = uxmlValueBounds == null;
			return !flag && (this.min == uxmlValueBounds.min && this.max == uxmlValueBounds.max && this.excludeMin == uxmlValueBounds.excludeMin) && this.excludeMax == uxmlValueBounds.excludeMax;
		}
	}
}
