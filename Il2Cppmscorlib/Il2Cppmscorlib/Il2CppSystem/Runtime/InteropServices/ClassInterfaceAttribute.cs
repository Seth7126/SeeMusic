using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000531 RID: 1329
	public sealed class ClassInterfaceAttribute : Attribute
	{
		// Token: 0x06004183 RID: 16771 RVA: 0x00163B54 File Offset: 0x00161D54
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClassInterfaceAttribute(ClassInterfaceType classInterfaceType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClassInterfaceAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref classInterfaceType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClassInterfaceAttribute.NativeMethodInfoPtr__ctor_Public_Void_ClassInterfaceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004184 RID: 16772 RVA: 0x00163BB4 File Offset: 0x00161DB4
		// Note: this type is marked as 'beforefieldinit'.
		static ClassInterfaceAttribute()
		{
			Il2CppClassPointerStore<ClassInterfaceAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "ClassInterfaceAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClassInterfaceAttribute>.NativeClassPtr);
			ClassInterfaceAttribute.NativeFieldInfoPtr__val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClassInterfaceAttribute>.NativeClassPtr, "_val");
			ClassInterfaceAttribute.NativeMethodInfoPtr__ctor_Public_Void_ClassInterfaceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClassInterfaceAttribute>.NativeClassPtr, 100672035);
		}

		// Token: 0x06004185 RID: 16773 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ClassInterfaceAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06004186 RID: 16774 RVA: 0x00163C0C File Offset: 0x00161E0C
		// (set) Token: 0x06004187 RID: 16775 RVA: 0x00163C34 File Offset: 0x00161E34
		public unsafe ClassInterfaceType _val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassInterfaceAttribute.NativeFieldInfoPtr__val);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClassInterfaceAttribute.NativeFieldInfoPtr__val)) = value;
			}
		}

		// Token: 0x040036D4 RID: 14036
		private static readonly IntPtr NativeFieldInfoPtr__val;

		// Token: 0x040036D5 RID: 14037
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ClassInterfaceType_0;
	}
}
