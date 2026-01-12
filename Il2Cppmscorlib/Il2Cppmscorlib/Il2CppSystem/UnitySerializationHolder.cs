using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x020001EF RID: 495
	[Serializable]
	public class UnitySerializationHolder : Object
	{
		// Token: 0x0600183B RID: 6203 RVA: 0x000956C4 File Offset: 0x000938C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1280893, RefRangeEnd = 1280894, XrefRangeStart = 1280860, XrefRangeEnd = 1280893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeType AddElementTypes(SerializationInfo info, RuntimeType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitySerializationHolder.NativeMethodInfoPtr_AddElementTypes_Internal_Static_RuntimeType_SerializationInfo_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeType>(intPtr3) : null;
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x0009573C File Offset: 0x0009393C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1280894, XrefRangeEnd = 1280897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type MakeElementTypes(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitySerializationHolder.NativeMethodInfoPtr_MakeElementTypes_Internal_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x000957AC File Offset: 0x000939AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1280919, RefRangeEnd = 1280920, XrefRangeStart = 1280897, XrefRangeEnd = 1280919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetUnitySerializationInfo(SerializationInfo info, int unityType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unityType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitySerializationHolder.NativeMethodInfoPtr_GetUnitySerializationInfo_Internal_Static_Void_SerializationInfo_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x0009580C File Offset: 0x00093A0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1280964, RefRangeEnd = 1280965, XrefRangeStart = 1280920, XrefRangeEnd = 1280964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetUnitySerializationInfo(SerializationInfo info, RuntimeType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitySerializationHolder.NativeMethodInfoPtr_GetUnitySerializationInfo_Internal_Static_Void_SerializationInfo_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x00095870 File Offset: 0x00093A70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1280989, RefRangeEnd = 1280992, XrefRangeStart = 1280965, XrefRangeEnd = 1280989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetUnitySerializationInfo(SerializationInfo info, int unityType, string data, RuntimeAssembly assembly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unityType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(data);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitySerializationHolder.NativeMethodInfoPtr_GetUnitySerializationInfo_Internal_Static_Void_SerializationInfo_Int32_String_RuntimeAssembly_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x00095900 File Offset: 0x00093B00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1280992, XrefRangeEnd = 1281036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnitySerializationHolder(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitySerializationHolder.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x00095980 File Offset: 0x00093B80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281036, XrefRangeEnd = 1281049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowInsufficientInformation(string field)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(field);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnitySerializationHolder.NativeMethodInfoPtr_ThrowInsufficientInformation_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x000959DC File Offset: 0x00093BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281049, XrefRangeEnd = 1281057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnitySerializationHolder.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x00095A60 File Offset: 0x00093C60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281057, XrefRangeEnd = 1281070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetRealObject(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnitySerializationHolder.NativeMethodInfoPtr_GetRealObject_Public_Virtual_New_Object_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x00095AE0 File Offset: 0x00093CE0
		// Note: this type is marked as 'beforefieldinit'.
		static UnitySerializationHolder()
		{
			Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "UnitySerializationHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr);
			UnitySerializationHolder.NativeFieldInfoPtr_m_instantiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, "m_instantiation");
			UnitySerializationHolder.NativeFieldInfoPtr_m_elementTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, "m_elementTypes");
			UnitySerializationHolder.NativeFieldInfoPtr_m_genericParameterPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, "m_genericParameterPosition");
			UnitySerializationHolder.NativeFieldInfoPtr_m_declaringType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, "m_declaringType");
			UnitySerializationHolder.NativeFieldInfoPtr_m_declaringMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, "m_declaringMethod");
			UnitySerializationHolder.NativeFieldInfoPtr_m_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, "m_data");
			UnitySerializationHolder.NativeFieldInfoPtr_m_assemblyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, "m_assemblyName");
			UnitySerializationHolder.NativeFieldInfoPtr_m_unityType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, "m_unityType");
			UnitySerializationHolder.NativeMethodInfoPtr_AddElementTypes_Internal_Static_RuntimeType_SerializationInfo_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, 100667149);
			UnitySerializationHolder.NativeMethodInfoPtr_MakeElementTypes_Internal_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, 100667150);
			UnitySerializationHolder.NativeMethodInfoPtr_GetUnitySerializationInfo_Internal_Static_Void_SerializationInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, 100667151);
			UnitySerializationHolder.NativeMethodInfoPtr_GetUnitySerializationInfo_Internal_Static_Void_SerializationInfo_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, 100667152);
			UnitySerializationHolder.NativeMethodInfoPtr_GetUnitySerializationInfo_Internal_Static_Void_SerializationInfo_Int32_String_RuntimeAssembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, 100667153);
			UnitySerializationHolder.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, 100667154);
			UnitySerializationHolder.NativeMethodInfoPtr_ThrowInsufficientInformation_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, 100667155);
			UnitySerializationHolder.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, 100667156);
			UnitySerializationHolder.NativeMethodInfoPtr_GetRealObject_Public_Virtual_New_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnitySerializationHolder>.NativeClassPtr, 100667157);
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x0000215C File Offset: 0x0000035C
		public UnitySerializationHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001846 RID: 6214 RVA: 0x00095C64 File Offset: 0x00093E64
		// (set) Token: 0x06001847 RID: 6215 RVA: 0x00095C98 File Offset: 0x00093E98
		public unsafe Il2CppReferenceArray<Type> m_instantiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_instantiation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_instantiation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001848 RID: 6216 RVA: 0x00095CC0 File Offset: 0x00093EC0
		// (set) Token: 0x06001849 RID: 6217 RVA: 0x00095CF4 File Offset: 0x00093EF4
		public unsafe Il2CppStructArray<int> m_elementTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_elementTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_elementTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x0600184A RID: 6218 RVA: 0x00095D1C File Offset: 0x00093F1C
		// (set) Token: 0x0600184B RID: 6219 RVA: 0x00095D44 File Offset: 0x00093F44
		public unsafe int m_genericParameterPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_genericParameterPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_genericParameterPosition)) = value;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x0600184C RID: 6220 RVA: 0x00095D68 File Offset: 0x00093F68
		// (set) Token: 0x0600184D RID: 6221 RVA: 0x00095D9C File Offset: 0x00093F9C
		public unsafe Type m_declaringType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_declaringType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_declaringType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600184E RID: 6222 RVA: 0x00095DC4 File Offset: 0x00093FC4
		// (set) Token: 0x0600184F RID: 6223 RVA: 0x00095DF8 File Offset: 0x00093FF8
		public unsafe MethodBase m_declaringMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_declaringMethod);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_declaringMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001850 RID: 6224 RVA: 0x00095E20 File Offset: 0x00094020
		// (set) Token: 0x06001851 RID: 6225 RVA: 0x00095E49 File Offset: 0x00094049
		public unsafe string m_data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_data);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_data), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001852 RID: 6226 RVA: 0x00095E70 File Offset: 0x00094070
		// (set) Token: 0x06001853 RID: 6227 RVA: 0x00095E99 File Offset: 0x00094099
		public unsafe string m_assemblyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_assemblyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_assemblyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001854 RID: 6228 RVA: 0x00095EC0 File Offset: 0x000940C0
		// (set) Token: 0x06001855 RID: 6229 RVA: 0x00095EE8 File Offset: 0x000940E8
		public unsafe int m_unityType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_unityType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnitySerializationHolder.NativeFieldInfoPtr_m_unityType)) = value;
			}
		}

		// Token: 0x0400169B RID: 5787
		private static readonly IntPtr NativeFieldInfoPtr_m_instantiation;

		// Token: 0x0400169C RID: 5788
		private static readonly IntPtr NativeFieldInfoPtr_m_elementTypes;

		// Token: 0x0400169D RID: 5789
		private static readonly IntPtr NativeFieldInfoPtr_m_genericParameterPosition;

		// Token: 0x0400169E RID: 5790
		private static readonly IntPtr NativeFieldInfoPtr_m_declaringType;

		// Token: 0x0400169F RID: 5791
		private static readonly IntPtr NativeFieldInfoPtr_m_declaringMethod;

		// Token: 0x040016A0 RID: 5792
		private static readonly IntPtr NativeFieldInfoPtr_m_data;

		// Token: 0x040016A1 RID: 5793
		private static readonly IntPtr NativeFieldInfoPtr_m_assemblyName;

		// Token: 0x040016A2 RID: 5794
		private static readonly IntPtr NativeFieldInfoPtr_m_unityType;

		// Token: 0x040016A3 RID: 5795
		private static readonly IntPtr NativeMethodInfoPtr_AddElementTypes_Internal_Static_RuntimeType_SerializationInfo_RuntimeType_0;

		// Token: 0x040016A4 RID: 5796
		private static readonly IntPtr NativeMethodInfoPtr_MakeElementTypes_Internal_Type_Type_0;

		// Token: 0x040016A5 RID: 5797
		private static readonly IntPtr NativeMethodInfoPtr_GetUnitySerializationInfo_Internal_Static_Void_SerializationInfo_Int32_0;

		// Token: 0x040016A6 RID: 5798
		private static readonly IntPtr NativeMethodInfoPtr_GetUnitySerializationInfo_Internal_Static_Void_SerializationInfo_RuntimeType_0;

		// Token: 0x040016A7 RID: 5799
		private static readonly IntPtr NativeMethodInfoPtr_GetUnitySerializationInfo_Internal_Static_Void_SerializationInfo_Int32_String_RuntimeAssembly_0;

		// Token: 0x040016A8 RID: 5800
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040016A9 RID: 5801
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInsufficientInformation_Private_Void_String_0;

		// Token: 0x040016AA RID: 5802
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040016AB RID: 5803
		private static readonly IntPtr NativeMethodInfoPtr_GetRealObject_Public_Virtual_New_Object_StreamingContext_0;
	}
}
