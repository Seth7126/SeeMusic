using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000D5 RID: 213
	public sealed class PropWithType : MethPropWithType
	{
		// Token: 0x06000ABF RID: 2751 RVA: 0x000400C8 File Offset: 0x0003E2C8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 975663, RefRangeEnd = 975676, XrefRangeStart = 975663, XrefRangeEnd = 975676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropWithType(PropertySymbol prop, AggregateType ats)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropWithType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prop);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropWithType.NativeMethodInfoPtr__ctor_Public_Void_PropertySymbol_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00040144 File Offset: 0x0003E344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975796, XrefRangeEnd = 975804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropWithType(SymWithType swt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropWithType>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropWithType.NativeMethodInfoPtr__ctor_Public_Void_SymWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x000401A8 File Offset: 0x0003E3A8
		// Note: this type is marked as 'beforefieldinit'.
		static PropWithType()
		{
			Il2CppClassPointerStore<PropWithType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "PropWithType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropWithType>.NativeClassPtr);
			PropWithType.NativeMethodInfoPtr__ctor_Public_Void_PropertySymbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropWithType>.NativeClassPtr, 100664828);
			PropWithType.NativeMethodInfoPtr__ctor_Public_Void_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropWithType>.NativeClassPtr, 100664829);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x000400BC File Offset: 0x0003E2BC
		public PropWithType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000AF5 RID: 2805
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PropertySymbol_AggregateType_0;

		// Token: 0x04000AF6 RID: 2806
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SymWithType_0;
	}
}
