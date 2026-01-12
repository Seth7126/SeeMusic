using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;
using UnityEngine.UIElements.StyleSheets.Syntax;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B0 RID: 688
	public class StyleVariableResolver : Object
	{
		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06002510 RID: 9488 RVA: 0x000AF4BC File Offset: 0x000AD6BC
		public unsafe StyleSheet currentSheet
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_get_currentSheet_Private_get_StyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr3) : null;
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06002511 RID: 9489 RVA: 0x000AF514 File Offset: 0x000AD714
		public unsafe Il2CppStructArray<StyleValueHandle> currentHandles
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_get_currentHandles_Private_get_Il2CppStructArray_1_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<StyleValueHandle>>(intPtr3) : null;
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06002512 RID: 9490 RVA: 0x000AF56C File Offset: 0x000AD76C
		public unsafe List<UnityEngine.UIElements.StyleSheets.StylePropertyValue> resolvedValues
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_get_resolvedValues_Public_get_List_1_StylePropertyValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<UnityEngine.UIElements.StyleSheets.StylePropertyValue>>(intPtr3) : null;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06002513 RID: 9491 RVA: 0x000AF5C4 File Offset: 0x000AD7C4
		// (set) Token: 0x06002514 RID: 9492 RVA: 0x000AF61C File Offset: 0x000AD81C
		public unsafe StyleVariableContext variableContext
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_get_variableContext_Public_get_StyleVariableContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StyleVariableContext>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_set_variableContext_Public_set_Void_StyleVariableContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x000AF678 File Offset: 0x000AD878
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662265, RefRangeEnd = 662266, XrefRangeStart = 662257, XrefRangeEnd = 662265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(StyleProperty property, StyleSheet sheet, Il2CppStructArray<StyleValueHandle> handles)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handles);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_Init_Public_Void_StyleProperty_StyleSheet_Il2CppStructArray_1_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x000AF704 File Offset: 0x000AD904
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662272, RefRangeEnd = 662273, XrefRangeStart = 662266, XrefRangeEnd = 662272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushContext(StyleSheet sheet, Il2CppStructArray<StyleValueHandle> handles)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handles);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_PushContext_Private_Void_StyleSheet_Il2CppStructArray_1_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x000AF778 File Offset: 0x000AD978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662273, XrefRangeEnd = 662281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_PopContext_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x000AF7BC File Offset: 0x000AD9BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662284, RefRangeEnd = 662285, XrefRangeStart = 662281, XrefRangeEnd = 662284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_AddValue_Public_Void_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x000AF810 File Offset: 0x000ADA10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662293, RefRangeEnd = 662294, XrefRangeStart = 662285, XrefRangeEnd = 662293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ResolveVarFunction(ref int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_ResolveVarFunction_Public_Boolean_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x000AF874 File Offset: 0x000ADA74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662306, RefRangeEnd = 662307, XrefRangeStart = 662294, XrefRangeEnd = 662306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleVariableResolver.Result ResolveVarFunction(ref int index, int argc, string varName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(varName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_ResolveVarFunction_Private_Result_byref_Int32_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x000AF904 File Offset: 0x000ADB04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662320, RefRangeEnd = 662321, XrefRangeStart = 662307, XrefRangeEnd = 662320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateResolvedValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_ValidateResolvedValues_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x000AF954 File Offset: 0x000ADB54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 662332, RefRangeEnd = 662334, XrefRangeStart = 662321, XrefRangeEnd = 662332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleVariableResolver.Result ResolveVariable(string variableName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(variableName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_ResolveVariable_Private_Result_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x000AF9BC File Offset: 0x000ADBBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 662357, RefRangeEnd = 662359, XrefRangeStart = 662334, XrefRangeEnd = 662357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleVariableResolver.Result ResolveFallback(ref int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_ResolveFallback_Private_Result_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x000AFA20 File Offset: 0x000ADC20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 662379, RefRangeEnd = 662381, XrefRangeStart = 662359, XrefRangeEnd = 662379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ParseVarFunction(StyleSheet sheet, Il2CppStructArray<StyleValueHandle> handles, ref int index, out int argCount, out string variableName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handles);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &argCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr_ParseVarFunction_Private_Static_Void_StyleSheet_Il2CppStructArray_1_StyleValueHandle_byref_Int32_byref_Int32_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			variableName = IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x000AFAD4 File Offset: 0x000ADCD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662409, RefRangeEnd = 662410, XrefRangeStart = 662381, XrefRangeEnd = 662409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleVariableResolver()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleVariableResolver.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x000AFB20 File Offset: 0x000ADD20
		// Note: this type is marked as 'beforefieldinit'.
		static StyleVariableResolver()
		{
			Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleVariableResolver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr);
			StyleVariableResolver.NativeFieldInfoPtr_kMaxResolves = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, "kMaxResolves");
			StyleVariableResolver.NativeFieldInfoPtr_s_SyntaxParser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, "s_SyntaxParser");
			StyleVariableResolver.NativeFieldInfoPtr_m_Matcher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, "m_Matcher");
			StyleVariableResolver.NativeFieldInfoPtr_m_ResolvedValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, "m_ResolvedValues");
			StyleVariableResolver.NativeFieldInfoPtr_m_ResolvedVarStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, "m_ResolvedVarStack");
			StyleVariableResolver.NativeFieldInfoPtr_m_Property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, "m_Property");
			StyleVariableResolver.NativeFieldInfoPtr_m_ContextStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, "m_ContextStack");
			StyleVariableResolver.NativeFieldInfoPtr_m_CurrentContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, "m_CurrentContext");
			StyleVariableResolver.NativeFieldInfoPtr_field_Private_StyleVariableContext_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, "<variableContext>k__BackingField");
			StyleVariableResolver.NativeMethodInfoPtr_get_currentSheet_Private_get_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667664);
			StyleVariableResolver.NativeMethodInfoPtr_get_currentHandles_Private_get_Il2CppStructArray_1_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667665);
			StyleVariableResolver.NativeMethodInfoPtr_get_resolvedValues_Public_get_List_1_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667666);
			StyleVariableResolver.NativeMethodInfoPtr_get_variableContext_Public_get_StyleVariableContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667667);
			StyleVariableResolver.NativeMethodInfoPtr_set_variableContext_Public_set_Void_StyleVariableContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667668);
			StyleVariableResolver.NativeMethodInfoPtr_Init_Public_Void_StyleProperty_StyleSheet_Il2CppStructArray_1_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667669);
			StyleVariableResolver.NativeMethodInfoPtr_PushContext_Private_Void_StyleSheet_Il2CppStructArray_1_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667670);
			StyleVariableResolver.NativeMethodInfoPtr_PopContext_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667671);
			StyleVariableResolver.NativeMethodInfoPtr_AddValue_Public_Void_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667672);
			StyleVariableResolver.NativeMethodInfoPtr_ResolveVarFunction_Public_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667673);
			StyleVariableResolver.NativeMethodInfoPtr_ResolveVarFunction_Private_Result_byref_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667674);
			StyleVariableResolver.NativeMethodInfoPtr_ValidateResolvedValues_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667675);
			StyleVariableResolver.NativeMethodInfoPtr_ResolveVariable_Private_Result_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667676);
			StyleVariableResolver.NativeMethodInfoPtr_ResolveFallback_Private_Result_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667677);
			StyleVariableResolver.NativeMethodInfoPtr_ParseVarFunction_Private_Static_Void_StyleSheet_Il2CppStructArray_1_StyleValueHandle_byref_Int32_byref_Int32_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667678);
			StyleVariableResolver.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, 100667679);
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleVariableResolver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06002522 RID: 9506 RVA: 0x000AFD44 File Offset: 0x000ADF44
		// (set) Token: 0x06002523 RID: 9507 RVA: 0x000AFD62 File Offset: 0x000ADF62
		public unsafe static int kMaxResolves
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(StyleVariableResolver.NativeFieldInfoPtr_kMaxResolves, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleVariableResolver.NativeFieldInfoPtr_kMaxResolves, (void*)(&value));
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06002524 RID: 9508 RVA: 0x000AFD74 File Offset: 0x000ADF74
		// (set) Token: 0x06002525 RID: 9509 RVA: 0x000AFD9F File Offset: 0x000ADF9F
		public unsafe static UnityEngine.UIElements.StyleSheets.Syntax.StyleSyntaxParser s_SyntaxParser
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StyleVariableResolver.NativeFieldInfoPtr_s_SyntaxParser, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.StyleSheets.Syntax.StyleSyntaxParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleVariableResolver.NativeFieldInfoPtr_s_SyntaxParser, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06002526 RID: 9510 RVA: 0x000AFDB4 File Offset: 0x000ADFB4
		// (set) Token: 0x06002527 RID: 9511 RVA: 0x000AFDE8 File Offset: 0x000ADFE8
		public unsafe UnityEngine.UIElements.StyleSheets.StylePropertyValueMatcher m_Matcher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_Matcher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.StyleSheets.StylePropertyValueMatcher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_Matcher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06002528 RID: 9512 RVA: 0x000AFE10 File Offset: 0x000AE010
		// (set) Token: 0x06002529 RID: 9513 RVA: 0x000AFE44 File Offset: 0x000AE044
		public unsafe List<UnityEngine.UIElements.StyleSheets.StylePropertyValue> m_ResolvedValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_ResolvedValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UnityEngine.UIElements.StyleSheets.StylePropertyValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_ResolvedValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x0600252A RID: 9514 RVA: 0x000AFE6C File Offset: 0x000AE06C
		// (set) Token: 0x0600252B RID: 9515 RVA: 0x000AFEA0 File Offset: 0x000AE0A0
		public unsafe Stack<string> m_ResolvedVarStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_ResolvedVarStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_ResolvedVarStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x0600252C RID: 9516 RVA: 0x000AFEC8 File Offset: 0x000AE0C8
		// (set) Token: 0x0600252D RID: 9517 RVA: 0x000AFEFC File Offset: 0x000AE0FC
		public unsafe StyleProperty m_Property
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_Property);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_Property), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x0600252E RID: 9518 RVA: 0x000AFF24 File Offset: 0x000AE124
		// (set) Token: 0x0600252F RID: 9519 RVA: 0x000AFF58 File Offset: 0x000AE158
		public unsafe Stack<StyleVariableResolver.ResolveContext> m_ContextStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_ContextStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<StyleVariableResolver.ResolveContext>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_ContextStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06002530 RID: 9520 RVA: 0x000AFF80 File Offset: 0x000AE180
		// (set) Token: 0x06002531 RID: 9521 RVA: 0x000AFFB2 File Offset: 0x000AE1B2
		public StyleVariableResolver.ResolveContext m_CurrentContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_CurrentContext);
				return new StyleVariableResolver.ResolveContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleVariableResolver.ResolveContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_m_CurrentContext), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StyleVariableResolver.ResolveContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06002532 RID: 9522 RVA: 0x000AFFE8 File Offset: 0x000AE1E8
		// (set) Token: 0x06002533 RID: 9523 RVA: 0x000B001C File Offset: 0x000AE21C
		public unsafe StyleVariableContext field_Private_StyleVariableContext_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_field_Private_StyleVariableContext_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleVariableContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.NativeFieldInfoPtr_field_Private_StyleVariableContext_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001A25 RID: 6693
		private static readonly IntPtr NativeFieldInfoPtr_kMaxResolves;

		// Token: 0x04001A26 RID: 6694
		private static readonly IntPtr NativeFieldInfoPtr_s_SyntaxParser;

		// Token: 0x04001A27 RID: 6695
		private static readonly IntPtr NativeFieldInfoPtr_m_Matcher;

		// Token: 0x04001A28 RID: 6696
		private static readonly IntPtr NativeFieldInfoPtr_m_ResolvedValues;

		// Token: 0x04001A29 RID: 6697
		private static readonly IntPtr NativeFieldInfoPtr_m_ResolvedVarStack;

		// Token: 0x04001A2A RID: 6698
		private static readonly IntPtr NativeFieldInfoPtr_m_Property;

		// Token: 0x04001A2B RID: 6699
		private static readonly IntPtr NativeFieldInfoPtr_m_ContextStack;

		// Token: 0x04001A2C RID: 6700
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentContext;

		// Token: 0x04001A2D RID: 6701
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StyleVariableContext_0;

		// Token: 0x04001A2E RID: 6702
		private static readonly IntPtr NativeMethodInfoPtr_get_currentSheet_Private_get_StyleSheet_0;

		// Token: 0x04001A2F RID: 6703
		private static readonly IntPtr NativeMethodInfoPtr_get_currentHandles_Private_get_Il2CppStructArray_1_StyleValueHandle_0;

		// Token: 0x04001A30 RID: 6704
		private static readonly IntPtr NativeMethodInfoPtr_get_resolvedValues_Public_get_List_1_StylePropertyValue_0;

		// Token: 0x04001A31 RID: 6705
		private static readonly IntPtr NativeMethodInfoPtr_get_variableContext_Public_get_StyleVariableContext_0;

		// Token: 0x04001A32 RID: 6706
		private static readonly IntPtr NativeMethodInfoPtr_set_variableContext_Public_set_Void_StyleVariableContext_0;

		// Token: 0x04001A33 RID: 6707
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_StyleProperty_StyleSheet_Il2CppStructArray_1_StyleValueHandle_0;

		// Token: 0x04001A34 RID: 6708
		private static readonly IntPtr NativeMethodInfoPtr_PushContext_Private_Void_StyleSheet_Il2CppStructArray_1_StyleValueHandle_0;

		// Token: 0x04001A35 RID: 6709
		private static readonly IntPtr NativeMethodInfoPtr_PopContext_Private_Void_0;

		// Token: 0x04001A36 RID: 6710
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_StyleValueHandle_0;

		// Token: 0x04001A37 RID: 6711
		private static readonly IntPtr NativeMethodInfoPtr_ResolveVarFunction_Public_Boolean_byref_Int32_0;

		// Token: 0x04001A38 RID: 6712
		private static readonly IntPtr NativeMethodInfoPtr_ResolveVarFunction_Private_Result_byref_Int32_Int32_String_0;

		// Token: 0x04001A39 RID: 6713
		private static readonly IntPtr NativeMethodInfoPtr_ValidateResolvedValues_Public_Boolean_0;

		// Token: 0x04001A3A RID: 6714
		private static readonly IntPtr NativeMethodInfoPtr_ResolveVariable_Private_Result_String_0;

		// Token: 0x04001A3B RID: 6715
		private static readonly IntPtr NativeMethodInfoPtr_ResolveFallback_Private_Result_byref_Int32_0;

		// Token: 0x04001A3C RID: 6716
		private static readonly IntPtr NativeMethodInfoPtr_ParseVarFunction_Private_Static_Void_StyleSheet_Il2CppStructArray_1_StyleValueHandle_byref_Int32_byref_Int32_byref_String_0;

		// Token: 0x04001A3D RID: 6717
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020002B1 RID: 689
		public enum Result
		{
			// Token: 0x04001A3F RID: 6719
			Valid,
			// Token: 0x04001A40 RID: 6720
			Invalid,
			// Token: 0x04001A41 RID: 6721
			NotFound
		}

		// Token: 0x020002B2 RID: 690
		public sealed class ResolveContext : ValueType
		{
			// Token: 0x06002534 RID: 9524 RVA: 0x000B0044 File Offset: 0x000AE244
			// Note: this type is marked as 'beforefieldinit'.
			static ResolveContext()
			{
				Il2CppClassPointerStore<StyleVariableResolver.ResolveContext>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StyleVariableResolver>.NativeClassPtr, "ResolveContext");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleVariableResolver.ResolveContext>.NativeClassPtr);
				StyleVariableResolver.ResolveContext.NativeFieldInfoPtr_sheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver.ResolveContext>.NativeClassPtr, "sheet");
				StyleVariableResolver.ResolveContext.NativeFieldInfoPtr_handles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleVariableResolver.ResolveContext>.NativeClassPtr, "handles");
			}

			// Token: 0x06002535 RID: 9525 RVA: 0x0000679C File Offset: 0x0000499C
			public ResolveContext(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002536 RID: 9526 RVA: 0x000B0097 File Offset: 0x000AE297
			public ResolveContext()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleVariableResolver.ResolveContext>.NativeClassPtr))
			{
			}

			// Token: 0x17000B89 RID: 2953
			// (get) Token: 0x06002537 RID: 9527 RVA: 0x000B00AC File Offset: 0x000AE2AC
			// (set) Token: 0x06002538 RID: 9528 RVA: 0x000B00E0 File Offset: 0x000AE2E0
			public unsafe StyleSheet sheet
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.ResolveContext.NativeFieldInfoPtr_sheet);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.ResolveContext.NativeFieldInfoPtr_sheet), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B8A RID: 2954
			// (get) Token: 0x06002539 RID: 9529 RVA: 0x000B0108 File Offset: 0x000AE308
			// (set) Token: 0x0600253A RID: 9530 RVA: 0x000B013C File Offset: 0x000AE33C
			public unsafe Il2CppStructArray<StyleValueHandle> handles
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.ResolveContext.NativeFieldInfoPtr_handles);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<StyleValueHandle>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleVariableResolver.ResolveContext.NativeFieldInfoPtr_handles), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001A42 RID: 6722
			private static readonly IntPtr NativeFieldInfoPtr_sheet;

			// Token: 0x04001A43 RID: 6723
			private static readonly IntPtr NativeFieldInfoPtr_handles;
		}
	}
}
