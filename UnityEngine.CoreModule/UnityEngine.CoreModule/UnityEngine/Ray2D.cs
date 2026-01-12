using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Globalization;

namespace UnityEngine
{
	// Token: 0x02000BE7 RID: 3047
	public struct Ray2D
	{
		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06003AD4 RID: 15060 RVA: 0x000B3798 File Offset: 0x000B1998
		// (set) Token: 0x06003AD5 RID: 15061 RVA: 0x000B37B0 File Offset: 0x000B19B0
		public Vector2 origin
		{
			get
			{
				return this.m_Origin;
			}
			set
			{
				this.m_Origin = value;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06003AD6 RID: 15062 RVA: 0x000B37BC File Offset: 0x000B19BC
		// (set) Token: 0x06003AD7 RID: 15063 RVA: 0x000B37D4 File Offset: 0x000B19D4
		public Vector2 direction
		{
			get
			{
				return this.m_Direction;
			}
			set
			{
				this.m_Direction = value.normalized;
			}
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x000B37E4 File Offset: 0x000B19E4
		public Vector2 GetPoint(float distance)
		{
			return this.m_Origin + this.m_Direction * distance;
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x000B3810 File Offset: 0x000B1A10
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x000B382C File Offset: 0x000B1A2C
		public string ToString(string format)
		{
			return this.ToString(format, null);
		}

		// Token: 0x06003ADB RID: 15067 RVA: 0x000B3848 File Offset: 0x000B1A48
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = string.IsNullOrEmpty(format);
			if (flag)
			{
				format = "F2";
			}
			bool flag2 = formatProvider == null;
			if (flag2)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			string text = "Origin: {0}, Dir: {1}";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(2L);
			il2CppReferenceArray[0] = this.m_Origin.ToString(format, formatProvider);
			il2CppReferenceArray[1] = this.m_Direction.ToString(format, formatProvider);
			return UnityString.Format(text, il2CppReferenceArray);
		}

		// Token: 0x0400260A RID: 9738
		public Vector2 m_Origin;

		// Token: 0x0400260B RID: 9739
		public Vector2 m_Direction;
	}
}
