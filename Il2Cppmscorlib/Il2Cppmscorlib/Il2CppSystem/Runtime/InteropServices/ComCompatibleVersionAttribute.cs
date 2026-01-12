using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200053F RID: 1343
	public sealed class ComCompatibleVersionAttribute : Attribute
	{
		// Token: 0x060041C4 RID: 16836 RVA: 0x00164968 File Offset: 0x00162B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1334266, XrefRangeEnd = 1334267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComCompatibleVersionAttribute(int major, int minor, int build, int revision)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComCompatibleVersionAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref major;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref build;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref revision;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComCompatibleVersionAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060041C5 RID: 16837 RVA: 0x00164A00 File Offset: 0x00162C00
		// Note: this type is marked as 'beforefieldinit'.
		static ComCompatibleVersionAttribute()
		{
			Il2CppClassPointerStore<ComCompatibleVersionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "ComCompatibleVersionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComCompatibleVersionAttribute>.NativeClassPtr);
			ComCompatibleVersionAttribute.NativeFieldInfoPtr__major = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComCompatibleVersionAttribute>.NativeClassPtr, "_major");
			ComCompatibleVersionAttribute.NativeFieldInfoPtr__minor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComCompatibleVersionAttribute>.NativeClassPtr, "_minor");
			ComCompatibleVersionAttribute.NativeFieldInfoPtr__build = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComCompatibleVersionAttribute>.NativeClassPtr, "_build");
			ComCompatibleVersionAttribute.NativeFieldInfoPtr__revision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComCompatibleVersionAttribute>.NativeClassPtr, "_revision");
			ComCompatibleVersionAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComCompatibleVersionAttribute>.NativeClassPtr, 100672050);
		}

		// Token: 0x060041C6 RID: 16838 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ComCompatibleVersionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x060041C7 RID: 16839 RVA: 0x00164A94 File Offset: 0x00162C94
		// (set) Token: 0x060041C8 RID: 16840 RVA: 0x00164ABC File Offset: 0x00162CBC
		public unsafe int _major
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComCompatibleVersionAttribute.NativeFieldInfoPtr__major);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComCompatibleVersionAttribute.NativeFieldInfoPtr__major)) = value;
			}
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x060041C9 RID: 16841 RVA: 0x00164AE0 File Offset: 0x00162CE0
		// (set) Token: 0x060041CA RID: 16842 RVA: 0x00164B08 File Offset: 0x00162D08
		public unsafe int _minor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComCompatibleVersionAttribute.NativeFieldInfoPtr__minor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComCompatibleVersionAttribute.NativeFieldInfoPtr__minor)) = value;
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x060041CB RID: 16843 RVA: 0x00164B2C File Offset: 0x00162D2C
		// (set) Token: 0x060041CC RID: 16844 RVA: 0x00164B54 File Offset: 0x00162D54
		public unsafe int _build
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComCompatibleVersionAttribute.NativeFieldInfoPtr__build);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComCompatibleVersionAttribute.NativeFieldInfoPtr__build)) = value;
			}
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x060041CD RID: 16845 RVA: 0x00164B78 File Offset: 0x00162D78
		// (set) Token: 0x060041CE RID: 16846 RVA: 0x00164BA0 File Offset: 0x00162DA0
		public unsafe int _revision
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComCompatibleVersionAttribute.NativeFieldInfoPtr__revision);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComCompatibleVersionAttribute.NativeFieldInfoPtr__revision)) = value;
			}
		}

		// Token: 0x0400374D RID: 14157
		private static readonly IntPtr NativeFieldInfoPtr__major;

		// Token: 0x0400374E RID: 14158
		private static readonly IntPtr NativeFieldInfoPtr__minor;

		// Token: 0x0400374F RID: 14159
		private static readonly IntPtr NativeFieldInfoPtr__build;

		// Token: 0x04003750 RID: 14160
		private static readonly IntPtr NativeFieldInfoPtr__revision;

		// Token: 0x04003751 RID: 14161
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_0;
	}
}
