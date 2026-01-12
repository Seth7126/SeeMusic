using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000581 RID: 1409
	public sealed class TupleElementNamesAttribute : Attribute
	{
		// Token: 0x06004374 RID: 17268 RVA: 0x0016C5F4 File Offset: 0x0016A7F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336294, XrefRangeEnd = 1336303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TupleElementNamesAttribute(Il2CppStringArray transformNames)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TupleElementNamesAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transformNames);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TupleElementNamesAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004375 RID: 17269 RVA: 0x0016C658 File Offset: 0x0016A858
		// Note: this type is marked as 'beforefieldinit'.
		static TupleElementNamesAttribute()
		{
			Il2CppClassPointerStore<TupleElementNamesAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "TupleElementNamesAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TupleElementNamesAttribute>.NativeClassPtr);
			TupleElementNamesAttribute.NativeFieldInfoPtr__transformNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TupleElementNamesAttribute>.NativeClassPtr, "_transformNames");
			TupleElementNamesAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TupleElementNamesAttribute>.NativeClassPtr, 100672251);
		}

		// Token: 0x06004376 RID: 17270 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public TupleElementNamesAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06004377 RID: 17271 RVA: 0x0016C6B0 File Offset: 0x0016A8B0
		// (set) Token: 0x06004378 RID: 17272 RVA: 0x0016C6E4 File Offset: 0x0016A8E4
		public unsafe Il2CppStringArray _transformNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TupleElementNamesAttribute.NativeFieldInfoPtr__transformNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TupleElementNamesAttribute.NativeFieldInfoPtr__transformNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003862 RID: 14434
		private static readonly IntPtr NativeFieldInfoPtr__transformNames;

		// Token: 0x04003863 RID: 14435
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0;
	}
}
