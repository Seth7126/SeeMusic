using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000164 RID: 356
	public sealed class VolumeComponentDeprecated : Attribute
	{
		// Token: 0x06001172 RID: 4466 RVA: 0x0005573C File Offset: 0x0005393C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VolumeComponentDeprecated()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VolumeComponentDeprecated>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VolumeComponentDeprecated.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x00055787 File Offset: 0x00053987
		// Note: this type is marked as 'beforefieldinit'.
		static VolumeComponentDeprecated()
		{
			Il2CppClassPointerStore<VolumeComponentDeprecated>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "VolumeComponentDeprecated");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VolumeComponentDeprecated>.NativeClassPtr);
			VolumeComponentDeprecated.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VolumeComponentDeprecated>.NativeClassPtr, 100665170);
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x000020D4 File Offset: 0x000002D4
		public VolumeComponentDeprecated(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CE4 RID: 3300
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
