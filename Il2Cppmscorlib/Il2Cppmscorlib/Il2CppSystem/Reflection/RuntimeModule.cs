using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000638 RID: 1592
	[Serializable]
	public class RuntimeModule : Module
	{
		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06004AA4 RID: 19108 RVA: 0x00194254 File Offset: 0x00192454
		public unsafe override Assembly Assembly
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeModule.NativeMethodInfoPtr_get_Assembly_Public_Virtual_get_Assembly_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
			}
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06004AA5 RID: 19109 RVA: 0x001942B8 File Offset: 0x001924B8
		public unsafe override string ScopeName
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeModule.NativeMethodInfoPtr_get_ScopeName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06004AA6 RID: 19110 RVA: 0x00194310 File Offset: 0x00192510
		public unsafe override Guid ModuleVersionId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeModule.NativeMethodInfoPtr_get_ModuleVersionId_Public_Virtual_get_Guid_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004AA7 RID: 19111 RVA: 0x0019436C File Offset: 0x0019256C
		[CallerCount(0)]
		public unsafe override bool IsResource()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeModule.NativeMethodInfoPtr_IsResource_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004AA8 RID: 19112 RVA: 0x001943C8 File Offset: 0x001925C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344110, XrefRangeEnd = 1344114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppReferenceArray<Object> GetCustomAttributes(bool inherit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inherit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeModule.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06004AA9 RID: 19113 RVA: 0x0019443C File Offset: 0x0019263C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344114, XrefRangeEnd = 1344118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeModule.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Type_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06004AAA RID: 19114 RVA: 0x001944C8 File Offset: 0x001926C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344118, XrefRangeEnd = 1344122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeModule.NativeMethodInfoPtr_IsDefined_Public_Virtual_Boolean_Type_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004AAB RID: 19115 RVA: 0x00194550 File Offset: 0x00192750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344122, XrefRangeEnd = 1344125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetObjectData(SerializationInfo info, StreamingContext context)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeModule.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004AAC RID: 19116 RVA: 0x001945D4 File Offset: 0x001927D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344125, XrefRangeEnd = 1344127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeAssembly GetRuntimeAssembly()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeModule.NativeMethodInfoPtr_GetRuntimeAssembly_Internal_RuntimeAssembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeAssembly>(intPtr3) : null;
		}

		// Token: 0x06004AAD RID: 19117 RVA: 0x0019462C File Offset: 0x0019282C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344127, XrefRangeEnd = 1344132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Guid GetModuleVersionId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeModule.NativeMethodInfoPtr_GetModuleVersionId_Internal_Virtual_Guid_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004AAE RID: 19118 RVA: 0x00194688 File Offset: 0x00192888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetGuidInternal(IntPtr module, Il2CppStructArray<byte> guid)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref module;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(guid);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeModule.NativeMethodInfoPtr_GetGuidInternal_Private_Static_Void_IntPtr_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004AAF RID: 19119 RVA: 0x001946E8 File Offset: 0x001928E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1344132, XrefRangeEnd = 1344136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeModule()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeModule.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004AB0 RID: 19120 RVA: 0x00194734 File Offset: 0x00192934
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeModule()
		{
			Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "RuntimeModule");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr);
			RuntimeModule.NativeFieldInfoPtr__impl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, "_impl");
			RuntimeModule.NativeFieldInfoPtr_assembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, "assembly");
			RuntimeModule.NativeFieldInfoPtr_fqname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, "fqname");
			RuntimeModule.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, "name");
			RuntimeModule.NativeFieldInfoPtr_scopename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, "scopename");
			RuntimeModule.NativeFieldInfoPtr_is_resource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, "is_resource");
			RuntimeModule.NativeFieldInfoPtr_token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, "token");
			RuntimeModule.NativeMethodInfoPtr_get_Assembly_Public_Virtual_get_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673303);
			RuntimeModule.NativeMethodInfoPtr_get_ScopeName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673304);
			RuntimeModule.NativeMethodInfoPtr_get_ModuleVersionId_Public_Virtual_get_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673305);
			RuntimeModule.NativeMethodInfoPtr_IsResource_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673306);
			RuntimeModule.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673307);
			RuntimeModule.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673308);
			RuntimeModule.NativeMethodInfoPtr_IsDefined_Public_Virtual_Boolean_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673309);
			RuntimeModule.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673310);
			RuntimeModule.NativeMethodInfoPtr_GetRuntimeAssembly_Internal_RuntimeAssembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673311);
			RuntimeModule.NativeMethodInfoPtr_GetModuleVersionId_Internal_Virtual_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673312);
			RuntimeModule.NativeMethodInfoPtr_GetGuidInternal_Private_Static_Void_IntPtr_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673313);
			RuntimeModule.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeModule>.NativeClassPtr, 100673314);
		}

		// Token: 0x06004AB1 RID: 19121 RVA: 0x001948E0 File Offset: 0x00192AE0
		public RuntimeModule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06004AB2 RID: 19122 RVA: 0x001948EC File Offset: 0x00192AEC
		// (set) Token: 0x06004AB3 RID: 19123 RVA: 0x00194914 File Offset: 0x00192B14
		public unsafe IntPtr _impl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr__impl);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr__impl)) = value;
			}
		}

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x06004AB4 RID: 19124 RVA: 0x00194938 File Offset: 0x00192B38
		// (set) Token: 0x06004AB5 RID: 19125 RVA: 0x0019496C File Offset: 0x00192B6C
		public unsafe Assembly assembly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_assembly);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_assembly), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x06004AB6 RID: 19126 RVA: 0x00194994 File Offset: 0x00192B94
		// (set) Token: 0x06004AB7 RID: 19127 RVA: 0x001949BD File Offset: 0x00192BBD
		public unsafe string fqname
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_fqname);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_fqname), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x06004AB8 RID: 19128 RVA: 0x001949E4 File Offset: 0x00192BE4
		// (set) Token: 0x06004AB9 RID: 19129 RVA: 0x00194A0D File Offset: 0x00192C0D
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06004ABA RID: 19130 RVA: 0x00194A34 File Offset: 0x00192C34
		// (set) Token: 0x06004ABB RID: 19131 RVA: 0x00194A5D File Offset: 0x00192C5D
		public unsafe string scopename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_scopename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_scopename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06004ABC RID: 19132 RVA: 0x00194A84 File Offset: 0x00192C84
		// (set) Token: 0x06004ABD RID: 19133 RVA: 0x00194AAC File Offset: 0x00192CAC
		public unsafe bool is_resource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_is_resource);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_is_resource)) = value;
			}
		}

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06004ABE RID: 19134 RVA: 0x00194AD0 File Offset: 0x00192CD0
		// (set) Token: 0x06004ABF RID: 19135 RVA: 0x00194AF8 File Offset: 0x00192CF8
		public unsafe int token
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_token);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeModule.NativeFieldInfoPtr_token)) = value;
			}
		}

		// Token: 0x04003EBF RID: 16063
		private static readonly IntPtr NativeFieldInfoPtr__impl;

		// Token: 0x04003EC0 RID: 16064
		private static readonly IntPtr NativeFieldInfoPtr_assembly;

		// Token: 0x04003EC1 RID: 16065
		private static readonly IntPtr NativeFieldInfoPtr_fqname;

		// Token: 0x04003EC2 RID: 16066
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04003EC3 RID: 16067
		private static readonly IntPtr NativeFieldInfoPtr_scopename;

		// Token: 0x04003EC4 RID: 16068
		private static readonly IntPtr NativeFieldInfoPtr_is_resource;

		// Token: 0x04003EC5 RID: 16069
		private static readonly IntPtr NativeFieldInfoPtr_token;

		// Token: 0x04003EC6 RID: 16070
		private static readonly IntPtr NativeMethodInfoPtr_get_Assembly_Public_Virtual_get_Assembly_0;

		// Token: 0x04003EC7 RID: 16071
		private static readonly IntPtr NativeMethodInfoPtr_get_ScopeName_Public_Virtual_get_String_0;

		// Token: 0x04003EC8 RID: 16072
		private static readonly IntPtr NativeMethodInfoPtr_get_ModuleVersionId_Public_Virtual_get_Guid_0;

		// Token: 0x04003EC9 RID: 16073
		private static readonly IntPtr NativeMethodInfoPtr_IsResource_Public_Virtual_Boolean_0;

		// Token: 0x04003ECA RID: 16074
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Boolean_0;

		// Token: 0x04003ECB RID: 16075
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Type_Boolean_0;

		// Token: 0x04003ECC RID: 16076
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Virtual_Boolean_Type_Boolean_0;

		// Token: 0x04003ECD RID: 16077
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003ECE RID: 16078
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeAssembly_Internal_RuntimeAssembly_0;

		// Token: 0x04003ECF RID: 16079
		private static readonly IntPtr NativeMethodInfoPtr_GetModuleVersionId_Internal_Virtual_Guid_0;

		// Token: 0x04003ED0 RID: 16080
		private static readonly IntPtr NativeMethodInfoPtr_GetGuidInternal_Private_Static_Void_IntPtr_Il2CppStructArray_1_Byte_0;

		// Token: 0x04003ED1 RID: 16081
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
