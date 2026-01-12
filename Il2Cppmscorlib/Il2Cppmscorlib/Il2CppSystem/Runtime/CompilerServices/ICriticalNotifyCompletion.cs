using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000574 RID: 1396
	public class ICriticalNotifyCompletion : Il2CppObjectBase
	{
		// Token: 0x06004342 RID: 17218 RVA: 0x0016BB20 File Offset: 0x00169D20
		[CallerCount(0)]
		public unsafe virtual void UnsafeOnCompleted(Action continuation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICriticalNotifyCompletion.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Abstract_Virtual_New_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004343 RID: 17219 RVA: 0x0016BB84 File Offset: 0x00169D84
		// Note: this type is marked as 'beforefieldinit'.
		static ICriticalNotifyCompletion()
		{
			Il2CppClassPointerStore<ICriticalNotifyCompletion>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "ICriticalNotifyCompletion");
			ICriticalNotifyCompletion.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Abstract_Virtual_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICriticalNotifyCompletion>.NativeClassPtr, 100672233);
		}

		// Token: 0x06004344 RID: 17220 RVA: 0x000068BA File Offset: 0x00004ABA
		public ICriticalNotifyCompletion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400384D RID: 14413
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeOnCompleted_Public_Abstract_Virtual_New_Void_Action_0;
	}
}
