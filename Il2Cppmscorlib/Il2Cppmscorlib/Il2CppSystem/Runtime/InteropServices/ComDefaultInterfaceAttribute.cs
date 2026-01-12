using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200052F RID: 1327
	public sealed class ComDefaultInterfaceAttribute : Attribute
	{
		// Token: 0x0600417E RID: 16766 RVA: 0x00163A3C File Offset: 0x00161C3C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComDefaultInterfaceAttribute(Type defaultInterface)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComDefaultInterfaceAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(defaultInterface);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComDefaultInterfaceAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600417F RID: 16767 RVA: 0x00163AA0 File Offset: 0x00161CA0
		// Note: this type is marked as 'beforefieldinit'.
		static ComDefaultInterfaceAttribute()
		{
			Il2CppClassPointerStore<ComDefaultInterfaceAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "ComDefaultInterfaceAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComDefaultInterfaceAttribute>.NativeClassPtr);
			ComDefaultInterfaceAttribute.NativeFieldInfoPtr__val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComDefaultInterfaceAttribute>.NativeClassPtr, "_val");
			ComDefaultInterfaceAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComDefaultInterfaceAttribute>.NativeClassPtr, 100672034);
		}

		// Token: 0x06004180 RID: 16768 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ComDefaultInterfaceAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06004181 RID: 16769 RVA: 0x00163AF8 File Offset: 0x00161CF8
		// (set) Token: 0x06004182 RID: 16770 RVA: 0x00163B2C File Offset: 0x00161D2C
		public unsafe Type _val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComDefaultInterfaceAttribute.NativeFieldInfoPtr__val);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComDefaultInterfaceAttribute.NativeFieldInfoPtr__val), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040036CE RID: 14030
		private static readonly IntPtr NativeFieldInfoPtr__val;

		// Token: 0x040036CF RID: 14031
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
	}
}
