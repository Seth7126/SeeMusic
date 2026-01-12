using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000313 RID: 787
	public class ITaskCompletionAction : Il2CppObjectBase
	{
		// Token: 0x060025B3 RID: 9651 RVA: 0x000D7D8C File Offset: 0x000D5F8C
		[CallerCount(0)]
		public unsafe virtual void Invoke(Task completingTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(completingTask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITaskCompletionAction.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_Task_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060025B4 RID: 9652 RVA: 0x000D7DF0 File Offset: 0x000D5FF0
		public unsafe virtual bool InvokeMayRunArbitraryCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITaskCompletionAction.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x000D7E4C File Offset: 0x000D604C
		// Note: this type is marked as 'beforefieldinit'.
		static ITaskCompletionAction()
		{
			Il2CppClassPointerStore<ITaskCompletionAction>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ITaskCompletionAction");
			ITaskCompletionAction.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITaskCompletionAction>.NativeClassPtr, 100668764);
			ITaskCompletionAction.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITaskCompletionAction>.NativeClassPtr, 100668765);
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x000068BA File Offset: 0x00004ABA
		public ITaskCompletionAction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002286 RID: 8838
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_Task_0;

		// Token: 0x04002287 RID: 8839
		private static readonly IntPtr NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Abstract_Virtual_New_get_Boolean_0;
	}
}
