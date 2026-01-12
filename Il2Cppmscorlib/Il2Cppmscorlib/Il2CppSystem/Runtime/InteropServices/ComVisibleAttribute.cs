using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000532 RID: 1330
	public sealed class ComVisibleAttribute : Attribute
	{
		// Token: 0x06004188 RID: 16776 RVA: 0x00163C58 File Offset: 0x00161E58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComVisibleAttribute(bool visibility)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComVisibleAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref visibility;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComVisibleAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004189 RID: 16777 RVA: 0x00163CB8 File Offset: 0x00161EB8
		// Note: this type is marked as 'beforefieldinit'.
		static ComVisibleAttribute()
		{
			Il2CppClassPointerStore<ComVisibleAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "ComVisibleAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComVisibleAttribute>.NativeClassPtr);
			ComVisibleAttribute.NativeFieldInfoPtr__val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComVisibleAttribute>.NativeClassPtr, "_val");
			ComVisibleAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComVisibleAttribute>.NativeClassPtr, 100672036);
		}

		// Token: 0x0600418A RID: 16778 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ComVisibleAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x0600418B RID: 16779 RVA: 0x00163D10 File Offset: 0x00161F10
		// (set) Token: 0x0600418C RID: 16780 RVA: 0x00163D38 File Offset: 0x00161F38
		public unsafe bool _val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComVisibleAttribute.NativeFieldInfoPtr__val);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComVisibleAttribute.NativeFieldInfoPtr__val)) = value;
			}
		}

		// Token: 0x040036D6 RID: 14038
		private static readonly IntPtr NativeFieldInfoPtr__val;

		// Token: 0x040036D7 RID: 14039
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;
	}
}
