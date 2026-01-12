using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;

namespace UnityEngine
{
	// Token: 0x02000BEF RID: 3055
	public sealed class Security
	{
		// Token: 0x06003B13 RID: 15123 RVA: 0x000B4148 File Offset: 0x000B2348
		public static Assembly LoadAndVerifyAssembly(Il2CppStructArray<byte> assemblyData, string authorizationKey)
		{
			return null;
		}

		// Token: 0x06003B14 RID: 15124 RVA: 0x000B415C File Offset: 0x000B235C
		public static Assembly LoadAndVerifyAssembly(Il2CppStructArray<byte> assemblyData)
		{
			return null;
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x000B4170 File Offset: 0x000B2370
		public static bool PrefetchSocketPolicy(string ip, int atPort)
		{
			int num = 3000;
			return Security.PrefetchSocketPolicy(ip, atPort, num);
		}

		// Token: 0x06003B16 RID: 15126 RVA: 0x000B4190 File Offset: 0x000B2390
		public static bool PrefetchSocketPolicy(string ip, int atPort, int timeout)
		{
			return false;
		}
	}
}
