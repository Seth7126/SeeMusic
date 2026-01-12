using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace ForieroEngine.Threading.Unity
{
	// Token: 0x020000AE RID: 174
	public class IThreadRunner : Il2CppObjectBase
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x0001842C File Offset: 0x0001662C
		[CallerCount(0)]
		public unsafe virtual void Execute(Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IThreadRunner.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00018490 File Offset: 0x00016690
		// Note: this type is marked as 'beforefieldinit'.
		static IThreadRunner()
		{
			Il2CppClassPointerStore<IThreadRunner>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Threading.Unity", "IThreadRunner");
			IThreadRunner.NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IThreadRunner>.NativeClassPtr, 100663790);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000BB70 File Offset: 0x00009D70
		public IThreadRunner(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Abstract_Virtual_New_Void_Action_0;
	}
}
