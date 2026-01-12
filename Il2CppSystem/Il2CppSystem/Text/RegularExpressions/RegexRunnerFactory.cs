using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000FA RID: 250
	public class RegexRunnerFactory : Object
	{
		// Token: 0x06000D47 RID: 3399 RVA: 0x00044458 File Offset: 0x00042658
		[CallerCount(0)]
		public unsafe virtual RegexRunner CreateInstance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RegexRunnerFactory.NativeMethodInfoPtr_CreateInstance_FamOrAssem_Abstract_Virtual_New_RegexRunner_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexRunner>(intPtr3) : null;
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x000444B9 File Offset: 0x000426B9
		// Note: this type is marked as 'beforefieldinit'.
		static RegexRunnerFactory()
		{
			Il2CppClassPointerStore<RegexRunnerFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexRunnerFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexRunnerFactory>.NativeClassPtr);
			RegexRunnerFactory.NativeMethodInfoPtr_CreateInstance_FamOrAssem_Abstract_Virtual_New_RegexRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexRunnerFactory>.NativeClassPtr, 100664895);
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0000257C File Offset: 0x0000077C
		public RegexRunnerFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000A61 RID: 2657
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_FamOrAssem_Abstract_Virtual_New_RegexRunner_0;
	}
}
