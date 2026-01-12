using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000022 RID: 34
	public class DropdownMenuSeparator : DropdownMenuItem
	{
		// Token: 0x06000182 RID: 386 RVA: 0x00008ECC File Offset: 0x000070CC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DropdownMenuSeparator(string subMenuPath)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DropdownMenuSeparator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(subMenuPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DropdownMenuSeparator.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00008F30 File Offset: 0x00007130
		// Note: this type is marked as 'beforefieldinit'.
		static DropdownMenuSeparator()
		{
			Il2CppClassPointerStore<DropdownMenuSeparator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DropdownMenuSeparator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DropdownMenuSeparator>.NativeClassPtr);
			DropdownMenuSeparator.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DropdownMenuSeparator>.NativeClassPtr, "<subMenuPath>k__BackingField");
			DropdownMenuSeparator.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DropdownMenuSeparator>.NativeClassPtr, 100663467);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00008F88 File Offset: 0x00007188
		public DropdownMenuSeparator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00008F94 File Offset: 0x00007194
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00008FBD File Offset: 0x000071BD
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuSeparator.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DropdownMenuSeparator.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00003789 File Offset: 0x00001989
		public string subMenuPath
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
