using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.ExceptionServices
{
	// Token: 0x02000557 RID: 1367
	public class FirstChanceExceptionEventArgs : EventArgs
	{
		// Token: 0x060042A6 RID: 17062 RVA: 0x00169322 File Offset: 0x00167522
		// Note: this type is marked as 'beforefieldinit'.
		static FirstChanceExceptionEventArgs()
		{
			Il2CppClassPointerStore<FirstChanceExceptionEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.ExceptionServices", "FirstChanceExceptionEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FirstChanceExceptionEventArgs>.NativeClassPtr);
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x000328E4 File Offset: 0x00030AE4
		public FirstChanceExceptionEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
