using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x020000FF RID: 255
	public class StyleMatchingContext : Object
	{
		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x0003C5B4 File Offset: 0x0003A7B4
		public unsafe int styleSheetCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 634501, RefRangeEnd = 634502, XrefRangeStart = 634500, XrefRangeEnd = 634501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleMatchingContext.NativeMethodInfoPtr_get_styleSheetCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0003C604 File Offset: 0x0003A804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634502, XrefRangeEnd = 634518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleMatchingContext(Action<VisualElement, UnityEngine.UIElements.StyleSheets.MatchResultInfo> processResult)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(processResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleMatchingContext.NativeMethodInfoPtr__ctor_Public_Void_Action_2_VisualElement_MatchResultInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0003C668 File Offset: 0x0003A868
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634525, RefRangeEnd = 634527, XrefRangeStart = 634518, XrefRangeEnd = 634525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddStyleSheet(StyleSheet sheet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleMatchingContext.NativeMethodInfoPtr_AddStyleSheet_Public_Void_StyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0003C6C4 File Offset: 0x0003A8C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634527, XrefRangeEnd = 634531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveStyleSheetRange(int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleMatchingContext.NativeMethodInfoPtr_RemoveStyleSheetRange_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0003C72C File Offset: 0x0003A92C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634535, RefRangeEnd = 634536, XrefRangeStart = 634531, XrefRangeEnd = 634535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleSheet GetStyleSheetAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleMatchingContext.NativeMethodInfoPtr_GetStyleSheetAt_Public_StyleSheet_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr3) : null;
			}
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0003C794 File Offset: 0x0003A994
		// Note: this type is marked as 'beforefieldinit'.
		static StyleMatchingContext()
		{
			Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleMatchingContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr);
			StyleMatchingContext.NativeFieldInfoPtr_m_StyleSheetStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr, "m_StyleSheetStack");
			StyleMatchingContext.NativeFieldInfoPtr_variableContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr, "variableContext");
			StyleMatchingContext.NativeFieldInfoPtr_currentElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr, "currentElement");
			StyleMatchingContext.NativeFieldInfoPtr_processResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr, "processResult");
			StyleMatchingContext.NativeMethodInfoPtr_get_styleSheetCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr, 100664773);
			StyleMatchingContext.NativeMethodInfoPtr__ctor_Public_Void_Action_2_VisualElement_MatchResultInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr, 100664774);
			StyleMatchingContext.NativeMethodInfoPtr_AddStyleSheet_Public_Void_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr, 100664775);
			StyleMatchingContext.NativeMethodInfoPtr_RemoveStyleSheetRange_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr, 100664776);
			StyleMatchingContext.NativeMethodInfoPtr_GetStyleSheetAt_Public_StyleSheet_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleMatchingContext>.NativeClassPtr, 100664777);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleMatchingContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x0003C878 File Offset: 0x0003AA78
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x0003C8AC File Offset: 0x0003AAAC
		public unsafe List<StyleSheet> m_StyleSheetStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleMatchingContext.NativeFieldInfoPtr_m_StyleSheetStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StyleSheet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleMatchingContext.NativeFieldInfoPtr_m_StyleSheetStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x0003C8D4 File Offset: 0x0003AAD4
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x0003C908 File Offset: 0x0003AB08
		public unsafe StyleVariableContext variableContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleMatchingContext.NativeFieldInfoPtr_variableContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleVariableContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleMatchingContext.NativeFieldInfoPtr_variableContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x0003C930 File Offset: 0x0003AB30
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x0003C964 File Offset: 0x0003AB64
		public unsafe VisualElement currentElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleMatchingContext.NativeFieldInfoPtr_currentElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleMatchingContext.NativeFieldInfoPtr_currentElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x0003C98C File Offset: 0x0003AB8C
		// (set) Token: 0x06000BFB RID: 3067 RVA: 0x0003C9C0 File Offset: 0x0003ABC0
		public unsafe Action<VisualElement, UnityEngine.UIElements.StyleSheets.MatchResultInfo> processResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleMatchingContext.NativeFieldInfoPtr_processResult);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, UnityEngine.UIElements.StyleSheets.MatchResultInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleMatchingContext.NativeFieldInfoPtr_processResult), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008AA RID: 2218
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleSheetStack;

		// Token: 0x040008AB RID: 2219
		private static readonly IntPtr NativeFieldInfoPtr_variableContext;

		// Token: 0x040008AC RID: 2220
		private static readonly IntPtr NativeFieldInfoPtr_currentElement;

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeFieldInfoPtr_processResult;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeMethodInfoPtr_get_styleSheetCount_Public_get_Int32_0;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Action_2_VisualElement_MatchResultInfo_0;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeMethodInfoPtr_AddStyleSheet_Public_Void_StyleSheet_0;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeMethodInfoPtr_RemoveStyleSheetRange_Public_Void_Int32_Int32_0;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeMethodInfoPtr_GetStyleSheetAt_Public_StyleSheet_Int32_0;
	}
}
