using System;

namespace UnityEngine.Assertions.Must
{
	// Token: 0x02000C23 RID: 3107
	public static class MustExtensions
	{
		// Token: 0x06003B5C RID: 15196 RVA: 0x000B4524 File Offset: 0x000B2724
		public static void MustBeApproximatelyEqual(float actual, float expected)
		{
			Assert.AreApproximatelyEqual(actual, expected);
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x000B452F File Offset: 0x000B272F
		public static void MustBeApproximatelyEqual(float actual, float expected, string message)
		{
			Assert.AreApproximatelyEqual(actual, expected, message);
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x000B453B File Offset: 0x000B273B
		public static void MustBeApproximatelyEqual(float actual, float expected, float tolerance)
		{
			Assert.AreApproximatelyEqual(actual, expected, tolerance);
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x000B4547 File Offset: 0x000B2747
		public static void MustBeApproximatelyEqual(float actual, float expected, float tolerance, string message)
		{
			Assert.AreApproximatelyEqual(expected, actual, tolerance, message);
		}

		// Token: 0x06003B60 RID: 15200 RVA: 0x000B4554 File Offset: 0x000B2754
		public static void MustNotBeApproximatelyEqual(float actual, float expected)
		{
			Assert.AreNotApproximatelyEqual(expected, actual);
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x000B455F File Offset: 0x000B275F
		public static void MustNotBeApproximatelyEqual(float actual, float expected, string message)
		{
			Assert.AreNotApproximatelyEqual(expected, actual, message);
		}

		// Token: 0x06003B62 RID: 15202 RVA: 0x000B456B File Offset: 0x000B276B
		public static void MustNotBeApproximatelyEqual(float actual, float expected, float tolerance)
		{
			Assert.AreNotApproximatelyEqual(expected, actual, tolerance);
		}

		// Token: 0x06003B63 RID: 15203 RVA: 0x000B4577 File Offset: 0x000B2777
		public static void MustNotBeApproximatelyEqual(float actual, float expected, float tolerance, string message)
		{
			Assert.AreNotApproximatelyEqual(expected, actual, tolerance, message);
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x000B4584 File Offset: 0x000B2784
		public static void MustBeTrue(bool value)
		{
			Assert.IsTrue(value);
		}

		// Token: 0x06003B65 RID: 15205 RVA: 0x000B458E File Offset: 0x000B278E
		public static void MustBeTrue(bool value, string message)
		{
			Assert.IsTrue(value, message);
		}

		// Token: 0x06003B66 RID: 15206 RVA: 0x000B4599 File Offset: 0x000B2799
		public static void MustBeFalse(bool value)
		{
			Assert.IsFalse(value);
		}

		// Token: 0x06003B67 RID: 15207 RVA: 0x000B45A3 File Offset: 0x000B27A3
		public static void MustBeFalse(bool value, string message)
		{
			Assert.IsFalse(value, message);
		}
	}
}
