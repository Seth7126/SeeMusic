using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace NatML.API.Services
{
	// Token: 0x02000059 RID: 89
	public sealed class DeletePredictorInput : PredictorInput
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x00014B2C File Offset: 0x00012D2C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeletePredictorInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeletePredictorInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeletePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00014B77 File Offset: 0x00012D77
		// Note: this type is marked as 'beforefieldinit'.
		static DeletePredictorInput()
		{
			Il2CppClassPointerStore<DeletePredictorInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "DeletePredictorInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeletePredictorInput>.NativeClassPtr);
			DeletePredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeletePredictorInput>.NativeClassPtr, 100663652);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00014BB0 File Offset: 0x00012DB0
		public DeletePredictorInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
