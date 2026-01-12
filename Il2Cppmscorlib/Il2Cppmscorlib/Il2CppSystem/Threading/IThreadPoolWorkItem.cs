using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000296 RID: 662
	public class IThreadPoolWorkItem : Il2CppObjectBase
	{
		// Token: 0x06002071 RID: 8305 RVA: 0x000BDD80 File Offset: 0x000BBF80
		[CallerCount(0)]
		public unsafe virtual void ExecuteWorkItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IThreadPoolWorkItem.NativeMethodInfoPtr_ExecuteWorkItem_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000BDDD0 File Offset: 0x000BBFD0
		[CallerCount(0)]
		public unsafe virtual void MarkAborted(ThreadAbortException tae)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tae);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IThreadPoolWorkItem.NativeMethodInfoPtr_MarkAborted_Public_Abstract_Virtual_New_Void_ThreadAbortException_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x000BDE34 File Offset: 0x000BC034
		// Note: this type is marked as 'beforefieldinit'.
		static IThreadPoolWorkItem()
		{
			Il2CppClassPointerStore<IThreadPoolWorkItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "IThreadPoolWorkItem");
			IThreadPoolWorkItem.NativeMethodInfoPtr_ExecuteWorkItem_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IThreadPoolWorkItem>.NativeClassPtr, 100668192);
			IThreadPoolWorkItem.NativeMethodInfoPtr_MarkAborted_Public_Abstract_Virtual_New_Void_ThreadAbortException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IThreadPoolWorkItem>.NativeClassPtr, 100668193);
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x000068BA File Offset: 0x00004ABA
		public IThreadPoolWorkItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001EF0 RID: 7920
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteWorkItem_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04001EF1 RID: 7921
		private static readonly IntPtr NativeMethodInfoPtr_MarkAborted_Public_Abstract_Virtual_New_Void_ThreadAbortException_0;
	}
}
