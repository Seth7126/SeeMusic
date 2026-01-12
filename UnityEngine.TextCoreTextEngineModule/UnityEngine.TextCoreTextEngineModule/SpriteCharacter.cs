using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class SpriteCharacter : TextElement
	{
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000B3D0 File Offset: 0x000095D0
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000B584 File Offset: 0x00009784
		public unsafe string name
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 627315, RefRangeEnd = 627322, XrefRangeStart = 627315, XrefRangeEnd = 627322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteCharacter.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				bool flag = value == this.m_Name;
				if (!flag)
				{
					this.m_Name = value;
					this.m_HashCode = TextUtilities.GetHashCodeCaseSensitive(this.m_Name);
				}
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000B41C File Offset: 0x0000961C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpriteCharacter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpriteCharacter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteCharacter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000B468 File Offset: 0x00009668
		// Note: this type is marked as 'beforefieldinit'.
		static SpriteCharacter()
		{
			Il2CppClassPointerStore<SpriteCharacter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "SpriteCharacter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpriteCharacter>.NativeClassPtr);
			SpriteCharacter.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteCharacter>.NativeClassPtr, "m_Name");
			SpriteCharacter.NativeFieldInfoPtr_m_HashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteCharacter>.NativeClassPtr, "m_HashCode");
			SpriteCharacter.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteCharacter>.NativeClassPtr, 100663494);
			SpriteCharacter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteCharacter>.NativeClassPtr, 100663495);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00002208 File Offset: 0x00000408
		public SpriteCharacter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000B4E8 File Offset: 0x000096E8
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000B511 File Offset: 0x00009711
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteCharacter.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteCharacter.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000B538 File Offset: 0x00009738
		// (set) Token: 0x060001FB RID: 507 RVA: 0x0000B560 File Offset: 0x00009760
		public unsafe int m_HashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteCharacter.NativeFieldInfoPtr_m_HashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteCharacter.NativeFieldInfoPtr_m_HashCode)) = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000B5BC File Offset: 0x000097BC
		public int hashCode
		{
			get
			{
				return this.m_HashCode;
			}
		}

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeFieldInfoPtr_m_HashCode;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
