using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Errors
{
	// Token: 0x020000DE RID: 222
	public sealed class SymWithTypeMemo : Object
	{
		// Token: 0x06000ADD RID: 2781 RVA: 0x00040A64 File Offset: 0x0003EC64
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SymWithTypeMemo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymWithTypeMemo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymWithTypeMemo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00040AB0 File Offset: 0x0003ECB0
		// Note: this type is marked as 'beforefieldinit'.
		static SymWithTypeMemo()
		{
			Il2CppClassPointerStore<SymWithTypeMemo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Errors", "SymWithTypeMemo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymWithTypeMemo>.NativeClassPtr);
			SymWithTypeMemo.NativeFieldInfoPtr_sym = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymWithTypeMemo>.NativeClassPtr, "sym");
			SymWithTypeMemo.NativeFieldInfoPtr_ats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymWithTypeMemo>.NativeClassPtr, "ats");
			SymWithTypeMemo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymWithTypeMemo>.NativeClassPtr, 100664844);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x000020F4 File Offset: 0x000002F4
		public SymWithTypeMemo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x00040B1C File Offset: 0x0003ED1C
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x00040B50 File Offset: 0x0003ED50
		public unsafe Symbol sym
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymWithTypeMemo.NativeFieldInfoPtr_sym);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymWithTypeMemo.NativeFieldInfoPtr_sym), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x00040B78 File Offset: 0x0003ED78
		// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x00040BAC File Offset: 0x0003EDAC
		public unsafe AggregateType ats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymWithTypeMemo.NativeFieldInfoPtr_ats);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymWithTypeMemo.NativeFieldInfoPtr_ats), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B50 RID: 2896
		private static readonly IntPtr NativeFieldInfoPtr_sym;

		// Token: 0x04000B51 RID: 2897
		private static readonly IntPtr NativeFieldInfoPtr_ats;

		// Token: 0x04000B52 RID: 2898
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
