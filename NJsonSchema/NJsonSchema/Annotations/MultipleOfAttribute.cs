using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace NJsonSchema.Annotations
{
	// Token: 0x0200008C RID: 140
	public class MultipleOfAttribute : Attribute
	{
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x0001F9A8 File Offset: 0x0001DBA8
		public unsafe Decimal MultipleOf
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MultipleOfAttribute.NativeMethodInfoPtr_get_MultipleOf_Public_get_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0001F9F8 File Offset: 0x0001DBF8
		// Note: this type is marked as 'beforefieldinit'.
		static MultipleOfAttribute()
		{
			Il2CppClassPointerStore<MultipleOfAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Annotations", "MultipleOfAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MultipleOfAttribute>.NativeClassPtr);
			MultipleOfAttribute.NativeFieldInfoPtr_field_Private_Decimal_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MultipleOfAttribute>.NativeClassPtr, "<MultipleOf>k__BackingField");
			MultipleOfAttribute.NativeMethodInfoPtr_get_MultipleOf_Public_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MultipleOfAttribute>.NativeClassPtr, 100663859);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0001C6E8 File Offset: 0x0001A8E8
		public MultipleOfAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x0001FA50 File Offset: 0x0001DC50
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x0001FA78 File Offset: 0x0001DC78
		public unsafe Decimal field_Private_Decimal_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultipleOfAttribute.NativeFieldInfoPtr_field_Private_Decimal_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MultipleOfAttribute.NativeFieldInfoPtr_field_Private_Decimal_0)) = value;
			}
		}

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Decimal_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_get_MultipleOf_Public_get_Decimal_0;
	}
}
