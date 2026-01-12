using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000604 RID: 1540
	[Serializable]
	public class ParameterInfo : Object
	{
		// Token: 0x06004721 RID: 18209 RVA: 0x0017EBF8 File Offset: 0x0017CDF8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParameterInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterInfo.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x06004722 RID: 18210 RVA: 0x0017EC44 File Offset: 0x0017CE44
		public unsafe virtual ParameterAttributes Attributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParameterInfo.NativeMethodInfoPtr_get_Attributes_Public_Virtual_New_get_ParameterAttributes_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06004723 RID: 18211 RVA: 0x0017ECA0 File Offset: 0x0017CEA0
		public unsafe virtual MemberInfo Member
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParameterInfo.NativeMethodInfoPtr_get_Member_Public_Virtual_New_get_MemberInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
			}
		}

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x06004724 RID: 18212 RVA: 0x0017ED04 File Offset: 0x0017CF04
		public unsafe virtual string Name
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParameterInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06004725 RID: 18213 RVA: 0x0017ED5C File Offset: 0x0017CF5C
		public unsafe virtual Type ParameterType
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParameterInfo.NativeMethodInfoPtr_get_ParameterType_Public_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06004726 RID: 18214 RVA: 0x0017EDC0 File Offset: 0x0017CFC0
		public unsafe virtual int Position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParameterInfo.NativeMethodInfoPtr_get_Position_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x06004727 RID: 18215 RVA: 0x0017EE1C File Offset: 0x0017D01C
		public unsafe bool IsIn
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1341113, RefRangeEnd = 1341118, XrefRangeStart = 1341113, XrefRangeEnd = 1341113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterInfo.NativeMethodInfoPtr_get_IsIn_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x06004728 RID: 18216 RVA: 0x0017EE6C File Offset: 0x0017D06C
		public unsafe bool IsOptional
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1341118, RefRangeEnd = 1341123, XrefRangeStart = 1341118, XrefRangeEnd = 1341118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterInfo.NativeMethodInfoPtr_get_IsOptional_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06004729 RID: 18217 RVA: 0x0017EEBC File Offset: 0x0017D0BC
		public unsafe bool IsOut
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1341123, RefRangeEnd = 1341132, XrefRangeStart = 1341123, XrefRangeEnd = 1341123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterInfo.NativeMethodInfoPtr_get_IsOut_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x0600472A RID: 18218 RVA: 0x0017EF0C File Offset: 0x0017D10C
		public unsafe virtual Object DefaultValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341132, XrefRangeEnd = 1341135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParameterInfo.NativeMethodInfoPtr_get_DefaultValue_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600472B RID: 18219 RVA: 0x0017EF70 File Offset: 0x0017D170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341135, XrefRangeEnd = 1341139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsDefined(Type attributeType, bool inherit)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParameterInfo.NativeMethodInfoPtr_IsDefined_Public_Virtual_New_Boolean_Type_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600472C RID: 18220 RVA: 0x0017EFF8 File Offset: 0x0017D1F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341139, XrefRangeEnd = 1341142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppReferenceArray<Object> GetCustomAttributes(bool inherit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inherit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParameterInfo.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_New_Il2CppReferenceArray_1_Object_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x0600472D RID: 18221 RVA: 0x0017F06C File Offset: 0x0017D26C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341142, XrefRangeEnd = 1341156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppReferenceArray<Object> GetCustomAttributes(Type attributeType, bool inherit)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParameterInfo.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_New_Il2CppReferenceArray_1_Object_Type_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x0600472E RID: 18222 RVA: 0x0017F0F8 File Offset: 0x0017D2F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341156, XrefRangeEnd = 1341170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetRealObject(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterInfo.NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600472F RID: 18223 RVA: 0x0017F16C File Offset: 0x0017D36C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1341170, XrefRangeEnd = 1341175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParameterInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004730 RID: 18224 RVA: 0x0017F1C4 File Offset: 0x0017D3C4
		// Note: this type is marked as 'beforefieldinit'.
		static ParameterInfo()
		{
			Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "ParameterInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr);
			ParameterInfo.NativeFieldInfoPtr_AttrsImpl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, "AttrsImpl");
			ParameterInfo.NativeFieldInfoPtr_ClassImpl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, "ClassImpl");
			ParameterInfo.NativeFieldInfoPtr_DefaultValueImpl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, "DefaultValueImpl");
			ParameterInfo.NativeFieldInfoPtr_MemberImpl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, "MemberImpl");
			ParameterInfo.NativeFieldInfoPtr_NameImpl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, "NameImpl");
			ParameterInfo.NativeFieldInfoPtr_PositionImpl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, "PositionImpl");
			ParameterInfo.NativeFieldInfoPtr_MetadataToken_ParamDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, "MetadataToken_ParamDef");
			ParameterInfo.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672702);
			ParameterInfo.NativeMethodInfoPtr_get_Attributes_Public_Virtual_New_get_ParameterAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672703);
			ParameterInfo.NativeMethodInfoPtr_get_Member_Public_Virtual_New_get_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672704);
			ParameterInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672705);
			ParameterInfo.NativeMethodInfoPtr_get_ParameterType_Public_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672706);
			ParameterInfo.NativeMethodInfoPtr_get_Position_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672707);
			ParameterInfo.NativeMethodInfoPtr_get_IsIn_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672708);
			ParameterInfo.NativeMethodInfoPtr_get_IsOptional_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672709);
			ParameterInfo.NativeMethodInfoPtr_get_IsOut_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672710);
			ParameterInfo.NativeMethodInfoPtr_get_DefaultValue_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672711);
			ParameterInfo.NativeMethodInfoPtr_IsDefined_Public_Virtual_New_Boolean_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672712);
			ParameterInfo.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_New_Il2CppReferenceArray_1_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672713);
			ParameterInfo.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_New_Il2CppReferenceArray_1_Object_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672714);
			ParameterInfo.NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672715);
			ParameterInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterInfo>.NativeClassPtr, 100672716);
		}

		// Token: 0x06004731 RID: 18225 RVA: 0x0000215C File Offset: 0x0000035C
		public ParameterInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x06004732 RID: 18226 RVA: 0x0017F3AC File Offset: 0x0017D5AC
		// (set) Token: 0x06004733 RID: 18227 RVA: 0x0017F3D4 File Offset: 0x0017D5D4
		public unsafe ParameterAttributes AttrsImpl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_AttrsImpl);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_AttrsImpl)) = value;
			}
		}

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x06004734 RID: 18228 RVA: 0x0017F3F8 File Offset: 0x0017D5F8
		// (set) Token: 0x06004735 RID: 18229 RVA: 0x0017F42C File Offset: 0x0017D62C
		public unsafe Type ClassImpl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_ClassImpl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_ClassImpl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x06004736 RID: 18230 RVA: 0x0017F454 File Offset: 0x0017D654
		// (set) Token: 0x06004737 RID: 18231 RVA: 0x0017F488 File Offset: 0x0017D688
		public unsafe Object DefaultValueImpl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_DefaultValueImpl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_DefaultValueImpl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x06004738 RID: 18232 RVA: 0x0017F4B0 File Offset: 0x0017D6B0
		// (set) Token: 0x06004739 RID: 18233 RVA: 0x0017F4E4 File Offset: 0x0017D6E4
		public unsafe MemberInfo MemberImpl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_MemberImpl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_MemberImpl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x0600473A RID: 18234 RVA: 0x0017F50C File Offset: 0x0017D70C
		// (set) Token: 0x0600473B RID: 18235 RVA: 0x0017F535 File Offset: 0x0017D735
		public unsafe string NameImpl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_NameImpl);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_NameImpl), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x0600473C RID: 18236 RVA: 0x0017F55C File Offset: 0x0017D75C
		// (set) Token: 0x0600473D RID: 18237 RVA: 0x0017F584 File Offset: 0x0017D784
		public unsafe int PositionImpl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_PositionImpl);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterInfo.NativeFieldInfoPtr_PositionImpl)) = value;
			}
		}

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x0600473E RID: 18238 RVA: 0x0017F5A8 File Offset: 0x0017D7A8
		// (set) Token: 0x0600473F RID: 18239 RVA: 0x0017F5C6 File Offset: 0x0017D7C6
		public unsafe static int MetadataToken_ParamDef
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ParameterInfo.NativeFieldInfoPtr_MetadataToken_ParamDef, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParameterInfo.NativeFieldInfoPtr_MetadataToken_ParamDef, (void*)(&value));
			}
		}

		// Token: 0x04003B68 RID: 15208
		private static readonly IntPtr NativeFieldInfoPtr_AttrsImpl;

		// Token: 0x04003B69 RID: 15209
		private static readonly IntPtr NativeFieldInfoPtr_ClassImpl;

		// Token: 0x04003B6A RID: 15210
		private static readonly IntPtr NativeFieldInfoPtr_DefaultValueImpl;

		// Token: 0x04003B6B RID: 15211
		private static readonly IntPtr NativeFieldInfoPtr_MemberImpl;

		// Token: 0x04003B6C RID: 15212
		private static readonly IntPtr NativeFieldInfoPtr_NameImpl;

		// Token: 0x04003B6D RID: 15213
		private static readonly IntPtr NativeFieldInfoPtr_PositionImpl;

		// Token: 0x04003B6E RID: 15214
		private static readonly IntPtr NativeFieldInfoPtr_MetadataToken_ParamDef;

		// Token: 0x04003B6F RID: 15215
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04003B70 RID: 15216
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_Virtual_New_get_ParameterAttributes_0;

		// Token: 0x04003B71 RID: 15217
		private static readonly IntPtr NativeMethodInfoPtr_get_Member_Public_Virtual_New_get_MemberInfo_0;

		// Token: 0x04003B72 RID: 15218
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0;

		// Token: 0x04003B73 RID: 15219
		private static readonly IntPtr NativeMethodInfoPtr_get_ParameterType_Public_Virtual_New_get_Type_0;

		// Token: 0x04003B74 RID: 15220
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_Virtual_New_get_Int32_0;

		// Token: 0x04003B75 RID: 15221
		private static readonly IntPtr NativeMethodInfoPtr_get_IsIn_Public_get_Boolean_0;

		// Token: 0x04003B76 RID: 15222
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOptional_Public_get_Boolean_0;

		// Token: 0x04003B77 RID: 15223
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOut_Public_get_Boolean_0;

		// Token: 0x04003B78 RID: 15224
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValue_Public_Virtual_New_get_Object_0;

		// Token: 0x04003B79 RID: 15225
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Virtual_New_Boolean_Type_Boolean_0;

		// Token: 0x04003B7A RID: 15226
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_New_Il2CppReferenceArray_1_Object_Boolean_0;

		// Token: 0x04003B7B RID: 15227
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_New_Il2CppReferenceArray_1_Object_Type_Boolean_0;

		// Token: 0x04003B7C RID: 15228
		private static readonly IntPtr NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0;

		// Token: 0x04003B7D RID: 15229
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
