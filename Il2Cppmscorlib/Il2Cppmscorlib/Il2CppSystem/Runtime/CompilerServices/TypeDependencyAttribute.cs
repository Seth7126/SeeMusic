using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x020005A7 RID: 1447
	public sealed class TypeDependencyAttribute : Attribute
	{
		// Token: 0x06004481 RID: 17537 RVA: 0x00171034 File Offset: 0x0016F234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338365, XrefRangeEnd = 1338374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeDependencyAttribute(string typeName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeDependencyAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeDependencyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004482 RID: 17538 RVA: 0x00171098 File Offset: 0x0016F298
		// Note: this type is marked as 'beforefieldinit'.
		static TypeDependencyAttribute()
		{
			Il2CppClassPointerStore<TypeDependencyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "TypeDependencyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeDependencyAttribute>.NativeClassPtr);
			TypeDependencyAttribute.NativeFieldInfoPtr_typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeDependencyAttribute>.NativeClassPtr, "typeName");
			TypeDependencyAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeDependencyAttribute>.NativeClassPtr, 100672358);
		}

		// Token: 0x06004483 RID: 17539 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public TypeDependencyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06004484 RID: 17540 RVA: 0x001710F0 File Offset: 0x0016F2F0
		// (set) Token: 0x06004485 RID: 17541 RVA: 0x00171119 File Offset: 0x0016F319
		public unsafe string typeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDependencyAttribute.NativeFieldInfoPtr_typeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeDependencyAttribute.NativeFieldInfoPtr_typeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003901 RID: 14593
		private static readonly IntPtr NativeFieldInfoPtr_typeName;

		// Token: 0x04003902 RID: 14594
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
