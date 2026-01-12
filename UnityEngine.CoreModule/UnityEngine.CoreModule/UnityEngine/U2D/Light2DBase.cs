using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.U2D
{
	// Token: 0x02000680 RID: 1664
	public class Light2DBase : MonoBehaviour
	{
		// Token: 0x060022B6 RID: 8886 RVA: 0x0006FD64 File Offset: 0x0006DF64
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Light2DBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Light2DBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x0006FDAF File Offset: 0x0006DFAF
		// Note: this type is marked as 'beforefieldinit'.
		static Light2DBase()
		{
			Il2CppClassPointerStore<Light2DBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.U2D", "Light2DBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Light2DBase>.NativeClassPtr);
			Light2DBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBase>.NativeClassPtr, 100665932);
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x0006FDE8 File Offset: 0x0006DFE8
		public Light2DBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001595 RID: 5525
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
