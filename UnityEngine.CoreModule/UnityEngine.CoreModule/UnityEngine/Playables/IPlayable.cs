using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Playables
{
	// Token: 0x02000921 RID: 2337
	public class IPlayable : Il2CppObjectBase
	{
		// Token: 0x060031F2 RID: 12786 RVA: 0x000A1850 File Offset: 0x0009FA50
		[CallerCount(0)]
		public unsafe virtual PlayableHandle GetHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPlayable.NativeMethodInfoPtr_GetHandle_Public_Abstract_Virtual_New_PlayableHandle_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x000A18AB File Offset: 0x0009FAAB
		// Note: this type is marked as 'beforefieldinit'.
		static IPlayable()
		{
			Il2CppClassPointerStore<IPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "IPlayable");
			IPlayable.NativeMethodInfoPtr_GetHandle_Public_Abstract_Virtual_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPlayable>.NativeClassPtr, 100666986);
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x000048D8 File Offset: 0x00002AD8
		public IPlayable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001FC2 RID: 8130
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Abstract_Virtual_New_PlayableHandle_0;
	}
}
