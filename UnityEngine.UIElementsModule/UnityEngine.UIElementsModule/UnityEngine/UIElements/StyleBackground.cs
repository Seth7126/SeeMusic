using System;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020003AA RID: 938
	public struct StyleBackground
	{
		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x060030F9 RID: 12537 RVA: 0x000E4C34 File Offset: 0x000E2E34
		// (set) Token: 0x060030FA RID: 12538 RVA: 0x000E4C5F File Offset: 0x000E2E5F
		public Background value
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

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x060030FB RID: 12539 RVA: 0x000E4C70 File Offset: 0x000E2E70
		// (set) Token: 0x060030FC RID: 12540 RVA: 0x000E4C88 File Offset: 0x000E2E88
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

		// Token: 0x060030FD RID: 12541 RVA: 0x000E4C94 File Offset: 0x000E2E94
		public static bool operator ==(StyleBackground lhs, StyleBackground rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x000E4CC8 File Offset: 0x000E2EC8
		public static bool operator !=(StyleBackground lhs, StyleBackground rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x000E4CE4 File Offset: 0x000E2EE4
		public static implicit operator StyleBackground(StyleKeyword keyword)
		{
			return new StyleBackground(keyword);
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x000E4CFC File Offset: 0x000E2EFC
		public static implicit operator StyleBackground(Background v)
		{
			return new StyleBackground(v);
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x000E4D14 File Offset: 0x000E2F14
		public static implicit operator StyleBackground(Texture2D v)
		{
			return new StyleBackground(v);
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x000E4D2C File Offset: 0x000E2F2C
		public bool Equals(StyleBackground other)
		{
			return other == this;
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x000E4D4C File Offset: 0x000E2F4C
		public override bool Equals(Object obj)
		{
			bool flag;
			if (obj is StyleBackground)
			{
				StyleBackground styleBackground = (StyleBackground)obj;
				flag = this.Equals(styleBackground);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x000E4D78 File Offset: 0x000E2F78
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x00003789 File Offset: 0x00001989
		public override string ToString()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x040022AC RID: 8876
		public Background m_Value;

		// Token: 0x040022AD RID: 8877
		public StyleKeyword m_Keyword;
	}
}
