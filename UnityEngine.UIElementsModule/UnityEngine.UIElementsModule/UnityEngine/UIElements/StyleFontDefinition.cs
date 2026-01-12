using System;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020003AB RID: 939
	public struct StyleFontDefinition
	{
		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06003106 RID: 12550 RVA: 0x000E4DAC File Offset: 0x000E2FAC
		// (set) Token: 0x06003107 RID: 12551 RVA: 0x000E4DD7 File Offset: 0x000E2FD7
		public FontDefinition value
		{
			get
			{
				return (this.m_Keyword == StyleKeyword.Undefined) ? this.m_Value : null;
			}
			set
			{
				this.m_Value = value;
				this.m_Keyword = StyleKeyword.Undefined;
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06003108 RID: 12552 RVA: 0x000E4DE8 File Offset: 0x000E2FE8
		// (set) Token: 0x06003109 RID: 12553 RVA: 0x000E4E00 File Offset: 0x000E3000
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
			set
			{
				this.m_Keyword = value;
			}
		}

		// Token: 0x0600310A RID: 12554 RVA: 0x000E4E0C File Offset: 0x000E300C
		public static implicit operator StyleFontDefinition(StyleKeyword keyword)
		{
			return new StyleFontDefinition(keyword);
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x000E4E24 File Offset: 0x000E3024
		public static implicit operator StyleFontDefinition(FontDefinition f)
		{
			return new StyleFontDefinition(f);
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x000E4E3C File Offset: 0x000E303C
		public bool Equals(StyleFontDefinition other)
		{
			return this.m_Keyword == other.m_Keyword && this.m_Value.Equals(other.m_Value);
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x000E4E70 File Offset: 0x000E3070
		public override bool Equals(Object obj)
		{
			bool flag;
			if (obj is StyleFontDefinition)
			{
				StyleFontDefinition styleFontDefinition = (StyleFontDefinition)obj;
				flag = this.Equals(styleFontDefinition);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x000E4E9C File Offset: 0x000E309C
		public override int GetHashCode()
		{
			return (int)((this.m_Keyword * (StyleKeyword)397) ^ (StyleKeyword)this.m_Value.GetHashCode());
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x000E4ED0 File Offset: 0x000E30D0
		public static bool operator ==(StyleFontDefinition left, StyleFontDefinition right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x000E4EEC File Offset: 0x000E30EC
		public static bool operator !=(StyleFontDefinition left, StyleFontDefinition right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040022AE RID: 8878
		public StyleKeyword m_Keyword;

		// Token: 0x040022AF RID: 8879
		public FontDefinition m_Value;
	}
}
