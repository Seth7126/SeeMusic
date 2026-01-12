using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000573 RID: 1395
	public class IAsyncStateMachine : Il2CppObjectBase
	{
		// Token: 0x0600433E RID: 17214 RVA: 0x0016BA1C File Offset: 0x00169C1C
		[CallerCount(0)]
		public unsafe virtual void MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAsyncStateMachine.NativeMethodInfoPtr_MoveNext_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600433F RID: 17215 RVA: 0x0016BA6C File Offset: 0x00169C6C
		[CallerCount(0)]
		public unsafe virtual void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAsyncStateMachine.NativeMethodInfoPtr_SetStateMachine_Public_Abstract_Virtual_New_Void_IAsyncStateMachine_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004340 RID: 17216 RVA: 0x0016BAD0 File Offset: 0x00169CD0
		// Note: this type is marked as 'beforefieldinit'.
		static IAsyncStateMachine()
		{
			Il2CppClassPointerStore<IAsyncStateMachine>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "IAsyncStateMachine");
			IAsyncStateMachine.NativeMethodInfoPtr_MoveNext_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAsyncStateMachine>.NativeClassPtr, 100672231);
			IAsyncStateMachine.NativeMethodInfoPtr_SetStateMachine_Public_Abstract_Virtual_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAsyncStateMachine>.NativeClassPtr, 100672232);
		}

		// Token: 0x06004341 RID: 17217 RVA: 0x000068BA File Offset: 0x00004ABA
		public IAsyncStateMachine(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400384B RID: 14411
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400384C RID: 14412
		private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Public_Abstract_Virtual_New_Void_IAsyncStateMachine_0;
	}
}
