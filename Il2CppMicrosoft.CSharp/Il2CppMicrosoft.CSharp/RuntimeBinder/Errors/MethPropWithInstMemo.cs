using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Errors
{
	// Token: 0x020000DF RID: 223
	public sealed class MethPropWithInstMemo : Object
	{
		// Token: 0x06000AE4 RID: 2788 RVA: 0x00040BD4 File Offset: 0x0003EDD4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethPropWithInstMemo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethPropWithInstMemo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethPropWithInstMemo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00040C20 File Offset: 0x0003EE20
		// Note: this type is marked as 'beforefieldinit'.
		static MethPropWithInstMemo()
		{
			Il2CppClassPointerStore<MethPropWithInstMemo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Errors", "MethPropWithInstMemo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethPropWithInstMemo>.NativeClassPtr);
			MethPropWithInstMemo.NativeFieldInfoPtr_sym = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethPropWithInstMemo>.NativeClassPtr, "sym");
			MethPropWithInstMemo.NativeFieldInfoPtr_ats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethPropWithInstMemo>.NativeClassPtr, "ats");
			MethPropWithInstMemo.NativeFieldInfoPtr_typeArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethPropWithInstMemo>.NativeClassPtr, "typeArgs");
			MethPropWithInstMemo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethPropWithInstMemo>.NativeClassPtr, 100664845);
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x000020F4 File Offset: 0x000002F4
		public MethPropWithInstMemo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00040CA0 File Offset: 0x0003EEA0
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x00040CD4 File Offset: 0x0003EED4
		public unsafe Symbol sym
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethPropWithInstMemo.NativeFieldInfoPtr_sym);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethPropWithInstMemo.NativeFieldInfoPtr_sym), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x00040CFC File Offset: 0x0003EEFC
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x00040D30 File Offset: 0x0003EF30
		public unsafe AggregateType ats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethPropWithInstMemo.NativeFieldInfoPtr_ats);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethPropWithInstMemo.NativeFieldInfoPtr_ats), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x00040D58 File Offset: 0x0003EF58
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x00040D8C File Offset: 0x0003EF8C
		public unsafe TypeArray typeArgs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethPropWithInstMemo.NativeFieldInfoPtr_typeArgs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethPropWithInstMemo.NativeFieldInfoPtr_typeArgs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B53 RID: 2899
		private static readonly IntPtr NativeFieldInfoPtr_sym;

		// Token: 0x04000B54 RID: 2900
		private static readonly IntPtr NativeFieldInfoPtr_ats;

		// Token: 0x04000B55 RID: 2901
		private static readonly IntPtr NativeFieldInfoPtr_typeArgs;

		// Token: 0x04000B56 RID: 2902
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
