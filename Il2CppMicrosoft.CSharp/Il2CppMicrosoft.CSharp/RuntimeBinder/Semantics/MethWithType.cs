using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000D4 RID: 212
	public sealed class MethWithType : MethPropWithType
	{
		// Token: 0x06000ABB RID: 2747 RVA: 0x0003FF9C File Offset: 0x0003E19C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethWithType()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethWithType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethWithType.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0003FFE8 File Offset: 0x0003E1E8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 975663, RefRangeEnd = 975676, XrefRangeStart = 975663, XrefRangeEnd = 975676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethWithType(MethodSymbol meth, AggregateType ats)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethWithType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(meth);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethWithType.NativeMethodInfoPtr__ctor_Public_Void_MethodSymbol_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00040064 File Offset: 0x0003E264
		// Note: this type is marked as 'beforefieldinit'.
		static MethWithType()
		{
			Il2CppClassPointerStore<MethWithType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MethWithType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethWithType>.NativeClassPtr);
			MethWithType.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethWithType>.NativeClassPtr, 100664826);
			MethWithType.NativeMethodInfoPtr__ctor_Public_Void_MethodSymbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethWithType>.NativeClassPtr, 100664827);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x000400BC File Offset: 0x0003E2BC
		public MethWithType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000AF3 RID: 2803
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000AF4 RID: 2804
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethodSymbol_AggregateType_0;
	}
}
