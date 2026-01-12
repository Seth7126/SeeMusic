using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000086 RID: 134
	public class ParentSymbol : Symbol
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x00028968 File Offset: 0x00026B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972458, XrefRangeEnd = 972466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToChildList(Symbol sym)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParentSymbol.NativeMethodInfoPtr_AddToChildList_Public_Void_Symbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000289C4 File Offset: 0x00026BC4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParentSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParentSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParentSymbol.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00028A10 File Offset: 0x00026C10
		// Note: this type is marked as 'beforefieldinit'.
		static ParentSymbol()
		{
			Il2CppClassPointerStore<ParentSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ParentSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParentSymbol>.NativeClassPtr);
			ParentSymbol.NativeFieldInfoPtr_firstChild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParentSymbol>.NativeClassPtr, "firstChild");
			ParentSymbol.NativeFieldInfoPtr__lastChild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParentSymbol>.NativeClassPtr, "_lastChild");
			ParentSymbol.NativeMethodInfoPtr_AddToChildList_Public_Void_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParentSymbol>.NativeClassPtr, 100664200);
			ParentSymbol.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParentSymbol>.NativeClassPtr, 100664201);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000264D4 File Offset: 0x000246D4
		public ParentSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x00028A90 File Offset: 0x00026C90
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x00028AC4 File Offset: 0x00026CC4
		public unsafe Symbol firstChild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParentSymbol.NativeFieldInfoPtr_firstChild);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParentSymbol.NativeFieldInfoPtr_firstChild), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x00028AEC File Offset: 0x00026CEC
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x00028B20 File Offset: 0x00026D20
		public unsafe Symbol _lastChild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParentSymbol.NativeFieldInfoPtr__lastChild);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParentSymbol.NativeFieldInfoPtr__lastChild), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007B9 RID: 1977
		private static readonly IntPtr NativeFieldInfoPtr_firstChild;

		// Token: 0x040007BA RID: 1978
		private static readonly IntPtr NativeFieldInfoPtr__lastChild;

		// Token: 0x040007BB RID: 1979
		private static readonly IntPtr NativeMethodInfoPtr_AddToChildList_Public_Void_Symbol_0;

		// Token: 0x040007BC RID: 1980
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
