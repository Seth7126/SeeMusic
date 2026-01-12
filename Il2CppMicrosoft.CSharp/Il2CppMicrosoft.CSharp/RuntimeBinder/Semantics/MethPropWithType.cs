using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000D3 RID: 211
	public class MethPropWithType : SymWithType
	{
		// Token: 0x06000AB7 RID: 2743 RVA: 0x0003FE70 File Offset: 0x0003E070
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethPropWithType()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethPropWithType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethPropWithType.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0003FEBC File Offset: 0x0003E0BC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 975663, RefRangeEnd = 975676, XrefRangeStart = 975663, XrefRangeEnd = 975676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethPropWithType(MethodOrPropertySymbol mps, AggregateType ats)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethPropWithType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mps);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethPropWithType.NativeMethodInfoPtr__ctor_Public_Void_MethodOrPropertySymbol_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0003FF38 File Offset: 0x0003E138
		// Note: this type is marked as 'beforefieldinit'.
		static MethPropWithType()
		{
			Il2CppClassPointerStore<MethPropWithType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MethPropWithType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethPropWithType>.NativeClassPtr);
			MethPropWithType.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethPropWithType>.NativeClassPtr, 100664824);
			MethPropWithType.NativeMethodInfoPtr__ctor_Public_Void_MethodOrPropertySymbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethPropWithType>.NativeClassPtr, 100664825);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0003FF90 File Offset: 0x0003E190
		public MethPropWithType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000AF1 RID: 2801
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000AF2 RID: 2802
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethodOrPropertySymbol_AggregateType_0;
	}
}
