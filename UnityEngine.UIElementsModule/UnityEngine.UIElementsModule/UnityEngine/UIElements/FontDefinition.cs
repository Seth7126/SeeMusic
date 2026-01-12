using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.TextCore.Text;

namespace UnityEngine.UIElements
{
	// Token: 0x0200026F RID: 623
	public sealed class FontDefinition : ValueType
	{
		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x0009B120 File Offset: 0x00099320
		// (set) Token: 0x060020E7 RID: 8423 RVA: 0x0009B7C0 File Offset: 0x000999C0
		public unsafe Font font
		{
			[CallerCount(73)]
			[CachedScanResults(RefRangeStart = 654881, RefRangeEnd = 654954, XrefRangeStart = 654881, XrefRangeEnd = 654954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_get_font_Public_get_Font_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Font>(intPtr3) : null;
			}
			set
			{
				bool flag = value != null && this.fontAsset != null;
				if (flag)
				{
					throw new InvalidOperationException("Cannot set both Font and FontAsset on FontDefinition");
				}
				this.m_Font = value;
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x060020D5 RID: 8405 RVA: 0x0009B17C File Offset: 0x0009937C
		// (set) Token: 0x060020E8 RID: 8424 RVA: 0x0009B7FC File Offset: 0x000999FC
		public unsafe FontAsset fontAsset
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 631516, RefRangeEnd = 631531, XrefRangeStart = 631516, XrefRangeEnd = 631531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_get_fontAsset_Public_get_FontAsset_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr3) : null;
			}
			set
			{
				bool flag = value != null && this.font != null;
				if (flag)
				{
					throw new InvalidOperationException("Cannot set both Font and FontAsset on FontDefinition");
				}
				this.m_FontAsset = value;
			}
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x0009B1D8 File Offset: 0x000993D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659144, RefRangeEnd = 659145, XrefRangeStart = 659143, XrefRangeEnd = 659144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FontDefinition FromFont(Font f)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_FromFont_Public_Static_FontDefinition_Font_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new FontDefinition(intPtr);
			}
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x0009B22C File Offset: 0x0009942C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659146, RefRangeEnd = 659147, XrefRangeStart = 659145, XrefRangeEnd = 659146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FontDefinition FromSDFFont(FontAsset f)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_FromSDFFont_Public_Static_FontDefinition_FontAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new FontDefinition(intPtr);
			}
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x0009B280 File Offset: 0x00099480
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659163, RefRangeEnd = 659164, XrefRangeStart = 659147, XrefRangeEnd = 659163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FontDefinition FromObject(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_FromObject_Internal_Static_FontDefinition_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new FontDefinition(intPtr);
			}
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x0009B2D4 File Offset: 0x000994D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659168, RefRangeEnd = 659169, XrefRangeStart = 659164, XrefRangeEnd = 659168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_IsEmpty_Internal_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x0009B32C File Offset: 0x0009952C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659169, XrefRangeEnd = 659176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x0009B37C File Offset: 0x0009957C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659176, XrefRangeEnd = 659177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(FontDefinition other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_FontDefinition_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x0009B3F0 File Offset: 0x000995F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659177, XrefRangeEnd = 659182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x0009B45C File Offset: 0x0009965C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659190, RefRangeEnd = 659192, XrefRangeStart = 659182, XrefRangeEnd = 659190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x0009B4B4 File Offset: 0x000996B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659193, RefRangeEnd = 659194, XrefRangeStart = 659192, XrefRangeEnd = 659193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(FontDefinition left, FontDefinition right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_FontDefinition_FontDefinition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x0009B530 File Offset: 0x00099730
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659195, RefRangeEnd = 659196, XrefRangeStart = 659194, XrefRangeEnd = 659195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(FontDefinition left, FontDefinition right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(left));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(right));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FontDefinition.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_FontDefinition_FontDefinition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x0009B5AC File Offset: 0x000997AC
		// Note: this type is marked as 'beforefieldinit'.
		static FontDefinition()
		{
			Il2CppClassPointerStore<FontDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "FontDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr);
			FontDefinition.NativeFieldInfoPtr_m_Font = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, "m_Font");
			FontDefinition.NativeFieldInfoPtr_m_FontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, "m_FontAsset");
			FontDefinition.NativeMethodInfoPtr_get_font_Public_get_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667127);
			FontDefinition.NativeMethodInfoPtr_get_fontAsset_Public_get_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667128);
			FontDefinition.NativeMethodInfoPtr_FromFont_Public_Static_FontDefinition_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667129);
			FontDefinition.NativeMethodInfoPtr_FromSDFFont_Public_Static_FontDefinition_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667130);
			FontDefinition.NativeMethodInfoPtr_FromObject_Internal_Static_FontDefinition_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667131);
			FontDefinition.NativeMethodInfoPtr_IsEmpty_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667132);
			FontDefinition.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667133);
			FontDefinition.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_FontDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667134);
			FontDefinition.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667135);
			FontDefinition.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667136);
			FontDefinition.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_FontDefinition_FontDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667137);
			FontDefinition.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_FontDefinition_FontDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, 100667138);
		}

		// Token: 0x060020E1 RID: 8417 RVA: 0x0000679C File Offset: 0x0000499C
		public FontDefinition(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x0009B6F4 File Offset: 0x000998F4
		public FontDefinition()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr))
		{
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x060020E3 RID: 8419 RVA: 0x0009B708 File Offset: 0x00099908
		// (set) Token: 0x060020E4 RID: 8420 RVA: 0x0009B73C File Offset: 0x0009993C
		public unsafe Font m_Font
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontDefinition.NativeFieldInfoPtr_m_Font);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Font>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontDefinition.NativeFieldInfoPtr_m_Font), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x060020E5 RID: 8421 RVA: 0x0009B764 File Offset: 0x00099964
		// (set) Token: 0x060020E6 RID: 8422 RVA: 0x0009B798 File Offset: 0x00099998
		public unsafe FontAsset m_FontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontDefinition.NativeFieldInfoPtr_m_FontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FontDefinition.NativeFieldInfoPtr_m_FontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040016C0 RID: 5824
		private static readonly IntPtr NativeFieldInfoPtr_m_Font;

		// Token: 0x040016C1 RID: 5825
		private static readonly IntPtr NativeFieldInfoPtr_m_FontAsset;

		// Token: 0x040016C2 RID: 5826
		private static readonly IntPtr NativeMethodInfoPtr_get_font_Public_get_Font_0;

		// Token: 0x040016C3 RID: 5827
		private static readonly IntPtr NativeMethodInfoPtr_get_fontAsset_Public_get_FontAsset_0;

		// Token: 0x040016C4 RID: 5828
		private static readonly IntPtr NativeMethodInfoPtr_FromFont_Public_Static_FontDefinition_Font_0;

		// Token: 0x040016C5 RID: 5829
		private static readonly IntPtr NativeMethodInfoPtr_FromSDFFont_Public_Static_FontDefinition_FontAsset_0;

		// Token: 0x040016C6 RID: 5830
		private static readonly IntPtr NativeMethodInfoPtr_FromObject_Internal_Static_FontDefinition_Object_0;

		// Token: 0x040016C7 RID: 5831
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Internal_Boolean_0;

		// Token: 0x040016C8 RID: 5832
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040016C9 RID: 5833
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_FontDefinition_0;

		// Token: 0x040016CA RID: 5834
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040016CB RID: 5835
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040016CC RID: 5836
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_FontDefinition_FontDefinition_0;

		// Token: 0x040016CD RID: 5837
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_FontDefinition_FontDefinition_0;
	}
}
