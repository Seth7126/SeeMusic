using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace NatML.API.Services
{
	// Token: 0x0200005B RID: 91
	public sealed class ArchivePredictorInput : PredictorInput
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x00014C40 File Offset: 0x00012E40
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArchivePredictorInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArchivePredictorInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArchivePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00014C8B File Offset: 0x00012E8B
		// Note: this type is marked as 'beforefieldinit'.
		static ArchivePredictorInput()
		{
			Il2CppClassPointerStore<ArchivePredictorInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "ArchivePredictorInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArchivePredictorInput>.NativeClassPtr);
			ArchivePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArchivePredictorInput>.NativeClassPtr, 100663654);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00014BB0 File Offset: 0x00012DB0
		public ArchivePredictorInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
