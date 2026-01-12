using System;
using Il2CppSystem;

namespace UnityEngine.Assertions.Comparers
{
	// Token: 0x02000C22 RID: 3106
	public class FloatComparer
	{
		// Token: 0x06003B58 RID: 15192 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool Equals(float a, float b)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003B59 RID: 15193 RVA: 0x000B44A4 File Offset: 0x000B26A4
		public int GetHashCode(float obj)
		{
			return base.GetHashCode();
		}

		// Token: 0x06003B5A RID: 15194 RVA: 0x000B44BC File Offset: 0x000B26BC
		public static bool AreEqual(float expected, float actual, float error)
		{
			return Math.Abs(actual - expected) <= error;
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x000B44DC File Offset: 0x000B26DC
		public static bool AreEqualRelative(float expected, float actual, float error)
		{
			bool flag = expected == actual;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				float num = Math.Abs(expected);
				float num2 = Math.Abs(actual);
				float num3 = Math.Abs((actual - expected) / ((num > num2) ? num : num2));
				flag2 = num3 <= error;
			}
			return flag2;
		}
	}
}
