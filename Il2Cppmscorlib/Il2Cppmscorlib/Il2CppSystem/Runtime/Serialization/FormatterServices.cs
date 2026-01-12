using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004C0 RID: 1216
	public static class FormatterServices : Object
	{
		// Token: 0x06003AB6 RID: 15030 RVA: 0x00143EB4 File Offset: 0x001420B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327178, RefRangeEnd = 1327179, XrefRangeStart = 1327176, XrefRangeEnd = 1327178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<MemberInfo> GetSerializableMembers(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetSerializableMembers_Private_Static_Il2CppReferenceArray_1_MemberInfo_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MemberInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x00143F14 File Offset: 0x00142114
		[CallerCount(0)]
		public unsafe static bool CheckSerializable(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_CheckSerializable_Private_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003AB8 RID: 15032 RVA: 0x00143F6C File Offset: 0x0014216C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1327234, RefRangeEnd = 1327236, XrefRangeStart = 1327179, XrefRangeEnd = 1327234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<MemberInfo> InternalGetSerializableMembers(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_InternalGetSerializableMembers_Private_Static_Il2CppReferenceArray_1_MemberInfo_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MemberInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x06003AB9 RID: 15033 RVA: 0x00143FCC File Offset: 0x001421CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327270, RefRangeEnd = 1327271, XrefRangeStart = 1327236, XrefRangeEnd = 1327270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetParentTypes(RuntimeType parentType, out Il2CppReferenceArray<RuntimeType> parentTypes, out int parentTypeCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentType);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &parentTypeCount;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetParentTypes_Private_Static_Boolean_RuntimeType_byref_Il2CppReferenceArray_1_RuntimeType_byref_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parentTypes = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x00144068 File Offset: 0x00142268
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1327321, RefRangeEnd = 1327323, XrefRangeStart = 1327271, XrefRangeEnd = 1327321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<MemberInfo> GetSerializableMembers(Type type, StreamingContext context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetSerializableMembers_Public_Static_Il2CppReferenceArray_1_MemberInfo_Type_StreamingContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MemberInfo>>(intPtr3) : null;
		}

		// Token: 0x06003ABB RID: 15035 RVA: 0x001440E4 File Offset: 0x001422E4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1327353, RefRangeEnd = 1327358, XrefRangeStart = 1327323, XrefRangeEnd = 1327353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetUninitializedObject(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetUninitializedObject_Public_Static_Object_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003ABC RID: 15036 RVA: 0x00144144 File Offset: 0x00142344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1327358, XrefRangeEnd = 1327359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object nativeGetUninitializedObject(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_nativeGetUninitializedObject_Private_Static_Object_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003ABD RID: 15037 RVA: 0x001441A4 File Offset: 0x001423A4
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetEnableUnsafeTypeForwarders()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetEnableUnsafeTypeForwarders_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003ABE RID: 15038 RVA: 0x001441E8 File Offset: 0x001423E8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1327372, RefRangeEnd = 1327377, XrefRangeStart = 1327359, XrefRangeEnd = 1327372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UnsafeTypeForwardersIsEnabled()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_UnsafeTypeForwardersIsEnabled_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x0014422C File Offset: 0x0014242C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1327391, RefRangeEnd = 1327394, XrefRangeStart = 1327377, XrefRangeEnd = 1327391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SerializationSetValue(MemberInfo fi, Object target, Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_SerializationSetValue_Internal_Static_Void_MemberInfo_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x001442A8 File Offset: 0x001424A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327400, RefRangeEnd = 1327401, XrefRangeStart = 1327394, XrefRangeEnd = 1327400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object PopulateObjectMembers(Object obj, Il2CppReferenceArray<MemberInfo> members, Il2CppReferenceArray<Object> data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(members);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_PopulateObjectMembers_Public_Static_Object_Object_Il2CppReferenceArray_1_MemberInfo_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x00144338 File Offset: 0x00142538
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327416, RefRangeEnd = 1327417, XrefRangeStart = 1327401, XrefRangeEnd = 1327416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Object> GetObjectData(Object obj, Il2CppReferenceArray<MemberInfo> members)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(members);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetObjectData_Public_Static_Il2CppReferenceArray_1_Object_Object_Il2CppReferenceArray_1_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x001443B0 File Offset: 0x001425B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1327418, RefRangeEnd = 1327420, XrefRangeStart = 1327417, XrefRangeEnd = 1327418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetTypeFromAssembly(Assembly assem, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetTypeFromAssembly_Public_Static_Type_Assembly_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06003AC3 RID: 15043 RVA: 0x00144428 File Offset: 0x00142628
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327421, RefRangeEnd = 1327422, XrefRangeStart = 1327420, XrefRangeEnd = 1327421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Assembly LoadAssemblyFromString(string assemblyName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_LoadAssemblyFromString_Internal_Static_Assembly_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
			}
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x00144488 File Offset: 0x00142688
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327426, RefRangeEnd = 1327427, XrefRangeStart = 1327422, XrefRangeEnd = 1327426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Assembly LoadAssemblyFromStringNoThrow(string assemblyName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_LoadAssemblyFromStringNoThrow_Internal_Static_Assembly_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
			}
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x001444E8 File Offset: 0x001426E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327435, RefRangeEnd = 1327436, XrefRangeStart = 1327427, XrefRangeEnd = 1327435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetClrAssemblyName(Type type, out bool hasTypeForwardedFrom)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hasTypeForwardedFrom;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetClrAssemblyName_Internal_Static_String_Type_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x00144550 File Offset: 0x00142750
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1327444, RefRangeEnd = 1327448, XrefRangeStart = 1327436, XrefRangeEnd = 1327444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetClrTypeFullName(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetClrTypeFullName_Internal_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x001445A4 File Offset: 0x001427A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327478, RefRangeEnd = 1327479, XrefRangeStart = 1327448, XrefRangeEnd = 1327478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetClrTypeFullNameForArray(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetClrTypeFullNameForArray_Private_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x001445F8 File Offset: 0x001427F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327515, RefRangeEnd = 1327516, XrefRangeStart = 1327479, XrefRangeEnd = 1327515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetClrTypeFullNameForNonArrayTypes(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.NativeMethodInfoPtr_GetClrTypeFullNameForNonArrayTypes_Private_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x0014464C File Offset: 0x0014284C
		// Note: this type is marked as 'beforefieldinit'.
		static FormatterServices()
		{
			Il2CppClassPointerStore<FormatterServices>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "FormatterServices");
			FormatterServices.NativeFieldInfoPtr_m_MemberInfoTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, "m_MemberInfoTable");
			FormatterServices.NativeFieldInfoPtr_unsafeTypeForwardersIsEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, "unsafeTypeForwardersIsEnabled");
			FormatterServices.NativeFieldInfoPtr_unsafeTypeForwardersIsEnabledInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, "unsafeTypeForwardersIsEnabledInitialized");
			FormatterServices.NativeFieldInfoPtr_advancedTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, "advancedTypes");
			FormatterServices.NativeFieldInfoPtr_s_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, "s_binder");
			FormatterServices.NativeMethodInfoPtr_GetSerializableMembers_Private_Static_Il2CppReferenceArray_1_MemberInfo_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671408);
			FormatterServices.NativeMethodInfoPtr_CheckSerializable_Private_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671409);
			FormatterServices.NativeMethodInfoPtr_InternalGetSerializableMembers_Private_Static_Il2CppReferenceArray_1_MemberInfo_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671410);
			FormatterServices.NativeMethodInfoPtr_GetParentTypes_Private_Static_Boolean_RuntimeType_byref_Il2CppReferenceArray_1_RuntimeType_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671411);
			FormatterServices.NativeMethodInfoPtr_GetSerializableMembers_Public_Static_Il2CppReferenceArray_1_MemberInfo_Type_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671412);
			FormatterServices.NativeMethodInfoPtr_GetUninitializedObject_Public_Static_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671413);
			FormatterServices.NativeMethodInfoPtr_nativeGetUninitializedObject_Private_Static_Object_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671414);
			FormatterServices.NativeMethodInfoPtr_GetEnableUnsafeTypeForwarders_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671415);
			FormatterServices.NativeMethodInfoPtr_UnsafeTypeForwardersIsEnabled_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671416);
			FormatterServices.NativeMethodInfoPtr_SerializationSetValue_Internal_Static_Void_MemberInfo_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671417);
			FormatterServices.NativeMethodInfoPtr_PopulateObjectMembers_Public_Static_Object_Object_Il2CppReferenceArray_1_MemberInfo_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671418);
			FormatterServices.NativeMethodInfoPtr_GetObjectData_Public_Static_Il2CppReferenceArray_1_Object_Object_Il2CppReferenceArray_1_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671419);
			FormatterServices.NativeMethodInfoPtr_GetTypeFromAssembly_Public_Static_Type_Assembly_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671420);
			FormatterServices.NativeMethodInfoPtr_LoadAssemblyFromString_Internal_Static_Assembly_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671421);
			FormatterServices.NativeMethodInfoPtr_LoadAssemblyFromStringNoThrow_Internal_Static_Assembly_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671422);
			FormatterServices.NativeMethodInfoPtr_GetClrAssemblyName_Internal_Static_String_Type_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671423);
			FormatterServices.NativeMethodInfoPtr_GetClrTypeFullName_Internal_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671424);
			FormatterServices.NativeMethodInfoPtr_GetClrTypeFullNameForArray_Private_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671425);
			FormatterServices.NativeMethodInfoPtr_GetClrTypeFullNameForNonArrayTypes_Private_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, 100671426);
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x0000215C File Offset: 0x0000035C
		public FormatterServices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06003ACB RID: 15051 RVA: 0x00144854 File Offset: 0x00142A54
		// (set) Token: 0x06003ACC RID: 15052 RVA: 0x0014487F File Offset: 0x00142A7F
		public unsafe static ConcurrentDictionary<MemberHolder, Il2CppReferenceArray<MemberInfo>> m_MemberInfoTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FormatterServices.NativeFieldInfoPtr_m_MemberInfoTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentDictionary<MemberHolder, Il2CppReferenceArray<MemberInfo>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FormatterServices.NativeFieldInfoPtr_m_MemberInfoTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06003ACD RID: 15053 RVA: 0x00144894 File Offset: 0x00142A94
		// (set) Token: 0x06003ACE RID: 15054 RVA: 0x001448B2 File Offset: 0x00142AB2
		public unsafe static bool unsafeTypeForwardersIsEnabled
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(FormatterServices.NativeFieldInfoPtr_unsafeTypeForwardersIsEnabled, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FormatterServices.NativeFieldInfoPtr_unsafeTypeForwardersIsEnabled, (void*)(&value));
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06003ACF RID: 15055 RVA: 0x001448C4 File Offset: 0x00142AC4
		// (set) Token: 0x06003AD0 RID: 15056 RVA: 0x001448E2 File Offset: 0x00142AE2
		public unsafe static bool unsafeTypeForwardersIsEnabledInitialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(FormatterServices.NativeFieldInfoPtr_unsafeTypeForwardersIsEnabledInitialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FormatterServices.NativeFieldInfoPtr_unsafeTypeForwardersIsEnabledInitialized, (void*)(&value));
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06003AD1 RID: 15057 RVA: 0x001448F4 File Offset: 0x00142AF4
		// (set) Token: 0x06003AD2 RID: 15058 RVA: 0x0014491F File Offset: 0x00142B1F
		public unsafe static Il2CppReferenceArray<Type> advancedTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FormatterServices.NativeFieldInfoPtr_advancedTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FormatterServices.NativeFieldInfoPtr_advancedTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06003AD3 RID: 15059 RVA: 0x00144934 File Offset: 0x00142B34
		// (set) Token: 0x06003AD4 RID: 15060 RVA: 0x0014495F File Offset: 0x00142B5F
		public unsafe static Binder s_binder
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FormatterServices.NativeFieldInfoPtr_s_binder, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Binder>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FormatterServices.NativeFieldInfoPtr_s_binder, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040031E0 RID: 12768
		private static readonly IntPtr NativeFieldInfoPtr_m_MemberInfoTable;

		// Token: 0x040031E1 RID: 12769
		private static readonly IntPtr NativeFieldInfoPtr_unsafeTypeForwardersIsEnabled;

		// Token: 0x040031E2 RID: 12770
		private static readonly IntPtr NativeFieldInfoPtr_unsafeTypeForwardersIsEnabledInitialized;

		// Token: 0x040031E3 RID: 12771
		private static readonly IntPtr NativeFieldInfoPtr_advancedTypes;

		// Token: 0x040031E4 RID: 12772
		private static readonly IntPtr NativeFieldInfoPtr_s_binder;

		// Token: 0x040031E5 RID: 12773
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializableMembers_Private_Static_Il2CppReferenceArray_1_MemberInfo_RuntimeType_0;

		// Token: 0x040031E6 RID: 12774
		private static readonly IntPtr NativeMethodInfoPtr_CheckSerializable_Private_Static_Boolean_RuntimeType_0;

		// Token: 0x040031E7 RID: 12775
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetSerializableMembers_Private_Static_Il2CppReferenceArray_1_MemberInfo_RuntimeType_0;

		// Token: 0x040031E8 RID: 12776
		private static readonly IntPtr NativeMethodInfoPtr_GetParentTypes_Private_Static_Boolean_RuntimeType_byref_Il2CppReferenceArray_1_RuntimeType_byref_Int32_0;

		// Token: 0x040031E9 RID: 12777
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializableMembers_Public_Static_Il2CppReferenceArray_1_MemberInfo_Type_StreamingContext_0;

		// Token: 0x040031EA RID: 12778
		private static readonly IntPtr NativeMethodInfoPtr_GetUninitializedObject_Public_Static_Object_Type_0;

		// Token: 0x040031EB RID: 12779
		private static readonly IntPtr NativeMethodInfoPtr_nativeGetUninitializedObject_Private_Static_Object_RuntimeType_0;

		// Token: 0x040031EC RID: 12780
		private static readonly IntPtr NativeMethodInfoPtr_GetEnableUnsafeTypeForwarders_Private_Static_Boolean_0;

		// Token: 0x040031ED RID: 12781
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeTypeForwardersIsEnabled_Internal_Static_Boolean_0;

		// Token: 0x040031EE RID: 12782
		private static readonly IntPtr NativeMethodInfoPtr_SerializationSetValue_Internal_Static_Void_MemberInfo_Object_Object_0;

		// Token: 0x040031EF RID: 12783
		private static readonly IntPtr NativeMethodInfoPtr_PopulateObjectMembers_Public_Static_Object_Object_Il2CppReferenceArray_1_MemberInfo_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040031F0 RID: 12784
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Static_Il2CppReferenceArray_1_Object_Object_Il2CppReferenceArray_1_MemberInfo_0;

		// Token: 0x040031F1 RID: 12785
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeFromAssembly_Public_Static_Type_Assembly_String_0;

		// Token: 0x040031F2 RID: 12786
		private static readonly IntPtr NativeMethodInfoPtr_LoadAssemblyFromString_Internal_Static_Assembly_String_0;

		// Token: 0x040031F3 RID: 12787
		private static readonly IntPtr NativeMethodInfoPtr_LoadAssemblyFromStringNoThrow_Internal_Static_Assembly_String_0;

		// Token: 0x040031F4 RID: 12788
		private static readonly IntPtr NativeMethodInfoPtr_GetClrAssemblyName_Internal_Static_String_Type_byref_Boolean_0;

		// Token: 0x040031F5 RID: 12789
		private static readonly IntPtr NativeMethodInfoPtr_GetClrTypeFullName_Internal_Static_String_Type_0;

		// Token: 0x040031F6 RID: 12790
		private static readonly IntPtr NativeMethodInfoPtr_GetClrTypeFullNameForArray_Private_Static_String_Type_0;

		// Token: 0x040031F7 RID: 12791
		private static readonly IntPtr NativeMethodInfoPtr_GetClrTypeFullNameForNonArrayTypes_Private_Static_String_Type_0;

		// Token: 0x020004C1 RID: 1217
		[ObfuscatedName("System.Runtime.Serialization.FormatterServices/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTytyUnique : Object
		{
			// Token: 0x06003AD5 RID: 15061 RVA: 0x00144974 File Offset: 0x00142B74
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTytyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003AD6 RID: 15062 RVA: 0x001449C0 File Offset: 0x00142BC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1327160, XrefRangeEnd = 1327176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppReferenceArray<MemberInfo> _GetSerializableMembers_b__0(MemberHolder _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique.NativeMethodInfoPtr__GetSerializableMembers_b__0_Internal_Il2CppReferenceArray_1_MemberInfo_MemberHolder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MemberInfo>>(intPtr3) : null;
				}
			}

			// Token: 0x06003AD7 RID: 15063 RVA: 0x00144A30 File Offset: 0x00142C30
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTytyUnique()
			{
				Il2CppClassPointerStore<FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FormatterServices>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique>.NativeClassPtr);
				FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique>.NativeClassPtr, "type");
				FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique>.NativeClassPtr, 100671427);
				FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique.NativeMethodInfoPtr__GetSerializableMembers_b__0_Internal_Il2CppReferenceArray_1_MemberInfo_MemberHolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique>.NativeClassPtr, 100671428);
			}

			// Token: 0x06003AD8 RID: 15064 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedTytyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D8C RID: 3468
			// (get) Token: 0x06003AD9 RID: 15065 RVA: 0x00144A98 File Offset: 0x00142C98
			// (set) Token: 0x06003ADA RID: 15066 RVA: 0x00144ACC File Offset: 0x00142CCC
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FormatterServices.ObjectCompilerGeneratedNPrivateSealedTytyUnique.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040031F8 RID: 12792
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x040031F9 RID: 12793
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040031FA RID: 12794
			private static readonly IntPtr NativeMethodInfoPtr__GetSerializableMembers_b__0_Internal_Il2CppReferenceArray_1_MemberInfo_MemberHolder_0;
		}
	}
}
