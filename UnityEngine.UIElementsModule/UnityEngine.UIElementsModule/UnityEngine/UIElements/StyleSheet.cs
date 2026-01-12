using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A4 RID: 676
	[Serializable]
	public class StyleSheet : ScriptableObject
	{
		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06002490 RID: 9360 RVA: 0x000ACD1C File Offset: 0x000AAF1C
		// (set) Token: 0x06002491 RID: 9361 RVA: 0x000ACD6C File Offset: 0x000AAF6C
		public unsafe bool importedWithErrors
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_get_importedWithErrors_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_set_importedWithErrors_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06002492 RID: 9362 RVA: 0x000ACDC0 File Offset: 0x000AAFC0
		// (set) Token: 0x06002493 RID: 9363 RVA: 0x000ACE10 File Offset: 0x000AB010
		public unsafe bool importedWithWarnings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_get_importedWithWarnings_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_set_importedWithWarnings_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06002494 RID: 9364 RVA: 0x000ACE64 File Offset: 0x000AB064
		// (set) Token: 0x06002495 RID: 9365 RVA: 0x000ACEBC File Offset: 0x000AB0BC
		public unsafe Il2CppReferenceArray<StyleRule> rules
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 652911, RefRangeEnd = 652991, XrefRangeStart = 652911, XrefRangeEnd = 652991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_get_rules_Internal_get_Il2CppReferenceArray_1_StyleRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleRule>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661826, XrefRangeEnd = 661828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_set_rules_Internal_set_Void_Il2CppReferenceArray_1_StyleRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002496 RID: 9366 RVA: 0x000ACF18 File Offset: 0x000AB118
		// (set) Token: 0x06002497 RID: 9367 RVA: 0x000ACF70 File Offset: 0x000AB170
		public unsafe Il2CppReferenceArray<StyleComplexSelector> complexSelectors
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 661828, RefRangeEnd = 661850, XrefRangeStart = 661828, XrefRangeEnd = 661828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_get_complexSelectors_Internal_get_Il2CppReferenceArray_1_StyleComplexSelector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleComplexSelector>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661850, XrefRangeEnd = 661852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_set_complexSelectors_Internal_set_Void_Il2CppReferenceArray_1_StyleComplexSelector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06002498 RID: 9368 RVA: 0x000ACFCC File Offset: 0x000AB1CC
		public unsafe List<StyleSheet> flattenedRecursiveImports
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 649315, RefRangeEnd = 649320, XrefRangeStart = 649315, XrefRangeEnd = 649320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_get_flattenedRecursiveImports_Internal_get_List_1_StyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<StyleSheet>>(intPtr3) : null;
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06002499 RID: 9369 RVA: 0x000AD024 File Offset: 0x000AB224
		// (set) Token: 0x0600249A RID: 9370 RVA: 0x000AD074 File Offset: 0x000AB274
		public unsafe int contentHash
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 661852, RefRangeEnd = 661859, XrefRangeStart = 661852, XrefRangeEnd = 661852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_get_contentHash_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 521105, RefRangeEnd = 521116, XrefRangeStart = 521105, XrefRangeEnd = 521116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_set_contentHash_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x0600249B RID: 9371 RVA: 0x000AD0C8 File Offset: 0x000AB2C8
		// (set) Token: 0x0600249C RID: 9372 RVA: 0x000AD118 File Offset: 0x000AB318
		public unsafe bool isDefaultStyleSheet
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 661859, RefRangeEnd = 661861, XrefRangeStart = 661859, XrefRangeEnd = 661859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_get_isDefaultStyleSheet_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 661876, RefRangeEnd = 661880, XrefRangeStart = 661861, XrefRangeEnd = 661876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_set_isDefaultStyleSheet_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x000AD16C File Offset: 0x000AB36C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661885, RefRangeEnd = 661886, XrefRangeStart = 661880, XrefRangeEnd = 661885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryCheckAccess<T>(Il2CppArrayBase<T> list, StyleValueType type, StyleValueHandle handle, out T value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handle;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref value;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(StyleSheet.MethodInfoStoreGeneric_TryCheckAccess_Private_Static_Boolean_Il2CppArrayBase_1_T_StyleValueType_StyleValueHandle_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				value = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x000AD250 File Offset: 0x000AB450
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661892, RefRangeEnd = 661893, XrefRangeStart = 661886, XrefRangeEnd = 661892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T CheckAccess<T>(Il2CppArrayBase<T> list, StyleValueType type, StyleValueHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.MethodInfoStoreGeneric_CheckAccess_Private_Static_T_Il2CppArrayBase_1_T_StyleValueType_StyleValueHandle_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x000AD2CC File Offset: 0x000AB4CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661893, XrefRangeEnd = 661894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StyleSheet.NativeMethodInfoPtr_OnEnable_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x000AD31C File Offset: 0x000AB51C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661894, XrefRangeEnd = 661903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlattenImportedStyleSheetsRecursive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_FlattenImportedStyleSheetsRecursive_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x000AD360 File Offset: 0x000AB560
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 661913, RefRangeEnd = 661915, XrefRangeStart = 661903, XrefRangeEnd = 661913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlattenImportedStyleSheetsRecursive(StyleSheet sheet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_FlattenImportedStyleSheetsRecursive_Private_Void_StyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x000AD3BC File Offset: 0x000AB5BC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 661983, RefRangeEnd = 661987, XrefRangeStart = 661915, XrefRangeEnd = 661983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupReferences()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_SetupReferences_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x000AD400 File Offset: 0x000AB600
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 661987, RefRangeEnd = 661990, XrefRangeStart = 661987, XrefRangeEnd = 661987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleValueKeyword ReadKeyword(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadKeyword_Internal_StyleValueKeyword_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x000AD464 File Offset: 0x000AB664
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 662000, RefRangeEnd = 662008, XrefRangeStart = 661990, XrefRangeEnd = 662000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ReadFloat(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadFloat_Internal_Single_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x000AD4C8 File Offset: 0x000AB6C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662008, XrefRangeEnd = 662020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryReadFloat(StyleValueHandle handle, out float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_TryReadFloat_Internal_Boolean_StyleValueHandle_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x000AD540 File Offset: 0x000AB740
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 662031, RefRangeEnd = 662047, XrefRangeStart = 662020, XrefRangeEnd = 662031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.UIElements.StyleSheets.Dimension ReadDimension(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadDimension_Internal_Dimension_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x000AD5A4 File Offset: 0x000AB7A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662059, RefRangeEnd = 662060, XrefRangeStart = 662047, XrefRangeEnd = 662059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryReadDimension(StyleValueHandle handle, out UnityEngine.UIElements.StyleSheets.Dimension value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_TryReadDimension_Internal_Boolean_StyleValueHandle_byref_Dimension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x000AD61C File Offset: 0x000AB81C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662066, RefRangeEnd = 662067, XrefRangeStart = 662060, XrefRangeEnd = 662066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color ReadColor(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadColor_Internal_Color_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x000AD680 File Offset: 0x000AB880
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662073, RefRangeEnd = 662074, XrefRangeStart = 662067, XrefRangeEnd = 662073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryReadColor(StyleValueHandle handle, out Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_TryReadColor_Internal_Boolean_StyleValueHandle_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x000AD6F8 File Offset: 0x000AB8F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662074, XrefRangeEnd = 662080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadString(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadString_Internal_String_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000AD758 File Offset: 0x000AB958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662080, XrefRangeEnd = 662086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryReadString(StyleValueHandle handle, out string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_TryReadString_Internal_Boolean_StyleValueHandle_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x000AD7E4 File Offset: 0x000AB9E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 662092, RefRangeEnd = 662095, XrefRangeStart = 662086, XrefRangeEnd = 662092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadEnum(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadEnum_Internal_String_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x000AD844 File Offset: 0x000ABA44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662095, XrefRangeEnd = 662101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryReadEnum(StyleValueHandle handle, out string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_TryReadEnum_Internal_Boolean_StyleValueHandle_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x000AD8D0 File Offset: 0x000ABAD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662101, XrefRangeEnd = 662107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadVariable(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadVariable_Internal_String_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x000AD930 File Offset: 0x000ABB30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662107, XrefRangeEnd = 662113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryReadVariable(StyleValueHandle handle, out string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_TryReadVariable_Internal_Boolean_StyleValueHandle_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x000AD9BC File Offset: 0x000ABBBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 662119, RefRangeEnd = 662121, XrefRangeStart = 662113, XrefRangeEnd = 662119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadResourcePath(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadResourcePath_Internal_String_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000ADA1C File Offset: 0x000ABC1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662121, XrefRangeEnd = 662127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryReadResourcePath(StyleValueHandle handle, out string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_TryReadResourcePath_Internal_Boolean_StyleValueHandle_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000ADAA8 File Offset: 0x000ABCA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 662133, RefRangeEnd = 662136, XrefRangeStart = 662127, XrefRangeEnd = 662133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadAssetReference(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadAssetReference_Internal_Object_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000ADB10 File Offset: 0x000ABD10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662136, XrefRangeEnd = 662142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadMissingAssetReferenceUrl(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadMissingAssetReferenceUrl_Internal_String_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x000ADB70 File Offset: 0x000ABD70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662142, XrefRangeEnd = 662148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryReadAssetReference(StyleValueHandle handle, out Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_TryReadAssetReference_Internal_Boolean_StyleValueHandle_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x000ADC04 File Offset: 0x000ABE04
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 661987, RefRangeEnd = 661990, XrefRangeStart = 661987, XrefRangeEnd = 661990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleValueFunction ReadFunction(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadFunction_Internal_StyleValueFunction_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x000ADC68 File Offset: 0x000ABE68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662148, XrefRangeEnd = 662157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadFunctionName(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadFunctionName_Internal_String_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x000ADCC8 File Offset: 0x000ABEC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662163, RefRangeEnd = 662164, XrefRangeStart = 662157, XrefRangeEnd = 662163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.UIElements.StyleSheets.ScalableImage ReadScalableImage(StyleValueHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_ReadScalableImage_Internal_ScalableImage_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new UnityEngine.UIElements.StyleSheets.ScalableImage(intPtr);
			}
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x000ADD28 File Offset: 0x000ABF28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662168, RefRangeEnd = 662169, XrefRangeStart = 662164, XrefRangeEnd = 662168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CustomStartsWith(string originalString, string pattern)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(originalString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr_CustomStartsWith_Private_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x000ADD98 File Offset: 0x000ABF98
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleSheet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x000ADDE4 File Offset: 0x000ABFE4
		// Note: this type is marked as 'beforefieldinit'.
		static StyleSheet()
		{
			Il2CppClassPointerStore<StyleSheet>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleSheet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr);
			StyleSheet.NativeFieldInfoPtr_m_ImportedWithErrors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "m_ImportedWithErrors");
			StyleSheet.NativeFieldInfoPtr_m_ImportedWithWarnings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "m_ImportedWithWarnings");
			StyleSheet.NativeFieldInfoPtr_m_Rules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "m_Rules");
			StyleSheet.NativeFieldInfoPtr_m_ComplexSelectors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "m_ComplexSelectors");
			StyleSheet.NativeFieldInfoPtr_floats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "floats");
			StyleSheet.NativeFieldInfoPtr_dimensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "dimensions");
			StyleSheet.NativeFieldInfoPtr_colors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "colors");
			StyleSheet.NativeFieldInfoPtr_strings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "strings");
			StyleSheet.NativeFieldInfoPtr_assets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "assets");
			StyleSheet.NativeFieldInfoPtr_imports = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "imports");
			StyleSheet.NativeFieldInfoPtr_m_FlattenedImportedStyleSheets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "m_FlattenedImportedStyleSheets");
			StyleSheet.NativeFieldInfoPtr_m_ContentHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "m_ContentHash");
			StyleSheet.NativeFieldInfoPtr_scalableImages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "scalableImages");
			StyleSheet.NativeFieldInfoPtr_orderedNameSelectors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "orderedNameSelectors");
			StyleSheet.NativeFieldInfoPtr_orderedTypeSelectors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "orderedTypeSelectors");
			StyleSheet.NativeFieldInfoPtr_orderedClassSelectors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "orderedClassSelectors");
			StyleSheet.NativeFieldInfoPtr_m_IsDefaultStyleSheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "m_IsDefaultStyleSheet");
			StyleSheet.NativeFieldInfoPtr_kCustomPropertyMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "kCustomPropertyMarker");
			StyleSheet.NativeMethodInfoPtr_get_importedWithErrors_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667607);
			StyleSheet.NativeMethodInfoPtr_set_importedWithErrors_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667608);
			StyleSheet.NativeMethodInfoPtr_get_importedWithWarnings_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667609);
			StyleSheet.NativeMethodInfoPtr_set_importedWithWarnings_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667610);
			StyleSheet.NativeMethodInfoPtr_get_rules_Internal_get_Il2CppReferenceArray_1_StyleRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667611);
			StyleSheet.NativeMethodInfoPtr_set_rules_Internal_set_Void_Il2CppReferenceArray_1_StyleRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667612);
			StyleSheet.NativeMethodInfoPtr_get_complexSelectors_Internal_get_Il2CppReferenceArray_1_StyleComplexSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667613);
			StyleSheet.NativeMethodInfoPtr_set_complexSelectors_Internal_set_Void_Il2CppReferenceArray_1_StyleComplexSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667614);
			StyleSheet.NativeMethodInfoPtr_get_flattenedRecursiveImports_Internal_get_List_1_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667615);
			StyleSheet.NativeMethodInfoPtr_get_contentHash_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667616);
			StyleSheet.NativeMethodInfoPtr_set_contentHash_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667617);
			StyleSheet.NativeMethodInfoPtr_get_isDefaultStyleSheet_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667618);
			StyleSheet.NativeMethodInfoPtr_set_isDefaultStyleSheet_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667619);
			StyleSheet.NativeMethodInfoPtr_TryCheckAccess_Private_Static_Boolean_Il2CppArrayBase_1_T_StyleValueType_StyleValueHandle_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667620);
			StyleSheet.NativeMethodInfoPtr_CheckAccess_Private_Static_T_Il2CppArrayBase_1_T_StyleValueType_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667621);
			StyleSheet.NativeMethodInfoPtr_OnEnable_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667622);
			StyleSheet.NativeMethodInfoPtr_FlattenImportedStyleSheetsRecursive_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667623);
			StyleSheet.NativeMethodInfoPtr_FlattenImportedStyleSheetsRecursive_Private_Void_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667624);
			StyleSheet.NativeMethodInfoPtr_SetupReferences_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667625);
			StyleSheet.NativeMethodInfoPtr_ReadKeyword_Internal_StyleValueKeyword_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667626);
			StyleSheet.NativeMethodInfoPtr_ReadFloat_Internal_Single_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667627);
			StyleSheet.NativeMethodInfoPtr_TryReadFloat_Internal_Boolean_StyleValueHandle_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667628);
			StyleSheet.NativeMethodInfoPtr_ReadDimension_Internal_Dimension_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667629);
			StyleSheet.NativeMethodInfoPtr_TryReadDimension_Internal_Boolean_StyleValueHandle_byref_Dimension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667630);
			StyleSheet.NativeMethodInfoPtr_ReadColor_Internal_Color_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667631);
			StyleSheet.NativeMethodInfoPtr_TryReadColor_Internal_Boolean_StyleValueHandle_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667632);
			StyleSheet.NativeMethodInfoPtr_ReadString_Internal_String_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667633);
			StyleSheet.NativeMethodInfoPtr_TryReadString_Internal_Boolean_StyleValueHandle_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667634);
			StyleSheet.NativeMethodInfoPtr_ReadEnum_Internal_String_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667635);
			StyleSheet.NativeMethodInfoPtr_TryReadEnum_Internal_Boolean_StyleValueHandle_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667636);
			StyleSheet.NativeMethodInfoPtr_ReadVariable_Internal_String_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667637);
			StyleSheet.NativeMethodInfoPtr_TryReadVariable_Internal_Boolean_StyleValueHandle_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667638);
			StyleSheet.NativeMethodInfoPtr_ReadResourcePath_Internal_String_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667639);
			StyleSheet.NativeMethodInfoPtr_TryReadResourcePath_Internal_Boolean_StyleValueHandle_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667640);
			StyleSheet.NativeMethodInfoPtr_ReadAssetReference_Internal_Object_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667641);
			StyleSheet.NativeMethodInfoPtr_ReadMissingAssetReferenceUrl_Internal_String_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667642);
			StyleSheet.NativeMethodInfoPtr_TryReadAssetReference_Internal_Boolean_StyleValueHandle_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667643);
			StyleSheet.NativeMethodInfoPtr_ReadFunction_Internal_StyleValueFunction_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667644);
			StyleSheet.NativeMethodInfoPtr_ReadFunctionName_Internal_String_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667645);
			StyleSheet.NativeMethodInfoPtr_ReadScalableImage_Internal_ScalableImage_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667646);
			StyleSheet.NativeMethodInfoPtr_CustomStartsWith_Private_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667647);
			StyleSheet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, 100667648);
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x00038548 File Offset: 0x00036748
		public StyleSheet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060024BC RID: 9404 RVA: 0x000AE2C4 File Offset: 0x000AC4C4
		// (set) Token: 0x060024BD RID: 9405 RVA: 0x000AE2EC File Offset: 0x000AC4EC
		public unsafe bool m_ImportedWithErrors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_ImportedWithErrors);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_ImportedWithErrors)) = value;
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060024BE RID: 9406 RVA: 0x000AE310 File Offset: 0x000AC510
		// (set) Token: 0x060024BF RID: 9407 RVA: 0x000AE338 File Offset: 0x000AC538
		public unsafe bool m_ImportedWithWarnings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_ImportedWithWarnings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_ImportedWithWarnings)) = value;
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060024C0 RID: 9408 RVA: 0x000AE35C File Offset: 0x000AC55C
		// (set) Token: 0x060024C1 RID: 9409 RVA: 0x000AE390 File Offset: 0x000AC590
		public unsafe Il2CppReferenceArray<StyleRule> m_Rules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_Rules);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleRule>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_Rules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060024C2 RID: 9410 RVA: 0x000AE3B8 File Offset: 0x000AC5B8
		// (set) Token: 0x060024C3 RID: 9411 RVA: 0x000AE3EC File Offset: 0x000AC5EC
		public unsafe Il2CppReferenceArray<StyleComplexSelector> m_ComplexSelectors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_ComplexSelectors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleComplexSelector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_ComplexSelectors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060024C4 RID: 9412 RVA: 0x000AE414 File Offset: 0x000AC614
		// (set) Token: 0x060024C5 RID: 9413 RVA: 0x000AE448 File Offset: 0x000AC648
		public unsafe Il2CppStructArray<float> floats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_floats);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_floats), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060024C6 RID: 9414 RVA: 0x000AE470 File Offset: 0x000AC670
		// (set) Token: 0x060024C7 RID: 9415 RVA: 0x000AE4A4 File Offset: 0x000AC6A4
		public unsafe Il2CppStructArray<UnityEngine.UIElements.StyleSheets.Dimension> dimensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_dimensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<UnityEngine.UIElements.StyleSheets.Dimension>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_dimensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060024C8 RID: 9416 RVA: 0x000AE4CC File Offset: 0x000AC6CC
		// (set) Token: 0x060024C9 RID: 9417 RVA: 0x000AE500 File Offset: 0x000AC700
		public unsafe Il2CppStructArray<Color> colors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_colors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_colors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x060024CA RID: 9418 RVA: 0x000AE528 File Offset: 0x000AC728
		// (set) Token: 0x060024CB RID: 9419 RVA: 0x000AE55C File Offset: 0x000AC75C
		public unsafe Il2CppStringArray strings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_strings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_strings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x060024CC RID: 9420 RVA: 0x000AE584 File Offset: 0x000AC784
		// (set) Token: 0x060024CD RID: 9421 RVA: 0x000AE5B8 File Offset: 0x000AC7B8
		public unsafe Il2CppReferenceArray<Object> assets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_assets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_assets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x060024CE RID: 9422 RVA: 0x000AE5E0 File Offset: 0x000AC7E0
		// (set) Token: 0x060024CF RID: 9423 RVA: 0x000AE614 File Offset: 0x000AC814
		public unsafe Il2CppReferenceArray<StyleSheet.ImportStruct> imports
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_imports);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleSheet.ImportStruct>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_imports), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x060024D0 RID: 9424 RVA: 0x000AE63C File Offset: 0x000AC83C
		// (set) Token: 0x060024D1 RID: 9425 RVA: 0x000AE670 File Offset: 0x000AC870
		public unsafe List<StyleSheet> m_FlattenedImportedStyleSheets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_FlattenedImportedStyleSheets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StyleSheet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_FlattenedImportedStyleSheets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x060024D2 RID: 9426 RVA: 0x000AE698 File Offset: 0x000AC898
		// (set) Token: 0x060024D3 RID: 9427 RVA: 0x000AE6C0 File Offset: 0x000AC8C0
		public unsafe int m_ContentHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_ContentHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_ContentHash)) = value;
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x060024D4 RID: 9428 RVA: 0x000AE6E4 File Offset: 0x000AC8E4
		// (set) Token: 0x060024D5 RID: 9429 RVA: 0x000AE718 File Offset: 0x000AC918
		public unsafe Il2CppReferenceArray<UnityEngine.UIElements.StyleSheets.ScalableImage> scalableImages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_scalableImages);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UnityEngine.UIElements.StyleSheets.ScalableImage>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_scalableImages), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x060024D6 RID: 9430 RVA: 0x000AE740 File Offset: 0x000AC940
		// (set) Token: 0x060024D7 RID: 9431 RVA: 0x000AE774 File Offset: 0x000AC974
		public unsafe Dictionary<string, StyleComplexSelector> orderedNameSelectors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_orderedNameSelectors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StyleComplexSelector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_orderedNameSelectors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x060024D8 RID: 9432 RVA: 0x000AE79C File Offset: 0x000AC99C
		// (set) Token: 0x060024D9 RID: 9433 RVA: 0x000AE7D0 File Offset: 0x000AC9D0
		public unsafe Dictionary<string, StyleComplexSelector> orderedTypeSelectors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_orderedTypeSelectors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StyleComplexSelector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_orderedTypeSelectors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x060024DA RID: 9434 RVA: 0x000AE7F8 File Offset: 0x000AC9F8
		// (set) Token: 0x060024DB RID: 9435 RVA: 0x000AE82C File Offset: 0x000ACA2C
		public unsafe Dictionary<string, StyleComplexSelector> orderedClassSelectors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_orderedClassSelectors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StyleComplexSelector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_orderedClassSelectors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x060024DC RID: 9436 RVA: 0x000AE854 File Offset: 0x000ACA54
		// (set) Token: 0x060024DD RID: 9437 RVA: 0x000AE87C File Offset: 0x000ACA7C
		public unsafe bool m_IsDefaultStyleSheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_IsDefaultStyleSheet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.NativeFieldInfoPtr_m_IsDefaultStyleSheet)) = value;
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x060024DE RID: 9438 RVA: 0x000AE8A0 File Offset: 0x000ACAA0
		// (set) Token: 0x060024DF RID: 9439 RVA: 0x000AE8C0 File Offset: 0x000ACAC0
		public unsafe static string kCustomPropertyMarker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StyleSheet.NativeFieldInfoPtr_kCustomPropertyMarker, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleSheet.NativeFieldInfoPtr_kCustomPropertyMarker, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040019B1 RID: 6577
		private static readonly IntPtr NativeFieldInfoPtr_m_ImportedWithErrors;

		// Token: 0x040019B2 RID: 6578
		private static readonly IntPtr NativeFieldInfoPtr_m_ImportedWithWarnings;

		// Token: 0x040019B3 RID: 6579
		private static readonly IntPtr NativeFieldInfoPtr_m_Rules;

		// Token: 0x040019B4 RID: 6580
		private static readonly IntPtr NativeFieldInfoPtr_m_ComplexSelectors;

		// Token: 0x040019B5 RID: 6581
		private static readonly IntPtr NativeFieldInfoPtr_floats;

		// Token: 0x040019B6 RID: 6582
		private static readonly IntPtr NativeFieldInfoPtr_dimensions;

		// Token: 0x040019B7 RID: 6583
		private static readonly IntPtr NativeFieldInfoPtr_colors;

		// Token: 0x040019B8 RID: 6584
		private static readonly IntPtr NativeFieldInfoPtr_strings;

		// Token: 0x040019B9 RID: 6585
		private static readonly IntPtr NativeFieldInfoPtr_assets;

		// Token: 0x040019BA RID: 6586
		private static readonly IntPtr NativeFieldInfoPtr_imports;

		// Token: 0x040019BB RID: 6587
		private static readonly IntPtr NativeFieldInfoPtr_m_FlattenedImportedStyleSheets;

		// Token: 0x040019BC RID: 6588
		private static readonly IntPtr NativeFieldInfoPtr_m_ContentHash;

		// Token: 0x040019BD RID: 6589
		private static readonly IntPtr NativeFieldInfoPtr_scalableImages;

		// Token: 0x040019BE RID: 6590
		private static readonly IntPtr NativeFieldInfoPtr_orderedNameSelectors;

		// Token: 0x040019BF RID: 6591
		private static readonly IntPtr NativeFieldInfoPtr_orderedTypeSelectors;

		// Token: 0x040019C0 RID: 6592
		private static readonly IntPtr NativeFieldInfoPtr_orderedClassSelectors;

		// Token: 0x040019C1 RID: 6593
		private static readonly IntPtr NativeFieldInfoPtr_m_IsDefaultStyleSheet;

		// Token: 0x040019C2 RID: 6594
		private static readonly IntPtr NativeFieldInfoPtr_kCustomPropertyMarker;

		// Token: 0x040019C3 RID: 6595
		private static readonly IntPtr NativeMethodInfoPtr_get_importedWithErrors_Public_get_Boolean_0;

		// Token: 0x040019C4 RID: 6596
		private static readonly IntPtr NativeMethodInfoPtr_set_importedWithErrors_Internal_set_Void_Boolean_0;

		// Token: 0x040019C5 RID: 6597
		private static readonly IntPtr NativeMethodInfoPtr_get_importedWithWarnings_Public_get_Boolean_0;

		// Token: 0x040019C6 RID: 6598
		private static readonly IntPtr NativeMethodInfoPtr_set_importedWithWarnings_Internal_set_Void_Boolean_0;

		// Token: 0x040019C7 RID: 6599
		private static readonly IntPtr NativeMethodInfoPtr_get_rules_Internal_get_Il2CppReferenceArray_1_StyleRule_0;

		// Token: 0x040019C8 RID: 6600
		private static readonly IntPtr NativeMethodInfoPtr_set_rules_Internal_set_Void_Il2CppReferenceArray_1_StyleRule_0;

		// Token: 0x040019C9 RID: 6601
		private static readonly IntPtr NativeMethodInfoPtr_get_complexSelectors_Internal_get_Il2CppReferenceArray_1_StyleComplexSelector_0;

		// Token: 0x040019CA RID: 6602
		private static readonly IntPtr NativeMethodInfoPtr_set_complexSelectors_Internal_set_Void_Il2CppReferenceArray_1_StyleComplexSelector_0;

		// Token: 0x040019CB RID: 6603
		private static readonly IntPtr NativeMethodInfoPtr_get_flattenedRecursiveImports_Internal_get_List_1_StyleSheet_0;

		// Token: 0x040019CC RID: 6604
		private static readonly IntPtr NativeMethodInfoPtr_get_contentHash_Public_get_Int32_0;

		// Token: 0x040019CD RID: 6605
		private static readonly IntPtr NativeMethodInfoPtr_set_contentHash_Public_set_Void_Int32_0;

		// Token: 0x040019CE RID: 6606
		private static readonly IntPtr NativeMethodInfoPtr_get_isDefaultStyleSheet_Internal_get_Boolean_0;

		// Token: 0x040019CF RID: 6607
		private static readonly IntPtr NativeMethodInfoPtr_set_isDefaultStyleSheet_Internal_set_Void_Boolean_0;

		// Token: 0x040019D0 RID: 6608
		private static readonly IntPtr NativeMethodInfoPtr_TryCheckAccess_Private_Static_Boolean_Il2CppArrayBase_1_T_StyleValueType_StyleValueHandle_byref_T_0;

		// Token: 0x040019D1 RID: 6609
		private static readonly IntPtr NativeMethodInfoPtr_CheckAccess_Private_Static_T_Il2CppArrayBase_1_T_StyleValueType_StyleValueHandle_0;

		// Token: 0x040019D2 RID: 6610
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Internal_Virtual_New_Void_0;

		// Token: 0x040019D3 RID: 6611
		private static readonly IntPtr NativeMethodInfoPtr_FlattenImportedStyleSheetsRecursive_Internal_Void_0;

		// Token: 0x040019D4 RID: 6612
		private static readonly IntPtr NativeMethodInfoPtr_FlattenImportedStyleSheetsRecursive_Private_Void_StyleSheet_0;

		// Token: 0x040019D5 RID: 6613
		private static readonly IntPtr NativeMethodInfoPtr_SetupReferences_Private_Void_0;

		// Token: 0x040019D6 RID: 6614
		private static readonly IntPtr NativeMethodInfoPtr_ReadKeyword_Internal_StyleValueKeyword_StyleValueHandle_0;

		// Token: 0x040019D7 RID: 6615
		private static readonly IntPtr NativeMethodInfoPtr_ReadFloat_Internal_Single_StyleValueHandle_0;

		// Token: 0x040019D8 RID: 6616
		private static readonly IntPtr NativeMethodInfoPtr_TryReadFloat_Internal_Boolean_StyleValueHandle_byref_Single_0;

		// Token: 0x040019D9 RID: 6617
		private static readonly IntPtr NativeMethodInfoPtr_ReadDimension_Internal_Dimension_StyleValueHandle_0;

		// Token: 0x040019DA RID: 6618
		private static readonly IntPtr NativeMethodInfoPtr_TryReadDimension_Internal_Boolean_StyleValueHandle_byref_Dimension_0;

		// Token: 0x040019DB RID: 6619
		private static readonly IntPtr NativeMethodInfoPtr_ReadColor_Internal_Color_StyleValueHandle_0;

		// Token: 0x040019DC RID: 6620
		private static readonly IntPtr NativeMethodInfoPtr_TryReadColor_Internal_Boolean_StyleValueHandle_byref_Color_0;

		// Token: 0x040019DD RID: 6621
		private static readonly IntPtr NativeMethodInfoPtr_ReadString_Internal_String_StyleValueHandle_0;

		// Token: 0x040019DE RID: 6622
		private static readonly IntPtr NativeMethodInfoPtr_TryReadString_Internal_Boolean_StyleValueHandle_byref_String_0;

		// Token: 0x040019DF RID: 6623
		private static readonly IntPtr NativeMethodInfoPtr_ReadEnum_Internal_String_StyleValueHandle_0;

		// Token: 0x040019E0 RID: 6624
		private static readonly IntPtr NativeMethodInfoPtr_TryReadEnum_Internal_Boolean_StyleValueHandle_byref_String_0;

		// Token: 0x040019E1 RID: 6625
		private static readonly IntPtr NativeMethodInfoPtr_ReadVariable_Internal_String_StyleValueHandle_0;

		// Token: 0x040019E2 RID: 6626
		private static readonly IntPtr NativeMethodInfoPtr_TryReadVariable_Internal_Boolean_StyleValueHandle_byref_String_0;

		// Token: 0x040019E3 RID: 6627
		private static readonly IntPtr NativeMethodInfoPtr_ReadResourcePath_Internal_String_StyleValueHandle_0;

		// Token: 0x040019E4 RID: 6628
		private static readonly IntPtr NativeMethodInfoPtr_TryReadResourcePath_Internal_Boolean_StyleValueHandle_byref_String_0;

		// Token: 0x040019E5 RID: 6629
		private static readonly IntPtr NativeMethodInfoPtr_ReadAssetReference_Internal_Object_StyleValueHandle_0;

		// Token: 0x040019E6 RID: 6630
		private static readonly IntPtr NativeMethodInfoPtr_ReadMissingAssetReferenceUrl_Internal_String_StyleValueHandle_0;

		// Token: 0x040019E7 RID: 6631
		private static readonly IntPtr NativeMethodInfoPtr_TryReadAssetReference_Internal_Boolean_StyleValueHandle_byref_Object_0;

		// Token: 0x040019E8 RID: 6632
		private static readonly IntPtr NativeMethodInfoPtr_ReadFunction_Internal_StyleValueFunction_StyleValueHandle_0;

		// Token: 0x040019E9 RID: 6633
		private static readonly IntPtr NativeMethodInfoPtr_ReadFunctionName_Internal_String_StyleValueHandle_0;

		// Token: 0x040019EA RID: 6634
		private static readonly IntPtr NativeMethodInfoPtr_ReadScalableImage_Internal_ScalableImage_StyleValueHandle_0;

		// Token: 0x040019EB RID: 6635
		private static readonly IntPtr NativeMethodInfoPtr_CustomStartsWith_Private_Static_Boolean_String_String_0;

		// Token: 0x040019EC RID: 6636
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020002A5 RID: 677
		[Serializable]
		public sealed class ImportStruct : ValueType
		{
			// Token: 0x060024E0 RID: 9440 RVA: 0x000AE8D8 File Offset: 0x000ACAD8
			// Note: this type is marked as 'beforefieldinit'.
			static ImportStruct()
			{
				Il2CppClassPointerStore<StyleSheet.ImportStruct>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StyleSheet>.NativeClassPtr, "ImportStruct");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSheet.ImportStruct>.NativeClassPtr);
				StyleSheet.ImportStruct.NativeFieldInfoPtr_styleSheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet.ImportStruct>.NativeClassPtr, "styleSheet");
				StyleSheet.ImportStruct.NativeFieldInfoPtr_mediaQueries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheet.ImportStruct>.NativeClassPtr, "mediaQueries");
			}

			// Token: 0x060024E1 RID: 9441 RVA: 0x0000679C File Offset: 0x0000499C
			public ImportStruct(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060024E2 RID: 9442 RVA: 0x000AE92B File Offset: 0x000ACB2B
			public ImportStruct()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSheet.ImportStruct>.NativeClassPtr))
			{
			}

			// Token: 0x17000B72 RID: 2930
			// (get) Token: 0x060024E3 RID: 9443 RVA: 0x000AE940 File Offset: 0x000ACB40
			// (set) Token: 0x060024E4 RID: 9444 RVA: 0x000AE974 File Offset: 0x000ACB74
			public unsafe StyleSheet styleSheet
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.ImportStruct.NativeFieldInfoPtr_styleSheet);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.ImportStruct.NativeFieldInfoPtr_styleSheet), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B73 RID: 2931
			// (get) Token: 0x060024E5 RID: 9445 RVA: 0x000AE99C File Offset: 0x000ACB9C
			// (set) Token: 0x060024E6 RID: 9446 RVA: 0x000AE9D0 File Offset: 0x000ACBD0
			public unsafe Il2CppStringArray mediaQueries
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.ImportStruct.NativeFieldInfoPtr_mediaQueries);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSheet.ImportStruct.NativeFieldInfoPtr_mediaQueries), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040019ED RID: 6637
			private static readonly IntPtr NativeFieldInfoPtr_styleSheet;

			// Token: 0x040019EE RID: 6638
			private static readonly IntPtr NativeFieldInfoPtr_mediaQueries;
		}

		// Token: 0x020002A6 RID: 678
		private sealed class MethodInfoStoreGeneric_TryCheckAccess_Private_Static_Boolean_Il2CppArrayBase_1_T_StyleValueType_StyleValueHandle_byref_T_0<T>
		{
			// Token: 0x040019EF RID: 6639
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StyleSheet.NativeMethodInfoPtr_TryCheckAccess_Private_Static_Boolean_Il2CppArrayBase_1_T_StyleValueType_StyleValueHandle_byref_T_0, Il2CppClassPointerStore<StyleSheet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020002A7 RID: 679
		private sealed class MethodInfoStoreGeneric_CheckAccess_Private_Static_T_Il2CppArrayBase_1_T_StyleValueType_StyleValueHandle_0<T>
		{
			// Token: 0x040019F0 RID: 6640
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StyleSheet.NativeMethodInfoPtr_CheckAccess_Private_Static_T_Il2CppArrayBase_1_T_StyleValueType_StyleValueHandle_0, Il2CppClassPointerStore<StyleSheet>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
