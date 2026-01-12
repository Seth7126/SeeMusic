using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem.Reflection
{
	// Token: 0x020005F3 RID: 1523
	[Serializable]
	public class FieldInfo : MemberInfo
	{
		// Token: 0x06004678 RID: 18040 RVA: 0x0017A7B8 File Offset: 0x001789B8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FieldInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06004679 RID: 18041 RVA: 0x0017A804 File Offset: 0x00178A04
		public unsafe override MemberTypes MemberType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_get_MemberType_Public_Virtual_get_MemberTypes_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x0600467A RID: 18042 RVA: 0x0017A860 File Offset: 0x00178A60
		public unsafe virtual FieldAttributes Attributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_get_Attributes_Public_Abstract_Virtual_New_get_FieldAttributes_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x0600467B RID: 18043 RVA: 0x0017A8BC File Offset: 0x00178ABC
		public unsafe virtual Type FieldType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_get_FieldType_Public_Abstract_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x0600467C RID: 18044 RVA: 0x0017A920 File Offset: 0x00178B20
		public unsafe virtual bool IsInitOnly
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1340265, RefRangeEnd = 1340270, XrefRangeStart = 1340265, XrefRangeEnd = 1340265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_get_IsInitOnly_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x0600467D RID: 18045 RVA: 0x0017A970 File Offset: 0x00178B70
		public unsafe virtual bool IsLiteral
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1340270, RefRangeEnd = 1340276, XrefRangeStart = 1340270, XrefRangeEnd = 1340270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_get_IsLiteral_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x0600467E RID: 18046 RVA: 0x0017A9C0 File Offset: 0x00178BC0
		public unsafe virtual bool IsNotSerialized
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1340276, RefRangeEnd = 1340277, XrefRangeStart = 1340276, XrefRangeEnd = 1340276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_get_IsNotSerialized_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x0600467F RID: 18047 RVA: 0x0017AA10 File Offset: 0x00178C10
		public unsafe virtual bool IsStatic
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 1340277, RefRangeEnd = 1340294, XrefRangeStart = 1340277, XrefRangeEnd = 1340277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_get_IsStatic_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06004680 RID: 18048 RVA: 0x0017AA60 File Offset: 0x00178C60
		public unsafe virtual bool IsAssembly
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1340294, RefRangeEnd = 1340295, XrefRangeStart = 1340294, XrefRangeEnd = 1340294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_get_IsAssembly_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x06004681 RID: 18049 RVA: 0x0017AAB0 File Offset: 0x00178CB0
		public unsafe virtual bool IsFamily
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1340295, RefRangeEnd = 1340296, XrefRangeStart = 1340295, XrefRangeEnd = 1340295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_get_IsFamily_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06004682 RID: 18050 RVA: 0x0017AB00 File Offset: 0x00178D00
		public unsafe virtual bool IsFamilyOrAssembly
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1340296, RefRangeEnd = 1340297, XrefRangeStart = 1340296, XrefRangeEnd = 1340296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_get_IsFamilyOrAssembly_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06004683 RID: 18051 RVA: 0x0017AB50 File Offset: 0x00178D50
		public unsafe virtual bool IsPrivate
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1340297, RefRangeEnd = 1340300, XrefRangeStart = 1340297, XrefRangeEnd = 1340297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_get_IsPrivate_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06004684 RID: 18052 RVA: 0x0017ABA0 File Offset: 0x00178DA0
		public unsafe virtual bool IsPublic
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1340300, RefRangeEnd = 1340306, XrefRangeStart = 1340300, XrefRangeEnd = 1340300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_get_IsPublic_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06004685 RID: 18053 RVA: 0x0017ABF0 File Offset: 0x00178DF0
		public unsafe virtual RuntimeFieldHandle FieldHandle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_get_FieldHandle_Public_Abstract_Virtual_New_get_RuntimeFieldHandle_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004686 RID: 18054 RVA: 0x0017AC4C File Offset: 0x00178E4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004687 RID: 18055 RVA: 0x0017ACC0 File Offset: 0x00178EC0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 520955, RefRangeEnd = 520966, XrefRangeStart = 520955, XrefRangeEnd = 520966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004688 RID: 18056 RVA: 0x0017AD1C File Offset: 0x00178F1C
		[CallerCount(212)]
		[CachedScanResults(RefRangeStart = 1284601, RefRangeEnd = 1284813, XrefRangeStart = 1284601, XrefRangeEnd = 1284813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(FieldInfo left, FieldInfo right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_FieldInfo_FieldInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004689 RID: 18057 RVA: 0x0017AD8C File Offset: 0x00178F8C
		[CallerCount(273)]
		[CachedScanResults(RefRangeStart = 1339986, RefRangeEnd = 1340259, XrefRangeStart = 1339986, XrefRangeEnd = 1340259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(FieldInfo left, FieldInfo right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_FieldInfo_FieldInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600468A RID: 18058 RVA: 0x0017ADFC File Offset: 0x00178FFC
		[CallerCount(0)]
		public unsafe virtual Object GetValue(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600468B RID: 18059 RVA: 0x0017AE74 File Offset: 0x00179074
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 1340310, RefRangeEnd = 1340353, XrefRangeStart = 1340306, XrefRangeEnd = 1340310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetValue(Object obj, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600468C RID: 18060 RVA: 0x0017AEE8 File Offset: 0x001790E8
		[CallerCount(0)]
		public unsafe virtual void SetValue(Object obj, Object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invokeAttr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_Object_BindingFlags_Binder_CultureInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600468D RID: 18061 RVA: 0x0017AFA8 File Offset: 0x001791A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1340353, XrefRangeEnd = 1340360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetValueDirect(TypedReference obj, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref obj;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_SetValueDirect_Public_Virtual_New_Void_TypedReference_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600468E RID: 18062 RVA: 0x0017B020 File Offset: 0x00179220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1340360, XrefRangeEnd = 1340367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetRawConstantValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_GetRawConstantValue_Public_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600468F RID: 18063 RVA: 0x0017B084 File Offset: 0x00179284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1340367, XrefRangeEnd = 1340368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FieldInfo internal_from_handle_type(IntPtr field_handle, IntPtr type_handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref field_handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type_handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_internal_from_handle_type_Private_Static_FieldInfo_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr3) : null;
		}

		// Token: 0x06004690 RID: 18064 RVA: 0x0017B0F0 File Offset: 0x001792F0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1340380, RefRangeEnd = 1340386, XrefRangeStart = 1340368, XrefRangeEnd = 1340380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_GetFieldFromHandle_Public_Static_FieldInfo_RuntimeFieldHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06004691 RID: 18065 RVA: 0x0017B14C File Offset: 0x0017934C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1340390, RefRangeEnd = 1340391, XrefRangeStart = 1340386, XrefRangeEnd = 1340390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle, RuntimeTypeHandle declaringType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref declaringType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_GetFieldFromHandle_Public_Static_FieldInfo_RuntimeFieldHandle_RuntimeTypeHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr3) : null;
		}

		// Token: 0x06004692 RID: 18066 RVA: 0x0017B1B8 File Offset: 0x001793B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1340391, XrefRangeEnd = 1340398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetFieldOffset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FieldInfo.NativeMethodInfoPtr_GetFieldOffset_Internal_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004693 RID: 18067 RVA: 0x0017B214 File Offset: 0x00179414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MarshalAsAttribute get_marshal_info()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_get_marshal_info_Private_MarshalAsAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MarshalAsAttribute>(intPtr3) : null;
		}

		// Token: 0x06004694 RID: 18068 RVA: 0x0017B26C File Offset: 0x0017946C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1340418, RefRangeEnd = 1340419, XrefRangeStart = 1340398, XrefRangeEnd = 1340418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetPseudoCustomAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_GetPseudoCustomAttributes_Internal_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06004695 RID: 18069 RVA: 0x0017B2C4 File Offset: 0x001794C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1340502, RefRangeEnd = 1340503, XrefRangeStart = 1340419, XrefRangeEnd = 1340502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<CustomAttributeData> GetPseudoCustomAttributesData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FieldInfo.NativeMethodInfoPtr_GetPseudoCustomAttributesData_Internal_Il2CppReferenceArray_1_CustomAttributeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CustomAttributeData>>(intPtr3) : null;
		}

		// Token: 0x06004696 RID: 18070 RVA: 0x0017B31C File Offset: 0x0017951C
		// Note: this type is marked as 'beforefieldinit'.
		static FieldInfo()
		{
			Il2CppClassPointerStore<FieldInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "FieldInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr);
			FieldInfo.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672566);
			FieldInfo.NativeMethodInfoPtr_get_MemberType_Public_Virtual_get_MemberTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672567);
			FieldInfo.NativeMethodInfoPtr_get_Attributes_Public_Abstract_Virtual_New_get_FieldAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672568);
			FieldInfo.NativeMethodInfoPtr_get_FieldType_Public_Abstract_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672569);
			FieldInfo.NativeMethodInfoPtr_get_IsInitOnly_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672570);
			FieldInfo.NativeMethodInfoPtr_get_IsLiteral_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672571);
			FieldInfo.NativeMethodInfoPtr_get_IsNotSerialized_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672572);
			FieldInfo.NativeMethodInfoPtr_get_IsStatic_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672573);
			FieldInfo.NativeMethodInfoPtr_get_IsAssembly_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672574);
			FieldInfo.NativeMethodInfoPtr_get_IsFamily_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672575);
			FieldInfo.NativeMethodInfoPtr_get_IsFamilyOrAssembly_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672576);
			FieldInfo.NativeMethodInfoPtr_get_IsPrivate_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672577);
			FieldInfo.NativeMethodInfoPtr_get_IsPublic_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672578);
			FieldInfo.NativeMethodInfoPtr_get_FieldHandle_Public_Abstract_Virtual_New_get_RuntimeFieldHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672579);
			FieldInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672580);
			FieldInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672581);
			FieldInfo.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_FieldInfo_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672582);
			FieldInfo.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_FieldInfo_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672583);
			FieldInfo.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672584);
			FieldInfo.NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672585);
			FieldInfo.NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_Object_BindingFlags_Binder_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672586);
			FieldInfo.NativeMethodInfoPtr_SetValueDirect_Public_Virtual_New_Void_TypedReference_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672587);
			FieldInfo.NativeMethodInfoPtr_GetRawConstantValue_Public_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672588);
			FieldInfo.NativeMethodInfoPtr_internal_from_handle_type_Private_Static_FieldInfo_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672589);
			FieldInfo.NativeMethodInfoPtr_GetFieldFromHandle_Public_Static_FieldInfo_RuntimeFieldHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672590);
			FieldInfo.NativeMethodInfoPtr_GetFieldFromHandle_Public_Static_FieldInfo_RuntimeFieldHandle_RuntimeTypeHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672591);
			FieldInfo.NativeMethodInfoPtr_GetFieldOffset_Internal_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672592);
			FieldInfo.NativeMethodInfoPtr_get_marshal_info_Private_MarshalAsAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672593);
			FieldInfo.NativeMethodInfoPtr_GetPseudoCustomAttributes_Internal_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672594);
			FieldInfo.NativeMethodInfoPtr_GetPseudoCustomAttributesData_Internal_Il2CppReferenceArray_1_CustomAttributeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FieldInfo>.NativeClassPtr, 100672595);
		}

		// Token: 0x06004697 RID: 18071 RVA: 0x00070B28 File Offset: 0x0006ED28
		public FieldInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003A93 RID: 14995
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04003A94 RID: 14996
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberType_Public_Virtual_get_MemberTypes_0;

		// Token: 0x04003A95 RID: 14997
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_Abstract_Virtual_New_get_FieldAttributes_0;

		// Token: 0x04003A96 RID: 14998
		private static readonly IntPtr NativeMethodInfoPtr_get_FieldType_Public_Abstract_Virtual_New_get_Type_0;

		// Token: 0x04003A97 RID: 14999
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInitOnly_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04003A98 RID: 15000
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLiteral_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04003A99 RID: 15001
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNotSerialized_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04003A9A RID: 15002
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStatic_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04003A9B RID: 15003
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAssembly_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04003A9C RID: 15004
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFamily_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04003A9D RID: 15005
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFamilyOrAssembly_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04003A9E RID: 15006
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPrivate_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04003A9F RID: 15007
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPublic_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04003AA0 RID: 15008
		private static readonly IntPtr NativeMethodInfoPtr_get_FieldHandle_Public_Abstract_Virtual_New_get_RuntimeFieldHandle_0;

		// Token: 0x04003AA1 RID: 15009
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04003AA2 RID: 15010
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04003AA3 RID: 15011
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_FieldInfo_FieldInfo_0;

		// Token: 0x04003AA4 RID: 15012
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_FieldInfo_FieldInfo_0;

		// Token: 0x04003AA5 RID: 15013
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Object_Object_0;

		// Token: 0x04003AA6 RID: 15014
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Virtual_Final_New_Void_Object_Object_0;

		// Token: 0x04003AA7 RID: 15015
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_Object_BindingFlags_Binder_CultureInfo_0;

		// Token: 0x04003AA8 RID: 15016
		private static readonly IntPtr NativeMethodInfoPtr_SetValueDirect_Public_Virtual_New_Void_TypedReference_Object_0;

		// Token: 0x04003AA9 RID: 15017
		private static readonly IntPtr NativeMethodInfoPtr_GetRawConstantValue_Public_Virtual_New_Object_0;

		// Token: 0x04003AAA RID: 15018
		private static readonly IntPtr NativeMethodInfoPtr_internal_from_handle_type_Private_Static_FieldInfo_IntPtr_IntPtr_0;

		// Token: 0x04003AAB RID: 15019
		private static readonly IntPtr NativeMethodInfoPtr_GetFieldFromHandle_Public_Static_FieldInfo_RuntimeFieldHandle_0;

		// Token: 0x04003AAC RID: 15020
		private static readonly IntPtr NativeMethodInfoPtr_GetFieldFromHandle_Public_Static_FieldInfo_RuntimeFieldHandle_RuntimeTypeHandle_0;

		// Token: 0x04003AAD RID: 15021
		private static readonly IntPtr NativeMethodInfoPtr_GetFieldOffset_Internal_Virtual_New_Int32_0;

		// Token: 0x04003AAE RID: 15022
		private static readonly IntPtr NativeMethodInfoPtr_get_marshal_info_Private_MarshalAsAttribute_0;

		// Token: 0x04003AAF RID: 15023
		private static readonly IntPtr NativeMethodInfoPtr_GetPseudoCustomAttributes_Internal_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04003AB0 RID: 15024
		private static readonly IntPtr NativeMethodInfoPtr_GetPseudoCustomAttributesData_Internal_Il2CppReferenceArray_1_CustomAttributeData_0;
	}
}
