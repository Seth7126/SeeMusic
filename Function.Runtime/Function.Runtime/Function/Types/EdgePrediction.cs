using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Function.Types
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class EdgePrediction : Prediction
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x00004C60 File Offset: 0x00002E60
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EdgePrediction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EdgePrediction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EdgePrediction.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004CAB File Offset: 0x00002EAB
		// Note: this type is marked as 'beforefieldinit'.
		static EdgePrediction()
		{
			Il2CppClassPointerStore<EdgePrediction>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Types", "EdgePrediction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EdgePrediction>.NativeClassPtr);
			EdgePrediction.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EdgePrediction>.NativeClassPtr, 100663334);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004AFC File Offset: 0x00002CFC
		public EdgePrediction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
