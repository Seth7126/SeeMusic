using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000270 RID: 624
	public class StyleValueCollection : Object
	{
		// Token: 0x060020E9 RID: 8425 RVA: 0x0009B838 File Offset: 0x00099A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659196, XrefRangeEnd = 659198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleLength GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueCollection.NativeMethodInfoPtr_GetStyleLength_Public_StyleLength_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x0009B89C File Offset: 0x00099A9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659201, RefRangeEnd = 659202, XrefRangeStart = 659198, XrefRangeEnd = 659201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleFloat GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueCollection.NativeMethodInfoPtr_GetStyleFloat_Public_StyleFloat_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x0009B900 File Offset: 0x00099B00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659202, XrefRangeEnd = 659205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleInt GetStyleInt(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueCollection.NativeMethodInfoPtr_GetStyleInt_Public_StyleInt_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x0009B964 File Offset: 0x00099B64
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 659221, RefRangeEnd = 659234, XrefRangeStart = 659205, XrefRangeEnd = 659221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, ref UnityEngine.UIElements.StyleSheets.StyleValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueCollection.NativeMethodInfoPtr_TryGetStyleValue_Public_Boolean_StylePropertyId_byref_StyleValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x0009B9DC File Offset: 0x00099BDC
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 659244, RefRangeEnd = 659275, XrefRangeStart = 659234, XrefRangeEnd = 659244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStyleValue(UnityEngine.UIElements.StyleSheets.StyleValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueCollection.NativeMethodInfoPtr_SetStyleValue_Public_Void_StyleValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x0009BA30 File Offset: 0x00099C30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659284, RefRangeEnd = 659285, XrefRangeStart = 659275, XrefRangeEnd = 659284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleValueCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleValueCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x0009BA7C File Offset: 0x00099C7C
		// Note: this type is marked as 'beforefieldinit'.
		static StyleValueCollection()
		{
			Il2CppClassPointerStore<StyleValueCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleValueCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleValueCollection>.NativeClassPtr);
			StyleValueCollection.NativeFieldInfoPtr_m_Values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValueCollection>.NativeClassPtr, "m_Values");
			StyleValueCollection.NativeMethodInfoPtr_GetStyleLength_Public_StyleLength_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueCollection>.NativeClassPtr, 100667139);
			StyleValueCollection.NativeMethodInfoPtr_GetStyleFloat_Public_StyleFloat_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueCollection>.NativeClassPtr, 100667140);
			StyleValueCollection.NativeMethodInfoPtr_GetStyleInt_Public_StyleInt_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueCollection>.NativeClassPtr, 100667141);
			StyleValueCollection.NativeMethodInfoPtr_TryGetStyleValue_Public_Boolean_StylePropertyId_byref_StyleValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueCollection>.NativeClassPtr, 100667142);
			StyleValueCollection.NativeMethodInfoPtr_SetStyleValue_Public_Void_StyleValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueCollection>.NativeClassPtr, 100667143);
			StyleValueCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueCollection>.NativeClassPtr, 100667144);
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleValueCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x060020F1 RID: 8433 RVA: 0x0009BB38 File Offset: 0x00099D38
		// (set) Token: 0x060020F2 RID: 8434 RVA: 0x0009BB6C File Offset: 0x00099D6C
		public unsafe List<UnityEngine.UIElements.StyleSheets.StyleValue> m_Values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleValueCollection.NativeFieldInfoPtr_m_Values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UnityEngine.UIElements.StyleSheets.StyleValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleValueCollection.NativeFieldInfoPtr_m_Values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x0009BB94 File Offset: 0x00099D94
		public StyleColor GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			UnityEngine.UIElements.StyleSheets.StyleValue styleValue = default(UnityEngine.UIElements.StyleSheets.StyleValue);
			bool flag = this.TryGetStyleValue(id, ref styleValue);
			StyleColor styleColor;
			if (flag)
			{
				styleColor = new StyleColor(styleValue.color, styleValue.keyword);
			}
			else
			{
				styleColor = StyleKeyword.Null;
			}
			return styleColor;
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x0009BBD8 File Offset: 0x00099DD8
		public StyleBackground GetStyleBackground(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			UnityEngine.UIElements.StyleSheets.StyleValue styleValue = default(UnityEngine.UIElements.StyleSheets.StyleValue);
			bool flag = this.TryGetStyleValue(id, ref styleValue);
			if (flag)
			{
				Texture2D texture2D = (styleValue.resource.IsAllocated ? styleValue.resource.Target.TryCast<Texture2D>() : null);
				bool flag2 = texture2D != null;
				if (flag2)
				{
					return new StyleBackground(texture2D, styleValue.keyword);
				}
				Sprite sprite = (styleValue.resource.IsAllocated ? styleValue.resource.Target.TryCast<Sprite>() : null);
				bool flag3 = sprite != null;
				if (flag3)
				{
					return new StyleBackground(sprite, styleValue.keyword);
				}
				VectorImage vectorImage = (styleValue.resource.IsAllocated ? styleValue.resource.Target.TryCast<VectorImage>() : null);
				bool flag4 = vectorImage != null;
				if (flag4)
				{
					return new StyleBackground(vectorImage, styleValue.keyword);
				}
			}
			return StyleKeyword.Null;
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x0009BCD4 File Offset: 0x00099ED4
		public StyleFontDefinition GetStyleFontDefinition(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			UnityEngine.UIElements.StyleSheets.StyleValue styleValue = default(UnityEngine.UIElements.StyleSheets.StyleValue);
			bool flag = this.TryGetStyleValue(id, ref styleValue);
			StyleFontDefinition styleFontDefinition;
			if (flag)
			{
				Object @object = (styleValue.resource.IsAllocated ? styleValue.resource.Target : null);
				styleFontDefinition = new StyleFontDefinition(@object, styleValue.keyword);
			}
			else
			{
				styleFontDefinition = StyleKeyword.Null;
			}
			return styleFontDefinition;
		}

		// Token: 0x040016CE RID: 5838
		private static readonly IntPtr NativeFieldInfoPtr_m_Values;

		// Token: 0x040016CF RID: 5839
		private static readonly IntPtr NativeMethodInfoPtr_GetStyleLength_Public_StyleLength_StylePropertyId_0;

		// Token: 0x040016D0 RID: 5840
		private static readonly IntPtr NativeMethodInfoPtr_GetStyleFloat_Public_StyleFloat_StylePropertyId_0;

		// Token: 0x040016D1 RID: 5841
		private static readonly IntPtr NativeMethodInfoPtr_GetStyleInt_Public_StyleInt_StylePropertyId_0;

		// Token: 0x040016D2 RID: 5842
		private static readonly IntPtr NativeMethodInfoPtr_TryGetStyleValue_Public_Boolean_StylePropertyId_byref_StyleValue_0;

		// Token: 0x040016D3 RID: 5843
		private static readonly IntPtr NativeMethodInfoPtr_SetStyleValue_Public_Void_StyleValue_0;

		// Token: 0x040016D4 RID: 5844
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
