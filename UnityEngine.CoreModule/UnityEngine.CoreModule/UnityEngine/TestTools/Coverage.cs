using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.TestTools
{
	// Token: 0x02000CD2 RID: 3282
	public static class Coverage
	{
		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06003DB4 RID: 15796 RVA: 0x000B6516 File Offset: 0x000B4716
		// (set) Token: 0x06003DB6 RID: 15798 RVA: 0x000B6560 File Offset: 0x000B4760
		public static bool enabled
		{
			get
			{
				return Coverage.get_enabledDelegateField();
			}
			set
			{
				Coverage.set_enabledDelegateField(value);
			}
		}

		// Token: 0x06003DB7 RID: 15799 RVA: 0x000B6570 File Offset: 0x000B4770
		public static void ResetFor_Internal(MethodBase method)
		{
			Coverage.ResetFor_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(method));
		}

		// Token: 0x06003DB8 RID: 15800 RVA: 0x000B6588 File Offset: 0x000B4788
		public static void ResetFor(MethodBase method)
		{
			bool flag = method == null;
			if (flag)
			{
				throw new ArgumentNullException("method");
			}
			Coverage.ResetFor_Internal(method);
		}

		// Token: 0x06003DB9 RID: 15801 RVA: 0x000B65B0 File Offset: 0x000B47B0
		public static void ResetAll()
		{
			Coverage.ResetAllDelegateField();
		}

		// Token: 0x040027D5 RID: 10197
		private static readonly Coverage.get_enabledDelegate get_enabledDelegateField = IL2CPP.ResolveICall<Coverage.get_enabledDelegate>("UnityEngine.TestTools.Coverage::get_enabled");

		// Token: 0x040027D6 RID: 10198
		private static readonly Coverage.set_enabledDelegate set_enabledDelegateField = IL2CPP.ResolveICall<Coverage.set_enabledDelegate>("UnityEngine.TestTools.Coverage::set_enabled");

		// Token: 0x040027D7 RID: 10199
		private static readonly Coverage.ResetFor_InternalDelegate ResetFor_InternalDelegateField = IL2CPP.ResolveICall<Coverage.ResetFor_InternalDelegate>("UnityEngine.TestTools.Coverage::ResetFor_Internal");

		// Token: 0x040027D8 RID: 10200
		private static readonly Coverage.ResetAllDelegate ResetAllDelegateField = IL2CPP.ResolveICall<Coverage.ResetAllDelegate>("UnityEngine.TestTools.Coverage::ResetAll");

		// Token: 0x02000CD3 RID: 3283
		// (Invoke) Token: 0x06003DBB RID: 15803
		private delegate bool get_enabledDelegate();

		// Token: 0x02000CD4 RID: 3284
		// (Invoke) Token: 0x06003DBD RID: 15805
		private delegate void set_enabledDelegate(bool value);

		// Token: 0x02000CD5 RID: 3285
		// (Invoke) Token: 0x06003DBF RID: 15807
		private delegate void ResetFor_InternalDelegate(IntPtr method);

		// Token: 0x02000CD6 RID: 3286
		// (Invoke) Token: 0x06003DC1 RID: 15809
		private delegate void ResetAllDelegate();
	}
}
