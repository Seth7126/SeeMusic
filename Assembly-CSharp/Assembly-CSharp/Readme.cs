using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x02000064 RID: 100
public class Readme : ScriptableObject
{
	// Token: 0x0600119E RID: 4510 RVA: 0x00066DE0 File Offset: 0x00064FE0
	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54209, XrefRangeEnd = 54210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Readme()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Readme>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Readme.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600119F RID: 4511 RVA: 0x00066E2C File Offset: 0x0006502C
	// Note: this type is marked as 'beforefieldinit'.
	static Readme()
	{
		Il2CppClassPointerStore<Readme>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Readme");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Readme>.NativeClassPtr);
		Readme.NativeFieldInfoPtr_icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Readme>.NativeClassPtr, "icon");
		Readme.NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Readme>.NativeClassPtr, "title");
		Readme.NativeFieldInfoPtr_sections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Readme>.NativeClassPtr, "sections");
		Readme.NativeFieldInfoPtr_loadedLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Readme>.NativeClassPtr, "loadedLayout");
		Readme.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Readme>.NativeClassPtr, 100666516);
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x00066EC0 File Offset: 0x000650C0
	public Readme(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x060011A1 RID: 4513 RVA: 0x00066ECC File Offset: 0x000650CC
	// (set) Token: 0x060011A2 RID: 4514 RVA: 0x00066F00 File Offset: 0x00065100
	public unsafe Texture2D icon
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.NativeFieldInfoPtr_icon);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.NativeFieldInfoPtr_icon), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700027A RID: 634
	// (get) Token: 0x060011A3 RID: 4515 RVA: 0x00066F28 File Offset: 0x00065128
	// (set) Token: 0x060011A4 RID: 4516 RVA: 0x00066F51 File Offset: 0x00065151
	public unsafe string title
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.NativeFieldInfoPtr_title);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.NativeFieldInfoPtr_title), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x060011A5 RID: 4517 RVA: 0x00066F78 File Offset: 0x00065178
	// (set) Token: 0x060011A6 RID: 4518 RVA: 0x00066FAC File Offset: 0x000651AC
	public unsafe Il2CppReferenceArray<Readme.Section> sections
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.NativeFieldInfoPtr_sections);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Readme.Section>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.NativeFieldInfoPtr_sections), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x060011A7 RID: 4519 RVA: 0x00066FD4 File Offset: 0x000651D4
	// (set) Token: 0x060011A8 RID: 4520 RVA: 0x00066FFC File Offset: 0x000651FC
	public unsafe bool loadedLayout
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.NativeFieldInfoPtr_loadedLayout);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.NativeFieldInfoPtr_loadedLayout)) = value;
		}
	}

	// Token: 0x04000EE2 RID: 3810
	private static readonly IntPtr NativeFieldInfoPtr_icon;

	// Token: 0x04000EE3 RID: 3811
	private static readonly IntPtr NativeFieldInfoPtr_title;

	// Token: 0x04000EE4 RID: 3812
	private static readonly IntPtr NativeFieldInfoPtr_sections;

	// Token: 0x04000EE5 RID: 3813
	private static readonly IntPtr NativeFieldInfoPtr_loadedLayout;

	// Token: 0x04000EE6 RID: 3814
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000065 RID: 101
	[Serializable]
	public class Section : global::Il2CppSystem.Object
	{
		// Token: 0x060011A9 RID: 4521 RVA: 0x00067020 File Offset: 0x00065220
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Section()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Readme.Section>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Readme.Section.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x0006706C File Offset: 0x0006526C
		// Note: this type is marked as 'beforefieldinit'.
		static Section()
		{
			Il2CppClassPointerStore<Readme.Section>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Readme>.NativeClassPtr, "Section");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Readme.Section>.NativeClassPtr);
			Readme.Section.NativeFieldInfoPtr_heading = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Readme.Section>.NativeClassPtr, "heading");
			Readme.Section.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Readme.Section>.NativeClassPtr, "text");
			Readme.Section.NativeFieldInfoPtr_linkText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Readme.Section>.NativeClassPtr, "linkText");
			Readme.Section.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Readme.Section>.NativeClassPtr, "url");
			Readme.Section.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Readme.Section>.NativeClassPtr, 100666517);
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x00003C40 File Offset: 0x00001E40
		public Section(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060011AC RID: 4524 RVA: 0x000670FC File Offset: 0x000652FC
		// (set) Token: 0x060011AD RID: 4525 RVA: 0x00067125 File Offset: 0x00065325
		public unsafe string heading
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.Section.NativeFieldInfoPtr_heading);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.Section.NativeFieldInfoPtr_heading), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x0006714C File Offset: 0x0006534C
		// (set) Token: 0x060011AF RID: 4527 RVA: 0x00067175 File Offset: 0x00065375
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.Section.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.Section.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x0006719C File Offset: 0x0006539C
		// (set) Token: 0x060011B1 RID: 4529 RVA: 0x000671C5 File Offset: 0x000653C5
		public unsafe string linkText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.Section.NativeFieldInfoPtr_linkText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.Section.NativeFieldInfoPtr_linkText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060011B2 RID: 4530 RVA: 0x000671EC File Offset: 0x000653EC
		// (set) Token: 0x060011B3 RID: 4531 RVA: 0x00067215 File Offset: 0x00065415
		public unsafe string url
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.Section.NativeFieldInfoPtr_url);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Readme.Section.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000EE7 RID: 3815
		private static readonly IntPtr NativeFieldInfoPtr_heading;

		// Token: 0x04000EE8 RID: 3816
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x04000EE9 RID: 3817
		private static readonly IntPtr NativeFieldInfoPtr_linkText;

		// Token: 0x04000EEA RID: 3818
		private static readonly IntPtr NativeFieldInfoPtr_url;

		// Token: 0x04000EEB RID: 3819
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
