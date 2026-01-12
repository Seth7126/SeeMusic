using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000360 RID: 864
	public sealed class SelectorMatchRecord : ValueType
	{
		// Token: 0x06002EF9 RID: 12025 RVA: 0x000DC204 File Offset: 0x000DA404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675667, XrefRangeEnd = 675668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SelectorMatchRecord(StyleSheet sheet, int styleSheetIndexInStack)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SelectorMatchRecord>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref styleSheetIndexInStack;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SelectorMatchRecord.NativeMethodInfoPtr__ctor_Public_Void_StyleSheet_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x000DC280 File Offset: 0x000DA480
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675675, RefRangeEnd = 675676, XrefRangeStart = 675668, XrefRangeEnd = 675675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Compare(SelectorMatchRecord a, SelectorMatchRecord b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(a));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SelectorMatchRecord.NativeMethodInfoPtr_Compare_Public_Static_Int32_SelectorMatchRecord_SelectorMatchRecord_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x000DC2FC File Offset: 0x000DA4FC
		// Note: this type is marked as 'beforefieldinit'.
		static SelectorMatchRecord()
		{
			Il2CppClassPointerStore<SelectorMatchRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "SelectorMatchRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SelectorMatchRecord>.NativeClassPtr);
			SelectorMatchRecord.NativeFieldInfoPtr_sheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SelectorMatchRecord>.NativeClassPtr, "sheet");
			SelectorMatchRecord.NativeFieldInfoPtr_styleSheetIndexInStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SelectorMatchRecord>.NativeClassPtr, "styleSheetIndexInStack");
			SelectorMatchRecord.NativeFieldInfoPtr_complexSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SelectorMatchRecord>.NativeClassPtr, "complexSelector");
			SelectorMatchRecord.NativeMethodInfoPtr__ctor_Public_Void_StyleSheet_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SelectorMatchRecord>.NativeClassPtr, 100668585);
			SelectorMatchRecord.NativeMethodInfoPtr_Compare_Public_Static_Int32_SelectorMatchRecord_SelectorMatchRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SelectorMatchRecord>.NativeClassPtr, 100668586);
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x0000679C File Offset: 0x0000499C
		public SelectorMatchRecord(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x000DC390 File Offset: 0x000DA590
		public SelectorMatchRecord()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SelectorMatchRecord>.NativeClassPtr))
		{
		}

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06002EFE RID: 12030 RVA: 0x000DC3A4 File Offset: 0x000DA5A4
		// (set) Token: 0x06002EFF RID: 12031 RVA: 0x000DC3D8 File Offset: 0x000DA5D8
		public unsafe StyleSheet sheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorMatchRecord.NativeFieldInfoPtr_sheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorMatchRecord.NativeFieldInfoPtr_sheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06002F00 RID: 12032 RVA: 0x000DC400 File Offset: 0x000DA600
		// (set) Token: 0x06002F01 RID: 12033 RVA: 0x000DC428 File Offset: 0x000DA628
		public unsafe int styleSheetIndexInStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorMatchRecord.NativeFieldInfoPtr_styleSheetIndexInStack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorMatchRecord.NativeFieldInfoPtr_styleSheetIndexInStack)) = value;
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06002F02 RID: 12034 RVA: 0x000DC44C File Offset: 0x000DA64C
		// (set) Token: 0x06002F03 RID: 12035 RVA: 0x000DC480 File Offset: 0x000DA680
		public unsafe StyleComplexSelector complexSelector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorMatchRecord.NativeFieldInfoPtr_complexSelector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleComplexSelector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectorMatchRecord.NativeFieldInfoPtr_complexSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002148 RID: 8520
		private static readonly IntPtr NativeFieldInfoPtr_sheet;

		// Token: 0x04002149 RID: 8521
		private static readonly IntPtr NativeFieldInfoPtr_styleSheetIndexInStack;

		// Token: 0x0400214A RID: 8522
		private static readonly IntPtr NativeFieldInfoPtr_complexSelector;

		// Token: 0x0400214B RID: 8523
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleSheet_Int32_0;

		// Token: 0x0400214C RID: 8524
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_SelectorMatchRecord_SelectorMatchRecord_0;
	}
}
