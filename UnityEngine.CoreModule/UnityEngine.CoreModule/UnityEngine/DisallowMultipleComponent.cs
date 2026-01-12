using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200054C RID: 1356
	public sealed class DisallowMultipleComponent : Attribute
	{
		// Token: 0x06001C34 RID: 7220 RVA: 0x00058E58 File Offset: 0x00057058
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisallowMultipleComponent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisallowMultipleComponent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisallowMultipleComponent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00058EA3 File Offset: 0x000570A3
		// Note: this type is marked as 'beforefieldinit'.
		static DisallowMultipleComponent()
		{
			Il2CppClassPointerStore<DisallowMultipleComponent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "DisallowMultipleComponent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisallowMultipleComponent>.NativeClassPtr);
			DisallowMultipleComponent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisallowMultipleComponent>.NativeClassPtr, 100665318);
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x000020D4 File Offset: 0x000002D4
		public DisallowMultipleComponent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011B5 RID: 4533
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
