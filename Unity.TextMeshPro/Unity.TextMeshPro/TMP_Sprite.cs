using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000080 RID: 128
	[Serializable]
	public class TMP_Sprite : TMP_TextElement_Legacy
	{
		// Token: 0x06000A91 RID: 2705 RVA: 0x0002FDA0 File Offset: 0x0002DFA0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_Sprite()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Sprite>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Sprite.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0002FDEC File Offset: 0x0002DFEC
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_Sprite()
		{
			Il2CppClassPointerStore<TMP_Sprite>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_Sprite");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Sprite>.NativeClassPtr);
			TMP_Sprite.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Sprite>.NativeClassPtr, "name");
			TMP_Sprite.NativeFieldInfoPtr_hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Sprite>.NativeClassPtr, "hashCode");
			TMP_Sprite.NativeFieldInfoPtr_unicode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Sprite>.NativeClassPtr, "unicode");
			TMP_Sprite.NativeFieldInfoPtr_pivot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Sprite>.NativeClassPtr, "pivot");
			TMP_Sprite.NativeFieldInfoPtr_sprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Sprite>.NativeClassPtr, "sprite");
			TMP_Sprite.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Sprite>.NativeClassPtr, 100664323);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0001C35C File Offset: 0x0001A55C
		public TMP_Sprite(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x0002FE94 File Offset: 0x0002E094
		// (set) Token: 0x06000A95 RID: 2709 RVA: 0x0002FEBD File Offset: 0x0002E0BD
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Sprite.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Sprite.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x0002FEE4 File Offset: 0x0002E0E4
		// (set) Token: 0x06000A97 RID: 2711 RVA: 0x0002FF0C File Offset: 0x0002E10C
		public unsafe int hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Sprite.NativeFieldInfoPtr_hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Sprite.NativeFieldInfoPtr_hashCode)) = value;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x0002FF30 File Offset: 0x0002E130
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x0002FF58 File Offset: 0x0002E158
		public unsafe int unicode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Sprite.NativeFieldInfoPtr_unicode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Sprite.NativeFieldInfoPtr_unicode)) = value;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x0002FF7C File Offset: 0x0002E17C
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x0002FFA4 File Offset: 0x0002E1A4
		public unsafe Vector2 pivot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Sprite.NativeFieldInfoPtr_pivot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Sprite.NativeFieldInfoPtr_pivot)) = value;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x0002FFC8 File Offset: 0x0002E1C8
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x0002FFFC File Offset: 0x0002E1FC
		public unsafe Sprite sprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Sprite.NativeFieldInfoPtr_sprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Sprite.NativeFieldInfoPtr_sprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400083F RID: 2111
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000840 RID: 2112
		private static readonly IntPtr NativeFieldInfoPtr_hashCode;

		// Token: 0x04000841 RID: 2113
		private static readonly IntPtr NativeFieldInfoPtr_unicode;

		// Token: 0x04000842 RID: 2114
		private static readonly IntPtr NativeFieldInfoPtr_pivot;

		// Token: 0x04000843 RID: 2115
		private static readonly IntPtr NativeFieldInfoPtr_sprite;

		// Token: 0x04000844 RID: 2116
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
