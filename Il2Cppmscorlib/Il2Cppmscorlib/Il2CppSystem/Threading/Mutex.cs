using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002AA RID: 682
	public sealed class Mutex : WaitHandle
	{
		// Token: 0x0600215B RID: 8539 RVA: 0x000C28D9 File Offset: 0x000C0AD9
		// Note: this type is marked as 'beforefieldinit'.
		static Mutex()
		{
			Il2CppClassPointerStore<Mutex>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "Mutex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Mutex>.NativeClassPtr);
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x000B8298 File Offset: 0x000B6498
		public Mutex(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
