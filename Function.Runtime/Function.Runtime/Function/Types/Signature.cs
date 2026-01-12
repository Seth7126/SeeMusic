using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Function.Types
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class Signature : Object
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x00005300 File Offset: 0x00003500
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Signature()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Signature>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Signature.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000534C File Offset: 0x0000354C
		// Note: this type is marked as 'beforefieldinit'.
		static Signature()
		{
			Il2CppClassPointerStore<Signature>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Types", "Signature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Signature>.NativeClassPtr);
			Signature.NativeFieldInfoPtr_inputs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Signature>.NativeClassPtr, "inputs");
			Signature.NativeFieldInfoPtr_outputs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Signature>.NativeClassPtr, "outputs");
			Signature.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Signature>.NativeClassPtr, 100663336);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000025B8 File Offset: 0x000007B8
		public Signature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000053B8 File Offset: 0x000035B8
		// (set) Token: 0x060000ED RID: 237 RVA: 0x000053EC File Offset: 0x000035EC
		public unsafe Il2CppReferenceArray<Parameter> inputs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Signature.NativeFieldInfoPtr_inputs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Parameter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Signature.NativeFieldInfoPtr_inputs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00005414 File Offset: 0x00003614
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00005448 File Offset: 0x00003648
		public unsafe Il2CppReferenceArray<Parameter> outputs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Signature.NativeFieldInfoPtr_outputs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Parameter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Signature.NativeFieldInfoPtr_outputs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_inputs;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeFieldInfoPtr_outputs;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
