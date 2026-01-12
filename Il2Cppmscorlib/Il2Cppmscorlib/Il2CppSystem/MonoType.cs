using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000212 RID: 530
	public sealed class MonoType : RuntimeType
	{
		// Token: 0x06001A3E RID: 6718 RVA: 0x0009F249 File Offset: 0x0009D449
		// Note: this type is marked as 'beforefieldinit'.
		static MonoType()
		{
			Il2CppClassPointerStore<MonoType>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MonoType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoType>.NativeClassPtr);
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x00094B7C File Offset: 0x00092D7C
		public MonoType(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
