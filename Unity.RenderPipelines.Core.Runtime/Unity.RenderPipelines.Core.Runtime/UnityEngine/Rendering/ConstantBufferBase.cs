using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200008C RID: 140
	public class ConstantBufferBase : Object
	{
		// Token: 0x0600077E RID: 1918 RVA: 0x000232C4 File Offset: 0x000214C4
		[CallerCount(0)]
		public unsafe virtual void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConstantBufferBase.NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00023314 File Offset: 0x00021514
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstantBufferBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstantBufferBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantBufferBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00023360 File Offset: 0x00021560
		// Note: this type is marked as 'beforefieldinit'.
		static ConstantBufferBase()
		{
			Il2CppClassPointerStore<ConstantBufferBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ConstantBufferBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConstantBufferBase>.NativeClassPtr);
			ConstantBufferBase.NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBufferBase>.NativeClassPtr, 100663999);
			ConstantBufferBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantBufferBase>.NativeClassPtr, 100664000);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ConstantBufferBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400054D RID: 1357
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400054E RID: 1358
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
