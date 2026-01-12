using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200035D RID: 861
	public class StylePropertyReader : Object
	{
		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x000DA3B4 File Offset: 0x000D85B4
		// (set) Token: 0x06002EA6 RID: 11942 RVA: 0x000DA40C File Offset: 0x000D860C
		public unsafe StyleProperty property
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_get_property_Public_get_StyleProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StyleProperty>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_set_property_Private_set_Void_StyleProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06002EA7 RID: 11943 RVA: 0x000DA468 File Offset: 0x000D8668
		// (set) Token: 0x06002EA8 RID: 11944 RVA: 0x000DA4B8 File Offset: 0x000D86B8
		public unsafe StylePropertyId propertyId
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_get_propertyId_Public_get_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_set_propertyId_Private_set_Void_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06002EA9 RID: 11945 RVA: 0x000DA50C File Offset: 0x000D870C
		// (set) Token: 0x06002EAA RID: 11946 RVA: 0x000DA55C File Offset: 0x000D875C
		public unsafe int valueCount
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_get_valueCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_set_valueCount_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06002EAB RID: 11947 RVA: 0x000DA5B0 File Offset: 0x000D87B0
		// (set) Token: 0x06002EAC RID: 11948 RVA: 0x000DA600 File Offset: 0x000D8800
		public unsafe float dpiScaling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_get_dpiScaling_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 674801, RefRangeEnd = 674802, XrefRangeStart = 674801, XrefRangeEnd = 674801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_set_dpiScaling_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x000DA654 File Offset: 0x000D8854
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 674813, RefRangeEnd = 674814, XrefRangeStart = 674802, XrefRangeEnd = 674813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetContext(StyleSheet sheet, StyleComplexSelector selector, StyleVariableContext varContext, float dpiScaling = 1f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(varContext);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dpiScaling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_SetContext_Public_Void_StyleSheet_StyleComplexSelector_StyleVariableContext_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x000DA6F0 File Offset: 0x000D88F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 674818, RefRangeEnd = 674819, XrefRangeStart = 674814, XrefRangeEnd = 674818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInlineContext(StyleSheet sheet, Il2CppReferenceArray<StyleProperty> properties, Il2CppStructArray<StylePropertyId> propertyIds, float dpiScaling = 1f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyIds);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dpiScaling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_SetInlineContext_Public_Void_StyleSheet_Il2CppReferenceArray_1_StyleProperty_Il2CppStructArray_1_StylePropertyId_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x000DA78C File Offset: 0x000D898C
		[CallerCount(86)]
		[CachedScanResults(RefRangeStart = 674820, RefRangeEnd = 674906, XrefRangeStart = 674819, XrefRangeEnd = 674820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StylePropertyId MoveNextProperty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_MoveNextProperty_Public_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x000DA7DC File Offset: 0x000D89DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 674909, RefRangeEnd = 674912, XrefRangeStart = 674906, XrefRangeEnd = 674909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StylePropertyValue GetValue(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_GetValue_Public_StylePropertyValue_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StylePropertyValue(intPtr);
			}
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x000DA83C File Offset: 0x000D8A3C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 674916, RefRangeEnd = 674921, XrefRangeStart = 674912, XrefRangeEnd = 674916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleValueType GetValueType(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_GetValueType_Public_StyleValueType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x000DA8A0 File Offset: 0x000D8AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674921, XrefRangeEnd = 674925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValueType(int index, StyleValueType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_IsValueType_Public_Boolean_Int32_StyleValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x000DA918 File Offset: 0x000D8B18
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 674929, RefRangeEnd = 674933, XrefRangeStart = 674925, XrefRangeEnd = 674929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsKeyword(int index, StyleValueKeyword keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_IsKeyword_Public_Boolean_Int32_StyleValueKeyword_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x000DA990 File Offset: 0x000D8B90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 674938, RefRangeEnd = 674939, XrefRangeStart = 674933, XrefRangeEnd = 674938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadAsString(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadAsString_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x000DA9F0 File Offset: 0x000D8BF0
		[CallerCount(71)]
		[CachedScanResults(RefRangeStart = 674945, RefRangeEnd = 675016, XrefRangeStart = 674939, XrefRangeEnd = 674945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Length ReadLength(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadLength_Public_Length_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x000DAA54 File Offset: 0x000D8C54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675021, RefRangeEnd = 675022, XrefRangeStart = 675016, XrefRangeEnd = 675021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeValue ReadTimeValue(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadTimeValue_Public_TimeValue_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x000DAAB8 File Offset: 0x000D8CB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675032, RefRangeEnd = 675033, XrefRangeStart = 675022, XrefRangeEnd = 675032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Translate ReadTranslate(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadTranslate_Public_Translate_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x000DAB1C File Offset: 0x000D8D1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675053, RefRangeEnd = 675054, XrefRangeStart = 675033, XrefRangeEnd = 675053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TransformOrigin ReadTransformOrigin(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadTransformOrigin_Public_TransformOrigin_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x000DAB80 File Offset: 0x000D8D80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675082, RefRangeEnd = 675083, XrefRangeStart = 675054, XrefRangeEnd = 675082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rotate ReadRotate(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadRotate_Public_Rotate_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x000DABE4 File Offset: 0x000D8DE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675093, RefRangeEnd = 675094, XrefRangeStart = 675083, XrefRangeEnd = 675093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Scale ReadScale(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadScale_Public_Scale_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x000DAC48 File Offset: 0x000D8E48
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 675099, RefRangeEnd = 675110, XrefRangeStart = 675094, XrefRangeEnd = 675099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ReadFloat(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadFloat_Public_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x000DACAC File Offset: 0x000D8EAC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 675114, RefRangeEnd = 675118, XrefRangeStart = 675110, XrefRangeEnd = 675114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadInt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadInt_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x000DAD10 File Offset: 0x000D8F10
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 675130, RefRangeEnd = 675157, XrefRangeStart = 675118, XrefRangeEnd = 675130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Color ReadColor(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadColor_Public_Color_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x000DAD74 File Offset: 0x000D8F74
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 675169, RefRangeEnd = 675186, XrefRangeStart = 675157, XrefRangeEnd = 675169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadEnum(StyleEnumType enumType, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enumType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadEnum_Public_Int32_StyleEnumType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x000DADEC File Offset: 0x000D8FEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675266, RefRangeEnd = 675267, XrefRangeStart = 675186, XrefRangeEnd = 675266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FontDefinition ReadFontDefinition(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadFontDefinition_Public_FontDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new FontDefinition(intPtr);
			}
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x000DAE4C File Offset: 0x000D904C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675314, RefRangeEnd = 675315, XrefRangeStart = 675267, XrefRangeEnd = 675314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Font ReadFont(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadFont_Public_Font_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Font>(intPtr3) : null;
			}
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x000DAEB4 File Offset: 0x000D90B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675352, RefRangeEnd = 675353, XrefRangeStart = 675315, XrefRangeEnd = 675352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Background ReadBackground(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadBackground_Public_Background_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Background(intPtr);
			}
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x000DAF14 File Offset: 0x000D9114
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675392, RefRangeEnd = 675393, XrefRangeStart = 675353, XrefRangeEnd = 675392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Cursor ReadCursor(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadCursor_Public_Cursor_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Cursor(intPtr);
			}
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x000DAF74 File Offset: 0x000D9174
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675415, RefRangeEnd = 675416, XrefRangeStart = 675393, XrefRangeEnd = 675415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextShadow ReadTextShadow(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadTextShadow_Public_TextShadow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x000DAFD8 File Offset: 0x000D91D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675433, RefRangeEnd = 675434, XrefRangeStart = 675416, XrefRangeEnd = 675433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadListEasingFunction(List<EasingFunction> list, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadListEasingFunction_Public_Void_List_1_EasingFunction_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x000DB044 File Offset: 0x000D9244
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675446, RefRangeEnd = 675447, XrefRangeStart = 675434, XrefRangeEnd = 675446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadListTimeValue(List<TimeValue> list, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadListTimeValue_Public_Void_List_1_TimeValue_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x000DB0B0 File Offset: 0x000D92B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675461, RefRangeEnd = 675462, XrefRangeStart = 675447, XrefRangeEnd = 675461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadListStylePropertyName(List<StylePropertyName> list, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadListStylePropertyName_Public_Void_List_1_StylePropertyName_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x000DB11C File Offset: 0x000D931C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 675496, RefRangeEnd = 675498, XrefRangeStart = 675462, XrefRangeEnd = 675496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_LoadProperties_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x000DB160 File Offset: 0x000D9360
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 675500, RefRangeEnd = 675502, XrefRangeStart = 675498, XrefRangeEnd = 675500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCurrentProperty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_SetCurrentProperty_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x000DB1A4 File Offset: 0x000D93A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675502, XrefRangeEnd = 675513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TransformOrigin ReadTransformOrigin(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue zVvalue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref valCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val1));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val2));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(zVvalue));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadTransformOrigin_Public_Static_TransformOrigin_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x000DB250 File Offset: 0x000D9450
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 675518, RefRangeEnd = 675524, XrefRangeStart = 675513, XrefRangeEnd = 675518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Length ReadTransformOriginEnum(StylePropertyValue value, out bool isVertical, out bool isHorizontal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isVertical;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isHorizontal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadTransformOriginEnum_Private_Static_Length_StylePropertyValue_byref_Boolean_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x000DB2D8 File Offset: 0x000D94D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675546, RefRangeEnd = 675547, XrefRangeStart = 675524, XrefRangeEnd = 675546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Translate ReadTranslate(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref valCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val1));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val2));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val3));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadTranslate_Public_Static_Translate_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002ECC RID: 11980 RVA: 0x000DB384 File Offset: 0x000D9584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675566, RefRangeEnd = 675567, XrefRangeStart = 675547, XrefRangeEnd = 675566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Scale ReadScale(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref valCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val1));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val2));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val3));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadScale_Public_Static_Scale_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002ECD RID: 11981 RVA: 0x000DB430 File Offset: 0x000D9630
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675567, XrefRangeEnd = 675586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rotate ReadRotate(int valCount, StylePropertyValue val1, StylePropertyValue val2, StylePropertyValue val3, StylePropertyValue val4)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref valCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val1));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val2));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val3));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(val4));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadRotate_Public_Static_Rotate_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_StylePropertyValue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x000DB4F8 File Offset: 0x000D96F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675586, XrefRangeEnd = 675595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadEnum(StyleEnumType enumType, StylePropertyValue value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enumType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadEnum_Private_Static_Int32_StyleEnumType_StylePropertyValue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x000DB568 File Offset: 0x000D9768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675595, XrefRangeEnd = 675598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Angle ReadAngle(StylePropertyValue value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_ReadAngle_Public_Static_Angle_StylePropertyValue_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x000DB5C8 File Offset: 0x000D97C8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 675640, RefRangeEnd = 675645, XrefRangeStart = 675598, XrefRangeEnd = 675640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetImageSourceFromValue(StylePropertyValue propertyValue, float dpiScaling, out ImageSource source)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(propertyValue));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dpiScaling;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr_TryGetImageSourceFromValue_Internal_Static_Boolean_StylePropertyValue_Single_byref_ImageSource_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			source = ((intPtr4 == 0) ? null : new ImageSource(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x000DB668 File Offset: 0x000D9868
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675666, RefRangeEnd = 675667, XrefRangeStart = 675645, XrefRangeEnd = 675666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StylePropertyReader()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x000DB6B4 File Offset: 0x000D98B4
		// Note: this type is marked as 'beforefieldinit'.
		static StylePropertyReader()
		{
			Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StylePropertyReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr);
			StylePropertyReader.NativeFieldInfoPtr_getCursorIdFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "getCursorIdFunc");
			StylePropertyReader.NativeFieldInfoPtr_m_Values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "m_Values");
			StylePropertyReader.NativeFieldInfoPtr_m_ValueCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "m_ValueCount");
			StylePropertyReader.NativeFieldInfoPtr_m_Resolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "m_Resolver");
			StylePropertyReader.NativeFieldInfoPtr_m_Sheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "m_Sheet");
			StylePropertyReader.NativeFieldInfoPtr_m_Properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "m_Properties");
			StylePropertyReader.NativeFieldInfoPtr_m_PropertyIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "m_PropertyIds");
			StylePropertyReader.NativeFieldInfoPtr_m_CurrentValueIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "m_CurrentValueIndex");
			StylePropertyReader.NativeFieldInfoPtr_m_CurrentPropertyIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "m_CurrentPropertyIndex");
			StylePropertyReader.NativeFieldInfoPtr_field_Private_StyleProperty_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "<property>k__BackingField");
			StylePropertyReader.NativeFieldInfoPtr_field_Private_StylePropertyId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "<propertyId>k__BackingField");
			StylePropertyReader.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "<valueCount>k__BackingField");
			StylePropertyReader.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "<dpiScaling>k__BackingField");
			StylePropertyReader.NativeMethodInfoPtr_get_property_Public_get_StyleProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668537);
			StylePropertyReader.NativeMethodInfoPtr_set_property_Private_set_Void_StyleProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668538);
			StylePropertyReader.NativeMethodInfoPtr_get_propertyId_Public_get_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668539);
			StylePropertyReader.NativeMethodInfoPtr_set_propertyId_Private_set_Void_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668540);
			StylePropertyReader.NativeMethodInfoPtr_get_valueCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668541);
			StylePropertyReader.NativeMethodInfoPtr_set_valueCount_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668542);
			StylePropertyReader.NativeMethodInfoPtr_get_dpiScaling_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668543);
			StylePropertyReader.NativeMethodInfoPtr_set_dpiScaling_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668544);
			StylePropertyReader.NativeMethodInfoPtr_SetContext_Public_Void_StyleSheet_StyleComplexSelector_StyleVariableContext_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668545);
			StylePropertyReader.NativeMethodInfoPtr_SetInlineContext_Public_Void_StyleSheet_Il2CppReferenceArray_1_StyleProperty_Il2CppStructArray_1_StylePropertyId_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668546);
			StylePropertyReader.NativeMethodInfoPtr_MoveNextProperty_Public_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668547);
			StylePropertyReader.NativeMethodInfoPtr_GetValue_Public_StylePropertyValue_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668548);
			StylePropertyReader.NativeMethodInfoPtr_GetValueType_Public_StyleValueType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668549);
			StylePropertyReader.NativeMethodInfoPtr_IsValueType_Public_Boolean_Int32_StyleValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668550);
			StylePropertyReader.NativeMethodInfoPtr_IsKeyword_Public_Boolean_Int32_StyleValueKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668551);
			StylePropertyReader.NativeMethodInfoPtr_ReadAsString_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668552);
			StylePropertyReader.NativeMethodInfoPtr_ReadLength_Public_Length_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668553);
			StylePropertyReader.NativeMethodInfoPtr_ReadTimeValue_Public_TimeValue_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668554);
			StylePropertyReader.NativeMethodInfoPtr_ReadTranslate_Public_Translate_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668555);
			StylePropertyReader.NativeMethodInfoPtr_ReadTransformOrigin_Public_TransformOrigin_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668556);
			StylePropertyReader.NativeMethodInfoPtr_ReadRotate_Public_Rotate_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668557);
			StylePropertyReader.NativeMethodInfoPtr_ReadScale_Public_Scale_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668558);
			StylePropertyReader.NativeMethodInfoPtr_ReadFloat_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668559);
			StylePropertyReader.NativeMethodInfoPtr_ReadInt_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668560);
			StylePropertyReader.NativeMethodInfoPtr_ReadColor_Public_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668561);
			StylePropertyReader.NativeMethodInfoPtr_ReadEnum_Public_Int32_StyleEnumType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668562);
			StylePropertyReader.NativeMethodInfoPtr_ReadFontDefinition_Public_FontDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668563);
			StylePropertyReader.NativeMethodInfoPtr_ReadFont_Public_Font_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668564);
			StylePropertyReader.NativeMethodInfoPtr_ReadBackground_Public_Background_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668565);
			StylePropertyReader.NativeMethodInfoPtr_ReadCursor_Public_Cursor_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668566);
			StylePropertyReader.NativeMethodInfoPtr_ReadTextShadow_Public_TextShadow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668567);
			StylePropertyReader.NativeMethodInfoPtr_ReadListEasingFunction_Public_Void_List_1_EasingFunction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668568);
			StylePropertyReader.NativeMethodInfoPtr_ReadListTimeValue_Public_Void_List_1_TimeValue_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668569);
			StylePropertyReader.NativeMethodInfoPtr_ReadListStylePropertyName_Public_Void_List_1_StylePropertyName_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668570);
			StylePropertyReader.NativeMethodInfoPtr_LoadProperties_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668571);
			StylePropertyReader.NativeMethodInfoPtr_SetCurrentProperty_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668572);
			StylePropertyReader.NativeMethodInfoPtr_ReadTransformOrigin_Public_Static_TransformOrigin_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668573);
			StylePropertyReader.NativeMethodInfoPtr_ReadTransformOriginEnum_Private_Static_Length_StylePropertyValue_byref_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668574);
			StylePropertyReader.NativeMethodInfoPtr_ReadTranslate_Public_Static_Translate_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668575);
			StylePropertyReader.NativeMethodInfoPtr_ReadScale_Public_Static_Scale_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668576);
			StylePropertyReader.NativeMethodInfoPtr_ReadRotate_Public_Static_Rotate_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668577);
			StylePropertyReader.NativeMethodInfoPtr_ReadEnum_Private_Static_Int32_StyleEnumType_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668578);
			StylePropertyReader.NativeMethodInfoPtr_ReadAngle_Public_Static_Angle_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668579);
			StylePropertyReader.NativeMethodInfoPtr_TryGetImageSourceFromValue_Internal_Static_Boolean_StylePropertyValue_Single_byref_ImageSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668580);
			StylePropertyReader.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, 100668581);
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x000022B4 File Offset: 0x000004B4
		public StylePropertyReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06002ED4 RID: 11988 RVA: 0x000DBB6C File Offset: 0x000D9D6C
		// (set) Token: 0x06002ED5 RID: 11989 RVA: 0x000DBB97 File Offset: 0x000D9D97
		public unsafe static StylePropertyReader.GetCursorIdFunction getCursorIdFunc
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StylePropertyReader.NativeFieldInfoPtr_getCursorIdFunc, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StylePropertyReader.GetCursorIdFunction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StylePropertyReader.NativeFieldInfoPtr_getCursorIdFunc, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06002ED6 RID: 11990 RVA: 0x000DBBAC File Offset: 0x000D9DAC
		// (set) Token: 0x06002ED7 RID: 11991 RVA: 0x000DBBE0 File Offset: 0x000D9DE0
		public unsafe List<StylePropertyValue> m_Values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_Values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StylePropertyValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_Values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x000DBC08 File Offset: 0x000D9E08
		// (set) Token: 0x06002ED9 RID: 11993 RVA: 0x000DBC3C File Offset: 0x000D9E3C
		public unsafe List<int> m_ValueCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_ValueCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_ValueCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06002EDA RID: 11994 RVA: 0x000DBC64 File Offset: 0x000D9E64
		// (set) Token: 0x06002EDB RID: 11995 RVA: 0x000DBC98 File Offset: 0x000D9E98
		public unsafe StyleVariableResolver m_Resolver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_Resolver);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleVariableResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_Resolver), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06002EDC RID: 11996 RVA: 0x000DBCC0 File Offset: 0x000D9EC0
		// (set) Token: 0x06002EDD RID: 11997 RVA: 0x000DBCF4 File Offset: 0x000D9EF4
		public unsafe StyleSheet m_Sheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_Sheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_Sheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06002EDE RID: 11998 RVA: 0x000DBD1C File Offset: 0x000D9F1C
		// (set) Token: 0x06002EDF RID: 11999 RVA: 0x000DBD50 File Offset: 0x000D9F50
		public unsafe Il2CppReferenceArray<StyleProperty> m_Properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_Properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleProperty>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_Properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06002EE0 RID: 12000 RVA: 0x000DBD78 File Offset: 0x000D9F78
		// (set) Token: 0x06002EE1 RID: 12001 RVA: 0x000DBDAC File Offset: 0x000D9FAC
		public unsafe Il2CppStructArray<StylePropertyId> m_PropertyIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_PropertyIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<StylePropertyId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_PropertyIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06002EE2 RID: 12002 RVA: 0x000DBDD4 File Offset: 0x000D9FD4
		// (set) Token: 0x06002EE3 RID: 12003 RVA: 0x000DBDFC File Offset: 0x000D9FFC
		public unsafe int m_CurrentValueIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_CurrentValueIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_CurrentValueIndex)) = value;
			}
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06002EE4 RID: 12004 RVA: 0x000DBE20 File Offset: 0x000DA020
		// (set) Token: 0x06002EE5 RID: 12005 RVA: 0x000DBE48 File Offset: 0x000DA048
		public unsafe int m_CurrentPropertyIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_CurrentPropertyIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_m_CurrentPropertyIndex)) = value;
			}
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x000DBE6C File Offset: 0x000DA06C
		// (set) Token: 0x06002EE7 RID: 12007 RVA: 0x000DBEA0 File Offset: 0x000DA0A0
		public unsafe StyleProperty field_Private_StyleProperty_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_field_Private_StyleProperty_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_field_Private_StyleProperty_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06002EE8 RID: 12008 RVA: 0x000DBEC8 File Offset: 0x000DA0C8
		// (set) Token: 0x06002EE9 RID: 12009 RVA: 0x000DBEF0 File Offset: 0x000DA0F0
		public unsafe StylePropertyId field_Private_StylePropertyId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_field_Private_StylePropertyId_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_field_Private_StylePropertyId_0)) = value;
			}
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06002EEA RID: 12010 RVA: 0x000DBF14 File Offset: 0x000DA114
		// (set) Token: 0x06002EEB RID: 12011 RVA: 0x000DBF3C File Offset: 0x000DA13C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06002EEC RID: 12012 RVA: 0x000DBF60 File Offset: 0x000DA160
		// (set) Token: 0x06002EED RID: 12013 RVA: 0x000DBF88 File Offset: 0x000DA188
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyReader.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x00003789 File Offset: 0x00001989
		public void ReadListString(List<string> list, int index)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04002105 RID: 8453
		private static readonly IntPtr NativeFieldInfoPtr_getCursorIdFunc;

		// Token: 0x04002106 RID: 8454
		private static readonly IntPtr NativeFieldInfoPtr_m_Values;

		// Token: 0x04002107 RID: 8455
		private static readonly IntPtr NativeFieldInfoPtr_m_ValueCount;

		// Token: 0x04002108 RID: 8456
		private static readonly IntPtr NativeFieldInfoPtr_m_Resolver;

		// Token: 0x04002109 RID: 8457
		private static readonly IntPtr NativeFieldInfoPtr_m_Sheet;

		// Token: 0x0400210A RID: 8458
		private static readonly IntPtr NativeFieldInfoPtr_m_Properties;

		// Token: 0x0400210B RID: 8459
		private static readonly IntPtr NativeFieldInfoPtr_m_PropertyIds;

		// Token: 0x0400210C RID: 8460
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentValueIndex;

		// Token: 0x0400210D RID: 8461
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentPropertyIndex;

		// Token: 0x0400210E RID: 8462
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StyleProperty_0;

		// Token: 0x0400210F RID: 8463
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StylePropertyId_0;

		// Token: 0x04002110 RID: 8464
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04002111 RID: 8465
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x04002112 RID: 8466
		private static readonly IntPtr NativeMethodInfoPtr_get_property_Public_get_StyleProperty_0;

		// Token: 0x04002113 RID: 8467
		private static readonly IntPtr NativeMethodInfoPtr_set_property_Private_set_Void_StyleProperty_0;

		// Token: 0x04002114 RID: 8468
		private static readonly IntPtr NativeMethodInfoPtr_get_propertyId_Public_get_StylePropertyId_0;

		// Token: 0x04002115 RID: 8469
		private static readonly IntPtr NativeMethodInfoPtr_set_propertyId_Private_set_Void_StylePropertyId_0;

		// Token: 0x04002116 RID: 8470
		private static readonly IntPtr NativeMethodInfoPtr_get_valueCount_Public_get_Int32_0;

		// Token: 0x04002117 RID: 8471
		private static readonly IntPtr NativeMethodInfoPtr_set_valueCount_Private_set_Void_Int32_0;

		// Token: 0x04002118 RID: 8472
		private static readonly IntPtr NativeMethodInfoPtr_get_dpiScaling_Public_get_Single_0;

		// Token: 0x04002119 RID: 8473
		private static readonly IntPtr NativeMethodInfoPtr_set_dpiScaling_Private_set_Void_Single_0;

		// Token: 0x0400211A RID: 8474
		private static readonly IntPtr NativeMethodInfoPtr_SetContext_Public_Void_StyleSheet_StyleComplexSelector_StyleVariableContext_Single_0;

		// Token: 0x0400211B RID: 8475
		private static readonly IntPtr NativeMethodInfoPtr_SetInlineContext_Public_Void_StyleSheet_Il2CppReferenceArray_1_StyleProperty_Il2CppStructArray_1_StylePropertyId_Single_0;

		// Token: 0x0400211C RID: 8476
		private static readonly IntPtr NativeMethodInfoPtr_MoveNextProperty_Public_StylePropertyId_0;

		// Token: 0x0400211D RID: 8477
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_StylePropertyValue_Int32_0;

		// Token: 0x0400211E RID: 8478
		private static readonly IntPtr NativeMethodInfoPtr_GetValueType_Public_StyleValueType_Int32_0;

		// Token: 0x0400211F RID: 8479
		private static readonly IntPtr NativeMethodInfoPtr_IsValueType_Public_Boolean_Int32_StyleValueType_0;

		// Token: 0x04002120 RID: 8480
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyword_Public_Boolean_Int32_StyleValueKeyword_0;

		// Token: 0x04002121 RID: 8481
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsString_Public_String_Int32_0;

		// Token: 0x04002122 RID: 8482
		private static readonly IntPtr NativeMethodInfoPtr_ReadLength_Public_Length_Int32_0;

		// Token: 0x04002123 RID: 8483
		private static readonly IntPtr NativeMethodInfoPtr_ReadTimeValue_Public_TimeValue_Int32_0;

		// Token: 0x04002124 RID: 8484
		private static readonly IntPtr NativeMethodInfoPtr_ReadTranslate_Public_Translate_Int32_0;

		// Token: 0x04002125 RID: 8485
		private static readonly IntPtr NativeMethodInfoPtr_ReadTransformOrigin_Public_TransformOrigin_Int32_0;

		// Token: 0x04002126 RID: 8486
		private static readonly IntPtr NativeMethodInfoPtr_ReadRotate_Public_Rotate_Int32_0;

		// Token: 0x04002127 RID: 8487
		private static readonly IntPtr NativeMethodInfoPtr_ReadScale_Public_Scale_Int32_0;

		// Token: 0x04002128 RID: 8488
		private static readonly IntPtr NativeMethodInfoPtr_ReadFloat_Public_Single_Int32_0;

		// Token: 0x04002129 RID: 8489
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt_Public_Int32_Int32_0;

		// Token: 0x0400212A RID: 8490
		private static readonly IntPtr NativeMethodInfoPtr_ReadColor_Public_Color_Int32_0;

		// Token: 0x0400212B RID: 8491
		private static readonly IntPtr NativeMethodInfoPtr_ReadEnum_Public_Int32_StyleEnumType_Int32_0;

		// Token: 0x0400212C RID: 8492
		private static readonly IntPtr NativeMethodInfoPtr_ReadFontDefinition_Public_FontDefinition_Int32_0;

		// Token: 0x0400212D RID: 8493
		private static readonly IntPtr NativeMethodInfoPtr_ReadFont_Public_Font_Int32_0;

		// Token: 0x0400212E RID: 8494
		private static readonly IntPtr NativeMethodInfoPtr_ReadBackground_Public_Background_Int32_0;

		// Token: 0x0400212F RID: 8495
		private static readonly IntPtr NativeMethodInfoPtr_ReadCursor_Public_Cursor_Int32_0;

		// Token: 0x04002130 RID: 8496
		private static readonly IntPtr NativeMethodInfoPtr_ReadTextShadow_Public_TextShadow_Int32_0;

		// Token: 0x04002131 RID: 8497
		private static readonly IntPtr NativeMethodInfoPtr_ReadListEasingFunction_Public_Void_List_1_EasingFunction_Int32_0;

		// Token: 0x04002132 RID: 8498
		private static readonly IntPtr NativeMethodInfoPtr_ReadListTimeValue_Public_Void_List_1_TimeValue_Int32_0;

		// Token: 0x04002133 RID: 8499
		private static readonly IntPtr NativeMethodInfoPtr_ReadListStylePropertyName_Public_Void_List_1_StylePropertyName_Int32_0;

		// Token: 0x04002134 RID: 8500
		private static readonly IntPtr NativeMethodInfoPtr_LoadProperties_Private_Void_0;

		// Token: 0x04002135 RID: 8501
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentProperty_Private_Void_0;

		// Token: 0x04002136 RID: 8502
		private static readonly IntPtr NativeMethodInfoPtr_ReadTransformOrigin_Public_Static_TransformOrigin_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_0;

		// Token: 0x04002137 RID: 8503
		private static readonly IntPtr NativeMethodInfoPtr_ReadTransformOriginEnum_Private_Static_Length_StylePropertyValue_byref_Boolean_byref_Boolean_0;

		// Token: 0x04002138 RID: 8504
		private static readonly IntPtr NativeMethodInfoPtr_ReadTranslate_Public_Static_Translate_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_0;

		// Token: 0x04002139 RID: 8505
		private static readonly IntPtr NativeMethodInfoPtr_ReadScale_Public_Static_Scale_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_0;

		// Token: 0x0400213A RID: 8506
		private static readonly IntPtr NativeMethodInfoPtr_ReadRotate_Public_Static_Rotate_Int32_StylePropertyValue_StylePropertyValue_StylePropertyValue_StylePropertyValue_0;

		// Token: 0x0400213B RID: 8507
		private static readonly IntPtr NativeMethodInfoPtr_ReadEnum_Private_Static_Int32_StyleEnumType_StylePropertyValue_0;

		// Token: 0x0400213C RID: 8508
		private static readonly IntPtr NativeMethodInfoPtr_ReadAngle_Public_Static_Angle_StylePropertyValue_0;

		// Token: 0x0400213D RID: 8509
		private static readonly IntPtr NativeMethodInfoPtr_TryGetImageSourceFromValue_Internal_Static_Boolean_StylePropertyValue_Single_byref_ImageSource_0;

		// Token: 0x0400213E RID: 8510
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200035E RID: 862
		public sealed class GetCursorIdFunction : MulticastDelegate
		{
			// Token: 0x06002EEF RID: 12015 RVA: 0x000DBFAC File Offset: 0x000DA1AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674789, XrefRangeEnd = 674801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetCursorIdFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyReader.GetCursorIdFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.GetCursorIdFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002EF0 RID: 12016 RVA: 0x000DC024 File Offset: 0x000DA224
			[CallerCount(0)]
			public unsafe int Invoke(StyleSheet sheet, StyleValueHandle handle)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyReader.GetCursorIdFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_StyleSheet_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002EF1 RID: 12017 RVA: 0x000DC09E File Offset: 0x000DA29E
			// Note: this type is marked as 'beforefieldinit'.
			static GetCursorIdFunction()
			{
				Il2CppClassPointerStore<StylePropertyReader.GetCursorIdFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StylePropertyReader>.NativeClassPtr, "GetCursorIdFunction");
				StylePropertyReader.GetCursorIdFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader.GetCursorIdFunction>.NativeClassPtr, 100668582);
				StylePropertyReader.GetCursorIdFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_StyleSheet_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyReader.GetCursorIdFunction>.NativeClassPtr, 100668583);
			}

			// Token: 0x06002EF2 RID: 12018 RVA: 0x00002ABA File Offset: 0x00000CBA
			public GetCursorIdFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002EF3 RID: 12019 RVA: 0x000DC0DC File Offset: 0x000DA2DC
			public static implicit operator StylePropertyReader.GetCursorIdFunction(Func<StyleSheet, StyleValueHandle, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<StylePropertyReader.GetCursorIdFunction>(A_0);
			}

			// Token: 0x06002EF4 RID: 12020 RVA: 0x000DC0E4 File Offset: 0x000DA2E4
			public static StylePropertyReader.GetCursorIdFunction operator +(StylePropertyReader.GetCursorIdFunction A_0, StylePropertyReader.GetCursorIdFunction A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<StylePropertyReader.GetCursorIdFunction>();
			}

			// Token: 0x06002EF5 RID: 12021 RVA: 0x000DC0F2 File Offset: 0x000DA2F2
			public static StylePropertyReader.GetCursorIdFunction operator -(StylePropertyReader.GetCursorIdFunction A_0, StylePropertyReader.GetCursorIdFunction A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<StylePropertyReader.GetCursorIdFunction>();
				}
				return delegate2;
			}

			// Token: 0x0400213F RID: 8511
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04002140 RID: 8512
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_StyleSheet_StyleValueHandle_0;
		}
	}
}
