using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020005C7 RID: 1479
	public class YieldInstruction : Object
	{
		// Token: 0x06001EB3 RID: 7859 RVA: 0x000638BC File Offset: 0x00061ABC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe YieldInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<YieldInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YieldInstruction.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x00063907 File Offset: 0x00061B07
		// Note: this type is marked as 'beforefieldinit'.
		static YieldInstruction()
		{
			Il2CppClassPointerStore<YieldInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "YieldInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<YieldInstruction>.NativeClassPtr);
			YieldInstruction.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YieldInstruction>.NativeClassPtr, 100665582);
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x000039F2 File Offset: 0x00001BF2
		public YieldInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400133F RID: 4927
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
