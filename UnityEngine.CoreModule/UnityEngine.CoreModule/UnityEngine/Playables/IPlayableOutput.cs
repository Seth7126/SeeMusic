using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Playables
{
	// Token: 0x02000923 RID: 2339
	public class IPlayableOutput : Il2CppObjectBase
	{
		// Token: 0x060031FF RID: 12799 RVA: 0x000A1D0C File Offset: 0x0009FF0C
		[CallerCount(0)]
		public unsafe virtual PlayableOutputHandle GetHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPlayableOutput.NativeMethodInfoPtr_GetHandle_Public_Abstract_Virtual_New_PlayableOutputHandle_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x000A1D67 File Offset: 0x0009FF67
		// Note: this type is marked as 'beforefieldinit'.
		static IPlayableOutput()
		{
			Il2CppClassPointerStore<IPlayableOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "IPlayableOutput");
			IPlayableOutput.NativeMethodInfoPtr_GetHandle_Public_Abstract_Virtual_New_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPlayableOutput>.NativeClassPtr, 100666995);
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x000048D8 File Offset: 0x00002AD8
		public IPlayableOutput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001FCB RID: 8139
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Abstract_Virtual_New_PlayableOutputHandle_0;
	}
}
