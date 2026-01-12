using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200025D RID: 605
	public class IDeferredDisposable : Il2CppObjectBase
	{
		// Token: 0x06001D50 RID: 7504 RVA: 0x000AF740 File Offset: 0x000AD940
		[CallerCount(0)]
		public unsafe virtual void OnFinalRelease(bool disposed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDeferredDisposable.NativeMethodInfoPtr_OnFinalRelease_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x000AF79F File Offset: 0x000AD99F
		// Note: this type is marked as 'beforefieldinit'.
		static IDeferredDisposable()
		{
			Il2CppClassPointerStore<IDeferredDisposable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "IDeferredDisposable");
			IDeferredDisposable.NativeMethodInfoPtr_OnFinalRelease_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDeferredDisposable>.NativeClassPtr, 100667830);
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x000068BA File Offset: 0x00004ABA
		public IDeferredDisposable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001CCB RID: 7371
		private static readonly IntPtr NativeMethodInfoPtr_OnFinalRelease_Public_Abstract_Virtual_New_Void_Boolean_0;
	}
}
