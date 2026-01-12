using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005DB RID: 1499
	public sealed class AssemblyCopyrightAttribute : Attribute
	{
		// Token: 0x060045FD RID: 17917 RVA: 0x00178324 File Offset: 0x00176524
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyCopyrightAttribute(string copyright)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyCopyrightAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(copyright);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyCopyrightAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060045FE RID: 17918 RVA: 0x00178388 File Offset: 0x00176588
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyCopyrightAttribute()
		{
			Il2CppClassPointerStore<AssemblyCopyrightAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyCopyrightAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyCopyrightAttribute>.NativeClassPtr);
			AssemblyCopyrightAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyCopyrightAttribute>.NativeClassPtr, "<Copyright>k__BackingField");
			AssemblyCopyrightAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyCopyrightAttribute>.NativeClassPtr, 100672515);
		}

		// Token: 0x060045FF RID: 17919 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyCopyrightAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06004600 RID: 17920 RVA: 0x001783E0 File Offset: 0x001765E0
		// (set) Token: 0x06004601 RID: 17921 RVA: 0x00178409 File Offset: 0x00176609
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyCopyrightAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyCopyrightAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003A10 RID: 14864
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04003A11 RID: 14865
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
