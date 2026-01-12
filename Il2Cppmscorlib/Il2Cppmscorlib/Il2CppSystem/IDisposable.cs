using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem
{
	// Token: 0x02000101 RID: 257
	public class IDisposable : Il2CppObjectBase
	{
		// Token: 0x06000D75 RID: 3445 RVA: 0x00050CD4 File Offset: 0x0004EED4
		[CallerCount(0)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDisposable.NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00050D21 File Offset: 0x0004EF21
		// Note: this type is marked as 'beforefieldinit'.
		static IDisposable()
		{
			Il2CppClassPointerStore<IDisposable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "IDisposable");
			IDisposable.NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDisposable>.NativeClassPtr, 100665321);
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x000068BA File Offset: 0x00004ABA
		public IDisposable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C9B RID: 3227
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0;
	}
}
