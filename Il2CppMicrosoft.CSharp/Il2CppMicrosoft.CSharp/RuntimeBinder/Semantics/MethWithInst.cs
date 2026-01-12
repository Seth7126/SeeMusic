using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000D9 RID: 217
	public sealed class MethWithInst : MethPropWithInst
	{
		// Token: 0x06000AD4 RID: 2772 RVA: 0x00040780 File Offset: 0x0003E980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975845, XrefRangeEnd = 975852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethWithInst(MethodSymbol meth, AggregateType ats)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethWithInst>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(meth);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethWithInst.NativeMethodInfoPtr__ctor_Public_Void_MethodSymbol_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x000407FC File Offset: 0x0003E9FC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 975859, RefRangeEnd = 975863, XrefRangeStart = 975852, XrefRangeEnd = 975859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethWithInst(MethodSymbol meth, AggregateType ats, TypeArray typeArgs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethWithInst>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(meth);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethWithInst.NativeMethodInfoPtr__ctor_Public_Void_MethodSymbol_AggregateType_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00040890 File Offset: 0x0003EA90
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 975881, RefRangeEnd = 975888, XrefRangeStart = 975863, XrefRangeEnd = 975881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethWithInst(MethPropWithInst mpwi)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethWithInst>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mpwi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethWithInst.NativeMethodInfoPtr__ctor_Public_Void_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x000408F4 File Offset: 0x0003EAF4
		// Note: this type is marked as 'beforefieldinit'.
		static MethWithInst()
		{
			Il2CppClassPointerStore<MethWithInst>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MethWithInst");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethWithInst>.NativeClassPtr);
			MethWithInst.NativeMethodInfoPtr__ctor_Public_Void_MethodSymbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethWithInst>.NativeClassPtr, 100664839);
			MethWithInst.NativeMethodInfoPtr__ctor_Public_Void_MethodSymbol_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethWithInst>.NativeClassPtr, 100664840);
			MethWithInst.NativeMethodInfoPtr__ctor_Public_Void_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethWithInst>.NativeClassPtr, 100664841);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00040960 File Offset: 0x0003EB60
		public MethWithInst(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethodSymbol_AggregateType_0;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethodSymbol_AggregateType_TypeArray_0;

		// Token: 0x04000B03 RID: 2819
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethPropWithInst_0;
	}
}
