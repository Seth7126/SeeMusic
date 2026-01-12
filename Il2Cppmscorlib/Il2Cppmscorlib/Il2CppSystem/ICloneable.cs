using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000FC RID: 252
	public class ICloneable : Il2CppObjectBase
	{
		// Token: 0x06000D56 RID: 3414 RVA: 0x0005007C File Offset: 0x0004E27C
		[CallerCount(0)]
		public unsafe virtual Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICloneable.NativeMethodInfoPtr_Clone_Public_Abstract_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x000500DD File Offset: 0x0004E2DD
		// Note: this type is marked as 'beforefieldinit'.
		static ICloneable()
		{
			Il2CppClassPointerStore<ICloneable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ICloneable");
			ICloneable.NativeMethodInfoPtr_Clone_Public_Abstract_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICloneable>.NativeClassPtr, 100665300);
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x000068BA File Offset: 0x00004ABA
		public ICloneable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C86 RID: 3206
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Abstract_Virtual_New_Object_0;
	}
}
