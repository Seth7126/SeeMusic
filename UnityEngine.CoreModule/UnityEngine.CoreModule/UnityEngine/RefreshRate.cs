using System;

namespace UnityEngine
{
	// Token: 0x02000B8F RID: 2959
	public struct RefreshRate
	{
		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06003987 RID: 14727 RVA: 0x000B2004 File Offset: 0x000B0204
		public double value
		{
			get
			{
				return this.numerator / this.denominator;
			}
		}

		// Token: 0x06003988 RID: 14728 RVA: 0x000B2018 File Offset: 0x000B0218
		public bool Equals(RefreshRate other)
		{
			return this.numerator == other.numerator && this.denominator == other.denominator;
		}

		// Token: 0x040025A3 RID: 9635
		public uint numerator;

		// Token: 0x040025A4 RID: 9636
		public uint denominator;
	}
}
