using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace AdvancedColorPicker
{
	// Token: 0x020003EF RID: 1007
	public class ColorTypeComponent : ColorComponent
	{
		// Token: 0x1700227E RID: 8830
		// (get) Token: 0x0600B496 RID: 46230 RVA: 0x003BDAD4 File Offset: 0x003BBCD4
		// (set) Token: 0x0600B497 RID: 46231 RVA: 0x003BDB24 File Offset: 0x003BBD24
		public unsafe EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique prop_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_0
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorTypeComponent.NativeMethodInfoPtr_get_Type_Public_get_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(104)]
			[CachedScanResults(RefRangeStart = 427188, RefRangeEnd = 427292, XrefRangeStart = 427188, XrefRangeEnd = 427188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorTypeComponent.NativeMethodInfoPtr_set_Type_Public_set_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600B498 RID: 46232 RVA: 0x003BDB78 File Offset: 0x003BBD78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 427293, RefRangeEnd = 427296, XrefRangeStart = 427292, XrefRangeEnd = 427293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorTypeComponent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorTypeComponent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorTypeComponent.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B499 RID: 46233 RVA: 0x003BDBC4 File Offset: 0x003BBDC4
		// Note: this type is marked as 'beforefieldinit'.
		static ColorTypeComponent()
		{
			Il2CppClassPointerStore<ColorTypeComponent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "AdvancedColorPicker", "ColorTypeComponent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorTypeComponent>.NativeClassPtr);
			ColorTypeComponent.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorTypeComponent>.NativeClassPtr, "type");
			ColorTypeComponent.NativeMethodInfoPtr_get_Type_Public_get_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorTypeComponent>.NativeClassPtr, 100692099);
			ColorTypeComponent.NativeMethodInfoPtr_set_Type_Public_set_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorTypeComponent>.NativeClassPtr, 100692100);
			ColorTypeComponent.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorTypeComponent>.NativeClassPtr, 100692101);
		}

		// Token: 0x0600B49A RID: 46234 RVA: 0x0007220C File Offset: 0x0007040C
		public ColorTypeComponent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700227D RID: 8829
		// (get) Token: 0x0600B49B RID: 46235 RVA: 0x003BDC44 File Offset: 0x003BBE44
		// (set) Token: 0x0600B49C RID: 46236 RVA: 0x003BDC6C File Offset: 0x003BBE6C
		public unsafe EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorTypeComponent.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorTypeComponent.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x040092C7 RID: 37575
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040092C8 RID: 37576
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_0;

		// Token: 0x040092C9 RID: 37577
		private static readonly IntPtr NativeMethodInfoPtr_set_Type_Public_set_Void_EnumPublicSealedvaAlRGHSRG11HSRGHSHSUnique_0;

		// Token: 0x040092CA RID: 37578
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
