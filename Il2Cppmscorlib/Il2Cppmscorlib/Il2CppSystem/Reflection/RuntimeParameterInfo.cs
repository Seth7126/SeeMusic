using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.InteropServices;
using Il2CppSystem.Text;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000639 RID: 1593
	[Serializable]
	public class RuntimeParameterInfo : ParameterInfo
	{
		// Token: 0x06004AC0 RID: 19136 RVA: 0x00194B1C File Offset: 0x00192D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344136, XrefRangeEnd = 1344142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeParameterInfo(string name, Type type, int position, int attrs, Object defaultValue, MemberInfo member, MarshalAsAttribute marshalAs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attrs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(marshalAs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeParameterInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_Type_Int32_Int32_Object_MemberInfo_MarshalAsAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004AC1 RID: 19137 RVA: 0x00194C04 File Offset: 0x00192E04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1344162, RefRangeEnd = 1344163, XrefRangeStart = 1344142, XrefRangeEnd = 1344162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FormatParameters(StringBuilder sb, Il2CppReferenceArray<ParameterInfo> p, CallingConventions callingConvention, bool serialization)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref callingConvention;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref serialization;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeParameterInfo.NativeMethodInfoPtr_FormatParameters_Internal_Static_Void_StringBuilder_Il2CppReferenceArray_1_ParameterInfo_CallingConventions_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004AC2 RID: 19138 RVA: 0x00194C8C File Offset: 0x00192E8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1344177, RefRangeEnd = 1344178, XrefRangeStart = 1344163, XrefRangeEnd = 1344177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeParameterInfo(ParameterInfo pinfo, MemberInfo member)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pinfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeParameterInfo.NativeMethodInfoPtr__ctor_Internal_Void_ParameterInfo_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004AC3 RID: 19139 RVA: 0x00194D08 File Offset: 0x00192F08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344178, XrefRangeEnd = 1344183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeParameterInfo(Type type, MemberInfo member, MarshalAsAttribute marshalAs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(marshalAs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeParameterInfo.NativeMethodInfoPtr__ctor_Internal_Void_Type_MemberInfo_MarshalAsAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06004AC4 RID: 19140 RVA: 0x00194D9C File Offset: 0x00192F9C
		public unsafe override Object DefaultValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344183, XrefRangeEnd = 1344225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeParameterInfo.NativeMethodInfoPtr_get_DefaultValue_Public_Virtual_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004AC5 RID: 19141 RVA: 0x00194E00 File Offset: 0x00193000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344225, XrefRangeEnd = 1344229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppReferenceArray<Object> GetCustomAttributes(bool inherit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inherit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeParameterInfo.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06004AC6 RID: 19142 RVA: 0x00194E74 File Offset: 0x00193074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344229, XrefRangeEnd = 1344233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppReferenceArray<Object> GetCustomAttributes(Type attributeType, bool inherit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeParameterInfo.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Type_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06004AC7 RID: 19143 RVA: 0x00194F00 File Offset: 0x00193100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344233, XrefRangeEnd = 1344242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetDefaultValueImpl(ParameterInfo pinfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pinfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeParameterInfo.NativeMethodInfoPtr_GetDefaultValueImpl_Internal_Object_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004AC8 RID: 19144 RVA: 0x00194F70 File Offset: 0x00193170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344242, XrefRangeEnd = 1344246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsDefined(Type attributeType, bool inherit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeParameterInfo.NativeMethodInfoPtr_IsDefined_Public_Virtual_Boolean_Type_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004AC9 RID: 19145 RVA: 0x00194FF8 File Offset: 0x001931F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1344276, RefRangeEnd = 1344277, XrefRangeStart = 1344246, XrefRangeEnd = 1344276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetPseudoCustomAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeParameterInfo.NativeMethodInfoPtr_GetPseudoCustomAttributes_Internal_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06004ACA RID: 19146 RVA: 0x00195050 File Offset: 0x00193250
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1344357, RefRangeEnd = 1344358, XrefRangeStart = 1344277, XrefRangeEnd = 1344357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<CustomAttributeData> GetPseudoCustomAttributesData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeParameterInfo.NativeMethodInfoPtr_GetPseudoCustomAttributesData_Internal_Il2CppReferenceArray_1_CustomAttributeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CustomAttributeData>>(intPtr3) : null;
		}

		// Token: 0x06004ACB RID: 19147 RVA: 0x001950A8 File Offset: 0x001932A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344358, XrefRangeEnd = 1344362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParameterInfo New(ParameterInfo pinfo, MemberInfo member)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pinfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeParameterInfo.NativeMethodInfoPtr_New_Internal_Static_ParameterInfo_ParameterInfo_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterInfo>(intPtr3) : null;
		}

		// Token: 0x06004ACC RID: 19148 RVA: 0x00195120 File Offset: 0x00193320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344362, XrefRangeEnd = 1344370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParameterInfo New(Type type, MemberInfo member, MarshalAsAttribute marshalAs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(marshalAs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeParameterInfo.NativeMethodInfoPtr_New_Internal_Static_ParameterInfo_Type_MemberInfo_MarshalAsAttribute_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterInfo>(intPtr3) : null;
		}

		// Token: 0x06004ACD RID: 19149 RVA: 0x001951B0 File Offset: 0x001933B0
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeParameterInfo()
		{
			Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "RuntimeParameterInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr);
			RuntimeParameterInfo.NativeFieldInfoPtr_marshalAs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, "marshalAs");
			RuntimeParameterInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_Type_Int32_Int32_Object_MemberInfo_MarshalAsAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673315);
			RuntimeParameterInfo.NativeMethodInfoPtr_FormatParameters_Internal_Static_Void_StringBuilder_Il2CppReferenceArray_1_ParameterInfo_CallingConventions_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673316);
			RuntimeParameterInfo.NativeMethodInfoPtr__ctor_Internal_Void_ParameterInfo_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673317);
			RuntimeParameterInfo.NativeMethodInfoPtr__ctor_Internal_Void_Type_MemberInfo_MarshalAsAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673318);
			RuntimeParameterInfo.NativeMethodInfoPtr_get_DefaultValue_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673319);
			RuntimeParameterInfo.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673320);
			RuntimeParameterInfo.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673321);
			RuntimeParameterInfo.NativeMethodInfoPtr_GetDefaultValueImpl_Internal_Object_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673322);
			RuntimeParameterInfo.NativeMethodInfoPtr_IsDefined_Public_Virtual_Boolean_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673323);
			RuntimeParameterInfo.NativeMethodInfoPtr_GetPseudoCustomAttributes_Internal_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673324);
			RuntimeParameterInfo.NativeMethodInfoPtr_GetPseudoCustomAttributesData_Internal_Il2CppReferenceArray_1_CustomAttributeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673325);
			RuntimeParameterInfo.NativeMethodInfoPtr_New_Internal_Static_ParameterInfo_ParameterInfo_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673326);
			RuntimeParameterInfo.NativeMethodInfoPtr_New_Internal_Static_ParameterInfo_Type_MemberInfo_MarshalAsAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeParameterInfo>.NativeClassPtr, 100673327);
		}

		// Token: 0x06004ACE RID: 19150 RVA: 0x001952F8 File Offset: 0x001934F8
		public RuntimeParameterInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06004ACF RID: 19151 RVA: 0x00195304 File Offset: 0x00193504
		// (set) Token: 0x06004AD0 RID: 19152 RVA: 0x00195338 File Offset: 0x00193538
		public unsafe MarshalAsAttribute marshalAs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeParameterInfo.NativeFieldInfoPtr_marshalAs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MarshalAsAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeParameterInfo.NativeFieldInfoPtr_marshalAs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003ED2 RID: 16082
		private static readonly IntPtr NativeFieldInfoPtr_marshalAs;

		// Token: 0x04003ED3 RID: 16083
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Type_Int32_Int32_Object_MemberInfo_MarshalAsAttribute_0;

		// Token: 0x04003ED4 RID: 16084
		private static readonly IntPtr NativeMethodInfoPtr_FormatParameters_Internal_Static_Void_StringBuilder_Il2CppReferenceArray_1_ParameterInfo_CallingConventions_Boolean_0;

		// Token: 0x04003ED5 RID: 16085
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ParameterInfo_MemberInfo_0;

		// Token: 0x04003ED6 RID: 16086
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_MemberInfo_MarshalAsAttribute_0;

		// Token: 0x04003ED7 RID: 16087
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValue_Public_Virtual_get_Object_0;

		// Token: 0x04003ED8 RID: 16088
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Boolean_0;

		// Token: 0x04003ED9 RID: 16089
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Type_Boolean_0;

		// Token: 0x04003EDA RID: 16090
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultValueImpl_Internal_Object_ParameterInfo_0;

		// Token: 0x04003EDB RID: 16091
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Virtual_Boolean_Type_Boolean_0;

		// Token: 0x04003EDC RID: 16092
		private static readonly IntPtr NativeMethodInfoPtr_GetPseudoCustomAttributes_Internal_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04003EDD RID: 16093
		private static readonly IntPtr NativeMethodInfoPtr_GetPseudoCustomAttributesData_Internal_Il2CppReferenceArray_1_CustomAttributeData_0;

		// Token: 0x04003EDE RID: 16094
		private static readonly IntPtr NativeMethodInfoPtr_New_Internal_Static_ParameterInfo_ParameterInfo_MemberInfo_0;

		// Token: 0x04003EDF RID: 16095
		private static readonly IntPtr NativeMethodInfoPtr_New_Internal_Static_ParameterInfo_Type_MemberInfo_MarshalAsAttribute_0;
	}
}
