using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002D9 RID: 729
	public class IRevertibleChangeTracking : Il2CppObjectBase
	{
		// Token: 0x06002A13 RID: 10771 RVA: 0x000D2C6C File Offset: 0x000D0E6C
		[CallerCount(0)]
		public unsafe virtual void RejectChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRevertibleChangeTracking.NativeMethodInfoPtr_RejectChanges_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x000D2CB9 File Offset: 0x000D0EB9
		// Note: this type is marked as 'beforefieldinit'.
		static IRevertibleChangeTracking()
		{
			Il2CppClassPointerStore<IRevertibleChangeTracking>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "IRevertibleChangeTracking");
			IRevertibleChangeTracking.NativeMethodInfoPtr_RejectChanges_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRevertibleChangeTracking>.NativeClassPtr, 100668351);
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x00014B1A File Offset: 0x00012D1A
		public IRevertibleChangeTracking(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002121 RID: 8481
		private static readonly IntPtr NativeMethodInfoPtr_RejectChanges_Public_Abstract_Virtual_New_Void_0;
	}
}
