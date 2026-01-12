using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200054E RID: 1358
	public sealed class AddComponentMenu : Attribute
	{
		// Token: 0x06001C42 RID: 7234 RVA: 0x0005920C File Offset: 0x0005740C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 778600, XrefRangeEnd = 778602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AddComponentMenu(string menuName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AddComponentMenu>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(menuName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddComponentMenu.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x00059270 File Offset: 0x00057470
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 778604, RefRangeEnd = 778609, XrefRangeStart = 778602, XrefRangeEnd = 778604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AddComponentMenu(string menuName, int order)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AddComponentMenu>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(menuName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref order;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AddComponentMenu.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x000592E8 File Offset: 0x000574E8
		// Note: this type is marked as 'beforefieldinit'.
		static AddComponentMenu()
		{
			Il2CppClassPointerStore<AddComponentMenu>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "AddComponentMenu");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AddComponentMenu>.NativeClassPtr);
			AddComponentMenu.NativeFieldInfoPtr_m_AddComponentMenu = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AddComponentMenu>.NativeClassPtr, "m_AddComponentMenu");
			AddComponentMenu.NativeFieldInfoPtr_m_Ordering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AddComponentMenu>.NativeClassPtr, "m_Ordering");
			AddComponentMenu.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddComponentMenu>.NativeClassPtr, 100665322);
			AddComponentMenu.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddComponentMenu>.NativeClassPtr, 100665323);
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x000020D4 File Offset: 0x000002D4
		public AddComponentMenu(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001C46 RID: 7238 RVA: 0x00059368 File Offset: 0x00057568
		// (set) Token: 0x06001C47 RID: 7239 RVA: 0x00059391 File Offset: 0x00057591
		public unsafe string m_AddComponentMenu
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AddComponentMenu.NativeFieldInfoPtr_m_AddComponentMenu);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AddComponentMenu.NativeFieldInfoPtr_m_AddComponentMenu), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001C48 RID: 7240 RVA: 0x000593B8 File Offset: 0x000575B8
		// (set) Token: 0x06001C49 RID: 7241 RVA: 0x000593E0 File Offset: 0x000575E0
		public unsafe int m_Ordering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AddComponentMenu.NativeFieldInfoPtr_m_Ordering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AddComponentMenu.NativeFieldInfoPtr_m_Ordering)) = value;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001C4A RID: 7242 RVA: 0x00059404 File Offset: 0x00057604
		public string componentMenu
		{
			get
			{
				return this.m_AddComponentMenu;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001C4B RID: 7243 RVA: 0x0005941C File Offset: 0x0005761C
		public int componentOrder
		{
			get
			{
				return this.m_Ordering;
			}
		}

		// Token: 0x040011BC RID: 4540
		private static readonly IntPtr NativeFieldInfoPtr_m_AddComponentMenu;

		// Token: 0x040011BD RID: 4541
		private static readonly IntPtr NativeFieldInfoPtr_m_Ordering;

		// Token: 0x040011BE RID: 4542
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040011BF RID: 4543
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;
	}
}
