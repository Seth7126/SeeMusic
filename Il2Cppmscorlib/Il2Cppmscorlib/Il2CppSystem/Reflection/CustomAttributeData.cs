using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Reflection
{
	// Token: 0x0200062B RID: 1579
	[Serializable]
	public class CustomAttributeData : Object
	{
		// Token: 0x06004948 RID: 18760 RVA: 0x0018C160 File Offset: 0x0018A360
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomAttributeData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004949 RID: 18761 RVA: 0x0018C1AC File Offset: 0x0018A3AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343172, XrefRangeEnd = 1343180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomAttributeData(ConstructorInfo ctorInfo, Assembly assembly, IntPtr data, uint data_length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctorInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data_length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_Assembly_IntPtr_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600494A RID: 18762 RVA: 0x0018C24C File Offset: 0x0018A44C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1343190, RefRangeEnd = 1343199, XrefRangeStart = 1343180, XrefRangeEnd = 1343190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomAttributeData(ConstructorInfo ctorInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctorInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600494B RID: 18763 RVA: 0x0018C2B0 File Offset: 0x0018A4B0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 602317, RefRangeEnd = 602327, XrefRangeStart = 602317, XrefRangeEnd = 602327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomAttributeData(ConstructorInfo ctorInfo, IList<CustomAttributeTypedArgument> ctorArgs, IList<CustomAttributeNamedArgument> namedArgs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctorInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctorArgs);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namedArgs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_IList_1_CustomAttributeTypedArgument_IList_1_CustomAttributeNamedArgument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600494C RID: 18764 RVA: 0x0018C344 File Offset: 0x0018A544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343199, XrefRangeEnd = 1343200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResolveArgumentsInternal(ConstructorInfo ctor, Assembly assembly, IntPtr data, uint data_length, out Il2CppReferenceArray<Object> ctorArgs, out Il2CppReferenceArray<Object> namedArgs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data_length;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr_ResolveArgumentsInternal_Private_Static_Void_ConstructorInfo_Assembly_IntPtr_UInt32_byref_Il2CppReferenceArray_1_Object_byref_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			ctorArgs = ((intPtr5 == 0) ? null : new Il2CppReferenceArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			namedArgs = ((intPtr6 == 0) ? null : new Il2CppReferenceArray(intPtr6));
		}

		// Token: 0x0600494D RID: 18765 RVA: 0x0018C42C File Offset: 0x0018A62C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1343224, RefRangeEnd = 1343227, XrefRangeStart = 1343200, XrefRangeEnd = 1343224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResolveArguments()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr_ResolveArguments_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x0600494E RID: 18766 RVA: 0x0018C470 File Offset: 0x0018A670
		public unsafe virtual ConstructorInfo Constructor
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CustomAttributeData.NativeMethodInfoPtr_get_Constructor_Public_Virtual_New_get_ConstructorInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x0600494F RID: 18767 RVA: 0x0018C4D4 File Offset: 0x0018A6D4
		public unsafe virtual IList<CustomAttributeTypedArgument> ConstructorArguments
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343227, XrefRangeEnd = 1343228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CustomAttributeData.NativeMethodInfoPtr_get_ConstructorArguments_Public_Virtual_New_get_IList_1_CustomAttributeTypedArgument_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeTypedArgument>>(intPtr3) : null;
			}
		}

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x06004950 RID: 18768 RVA: 0x0018C538 File Offset: 0x0018A738
		public unsafe virtual IList<CustomAttributeNamedArgument> NamedArguments
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343228, XrefRangeEnd = 1343229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CustomAttributeData.NativeMethodInfoPtr_get_NamedArguments_Public_Virtual_New_get_IList_1_CustomAttributeNamedArgument_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeNamedArgument>>(intPtr3) : null;
			}
		}

		// Token: 0x06004951 RID: 18769 RVA: 0x0018C59C File Offset: 0x0018A79C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343229, XrefRangeEnd = 1343233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<CustomAttributeData> GetCustomAttributes(Assembly target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_Assembly_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeData>>(intPtr3) : null;
			}
		}

		// Token: 0x06004952 RID: 18770 RVA: 0x0018C5FC File Offset: 0x0018A7FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343233, XrefRangeEnd = 1343237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<CustomAttributeData> GetCustomAttributes(MemberInfo target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeData>>(intPtr3) : null;
			}
		}

		// Token: 0x06004953 RID: 18771 RVA: 0x0018C65C File Offset: 0x0018A85C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1343241, RefRangeEnd = 1343242, XrefRangeStart = 1343237, XrefRangeEnd = 1343241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<CustomAttributeData> GetCustomAttributesInternal(RuntimeType target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr_GetCustomAttributesInternal_Internal_Static_IList_1_CustomAttributeData_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeData>>(intPtr3) : null;
			}
		}

		// Token: 0x06004954 RID: 18772 RVA: 0x0018C6BC File Offset: 0x0018A8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343242, XrefRangeEnd = 1343246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<CustomAttributeData> GetCustomAttributes(Module target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_Module_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeData>>(intPtr3) : null;
			}
		}

		// Token: 0x06004955 RID: 18773 RVA: 0x0018C71C File Offset: 0x0018A91C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343246, XrefRangeEnd = 1343250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<CustomAttributeData> GetCustomAttributes(ParameterInfo target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeData>>(intPtr3) : null;
			}
		}

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x06004956 RID: 18774 RVA: 0x0018C77C File Offset: 0x0018A97C
		public unsafe Type AttributeType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 497354, RefRangeEnd = 497355, XrefRangeStart = 497354, XrefRangeEnd = 497355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.NativeMethodInfoPtr_get_AttributeType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06004957 RID: 18775 RVA: 0x0018C7D4 File Offset: 0x0018A9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343250, XrefRangeEnd = 1343306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CustomAttributeData.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004958 RID: 18776 RVA: 0x0018C82C File Offset: 0x0018AA2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1343312, RefRangeEnd = 1343313, XrefRangeStart = 1343306, XrefRangeEnd = 1343312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> UnboxValues<T>(Il2CppReferenceArray<Object> values)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.MethodInfoStoreGeneric_UnboxValues_Private_Static_Il2CppArrayBase_1_T_Il2CppReferenceArray_1_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x06004959 RID: 18777 RVA: 0x0018C880 File Offset: 0x0018AA80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343313, XrefRangeEnd = 1343359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CustomAttributeData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600495A RID: 18778 RVA: 0x0018C8F4 File Offset: 0x0018AAF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343359, XrefRangeEnd = 1343384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CustomAttributeData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600495B RID: 18779 RVA: 0x0018C950 File Offset: 0x0018AB50
		// Note: this type is marked as 'beforefieldinit'.
		static CustomAttributeData()
		{
			Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "CustomAttributeData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr);
			CustomAttributeData.NativeFieldInfoPtr_ctorInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, "ctorInfo");
			CustomAttributeData.NativeFieldInfoPtr_ctorArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, "ctorArgs");
			CustomAttributeData.NativeFieldInfoPtr_namedArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, "namedArgs");
			CustomAttributeData.NativeFieldInfoPtr_lazyData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, "lazyData");
			CustomAttributeData.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673089);
			CustomAttributeData.NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_Assembly_IntPtr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673090);
			CustomAttributeData.NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673091);
			CustomAttributeData.NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_IList_1_CustomAttributeTypedArgument_IList_1_CustomAttributeNamedArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673092);
			CustomAttributeData.NativeMethodInfoPtr_ResolveArgumentsInternal_Private_Static_Void_ConstructorInfo_Assembly_IntPtr_UInt32_byref_Il2CppReferenceArray_1_Object_byref_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673093);
			CustomAttributeData.NativeMethodInfoPtr_ResolveArguments_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673094);
			CustomAttributeData.NativeMethodInfoPtr_get_Constructor_Public_Virtual_New_get_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673095);
			CustomAttributeData.NativeMethodInfoPtr_get_ConstructorArguments_Public_Virtual_New_get_IList_1_CustomAttributeTypedArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673096);
			CustomAttributeData.NativeMethodInfoPtr_get_NamedArguments_Public_Virtual_New_get_IList_1_CustomAttributeNamedArgument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673097);
			CustomAttributeData.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673098);
			CustomAttributeData.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673099);
			CustomAttributeData.NativeMethodInfoPtr_GetCustomAttributesInternal_Internal_Static_IList_1_CustomAttributeData_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673100);
			CustomAttributeData.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_Module_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673101);
			CustomAttributeData.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673102);
			CustomAttributeData.NativeMethodInfoPtr_get_AttributeType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673103);
			CustomAttributeData.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673104);
			CustomAttributeData.NativeMethodInfoPtr_UnboxValues_Private_Static_Il2CppArrayBase_1_T_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673105);
			CustomAttributeData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673106);
			CustomAttributeData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, 100673107);
		}

		// Token: 0x0600495C RID: 18780 RVA: 0x0000215C File Offset: 0x0000035C
		public CustomAttributeData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x0600495D RID: 18781 RVA: 0x0018CB4C File Offset: 0x0018AD4C
		// (set) Token: 0x0600495E RID: 18782 RVA: 0x0018CB80 File Offset: 0x0018AD80
		public unsafe ConstructorInfo ctorInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.NativeFieldInfoPtr_ctorInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.NativeFieldInfoPtr_ctorInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x0600495F RID: 18783 RVA: 0x0018CBA8 File Offset: 0x0018ADA8
		// (set) Token: 0x06004960 RID: 18784 RVA: 0x0018CBDC File Offset: 0x0018ADDC
		public unsafe IList<CustomAttributeTypedArgument> ctorArgs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.NativeFieldInfoPtr_ctorArgs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeTypedArgument>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.NativeFieldInfoPtr_ctorArgs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06004961 RID: 18785 RVA: 0x0018CC04 File Offset: 0x0018AE04
		// (set) Token: 0x06004962 RID: 18786 RVA: 0x0018CC38 File Offset: 0x0018AE38
		public unsafe IList<CustomAttributeNamedArgument> namedArgs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.NativeFieldInfoPtr_namedArgs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeNamedArgument>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.NativeFieldInfoPtr_namedArgs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06004963 RID: 18787 RVA: 0x0018CC60 File Offset: 0x0018AE60
		// (set) Token: 0x06004964 RID: 18788 RVA: 0x0018CC94 File Offset: 0x0018AE94
		public unsafe CustomAttributeData.LazyCAttrData lazyData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.NativeFieldInfoPtr_lazyData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomAttributeData.LazyCAttrData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.NativeFieldInfoPtr_lazyData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003DB3 RID: 15795
		private static readonly IntPtr NativeFieldInfoPtr_ctorInfo;

		// Token: 0x04003DB4 RID: 15796
		private static readonly IntPtr NativeFieldInfoPtr_ctorArgs;

		// Token: 0x04003DB5 RID: 15797
		private static readonly IntPtr NativeFieldInfoPtr_namedArgs;

		// Token: 0x04003DB6 RID: 15798
		private static readonly IntPtr NativeFieldInfoPtr_lazyData;

		// Token: 0x04003DB7 RID: 15799
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04003DB8 RID: 15800
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_Assembly_IntPtr_UInt32_0;

		// Token: 0x04003DB9 RID: 15801
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_0;

		// Token: 0x04003DBA RID: 15802
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_IList_1_CustomAttributeTypedArgument_IList_1_CustomAttributeNamedArgument_0;

		// Token: 0x04003DBB RID: 15803
		private static readonly IntPtr NativeMethodInfoPtr_ResolveArgumentsInternal_Private_Static_Void_ConstructorInfo_Assembly_IntPtr_UInt32_byref_Il2CppReferenceArray_1_Object_byref_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04003DBC RID: 15804
		private static readonly IntPtr NativeMethodInfoPtr_ResolveArguments_Private_Void_0;

		// Token: 0x04003DBD RID: 15805
		private static readonly IntPtr NativeMethodInfoPtr_get_Constructor_Public_Virtual_New_get_ConstructorInfo_0;

		// Token: 0x04003DBE RID: 15806
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstructorArguments_Public_Virtual_New_get_IList_1_CustomAttributeTypedArgument_0;

		// Token: 0x04003DBF RID: 15807
		private static readonly IntPtr NativeMethodInfoPtr_get_NamedArguments_Public_Virtual_New_get_IList_1_CustomAttributeNamedArgument_0;

		// Token: 0x04003DC0 RID: 15808
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_Assembly_0;

		// Token: 0x04003DC1 RID: 15809
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_MemberInfo_0;

		// Token: 0x04003DC2 RID: 15810
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributesInternal_Internal_Static_IList_1_CustomAttributeData_RuntimeType_0;

		// Token: 0x04003DC3 RID: 15811
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_Module_0;

		// Token: 0x04003DC4 RID: 15812
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IList_1_CustomAttributeData_ParameterInfo_0;

		// Token: 0x04003DC5 RID: 15813
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeType_Public_get_Type_0;

		// Token: 0x04003DC6 RID: 15814
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04003DC7 RID: 15815
		private static readonly IntPtr NativeMethodInfoPtr_UnboxValues_Private_Static_Il2CppArrayBase_1_T_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04003DC8 RID: 15816
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04003DC9 RID: 15817
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0200062C RID: 1580
		public class LazyCAttrData : Object
		{
			// Token: 0x06004965 RID: 18789 RVA: 0x0018CCBC File Offset: 0x0018AEBC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LazyCAttrData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomAttributeData.LazyCAttrData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeData.LazyCAttrData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004966 RID: 18790 RVA: 0x0018CD08 File Offset: 0x0018AF08
			// Note: this type is marked as 'beforefieldinit'.
			static LazyCAttrData()
			{
				Il2CppClassPointerStore<CustomAttributeData.LazyCAttrData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr, "LazyCAttrData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomAttributeData.LazyCAttrData>.NativeClassPtr);
				CustomAttributeData.LazyCAttrData.NativeFieldInfoPtr_assembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeData.LazyCAttrData>.NativeClassPtr, "assembly");
				CustomAttributeData.LazyCAttrData.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeData.LazyCAttrData>.NativeClassPtr, "data");
				CustomAttributeData.LazyCAttrData.NativeFieldInfoPtr_data_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomAttributeData.LazyCAttrData>.NativeClassPtr, "data_length");
				CustomAttributeData.LazyCAttrData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeData.LazyCAttrData>.NativeClassPtr, 100673108);
			}

			// Token: 0x06004967 RID: 18791 RVA: 0x0000215C File Offset: 0x0000035C
			public LazyCAttrData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001184 RID: 4484
			// (get) Token: 0x06004968 RID: 18792 RVA: 0x0018CD84 File Offset: 0x0018AF84
			// (set) Token: 0x06004969 RID: 18793 RVA: 0x0018CDB8 File Offset: 0x0018AFB8
			public unsafe Assembly assembly
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.LazyCAttrData.NativeFieldInfoPtr_assembly);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.LazyCAttrData.NativeFieldInfoPtr_assembly), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001185 RID: 4485
			// (get) Token: 0x0600496A RID: 18794 RVA: 0x0018CDE0 File Offset: 0x0018AFE0
			// (set) Token: 0x0600496B RID: 18795 RVA: 0x0018CE08 File Offset: 0x0018B008
			public unsafe IntPtr data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.LazyCAttrData.NativeFieldInfoPtr_data);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.LazyCAttrData.NativeFieldInfoPtr_data)) = value;
				}
			}

			// Token: 0x17001186 RID: 4486
			// (get) Token: 0x0600496C RID: 18796 RVA: 0x0018CE2C File Offset: 0x0018B02C
			// (set) Token: 0x0600496D RID: 18797 RVA: 0x0018CE54 File Offset: 0x0018B054
			public unsafe uint data_length
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.LazyCAttrData.NativeFieldInfoPtr_data_length);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomAttributeData.LazyCAttrData.NativeFieldInfoPtr_data_length)) = value;
				}
			}

			// Token: 0x04003DCA RID: 15818
			private static readonly IntPtr NativeFieldInfoPtr_assembly;

			// Token: 0x04003DCB RID: 15819
			private static readonly IntPtr NativeFieldInfoPtr_data;

			// Token: 0x04003DCC RID: 15820
			private static readonly IntPtr NativeFieldInfoPtr_data_length;

			// Token: 0x04003DCD RID: 15821
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200062D RID: 1581
		private sealed class MethodInfoStoreGeneric_UnboxValues_Private_Static_Il2CppArrayBase_1_T_Il2CppReferenceArray_1_Object_0<T>
		{
			// Token: 0x04003DCE RID: 15822
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CustomAttributeData.NativeMethodInfoPtr_UnboxValues_Private_Static_Il2CppArrayBase_1_T_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<CustomAttributeData>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
