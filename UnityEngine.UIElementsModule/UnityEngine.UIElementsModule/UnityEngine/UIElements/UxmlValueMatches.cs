using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000393 RID: 915
	public class UxmlValueMatches : UxmlTypeRestriction
	{
		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x060030D5 RID: 12501 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060030D6 RID: 12502 RVA: 0x00003789 File Offset: 0x00001989
		public string regex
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

		// Token: 0x060030D7 RID: 12503 RVA: 0x000E49C8 File Offset: 0x000E2BC8
		public override bool Equals(UxmlTypeRestriction other)
		{
			UxmlValueMatches uxmlValueMatches = other.TryCast<UxmlValueMatches>();
			bool flag = uxmlValueMatches == null;
			return !flag && this.regex == uxmlValueMatches.regex;
		}
	}
}
