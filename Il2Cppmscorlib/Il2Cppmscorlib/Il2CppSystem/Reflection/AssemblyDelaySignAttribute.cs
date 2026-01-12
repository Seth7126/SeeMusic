using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005DD RID: 1501
	public sealed class AssemblyDelaySignAttribute : Attribute
	{
		// Token: 0x06004607 RID: 17927 RVA: 0x0017853C File Offset: 0x0017673C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyDelaySignAttribute(bool delaySign)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyDelaySignAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delaySign;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyDelaySignAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004608 RID: 17928 RVA: 0x0017859C File Offset: 0x0017679C
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyDelaySignAttribute()
		{
			Il2CppClassPointerStore<AssemblyDelaySignAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyDelaySignAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyDelaySignAttribute>.NativeClassPtr);
			AssemblyDelaySignAttribute.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyDelaySignAttribute>.NativeClassPtr, "<DelaySign>k__BackingField");
			AssemblyDelaySignAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyDelaySignAttribute>.NativeClassPtr, 100672517);
		}

		// Token: 0x06004609 RID: 17929 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public AssemblyDelaySignAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x0600460A RID: 17930 RVA: 0x001785F4 File Offset: 0x001767F4
		// (set) Token: 0x0600460B RID: 17931 RVA: 0x0017861C File Offset: 0x0017681C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyDelaySignAttribute.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyDelaySignAttribute.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04003A14 RID: 14868
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04003A15 RID: 14869
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;
	}
}
