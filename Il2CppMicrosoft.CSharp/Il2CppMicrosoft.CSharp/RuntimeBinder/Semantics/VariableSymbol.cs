using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000094 RID: 148
	public class VariableSymbol : Symbol
	{
		// Token: 0x06000726 RID: 1830 RVA: 0x0002BB60 File Offset: 0x00029D60
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VariableSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VariableSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VariableSymbol.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0002BBAC File Offset: 0x00029DAC
		// Note: this type is marked as 'beforefieldinit'.
		static VariableSymbol()
		{
			Il2CppClassPointerStore<VariableSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "VariableSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VariableSymbol>.NativeClassPtr);
			VariableSymbol.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VariableSymbol>.NativeClassPtr, "type");
			VariableSymbol.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VariableSymbol>.NativeClassPtr, 100664285);
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x000264D4 File Offset: 0x000246D4
		public VariableSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x0002BC04 File Offset: 0x00029E04
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x0002BC38 File Offset: 0x00029E38
		public unsafe CType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VariableSymbol.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VariableSymbol.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400084E RID: 2126
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x0400084F RID: 2127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
