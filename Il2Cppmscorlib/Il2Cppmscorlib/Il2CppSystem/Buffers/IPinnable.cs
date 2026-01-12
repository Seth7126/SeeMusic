using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Buffers
{
	// Token: 0x0200074B RID: 1867
	public class IPinnable : Il2CppObjectBase
	{
		// Token: 0x06005B98 RID: 23448 RVA: 0x001F3564 File Offset: 0x001F1764
		[CallerCount(0)]
		public unsafe virtual void Unpin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPinnable.NativeMethodInfoPtr_Unpin_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B99 RID: 23449 RVA: 0x001F35B1 File Offset: 0x001F17B1
		// Note: this type is marked as 'beforefieldinit'.
		static IPinnable()
		{
			Il2CppClassPointerStore<IPinnable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Buffers", "IPinnable");
			IPinnable.NativeMethodInfoPtr_Unpin_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPinnable>.NativeClassPtr, 100675596);
		}

		// Token: 0x06005B9A RID: 23450 RVA: 0x000068BA File Offset: 0x00004ABA
		public IPinnable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004C95 RID: 19605
		private static readonly IntPtr NativeMethodInfoPtr_Unpin_Public_Abstract_Virtual_New_Void_0;
	}
}
