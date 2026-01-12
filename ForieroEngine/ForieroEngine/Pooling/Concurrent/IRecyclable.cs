using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace ForieroEngine.Pooling.Concurrent
{
	// Token: 0x020000A6 RID: 166
	public class IRecyclable : Il2CppObjectBase
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x00016F80 File Offset: 0x00015180
		[CallerCount(0)]
		public unsafe virtual void Recycle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRecyclable.NativeMethodInfoPtr_Recycle_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00016FD0 File Offset: 0x000151D0
		[CallerCount(0)]
		public unsafe virtual void Bind(ReleaseInstanceDelegate releaser)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(releaser);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRecyclable.NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_Void_ReleaseInstanceDelegate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00017034 File Offset: 0x00015234
		[CallerCount(0)]
		public unsafe virtual void OnAcquire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRecyclable.NativeMethodInfoPtr_OnAcquire_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00017084 File Offset: 0x00015284
		// Note: this type is marked as 'beforefieldinit'.
		static IRecyclable()
		{
			Il2CppClassPointerStore<IRecyclable>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Pooling.Concurrent", "IRecyclable");
			IRecyclable.NativeMethodInfoPtr_Recycle_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRecyclable>.NativeClassPtr, 100663751);
			IRecyclable.NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_Void_ReleaseInstanceDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRecyclable>.NativeClassPtr, 100663752);
			IRecyclable.NativeMethodInfoPtr_OnAcquire_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRecyclable>.NativeClassPtr, 100663753);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0000BB70 File Offset: 0x00009D70
		public IRecyclable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr_Recycle_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_Void_ReleaseInstanceDelegate_0;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_OnAcquire_Public_Abstract_Virtual_New_Void_0;
	}
}
