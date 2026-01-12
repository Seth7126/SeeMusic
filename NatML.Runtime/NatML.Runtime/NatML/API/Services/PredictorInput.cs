using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace NatML.API.Services
{
	// Token: 0x02000055 RID: 85
	public class PredictorInput : Object
	{
		// Token: 0x06000419 RID: 1049 RVA: 0x000140A8 File Offset: 0x000122A8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PredictorInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PredictorInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000140F4 File Offset: 0x000122F4
		// Note: this type is marked as 'beforefieldinit'.
		static PredictorInput()
		{
			Il2CppClassPointerStore<PredictorInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "PredictorInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredictorInput>.NativeClassPtr);
			PredictorInput.NativeFieldInfoPtr_tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredictorInput>.NativeClassPtr, "tag");
			PredictorInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredictorInput>.NativeClassPtr, 100663648);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00002833 File Offset: 0x00000A33
		public PredictorInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0001414C File Offset: 0x0001234C
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x00014175 File Offset: 0x00012375
		public unsafe string tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorInput.NativeFieldInfoPtr_tag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PredictorInput.NativeFieldInfoPtr_tag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeFieldInfoPtr_tag;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
