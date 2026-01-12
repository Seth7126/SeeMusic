using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000635 RID: 1589
	public sealed class MonoMethodInfo : ValueType
	{
		// Token: 0x06004A21 RID: 18977 RVA: 0x00190B6C File Offset: 0x0018ED6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343713, XrefRangeEnd = 1343714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_method_info(IntPtr handle, out MonoMethodInfo info)
		{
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_get_method_info_Private_Static_Void_IntPtr_byref_MonoMethodInfo_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			info = ((intPtr4 == 0) ? null : new MonoMethodInfo(intPtr4));
		}

		// Token: 0x06004A22 RID: 18978 RVA: 0x00190BE0 File Offset: 0x0018EDE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343714, XrefRangeEnd = 1343715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int get_method_attributes(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_get_method_attributes_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004A23 RID: 18979 RVA: 0x00190C34 File Offset: 0x0018EE34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343715, XrefRangeEnd = 1343716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoMethodInfo GetMethodInfo(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_GetMethodInfo_Internal_Static_MonoMethodInfo_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MonoMethodInfo(intPtr);
			}
		}

		// Token: 0x06004A24 RID: 18980 RVA: 0x00190C84 File Offset: 0x0018EE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343716, XrefRangeEnd = 1343717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetDeclaringType(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_GetDeclaringType_Internal_Static_Type_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06004A25 RID: 18981 RVA: 0x00190CE0 File Offset: 0x0018EEE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343717, XrefRangeEnd = 1343718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetReturnType(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_GetReturnType_Internal_Static_Type_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06004A26 RID: 18982 RVA: 0x00190D3C File Offset: 0x0018EF3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodAttributes GetAttributes(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_GetAttributes_Internal_Static_MethodAttributes_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004A27 RID: 18983 RVA: 0x00190D90 File Offset: 0x0018EF90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343718, XrefRangeEnd = 1343719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallingConventions GetCallingConvention(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_GetCallingConvention_Internal_Static_CallingConventions_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004A28 RID: 18984 RVA: 0x00190DE4 File Offset: 0x0018EFE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343719, XrefRangeEnd = 1343720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodImplAttributes GetMethodImplementationFlags(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_GetMethodImplementationFlags_Internal_Static_MethodImplAttributes_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004A29 RID: 18985 RVA: 0x00190E38 File Offset: 0x0018F038
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343720, XrefRangeEnd = 1343721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<ParameterInfo> get_parameter_info(IntPtr handle, MemberInfo member)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_get_parameter_info_Private_Static_Il2CppReferenceArray_1_ParameterInfo_IntPtr_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterInfo>>(intPtr3) : null;
		}

		// Token: 0x06004A2A RID: 18986 RVA: 0x00190EAC File Offset: 0x0018F0AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<ParameterInfo> GetParametersInfo(IntPtr handle, MemberInfo member)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_GetParametersInfo_Internal_Static_Il2CppReferenceArray_1_ParameterInfo_IntPtr_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterInfo>>(intPtr3) : null;
		}

		// Token: 0x06004A2B RID: 18987 RVA: 0x00190F20 File Offset: 0x0018F120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MarshalAsAttribute get_retval_marshal(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_get_retval_marshal_Private_Static_MarshalAsAttribute_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MarshalAsAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x06004A2C RID: 18988 RVA: 0x00190F7C File Offset: 0x0018F17C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343721, XrefRangeEnd = 1343731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParameterInfo GetReturnParameterInfo(RuntimeMethodInfo method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoMethodInfo.NativeMethodInfoPtr_GetReturnParameterInfo_Internal_Static_ParameterInfo_RuntimeMethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06004A2D RID: 18989 RVA: 0x00190FDC File Offset: 0x0018F1DC
		// Note: this type is marked as 'beforefieldinit'.
		static MonoMethodInfo()
		{
			Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "MonoMethodInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr);
			MonoMethodInfo.NativeFieldInfoPtr_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, "parent");
			MonoMethodInfo.NativeFieldInfoPtr_ret = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, "ret");
			MonoMethodInfo.NativeFieldInfoPtr_attrs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, "attrs");
			MonoMethodInfo.NativeFieldInfoPtr_iattrs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, "iattrs");
			MonoMethodInfo.NativeFieldInfoPtr_callconv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, "callconv");
			MonoMethodInfo.NativeMethodInfoPtr_get_method_info_Private_Static_Void_IntPtr_byref_MonoMethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673202);
			MonoMethodInfo.NativeMethodInfoPtr_get_method_attributes_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673203);
			MonoMethodInfo.NativeMethodInfoPtr_GetMethodInfo_Internal_Static_MonoMethodInfo_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673204);
			MonoMethodInfo.NativeMethodInfoPtr_GetDeclaringType_Internal_Static_Type_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673205);
			MonoMethodInfo.NativeMethodInfoPtr_GetReturnType_Internal_Static_Type_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673206);
			MonoMethodInfo.NativeMethodInfoPtr_GetAttributes_Internal_Static_MethodAttributes_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673207);
			MonoMethodInfo.NativeMethodInfoPtr_GetCallingConvention_Internal_Static_CallingConventions_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673208);
			MonoMethodInfo.NativeMethodInfoPtr_GetMethodImplementationFlags_Internal_Static_MethodImplAttributes_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673209);
			MonoMethodInfo.NativeMethodInfoPtr_get_parameter_info_Private_Static_Il2CppReferenceArray_1_ParameterInfo_IntPtr_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673210);
			MonoMethodInfo.NativeMethodInfoPtr_GetParametersInfo_Internal_Static_Il2CppReferenceArray_1_ParameterInfo_IntPtr_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673211);
			MonoMethodInfo.NativeMethodInfoPtr_get_retval_marshal_Private_Static_MarshalAsAttribute_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673212);
			MonoMethodInfo.NativeMethodInfoPtr_GetReturnParameterInfo_Internal_Static_ParameterInfo_RuntimeMethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr, 100673213);
		}

		// Token: 0x06004A2E RID: 18990 RVA: 0x00007B0B File Offset: 0x00005D0B
		public MonoMethodInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004A2F RID: 18991 RVA: 0x00191160 File Offset: 0x0018F360
		public MonoMethodInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoMethodInfo>.NativeClassPtr))
		{
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x06004A30 RID: 18992 RVA: 0x00191174 File Offset: 0x0018F374
		// (set) Token: 0x06004A31 RID: 18993 RVA: 0x001911A8 File Offset: 0x0018F3A8
		public unsafe Type parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoMethodInfo.NativeFieldInfoPtr_parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoMethodInfo.NativeFieldInfoPtr_parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x06004A32 RID: 18994 RVA: 0x001911D0 File Offset: 0x0018F3D0
		// (set) Token: 0x06004A33 RID: 18995 RVA: 0x00191204 File Offset: 0x0018F404
		public unsafe Type ret
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoMethodInfo.NativeFieldInfoPtr_ret);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoMethodInfo.NativeFieldInfoPtr_ret), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x06004A34 RID: 18996 RVA: 0x0019122C File Offset: 0x0018F42C
		// (set) Token: 0x06004A35 RID: 18997 RVA: 0x00191254 File Offset: 0x0018F454
		public unsafe MethodAttributes attrs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoMethodInfo.NativeFieldInfoPtr_attrs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoMethodInfo.NativeFieldInfoPtr_attrs)) = value;
			}
		}

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06004A36 RID: 18998 RVA: 0x00191278 File Offset: 0x0018F478
		// (set) Token: 0x06004A37 RID: 18999 RVA: 0x001912A0 File Offset: 0x0018F4A0
		public unsafe MethodImplAttributes iattrs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoMethodInfo.NativeFieldInfoPtr_iattrs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoMethodInfo.NativeFieldInfoPtr_iattrs)) = value;
			}
		}

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06004A38 RID: 19000 RVA: 0x001912C4 File Offset: 0x0018F4C4
		// (set) Token: 0x06004A39 RID: 19001 RVA: 0x001912EC File Offset: 0x0018F4EC
		public unsafe CallingConventions callconv
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoMethodInfo.NativeFieldInfoPtr_callconv);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoMethodInfo.NativeFieldInfoPtr_callconv)) = value;
			}
		}

		// Token: 0x04003E4F RID: 15951
		private static readonly IntPtr NativeFieldInfoPtr_parent;

		// Token: 0x04003E50 RID: 15952
		private static readonly IntPtr NativeFieldInfoPtr_ret;

		// Token: 0x04003E51 RID: 15953
		private static readonly IntPtr NativeFieldInfoPtr_attrs;

		// Token: 0x04003E52 RID: 15954
		private static readonly IntPtr NativeFieldInfoPtr_iattrs;

		// Token: 0x04003E53 RID: 15955
		private static readonly IntPtr NativeFieldInfoPtr_callconv;

		// Token: 0x04003E54 RID: 15956
		private static readonly IntPtr NativeMethodInfoPtr_get_method_info_Private_Static_Void_IntPtr_byref_MonoMethodInfo_0;

		// Token: 0x04003E55 RID: 15957
		private static readonly IntPtr NativeMethodInfoPtr_get_method_attributes_Private_Static_Int32_IntPtr_0;

		// Token: 0x04003E56 RID: 15958
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodInfo_Internal_Static_MonoMethodInfo_IntPtr_0;

		// Token: 0x04003E57 RID: 15959
		private static readonly IntPtr NativeMethodInfoPtr_GetDeclaringType_Internal_Static_Type_IntPtr_0;

		// Token: 0x04003E58 RID: 15960
		private static readonly IntPtr NativeMethodInfoPtr_GetReturnType_Internal_Static_Type_IntPtr_0;

		// Token: 0x04003E59 RID: 15961
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Internal_Static_MethodAttributes_IntPtr_0;

		// Token: 0x04003E5A RID: 15962
		private static readonly IntPtr NativeMethodInfoPtr_GetCallingConvention_Internal_Static_CallingConventions_IntPtr_0;

		// Token: 0x04003E5B RID: 15963
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodImplementationFlags_Internal_Static_MethodImplAttributes_IntPtr_0;

		// Token: 0x04003E5C RID: 15964
		private static readonly IntPtr NativeMethodInfoPtr_get_parameter_info_Private_Static_Il2CppReferenceArray_1_ParameterInfo_IntPtr_MemberInfo_0;

		// Token: 0x04003E5D RID: 15965
		private static readonly IntPtr NativeMethodInfoPtr_GetParametersInfo_Internal_Static_Il2CppReferenceArray_1_ParameterInfo_IntPtr_MemberInfo_0;

		// Token: 0x04003E5E RID: 15966
		private static readonly IntPtr NativeMethodInfoPtr_get_retval_marshal_Private_Static_MarshalAsAttribute_IntPtr_0;

		// Token: 0x04003E5F RID: 15967
		private static readonly IntPtr NativeMethodInfoPtr_GetReturnParameterInfo_Internal_Static_ParameterInfo_RuntimeMethodInfo_0;
	}
}
