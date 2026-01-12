using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Globalization;

namespace UnityEngine.Playables
{
	// Token: 0x02000CC6 RID: 3270
	public struct FrameRate
	{
		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06003D8D RID: 15757 RVA: 0x000B60D7 File Offset: 0x000B42D7
		public bool dropFrame
		{
			get
			{
				return this.m_Rate < 0;
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06003D8E RID: 15758 RVA: 0x000B60E2 File Offset: 0x000B42E2
		public double rate
		{
			get
			{
				return this.dropFrame ? ((double)(-(double)this.m_Rate) * 0.999000999000999) : ((double)this.m_Rate);
			}
		}

		// Token: 0x06003D8F RID: 15759 RVA: 0x000B6108 File Offset: 0x000B4308
		public bool IsValid()
		{
			return this.m_Rate != 0;
		}

		// Token: 0x06003D90 RID: 15760 RVA: 0x000B6124 File Offset: 0x000B4324
		public bool Equals(FrameRate other)
		{
			return this.m_Rate == other.m_Rate;
		}

		// Token: 0x06003D91 RID: 15761 RVA: 0x000B6144 File Offset: 0x000B4344
		public override bool Equals(Object obj)
		{
			return obj is FrameRate && this.Equals((FrameRate)obj);
		}

		// Token: 0x06003D92 RID: 15762 RVA: 0x000B616D File Offset: 0x000B436D
		public static bool operator ==(FrameRate a, FrameRate b)
		{
			return a.Equals(b);
		}

		// Token: 0x06003D93 RID: 15763 RVA: 0x000B6177 File Offset: 0x000B4377
		public static bool operator !=(FrameRate a, FrameRate b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06003D94 RID: 15764 RVA: 0x000B6184 File Offset: 0x000B4384
		public static bool operator <(FrameRate a, FrameRate b)
		{
			return a.rate < b.rate;
		}

		// Token: 0x06003D95 RID: 15765 RVA: 0x000B6196 File Offset: 0x000B4396
		public static bool operator <=(FrameRate a, FrameRate b)
		{
			return a.rate <= b.rate;
		}

		// Token: 0x06003D96 RID: 15766 RVA: 0x000B61AB File Offset: 0x000B43AB
		public static bool operator >(FrameRate a, FrameRate b)
		{
			return a.rate > b.rate;
		}

		// Token: 0x06003D97 RID: 15767 RVA: 0x000B6196 File Offset: 0x000B4396
		public static bool operator >=(FrameRate a, FrameRate b)
		{
			return a.rate <= b.rate;
		}

		// Token: 0x06003D98 RID: 15768 RVA: 0x000B61C0 File Offset: 0x000B43C0
		public override int GetHashCode()
		{
			return this.m_Rate;
		}

		// Token: 0x06003D99 RID: 15769 RVA: 0x000B61D8 File Offset: 0x000B43D8
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x06003D9A RID: 15770 RVA: 0x000B61F4 File Offset: 0x000B43F4
		public string ToString(string format)
		{
			return this.ToString(format, null);
		}

		// Token: 0x06003D9B RID: 15771 RVA: 0x000B6210 File Offset: 0x000B4410
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = string.IsNullOrEmpty(format);
			if (flag)
			{
				format = (this.dropFrame ? "F2" : "F0");
			}
			bool flag2 = formatProvider == null;
			if (flag2)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			string text = "{0} Fps";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(1L);
			il2CppReferenceArray[0] = this.rate.ToString(format, formatProvider);
			return UnityString.Format(text, il2CppReferenceArray);
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x000B627C File Offset: 0x000B447C
		public static int FrameRateToInt(FrameRate framerate)
		{
			return framerate.m_Rate;
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x000B6294 File Offset: 0x000B4494
		public static FrameRate DoubleToFrameRate(double framerate)
		{
			uint num = (uint)Math.Ceiling(framerate);
			bool flag = num <= 0U;
			FrameRate frameRate;
			if (flag)
			{
				frameRate = new FrameRate(1U, false);
			}
			else
			{
				FrameRate frameRate2 = new FrameRate(num, true);
				bool flag2 = Math.Abs(framerate - frameRate2.rate) < Math.Abs(framerate - num);
				if (flag2)
				{
					frameRate = frameRate2;
				}
				else
				{
					frameRate = new FrameRate(num, false);
				}
			}
			return frameRate;
		}

		// Token: 0x040027C8 RID: 10184
		public int m_Rate;
	}
}
