using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200053E RID: 1342
	public sealed class FieldOffsetAttribute : Attribute
	{
		// Token: 0x060041BF RID: 16831 RVA: 0x00164864 File Offset: 0x00162A64
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldOffsetAttribute(int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FieldOffsetAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldOffsetAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060041C0 RID: 16832 RVA: 0x001648C4 File Offset: 0x00162AC4
		// Note: this type is marked as 'beforefieldinit'.
		static FieldOffsetAttribute()
		{
			Il2CppClassPointerStore<FieldOffsetAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "FieldOffsetAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FieldOffsetAttribute>.NativeClassPtr);
			FieldOffsetAttribute.NativeFieldInfoPtr__val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FieldOffsetAttribute>.NativeClassPtr, "_val");
			FieldOffsetAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldOffsetAttribute>.NativeClassPtr, 100672049);
		}

		// Token: 0x060041C1 RID: 16833 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public FieldOffsetAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x060041C2 RID: 16834 RVA: 0x0016491C File Offset: 0x00162B1C
		// (set) Token: 0x060041C3 RID: 16835 RVA: 0x00164944 File Offset: 0x00162B44
		public unsafe int _val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldOffsetAttribute.NativeFieldInfoPtr__val);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FieldOffsetAttribute.NativeFieldInfoPtr__val)) = value;
			}
		}

		// Token: 0x0400374B RID: 14155
		private static readonly IntPtr NativeFieldInfoPtr__val;

		// Token: 0x0400374C RID: 14156
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;
	}
}
