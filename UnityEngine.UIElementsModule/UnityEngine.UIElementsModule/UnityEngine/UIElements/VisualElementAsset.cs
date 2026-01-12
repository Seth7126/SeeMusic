using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002E9 RID: 745
	[Serializable]
	public class VisualElementAsset : Object
	{
		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x060026C7 RID: 9927 RVA: 0x000B6F7C File Offset: 0x000B517C
		// (set) Token: 0x060026F0 RID: 9968 RVA: 0x000B7AD5 File Offset: 0x000B5CD5
		public unsafe int id
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 623728, RefRangeEnd = 623783, XrefRangeStart = 623728, XrefRangeEnd = 623783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_get_id_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x060026C8 RID: 9928 RVA: 0x000B6FCC File Offset: 0x000B51CC
		// (set) Token: 0x060026F1 RID: 9969 RVA: 0x000B7ADF File Offset: 0x000B5CDF
		public unsafe int orderInDocument
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_get_orderInDocument_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_OrderInDocument = value;
			}
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x060026C9 RID: 9929 RVA: 0x000B701C File Offset: 0x000B521C
		// (set) Token: 0x060026F2 RID: 9970 RVA: 0x000B7AE9 File Offset: 0x000B5CE9
		public unsafe int parentId
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 663720, RefRangeEnd = 663722, XrefRangeStart = 663720, XrefRangeEnd = 663720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_get_parentId_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_ParentId = value;
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x060026CA RID: 9930 RVA: 0x000B706C File Offset: 0x000B526C
		// (set) Token: 0x060026F3 RID: 9971 RVA: 0x000B7AF3 File Offset: 0x000B5CF3
		public unsafe int ruleIndex
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 663722, RefRangeEnd = 663735, XrefRangeStart = 663722, XrefRangeEnd = 663722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_get_ruleIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_RuleIndex = value;
			}
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x060026CB RID: 9931 RVA: 0x000B70BC File Offset: 0x000B52BC
		// (set) Token: 0x060026F4 RID: 9972 RVA: 0x000B7AFD File Offset: 0x000B5CFD
		public unsafe string fullTypeName
		{
			[CallerCount(41)]
			[CachedScanResults(RefRangeStart = 628198, RefRangeEnd = 628239, XrefRangeStart = 628198, XrefRangeEnd = 628239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_get_fullTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				this.m_FullTypeName = value;
			}
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x060026CC RID: 9932 RVA: 0x000B7108 File Offset: 0x000B5308
		// (set) Token: 0x060026F5 RID: 9973 RVA: 0x000B7B07 File Offset: 0x000B5D07
		public unsafe Il2CppStringArray classes
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 663735, RefRangeEnd = 663753, XrefRangeStart = 663735, XrefRangeEnd = 663735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_get_classes_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			set
			{
				this.m_Classes = value;
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x060026CD RID: 9933 RVA: 0x000B7160 File Offset: 0x000B5360
		// (set) Token: 0x060026F6 RID: 9974 RVA: 0x000B7B11 File Offset: 0x000B5D11
		public unsafe List<string> stylesheetPaths
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 663760, RefRangeEnd = 663761, XrefRangeStart = 663753, XrefRangeEnd = 663760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_get_stylesheetPaths_Public_get_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
			}
			set
			{
				this.m_StylesheetPaths = value;
			}
		}

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x060026CE RID: 9934 RVA: 0x000B71B8 File Offset: 0x000B53B8
		public unsafe bool hasStylesheetPaths
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_get_hasStylesheetPaths_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x060026CF RID: 9935 RVA: 0x000B7208 File Offset: 0x000B5408
		// (set) Token: 0x060026F7 RID: 9975 RVA: 0x000B7B1B File Offset: 0x000B5D1B
		public unsafe List<StyleSheet> stylesheets
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 663768, RefRangeEnd = 663770, XrefRangeStart = 663761, XrefRangeEnd = 663768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_get_stylesheets_Public_get_List_1_StyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<StyleSheet>>(intPtr3) : null;
			}
			set
			{
				this.m_Stylesheets = value;
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x060026D0 RID: 9936 RVA: 0x000B7260 File Offset: 0x000B5460
		public unsafe bool hasStylesheets
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 521244, RefRangeEnd = 521245, XrefRangeStart = 521244, XrefRangeEnd = 521245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_get_hasStylesheets_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x000B72B0 File Offset: 0x000B54B0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x000B72F4 File Offset: 0x000B54F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663770, XrefRangeEnd = 663798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x000B7338 File Offset: 0x000B5538
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 663815, RefRangeEnd = 663818, XrefRangeStart = 663798, XrefRangeEnd = 663815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddProperty(string propertyName, string propertyValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_AddProperty_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x000B73AC File Offset: 0x000B55AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 663815, RefRangeEnd = 663818, XrefRangeStart = 663815, XrefRangeEnd = 663818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOrAddProperty(string propertyName, string propertyValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_SetOrAddProperty_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x000B7420 File Offset: 0x000B5620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663818, XrefRangeEnd = 663829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetAttributeValue(string propertyName, out string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VisualElementAsset.NativeMethodInfoPtr_TryGetAttributeValue_Public_Virtual_Final_New_Boolean_String_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060026D6 RID: 9942 RVA: 0x000B74B0 File Offset: 0x000B56B0
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementAsset()
		{
			Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr);
			VisualElementAsset.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_Name");
			VisualElementAsset.NativeFieldInfoPtr_m_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_Id");
			VisualElementAsset.NativeFieldInfoPtr_m_OrderInDocument = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_OrderInDocument");
			VisualElementAsset.NativeFieldInfoPtr_m_ParentId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_ParentId");
			VisualElementAsset.NativeFieldInfoPtr_m_RuleIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_RuleIndex");
			VisualElementAsset.NativeFieldInfoPtr_m_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_Text");
			VisualElementAsset.NativeFieldInfoPtr_m_PickingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_PickingMode");
			VisualElementAsset.NativeFieldInfoPtr_m_FullTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_FullTypeName");
			VisualElementAsset.NativeFieldInfoPtr_m_Classes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_Classes");
			VisualElementAsset.NativeFieldInfoPtr_m_StylesheetPaths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_StylesheetPaths");
			VisualElementAsset.NativeFieldInfoPtr_m_Stylesheets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_Stylesheets");
			VisualElementAsset.NativeFieldInfoPtr_m_Properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, "m_Properties");
			VisualElementAsset.NativeMethodInfoPtr_get_id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667838);
			VisualElementAsset.NativeMethodInfoPtr_get_orderInDocument_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667839);
			VisualElementAsset.NativeMethodInfoPtr_get_parentId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667840);
			VisualElementAsset.NativeMethodInfoPtr_get_ruleIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667841);
			VisualElementAsset.NativeMethodInfoPtr_get_fullTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667842);
			VisualElementAsset.NativeMethodInfoPtr_get_classes_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667843);
			VisualElementAsset.NativeMethodInfoPtr_get_stylesheetPaths_Public_get_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667844);
			VisualElementAsset.NativeMethodInfoPtr_get_hasStylesheetPaths_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667845);
			VisualElementAsset.NativeMethodInfoPtr_get_stylesheets_Public_get_List_1_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667846);
			VisualElementAsset.NativeMethodInfoPtr_get_hasStylesheets_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667847);
			VisualElementAsset.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667848);
			VisualElementAsset.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667849);
			VisualElementAsset.NativeMethodInfoPtr_AddProperty_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667850);
			VisualElementAsset.NativeMethodInfoPtr_SetOrAddProperty_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667851);
			VisualElementAsset.NativeMethodInfoPtr_TryGetAttributeValue_Public_Virtual_Final_New_Boolean_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementAsset>.NativeClassPtr, 100667852);
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x000022B4 File Offset: 0x000004B4
		public VisualElementAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x060026D8 RID: 9944 RVA: 0x000B76FC File Offset: 0x000B58FC
		// (set) Token: 0x060026D9 RID: 9945 RVA: 0x000B7725 File Offset: 0x000B5925
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x060026DA RID: 9946 RVA: 0x000B774C File Offset: 0x000B594C
		// (set) Token: 0x060026DB RID: 9947 RVA: 0x000B7774 File Offset: 0x000B5974
		public unsafe int m_Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Id)) = value;
			}
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x060026DC RID: 9948 RVA: 0x000B7798 File Offset: 0x000B5998
		// (set) Token: 0x060026DD RID: 9949 RVA: 0x000B77C0 File Offset: 0x000B59C0
		public unsafe int m_OrderInDocument
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_OrderInDocument);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_OrderInDocument)) = value;
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x060026DE RID: 9950 RVA: 0x000B77E4 File Offset: 0x000B59E4
		// (set) Token: 0x060026DF RID: 9951 RVA: 0x000B780C File Offset: 0x000B5A0C
		public unsafe int m_ParentId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_ParentId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_ParentId)) = value;
			}
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x060026E0 RID: 9952 RVA: 0x000B7830 File Offset: 0x000B5A30
		// (set) Token: 0x060026E1 RID: 9953 RVA: 0x000B7858 File Offset: 0x000B5A58
		public unsafe int m_RuleIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_RuleIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_RuleIndex)) = value;
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x060026E2 RID: 9954 RVA: 0x000B787C File Offset: 0x000B5A7C
		// (set) Token: 0x060026E3 RID: 9955 RVA: 0x000B78A5 File Offset: 0x000B5AA5
		public unsafe string m_Text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x060026E4 RID: 9956 RVA: 0x000B78CC File Offset: 0x000B5ACC
		// (set) Token: 0x060026E5 RID: 9957 RVA: 0x000B78F4 File Offset: 0x000B5AF4
		public unsafe PickingMode m_PickingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_PickingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_PickingMode)) = value;
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x060026E6 RID: 9958 RVA: 0x000B7918 File Offset: 0x000B5B18
		// (set) Token: 0x060026E7 RID: 9959 RVA: 0x000B7941 File Offset: 0x000B5B41
		public unsafe string m_FullTypeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_FullTypeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_FullTypeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x060026E8 RID: 9960 RVA: 0x000B7968 File Offset: 0x000B5B68
		// (set) Token: 0x060026E9 RID: 9961 RVA: 0x000B799C File Offset: 0x000B5B9C
		public unsafe Il2CppStringArray m_Classes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Classes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Classes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x060026EA RID: 9962 RVA: 0x000B79C4 File Offset: 0x000B5BC4
		// (set) Token: 0x060026EB RID: 9963 RVA: 0x000B79F8 File Offset: 0x000B5BF8
		public unsafe List<string> m_StylesheetPaths
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_StylesheetPaths);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_StylesheetPaths), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x060026EC RID: 9964 RVA: 0x000B7A20 File Offset: 0x000B5C20
		// (set) Token: 0x060026ED RID: 9965 RVA: 0x000B7A54 File Offset: 0x000B5C54
		public unsafe List<StyleSheet> m_Stylesheets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Stylesheets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StyleSheet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Stylesheets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x060026EE RID: 9966 RVA: 0x000B7A7C File Offset: 0x000B5C7C
		// (set) Token: 0x060026EF RID: 9967 RVA: 0x000B7AB0 File Offset: 0x000B5CB0
		public unsafe List<string> m_Properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementAsset.NativeFieldInfoPtr_m_Properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B1A RID: 6938
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04001B1B RID: 6939
		private static readonly IntPtr NativeFieldInfoPtr_m_Id;

		// Token: 0x04001B1C RID: 6940
		private static readonly IntPtr NativeFieldInfoPtr_m_OrderInDocument;

		// Token: 0x04001B1D RID: 6941
		private static readonly IntPtr NativeFieldInfoPtr_m_ParentId;

		// Token: 0x04001B1E RID: 6942
		private static readonly IntPtr NativeFieldInfoPtr_m_RuleIndex;

		// Token: 0x04001B1F RID: 6943
		private static readonly IntPtr NativeFieldInfoPtr_m_Text;

		// Token: 0x04001B20 RID: 6944
		private static readonly IntPtr NativeFieldInfoPtr_m_PickingMode;

		// Token: 0x04001B21 RID: 6945
		private static readonly IntPtr NativeFieldInfoPtr_m_FullTypeName;

		// Token: 0x04001B22 RID: 6946
		private static readonly IntPtr NativeFieldInfoPtr_m_Classes;

		// Token: 0x04001B23 RID: 6947
		private static readonly IntPtr NativeFieldInfoPtr_m_StylesheetPaths;

		// Token: 0x04001B24 RID: 6948
		private static readonly IntPtr NativeFieldInfoPtr_m_Stylesheets;

		// Token: 0x04001B25 RID: 6949
		private static readonly IntPtr NativeFieldInfoPtr_m_Properties;

		// Token: 0x04001B26 RID: 6950
		private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_get_Int32_0;

		// Token: 0x04001B27 RID: 6951
		private static readonly IntPtr NativeMethodInfoPtr_get_orderInDocument_Public_get_Int32_0;

		// Token: 0x04001B28 RID: 6952
		private static readonly IntPtr NativeMethodInfoPtr_get_parentId_Public_get_Int32_0;

		// Token: 0x04001B29 RID: 6953
		private static readonly IntPtr NativeMethodInfoPtr_get_ruleIndex_Public_get_Int32_0;

		// Token: 0x04001B2A RID: 6954
		private static readonly IntPtr NativeMethodInfoPtr_get_fullTypeName_Public_get_String_0;

		// Token: 0x04001B2B RID: 6955
		private static readonly IntPtr NativeMethodInfoPtr_get_classes_Public_get_Il2CppStringArray_0;

		// Token: 0x04001B2C RID: 6956
		private static readonly IntPtr NativeMethodInfoPtr_get_stylesheetPaths_Public_get_List_1_String_0;

		// Token: 0x04001B2D RID: 6957
		private static readonly IntPtr NativeMethodInfoPtr_get_hasStylesheetPaths_Public_get_Boolean_0;

		// Token: 0x04001B2E RID: 6958
		private static readonly IntPtr NativeMethodInfoPtr_get_stylesheets_Public_get_List_1_StyleSheet_0;

		// Token: 0x04001B2F RID: 6959
		private static readonly IntPtr NativeMethodInfoPtr_get_hasStylesheets_Public_get_Boolean_0;

		// Token: 0x04001B30 RID: 6960
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001B31 RID: 6961
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001B32 RID: 6962
		private static readonly IntPtr NativeMethodInfoPtr_AddProperty_Public_Void_String_String_0;

		// Token: 0x04001B33 RID: 6963
		private static readonly IntPtr NativeMethodInfoPtr_SetOrAddProperty_Private_Void_String_String_0;

		// Token: 0x04001B34 RID: 6964
		private static readonly IntPtr NativeMethodInfoPtr_TryGetAttributeValue_Public_Virtual_Final_New_Boolean_String_byref_String_0;
	}
}
