using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000D7 RID: 215
	public sealed class FieldWithType : SymWithType
	{
		// Token: 0x06000AC6 RID: 2758 RVA: 0x000402B4 File Offset: 0x0003E4B4
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 975663, RefRangeEnd = 975676, XrefRangeStart = 975663, XrefRangeEnd = 975676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldWithType(FieldSymbol field, AggregateType ats)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FieldWithType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(field);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldWithType.NativeMethodInfoPtr__ctor_Public_Void_FieldSymbol_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0004032E File Offset: 0x0003E52E
		// Note: this type is marked as 'beforefieldinit'.
		static FieldWithType()
		{
			Il2CppClassPointerStore<FieldWithType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "FieldWithType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FieldWithType>.NativeClassPtr);
			FieldWithType.NativeMethodInfoPtr__ctor_Public_Void_FieldSymbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldWithType>.NativeClassPtr, 100664831);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0003FF90 File Offset: 0x0003E190
		public FieldWithType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000AF8 RID: 2808
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FieldSymbol_AggregateType_0;
	}
}
