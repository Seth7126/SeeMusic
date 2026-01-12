using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Security.Policy;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000630 RID: 1584
	[Serializable]
	public class RuntimeAssembly : Assembly
	{
		// Token: 0x0600498B RID: 18827 RVA: 0x0018D4A4 File Offset: 0x0018B6A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343434, XrefRangeEnd = 1343441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeAssembly()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAssembly.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600498C RID: 18828 RVA: 0x0018D4F0 File Offset: 0x0018B6F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343441, XrefRangeEnd = 1343442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600498D RID: 18829 RVA: 0x0018D574 File Offset: 0x0018B774
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1343445, RefRangeEnd = 1343446, XrefRangeStart = 1343442, XrefRangeEnd = 1343445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeAssembly LoadWithPartialNameInternal(string partialName, Evidence securityEvidence, ref StackCrawlMark stackMark)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(partialName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(securityEvidence);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackMark;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAssembly.NativeMethodInfoPtr_LoadWithPartialNameInternal_Internal_Static_RuntimeAssembly_String_Evidence_byref_StackCrawlMark_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeAssembly>(intPtr3) : null;
		}

		// Token: 0x0600498E RID: 18830 RVA: 0x0018D600 File Offset: 0x0018B800
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1343449, RefRangeEnd = 1343450, XrefRangeStart = 1343446, XrefRangeEnd = 1343449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeAssembly LoadWithPartialNameInternal(AssemblyName an, Evidence securityEvidence, ref StackCrawlMark stackMark)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(an);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(securityEvidence);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackMark;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAssembly.NativeMethodInfoPtr_LoadWithPartialNameInternal_Internal_Static_RuntimeAssembly_AssemblyName_Evidence_byref_StackCrawlMark_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeAssembly>(intPtr3) : null;
		}

		// Token: 0x0600498F RID: 18831 RVA: 0x0018D68C File Offset: 0x0018B88C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343450, XrefRangeEnd = 1343456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override AssemblyName GetName(bool copiedName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref copiedName;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_GetName_Public_Virtual_AssemblyName_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssemblyName>(intPtr3) : null;
			}
		}

		// Token: 0x06004990 RID: 18832 RVA: 0x0018D700 File Offset: 0x0018B900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343456, XrefRangeEnd = 1343471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Type GetType(string name, bool throwOnError, bool ignoreCase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwOnError;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_GetType_Public_Virtual_Type_String_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06004991 RID: 18833 RVA: 0x0018D7A0 File Offset: 0x0018B9A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343471, XrefRangeEnd = 1343473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Module GetModule(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_GetModule_Public_Virtual_Module_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Module>(intPtr3) : null;
			}
		}

		// Token: 0x06004992 RID: 18834 RVA: 0x0018D818 File Offset: 0x0018BA18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343473, XrefRangeEnd = 1343474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppReferenceArray<AssemblyName> GetReferencedAssemblies()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_GetReferencedAssemblies_Public_Virtual_Il2CppReferenceArray_1_AssemblyName_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AssemblyName>>(intPtr3) : null;
		}

		// Token: 0x06004993 RID: 18835 RVA: 0x0018D87C File Offset: 0x0018BA7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343474, XrefRangeEnd = 1343487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppReferenceArray<Module> GetModules(bool getResourceModules)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref getResourceModules;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_GetModules_Public_Virtual_Il2CppReferenceArray_1_Module_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Module>>(intPtr3) : null;
			}
		}

		// Token: 0x06004994 RID: 18836 RVA: 0x0018D8F0 File Offset: 0x0018BAF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1343491, RefRangeEnd = 1343492, XrefRangeStart = 1343487, XrefRangeEnd = 1343491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetAotId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAssembly.NativeMethodInfoPtr_GetAotId_Internal_Static_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06004995 RID: 18837 RVA: 0x0018D938 File Offset: 0x0018BB38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343492, XrefRangeEnd = 1343493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string get_code_base(Assembly a, bool escaped)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref escaped;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAssembly.NativeMethodInfoPtr_get_code_base_Private_Static_String_Assembly_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004996 RID: 18838 RVA: 0x0018D9A0 File Offset: 0x0018BBA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343493, XrefRangeEnd = 1343494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string get_location()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAssembly.NativeMethodInfoPtr_get_location_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004997 RID: 18839 RVA: 0x0018D9EC File Offset: 0x0018BBEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343494, XrefRangeEnd = 1343495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string get_fullname(Assembly a)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAssembly.NativeMethodInfoPtr_get_fullname_Internal_Static_String_Assembly_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004998 RID: 18840 RVA: 0x0018DA40 File Offset: 0x0018BC40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetAotIdInternal(Il2CppStructArray<byte> aotid)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(aotid);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAssembly.NativeMethodInfoPtr_GetAotIdInternal_Internal_Static_Boolean_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004999 RID: 18841 RVA: 0x0018DA98 File Offset: 0x0018BC98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetCodeBase(Assembly a, bool escaped)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref escaped;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeAssembly.NativeMethodInfoPtr_GetCodeBase_Internal_Static_String_Assembly_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x0600499A RID: 18842 RVA: 0x0018DB00 File Offset: 0x0018BD00
		public unsafe override string CodeBase
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343495, XrefRangeEnd = 1343496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_get_CodeBase_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x0600499B RID: 18843 RVA: 0x0018DB58 File Offset: 0x0018BD58
		public unsafe override string FullName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_get_FullName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x0600499C RID: 18844 RVA: 0x0018DBB0 File Offset: 0x0018BDB0
		public unsafe override IntPtr MonoAssembly
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_get_MonoAssembly_Internal_Virtual_get_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x0600499D RID: 18845 RVA: 0x0018DC0C File Offset: 0x0018BE0C
		public unsafe override string Location
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343496, XrefRangeEnd = 1343499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_get_Location_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600499E RID: 18846 RVA: 0x0018DC64 File Offset: 0x0018BE64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1343500, RefRangeEnd = 1343501, XrefRangeStart = 1343499, XrefRangeEnd = 1343500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr GetManifestResourceInternal(string name, out int size, out Module module)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &size;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RuntimeAssembly.NativeMethodInfoPtr_GetManifestResourceInternal_Internal_IntPtr_String_byref_Int32_byref_Module_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			module = ((intPtr4 == 0) ? null : new Module(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600499F RID: 18847 RVA: 0x0018DD10 File Offset: 0x0018BF10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343501, XrefRangeEnd = 1343505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_IsDefined_Public_Virtual_Boolean_Type_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060049A0 RID: 18848 RVA: 0x0018DD98 File Offset: 0x0018BF98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343505, XrefRangeEnd = 1343509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppReferenceArray<Object> GetCustomAttributes(bool inherit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inherit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060049A1 RID: 18849 RVA: 0x0018DE0C File Offset: 0x0018C00C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343509, XrefRangeEnd = 1343513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Type_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x060049A2 RID: 18850 RVA: 0x0018DE98 File Offset: 0x0018C098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343513, XrefRangeEnd = 1343514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppReferenceArray<Module> GetModulesInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_GetModulesInternal_Internal_Virtual_Il2CppReferenceArray_1_Module_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Module>>(intPtr3) : null;
		}

		// Token: 0x060049A3 RID: 18851 RVA: 0x0018DEFC File Offset: 0x0018C0FC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 520955, RefRangeEnd = 520966, XrefRangeStart = 520955, XrefRangeEnd = 520966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060049A4 RID: 18852 RVA: 0x0018DF58 File Offset: 0x0018C158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343514, XrefRangeEnd = 1343517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060049A5 RID: 18853 RVA: 0x0018DFCC File Offset: 0x0018C1CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343517, XrefRangeEnd = 1343518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimeAssembly.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060049A6 RID: 18854 RVA: 0x0018E024 File Offset: 0x0018C224
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeAssembly()
		{
			Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "RuntimeAssembly");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr);
			RuntimeAssembly.NativeFieldInfoPtr__mono_assembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, "_mono_assembly");
			RuntimeAssembly.NativeFieldInfoPtr__evidence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, "_evidence");
			RuntimeAssembly.NativeFieldInfoPtr_resolve_event_holder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, "resolve_event_holder");
			RuntimeAssembly.NativeFieldInfoPtr__minimum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, "_minimum");
			RuntimeAssembly.NativeFieldInfoPtr__optional = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, "_optional");
			RuntimeAssembly.NativeFieldInfoPtr__refuse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, "_refuse");
			RuntimeAssembly.NativeFieldInfoPtr__granted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, "_granted");
			RuntimeAssembly.NativeFieldInfoPtr__denied = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, "_denied");
			RuntimeAssembly.NativeFieldInfoPtr_fromByteArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, "fromByteArray");
			RuntimeAssembly.NativeFieldInfoPtr_assemblyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, "assemblyName");
			RuntimeAssembly.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673113);
			RuntimeAssembly.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673114);
			RuntimeAssembly.NativeMethodInfoPtr_LoadWithPartialNameInternal_Internal_Static_RuntimeAssembly_String_Evidence_byref_StackCrawlMark_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673115);
			RuntimeAssembly.NativeMethodInfoPtr_LoadWithPartialNameInternal_Internal_Static_RuntimeAssembly_AssemblyName_Evidence_byref_StackCrawlMark_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673116);
			RuntimeAssembly.NativeMethodInfoPtr_GetName_Public_Virtual_AssemblyName_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673117);
			RuntimeAssembly.NativeMethodInfoPtr_GetType_Public_Virtual_Type_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673118);
			RuntimeAssembly.NativeMethodInfoPtr_GetModule_Public_Virtual_Module_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673119);
			RuntimeAssembly.NativeMethodInfoPtr_GetReferencedAssemblies_Public_Virtual_Il2CppReferenceArray_1_AssemblyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673120);
			RuntimeAssembly.NativeMethodInfoPtr_GetModules_Public_Virtual_Il2CppReferenceArray_1_Module_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673121);
			RuntimeAssembly.NativeMethodInfoPtr_GetAotId_Internal_Static_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673122);
			RuntimeAssembly.NativeMethodInfoPtr_get_code_base_Private_Static_String_Assembly_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673123);
			RuntimeAssembly.NativeMethodInfoPtr_get_location_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673124);
			RuntimeAssembly.NativeMethodInfoPtr_get_fullname_Internal_Static_String_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673125);
			RuntimeAssembly.NativeMethodInfoPtr_GetAotIdInternal_Internal_Static_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673126);
			RuntimeAssembly.NativeMethodInfoPtr_GetCodeBase_Internal_Static_String_Assembly_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673127);
			RuntimeAssembly.NativeMethodInfoPtr_get_CodeBase_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673128);
			RuntimeAssembly.NativeMethodInfoPtr_get_FullName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673129);
			RuntimeAssembly.NativeMethodInfoPtr_get_MonoAssembly_Internal_Virtual_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673130);
			RuntimeAssembly.NativeMethodInfoPtr_get_Location_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673131);
			RuntimeAssembly.NativeMethodInfoPtr_GetManifestResourceInternal_Internal_IntPtr_String_byref_Int32_byref_Module_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673132);
			RuntimeAssembly.NativeMethodInfoPtr_IsDefined_Public_Virtual_Boolean_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673133);
			RuntimeAssembly.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673134);
			RuntimeAssembly.NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673135);
			RuntimeAssembly.NativeMethodInfoPtr_GetModulesInternal_Internal_Virtual_Il2CppReferenceArray_1_Module_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673136);
			RuntimeAssembly.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673137);
			RuntimeAssembly.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673138);
			RuntimeAssembly.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeAssembly>.NativeClassPtr, 100673139);
		}

		// Token: 0x060049A7 RID: 18855 RVA: 0x0018E338 File Offset: 0x0018C538
		public RuntimeAssembly(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x060049A8 RID: 18856 RVA: 0x0018E344 File Offset: 0x0018C544
		// (set) Token: 0x060049A9 RID: 18857 RVA: 0x0018E36C File Offset: 0x0018C56C
		public unsafe IntPtr _mono_assembly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__mono_assembly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__mono_assembly)) = value;
			}
		}

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x060049AA RID: 18858 RVA: 0x0018E390 File Offset: 0x0018C590
		// (set) Token: 0x060049AB RID: 18859 RVA: 0x0018E3C4 File Offset: 0x0018C5C4
		public unsafe Object _evidence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__evidence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__evidence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x060049AC RID: 18860 RVA: 0x0018E3EC File Offset: 0x0018C5EC
		// (set) Token: 0x060049AD RID: 18861 RVA: 0x0018E420 File Offset: 0x0018C620
		public unsafe Assembly.ResolveEventHolder resolve_event_holder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr_resolve_event_holder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly.ResolveEventHolder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr_resolve_event_holder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x060049AE RID: 18862 RVA: 0x0018E448 File Offset: 0x0018C648
		// (set) Token: 0x060049AF RID: 18863 RVA: 0x0018E47C File Offset: 0x0018C67C
		public unsafe Object _minimum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__minimum);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__minimum), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x060049B0 RID: 18864 RVA: 0x0018E4A4 File Offset: 0x0018C6A4
		// (set) Token: 0x060049B1 RID: 18865 RVA: 0x0018E4D8 File Offset: 0x0018C6D8
		public unsafe Object _optional
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__optional);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__optional), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x060049B2 RID: 18866 RVA: 0x0018E500 File Offset: 0x0018C700
		// (set) Token: 0x060049B3 RID: 18867 RVA: 0x0018E534 File Offset: 0x0018C734
		public unsafe Object _refuse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__refuse);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__refuse), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x060049B4 RID: 18868 RVA: 0x0018E55C File Offset: 0x0018C75C
		// (set) Token: 0x060049B5 RID: 18869 RVA: 0x0018E590 File Offset: 0x0018C790
		public unsafe Object _granted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__granted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__granted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x060049B6 RID: 18870 RVA: 0x0018E5B8 File Offset: 0x0018C7B8
		// (set) Token: 0x060049B7 RID: 18871 RVA: 0x0018E5EC File Offset: 0x0018C7EC
		public unsafe Object _denied
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__denied);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr__denied), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x060049B8 RID: 18872 RVA: 0x0018E614 File Offset: 0x0018C814
		// (set) Token: 0x060049B9 RID: 18873 RVA: 0x0018E63C File Offset: 0x0018C83C
		public unsafe bool fromByteArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr_fromByteArray);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr_fromByteArray)) = value;
			}
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x060049BA RID: 18874 RVA: 0x0018E660 File Offset: 0x0018C860
		// (set) Token: 0x060049BB RID: 18875 RVA: 0x0018E689 File Offset: 0x0018C889
		public unsafe string assemblyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr_assemblyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeAssembly.NativeFieldInfoPtr_assemblyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003DDD RID: 15837
		private static readonly IntPtr NativeFieldInfoPtr__mono_assembly;

		// Token: 0x04003DDE RID: 15838
		private static readonly IntPtr NativeFieldInfoPtr__evidence;

		// Token: 0x04003DDF RID: 15839
		private static readonly IntPtr NativeFieldInfoPtr_resolve_event_holder;

		// Token: 0x04003DE0 RID: 15840
		private static readonly IntPtr NativeFieldInfoPtr__minimum;

		// Token: 0x04003DE1 RID: 15841
		private static readonly IntPtr NativeFieldInfoPtr__optional;

		// Token: 0x04003DE2 RID: 15842
		private static readonly IntPtr NativeFieldInfoPtr__refuse;

		// Token: 0x04003DE3 RID: 15843
		private static readonly IntPtr NativeFieldInfoPtr__granted;

		// Token: 0x04003DE4 RID: 15844
		private static readonly IntPtr NativeFieldInfoPtr__denied;

		// Token: 0x04003DE5 RID: 15845
		private static readonly IntPtr NativeFieldInfoPtr_fromByteArray;

		// Token: 0x04003DE6 RID: 15846
		private static readonly IntPtr NativeFieldInfoPtr_assemblyName;

		// Token: 0x04003DE7 RID: 15847
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04003DE8 RID: 15848
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003DE9 RID: 15849
		private static readonly IntPtr NativeMethodInfoPtr_LoadWithPartialNameInternal_Internal_Static_RuntimeAssembly_String_Evidence_byref_StackCrawlMark_0;

		// Token: 0x04003DEA RID: 15850
		private static readonly IntPtr NativeMethodInfoPtr_LoadWithPartialNameInternal_Internal_Static_RuntimeAssembly_AssemblyName_Evidence_byref_StackCrawlMark_0;

		// Token: 0x04003DEB RID: 15851
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_AssemblyName_Boolean_0;

		// Token: 0x04003DEC RID: 15852
		private static readonly IntPtr NativeMethodInfoPtr_GetType_Public_Virtual_Type_String_Boolean_Boolean_0;

		// Token: 0x04003DED RID: 15853
		private static readonly IntPtr NativeMethodInfoPtr_GetModule_Public_Virtual_Module_String_0;

		// Token: 0x04003DEE RID: 15854
		private static readonly IntPtr NativeMethodInfoPtr_GetReferencedAssemblies_Public_Virtual_Il2CppReferenceArray_1_AssemblyName_0;

		// Token: 0x04003DEF RID: 15855
		private static readonly IntPtr NativeMethodInfoPtr_GetModules_Public_Virtual_Il2CppReferenceArray_1_Module_Boolean_0;

		// Token: 0x04003DF0 RID: 15856
		private static readonly IntPtr NativeMethodInfoPtr_GetAotId_Internal_Static_Il2CppStructArray_1_Byte_0;

		// Token: 0x04003DF1 RID: 15857
		private static readonly IntPtr NativeMethodInfoPtr_get_code_base_Private_Static_String_Assembly_Boolean_0;

		// Token: 0x04003DF2 RID: 15858
		private static readonly IntPtr NativeMethodInfoPtr_get_location_Private_String_0;

		// Token: 0x04003DF3 RID: 15859
		private static readonly IntPtr NativeMethodInfoPtr_get_fullname_Internal_Static_String_Assembly_0;

		// Token: 0x04003DF4 RID: 15860
		private static readonly IntPtr NativeMethodInfoPtr_GetAotIdInternal_Internal_Static_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04003DF5 RID: 15861
		private static readonly IntPtr NativeMethodInfoPtr_GetCodeBase_Internal_Static_String_Assembly_Boolean_0;

		// Token: 0x04003DF6 RID: 15862
		private static readonly IntPtr NativeMethodInfoPtr_get_CodeBase_Public_Virtual_get_String_0;

		// Token: 0x04003DF7 RID: 15863
		private static readonly IntPtr NativeMethodInfoPtr_get_FullName_Public_Virtual_get_String_0;

		// Token: 0x04003DF8 RID: 15864
		private static readonly IntPtr NativeMethodInfoPtr_get_MonoAssembly_Internal_Virtual_get_IntPtr_0;

		// Token: 0x04003DF9 RID: 15865
		private static readonly IntPtr NativeMethodInfoPtr_get_Location_Public_Virtual_get_String_0;

		// Token: 0x04003DFA RID: 15866
		private static readonly IntPtr NativeMethodInfoPtr_GetManifestResourceInternal_Internal_IntPtr_String_byref_Int32_byref_Module_0;

		// Token: 0x04003DFB RID: 15867
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Virtual_Boolean_Type_Boolean_0;

		// Token: 0x04003DFC RID: 15868
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Boolean_0;

		// Token: 0x04003DFD RID: 15869
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Virtual_Il2CppReferenceArray_1_Object_Type_Boolean_0;

		// Token: 0x04003DFE RID: 15870
		private static readonly IntPtr NativeMethodInfoPtr_GetModulesInternal_Internal_Virtual_Il2CppReferenceArray_1_Module_0;

		// Token: 0x04003DFF RID: 15871
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04003E00 RID: 15872
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04003E01 RID: 15873
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
