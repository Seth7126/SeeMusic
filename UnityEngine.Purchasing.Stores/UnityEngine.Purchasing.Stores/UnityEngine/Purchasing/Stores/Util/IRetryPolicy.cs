using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Stores.Util
{
	// Token: 0x020000CF RID: 207
	public class IRetryPolicy : Il2CppObjectBase
	{
		// Token: 0x060007F4 RID: 2036 RVA: 0x0002532C File Offset: 0x0002352C
		[CallerCount(0)]
		public unsafe virtual void Invoke(Action<Action> actionToTry, Action onRetryAction = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(actionToTry);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onRetryAction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRetryPolicy.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_Action_1_Action_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x000253A8 File Offset: 0x000235A8
		// Note: this type is marked as 'beforefieldinit'.
		static IRetryPolicy()
		{
			Il2CppClassPointerStore<IRetryPolicy>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Stores.Util", "IRetryPolicy");
			IRetryPolicy.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_Action_1_Action_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRetryPolicy>.NativeClassPtr, 100664050);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x000026D3 File Offset: 0x000008D3
		public IRetryPolicy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_Action_1_Action_Action_0;
	}
}
