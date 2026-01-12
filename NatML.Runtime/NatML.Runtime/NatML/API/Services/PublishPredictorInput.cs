using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace NatML.API.Services
{
	// Token: 0x0200005A RID: 90
	public sealed class PublishPredictorInput : PredictorInput
	{
		// Token: 0x0600044E RID: 1102 RVA: 0x00014BBC File Offset: 0x00012DBC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PublishPredictorInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PublishPredictorInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PublishPredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00014C07 File Offset: 0x00012E07
		// Note: this type is marked as 'beforefieldinit'.
		static PublishPredictorInput()
		{
			Il2CppClassPointerStore<PublishPredictorInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "PublishPredictorInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PublishPredictorInput>.NativeClassPtr);
			PublishPredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PublishPredictorInput>.NativeClassPtr, 100663653);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00014BB0 File Offset: 0x00012DB0
		public PublishPredictorInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
