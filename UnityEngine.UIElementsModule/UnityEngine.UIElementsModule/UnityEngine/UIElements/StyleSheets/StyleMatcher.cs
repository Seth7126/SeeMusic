using System;
using Il2CppSystem.Text.RegularExpressions;
using UnityEngine.UIElements.StyleSheets.Syntax;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x020003BE RID: 958
	public class StyleMatcher : BaseStyleMatcher
	{
		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x060031A2 RID: 12706 RVA: 0x00003789 File Offset: 0x00001989
		public string current
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x060031A3 RID: 12707 RVA: 0x00003789 File Offset: 0x00001989
		public override int valueCount
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x060031A4 RID: 12708 RVA: 0x000E67BD File Offset: 0x000E49BD
		public override bool isCurrentVariable
		{
			get
			{
				return base.hasCurrent && this.current.StartsWith("var(");
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x060031A5 RID: 12709 RVA: 0x000E67DA File Offset: 0x000E49DA
		public override bool isCurrentComma
		{
			get
			{
				return base.hasCurrent && this.current == ",";
			}
		}

		// Token: 0x060031A6 RID: 12710 RVA: 0x00003789 File Offset: 0x00001989
		public void Initialize(string propertyValue)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060031A7 RID: 12711 RVA: 0x000E67F8 File Offset: 0x000E49F8
		public MatchResult Match(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp, string propertyValue)
		{
			MatchResult matchResult = null;
			matchResult.errorCode = MatchResultErrorCode.None;
			MatchResult matchResult2 = matchResult;
			bool flag = string.IsNullOrEmpty(propertyValue);
			MatchResult matchResult3;
			if (flag)
			{
				matchResult2.errorCode = MatchResultErrorCode.EmptyValue;
				matchResult3 = matchResult2;
			}
			else
			{
				this.Initialize(propertyValue);
				string current = this.current;
				bool flag2 = current == "initial" || current.StartsWith("env(");
				bool flag3;
				if (flag2)
				{
					base.MoveNext();
					flag3 = true;
				}
				else
				{
					flag3 = base.Match(exp);
				}
				bool flag4 = !flag3;
				if (flag4)
				{
					matchResult2.errorCode = MatchResultErrorCode.Syntax;
					matchResult2.errorValue = this.current;
				}
				else
				{
					bool hasCurrent = base.hasCurrent;
					if (hasCurrent)
					{
						matchResult2.errorCode = MatchResultErrorCode.ExpectedEndOfValue;
						matchResult2.errorValue = this.current;
					}
				}
				matchResult3 = matchResult2;
			}
			return matchResult3;
		}

		// Token: 0x060031A8 RID: 12712 RVA: 0x000E68CC File Offset: 0x000E4ACC
		public override bool MatchKeyword(string keyword)
		{
			return this.current != null && keyword == this.current.ToLower();
		}

		// Token: 0x060031A9 RID: 12713 RVA: 0x00003789 File Offset: 0x00001989
		public override bool MatchNumber()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060031AA RID: 12714 RVA: 0x00003789 File Offset: 0x00001989
		public override bool MatchInteger()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060031AB RID: 12715 RVA: 0x00003789 File Offset: 0x00001989
		public override bool MatchLength()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060031AC RID: 12716 RVA: 0x00003789 File Offset: 0x00001989
		public override bool MatchPercentage()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060031AD RID: 12717 RVA: 0x00003789 File Offset: 0x00001989
		public override bool MatchColor()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060031AE RID: 12718 RVA: 0x00003789 File Offset: 0x00001989
		public override bool MatchResource()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060031AF RID: 12719 RVA: 0x00003789 File Offset: 0x00001989
		public override bool MatchUrl()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060031B0 RID: 12720 RVA: 0x00003789 File Offset: 0x00001989
		public override bool MatchTime()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x00003789 File Offset: 0x00001989
		public override bool MatchAngle()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060031B2 RID: 12722 RVA: 0x000E68FC File Offset: 0x000E4AFC
		public override bool MatchCustomIdent()
		{
			string current = this.current;
			Match match = BaseStyleMatcher.s_CustomIdentRegex.Match(current);
			return match.Success && match.Length == current.Length;
		}
	}
}
