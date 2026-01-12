using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono;
using Il2CppSystem.Configuration.Assemblies;
using Il2CppSystem.Globalization;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Reflection
{
	// Token: 0x0200062A RID: 1578
	[Serializable]
	public sealed class AssemblyName : Object
	{
		// Token: 0x0600490E RID: 18702 RVA: 0x0018AFB0 File Offset: 0x001891B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342841, XrefRangeEnd = 1342842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyName()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600490F RID: 18703 RVA: 0x0018AFFC File Offset: 0x001891FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342842, XrefRangeEnd = 1342843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseAssemblyName(IntPtr name, out MonoAssemblyName aname, out bool is_version_definited, out bool is_token_defined)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &aname;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &is_version_definited;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &is_token_defined;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_ParseAssemblyName_Private_Static_Boolean_IntPtr_byref_MonoAssemblyName_byref_Boolean_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004910 RID: 18704 RVA: 0x0018B08C File Offset: 0x0018928C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1342853, RefRangeEnd = 1342864, XrefRangeStart = 1342843, XrefRangeEnd = 1342853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyName(string assemblyName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(assemblyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004911 RID: 18705 RVA: 0x0018B0F0 File Offset: 0x001892F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342864, XrefRangeEnd = 1342957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyName(SerializationInfo si, StreamingContext sc)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(si);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06004912 RID: 18706 RVA: 0x0018B170 File Offset: 0x00189370
		public unsafe string Name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06004913 RID: 18707 RVA: 0x0018B1BC File Offset: 0x001893BC
		public unsafe string CodeBase
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_get_CodeBase_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06004914 RID: 18708 RVA: 0x0018B208 File Offset: 0x00189408
		public unsafe CultureInfo CultureInfo
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_get_CultureInfo_Public_get_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06004915 RID: 18709 RVA: 0x0018B260 File Offset: 0x00189460
		public unsafe AssemblyNameFlags Flags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_get_Flags_Public_get_AssemblyNameFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06004916 RID: 18710 RVA: 0x0018B2B0 File Offset: 0x001894B0
		public unsafe string FullName
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1343009, RefRangeEnd = 1343015, XrefRangeStart = 1342957, XrefRangeEnd = 1343009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_get_FullName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x06004917 RID: 18711 RVA: 0x0018B2FC File Offset: 0x001894FC
		// (set) Token: 0x06004918 RID: 18712 RVA: 0x0018B354 File Offset: 0x00189554
		public unsafe Version Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_get_Version_Public_get_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343015, XrefRangeEnd = 1343017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_set_Version_Public_set_Void_Version_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06004919 RID: 18713 RVA: 0x0018B3B0 File Offset: 0x001895B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343017, XrefRangeEnd = 1343019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600491A RID: 18714 RVA: 0x0018B3FC File Offset: 0x001895FC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1343023, RefRangeEnd = 1343033, XrefRangeStart = 1343019, XrefRangeEnd = 1343023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetPublicKeyToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_GetPublicKeyToken_Public_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x0600491B RID: 18715 RVA: 0x0018B454 File Offset: 0x00189654
		public unsafe bool IsPublicKeyValid
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1343034, RefRangeEnd = 1343037, XrefRangeStart = 1343033, XrefRangeEnd = 1343034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_get_IsPublicKeyValid_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600491C RID: 18716 RVA: 0x0018B4A4 File Offset: 0x001896A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343037, XrefRangeEnd = 1343043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> InternalGetPublicKeyToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_InternalGetPublicKeyToken_Private_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600491D RID: 18717 RVA: 0x0018B4FC File Offset: 0x001896FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343043, XrefRangeEnd = 1343044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_public_token(byte* token, byte* pubkey, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(token);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pubkey);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_get_public_token_Private_Static_Void_ptr_Byte_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600491E RID: 18718 RVA: 0x0018B574 File Offset: 0x00189774
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1343049, RefRangeEnd = 1343052, XrefRangeStart = 1343044, XrefRangeEnd = 1343049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ComputePublicKeyToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_ComputePublicKeyToken_Private_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600491F RID: 18719 RVA: 0x0018B5CC File Offset: 0x001897CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1343067, RefRangeEnd = 1343068, XrefRangeStart = 1343052, XrefRangeEnd = 1343067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ReferenceMatchesDefinition(AssemblyName reference, AssemblyName definition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reference);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_ReferenceMatchesDefinition_Public_Static_Boolean_AssemblyName_AssemblyName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004920 RID: 18720 RVA: 0x0018B63C File Offset: 0x0018983C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343068, XrefRangeEnd = 1343116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetObjectData(SerializationInfo info, StreamingContext context)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004921 RID: 18721 RVA: 0x0018B6B4 File Offset: 0x001898B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343116, XrefRangeEnd = 1343127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06004922 RID: 18722 RVA: 0x0018B70C File Offset: 0x0018990C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343127, XrefRangeEnd = 1343129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_OnDeserialization_Public_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004923 RID: 18723 RVA: 0x0018B768 File Offset: 0x00189968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343129, XrefRangeEnd = 1343130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoAssemblyName* GetNativeName(IntPtr assembly_ptr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref assembly_ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_GetNativeName_Private_Static_ptr_MonoAssemblyName_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoAssemblyName*>(intPtr3) : null;
			}
		}

		// Token: 0x06004924 RID: 18724 RVA: 0x0018B7C4 File Offset: 0x001899C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1343161, RefRangeEnd = 1343165, XrefRangeStart = 1343130, XrefRangeEnd = 1343161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FillName(MonoAssemblyName* native, string codeBase, bool addVersion, bool addPublickey, bool defaultToken, bool assemblyRef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(native);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(codeBase);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addVersion;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addPublickey;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultToken;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref assemblyRef;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_FillName_Internal_Void_ptr_MonoAssemblyName_String_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004925 RID: 18725 RVA: 0x0018B884 File Offset: 0x00189A84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343165, XrefRangeEnd = 1343172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AssemblyName Create(Assembly assembly, bool fillCodebase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fillCodebase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyName.NativeMethodInfoPtr_Create_Internal_Static_AssemblyName_Assembly_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssemblyName>(intPtr3) : null;
		}

		// Token: 0x06004926 RID: 18726 RVA: 0x0018B8F8 File Offset: 0x00189AF8
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyName()
		{
			Il2CppClassPointerStore<AssemblyName>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "AssemblyName");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr);
			AssemblyName.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "name");
			AssemblyName.NativeFieldInfoPtr_codebase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "codebase");
			AssemblyName.NativeFieldInfoPtr_major = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "major");
			AssemblyName.NativeFieldInfoPtr_minor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "minor");
			AssemblyName.NativeFieldInfoPtr_build = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "build");
			AssemblyName.NativeFieldInfoPtr_revision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "revision");
			AssemblyName.NativeFieldInfoPtr_cultureinfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "cultureinfo");
			AssemblyName.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "flags");
			AssemblyName.NativeFieldInfoPtr_hashalg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "hashalg");
			AssemblyName.NativeFieldInfoPtr_keypair = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "keypair");
			AssemblyName.NativeFieldInfoPtr_publicKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "publicKey");
			AssemblyName.NativeFieldInfoPtr_keyToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "keyToken");
			AssemblyName.NativeFieldInfoPtr_versioncompat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "versioncompat");
			AssemblyName.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "version");
			AssemblyName.NativeFieldInfoPtr_processor_architecture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "processor_architecture");
			AssemblyName.NativeFieldInfoPtr_contentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, "contentType");
			AssemblyName.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673065);
			AssemblyName.NativeMethodInfoPtr_ParseAssemblyName_Private_Static_Boolean_IntPtr_byref_MonoAssemblyName_byref_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673066);
			AssemblyName.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673067);
			AssemblyName.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673068);
			AssemblyName.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673069);
			AssemblyName.NativeMethodInfoPtr_get_CodeBase_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673070);
			AssemblyName.NativeMethodInfoPtr_get_CultureInfo_Public_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673071);
			AssemblyName.NativeMethodInfoPtr_get_Flags_Public_get_AssemblyNameFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673072);
			AssemblyName.NativeMethodInfoPtr_get_FullName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673073);
			AssemblyName.NativeMethodInfoPtr_get_Version_Public_get_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673074);
			AssemblyName.NativeMethodInfoPtr_set_Version_Public_set_Void_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673075);
			AssemblyName.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673076);
			AssemblyName.NativeMethodInfoPtr_GetPublicKeyToken_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673077);
			AssemblyName.NativeMethodInfoPtr_get_IsPublicKeyValid_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673078);
			AssemblyName.NativeMethodInfoPtr_InternalGetPublicKeyToken_Private_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673079);
			AssemblyName.NativeMethodInfoPtr_get_public_token_Private_Static_Void_ptr_Byte_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673080);
			AssemblyName.NativeMethodInfoPtr_ComputePublicKeyToken_Private_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673081);
			AssemblyName.NativeMethodInfoPtr_ReferenceMatchesDefinition_Public_Static_Boolean_AssemblyName_AssemblyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673082);
			AssemblyName.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673083);
			AssemblyName.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673084);
			AssemblyName.NativeMethodInfoPtr_OnDeserialization_Public_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673085);
			AssemblyName.NativeMethodInfoPtr_GetNativeName_Private_Static_ptr_MonoAssemblyName_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673086);
			AssemblyName.NativeMethodInfoPtr_FillName_Internal_Void_ptr_MonoAssemblyName_String_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673087);
			AssemblyName.NativeMethodInfoPtr_Create_Internal_Static_AssemblyName_Assembly_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyName>.NativeClassPtr, 100673088);
		}

		// Token: 0x06004927 RID: 18727 RVA: 0x0000215C File Offset: 0x0000035C
		public AssemblyName(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06004928 RID: 18728 RVA: 0x0018BC48 File Offset: 0x00189E48
		// (set) Token: 0x06004929 RID: 18729 RVA: 0x0018BC71 File Offset: 0x00189E71
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x0600492A RID: 18730 RVA: 0x0018BC98 File Offset: 0x00189E98
		// (set) Token: 0x0600492B RID: 18731 RVA: 0x0018BCC1 File Offset: 0x00189EC1
		public unsafe string codebase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_codebase);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_codebase), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x0600492C RID: 18732 RVA: 0x0018BCE8 File Offset: 0x00189EE8
		// (set) Token: 0x0600492D RID: 18733 RVA: 0x0018BD10 File Offset: 0x00189F10
		public unsafe int major
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_major);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_major)) = value;
			}
		}

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x0600492E RID: 18734 RVA: 0x0018BD34 File Offset: 0x00189F34
		// (set) Token: 0x0600492F RID: 18735 RVA: 0x0018BD5C File Offset: 0x00189F5C
		public unsafe int minor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_minor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_minor)) = value;
			}
		}

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06004930 RID: 18736 RVA: 0x0018BD80 File Offset: 0x00189F80
		// (set) Token: 0x06004931 RID: 18737 RVA: 0x0018BDA8 File Offset: 0x00189FA8
		public unsafe int build
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_build);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_build)) = value;
			}
		}

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06004932 RID: 18738 RVA: 0x0018BDCC File Offset: 0x00189FCC
		// (set) Token: 0x06004933 RID: 18739 RVA: 0x0018BDF4 File Offset: 0x00189FF4
		public unsafe int revision
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_revision);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_revision)) = value;
			}
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06004934 RID: 18740 RVA: 0x0018BE18 File Offset: 0x0018A018
		// (set) Token: 0x06004935 RID: 18741 RVA: 0x0018BE4C File Offset: 0x0018A04C
		public unsafe CultureInfo cultureinfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_cultureinfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_cultureinfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06004936 RID: 18742 RVA: 0x0018BE74 File Offset: 0x0018A074
		// (set) Token: 0x06004937 RID: 18743 RVA: 0x0018BE9C File Offset: 0x0018A09C
		public unsafe AssemblyNameFlags flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06004938 RID: 18744 RVA: 0x0018BEC0 File Offset: 0x0018A0C0
		// (set) Token: 0x06004939 RID: 18745 RVA: 0x0018BEE8 File Offset: 0x0018A0E8
		public unsafe AssemblyHashAlgorithm hashalg
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_hashalg);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_hashalg)) = value;
			}
		}

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x0600493A RID: 18746 RVA: 0x0018BF0C File Offset: 0x0018A10C
		// (set) Token: 0x0600493B RID: 18747 RVA: 0x0018BF40 File Offset: 0x0018A140
		public unsafe StrongNameKeyPair keypair
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_keypair);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StrongNameKeyPair>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_keypair), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x0600493C RID: 18748 RVA: 0x0018BF68 File Offset: 0x0018A168
		// (set) Token: 0x0600493D RID: 18749 RVA: 0x0018BF9C File Offset: 0x0018A19C
		public unsafe Il2CppStructArray<byte> publicKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_publicKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_publicKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x0600493E RID: 18750 RVA: 0x0018BFC4 File Offset: 0x0018A1C4
		// (set) Token: 0x0600493F RID: 18751 RVA: 0x0018BFF8 File Offset: 0x0018A1F8
		public unsafe Il2CppStructArray<byte> keyToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_keyToken);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_keyToken), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06004940 RID: 18752 RVA: 0x0018C020 File Offset: 0x0018A220
		// (set) Token: 0x06004941 RID: 18753 RVA: 0x0018C048 File Offset: 0x0018A248
		public unsafe AssemblyVersionCompatibility versioncompat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_versioncompat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_versioncompat)) = value;
			}
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06004942 RID: 18754 RVA: 0x0018C06C File Offset: 0x0018A26C
		// (set) Token: 0x06004943 RID: 18755 RVA: 0x0018C0A0 File Offset: 0x0018A2A0
		public unsafe Version version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_version);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Version>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_version), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06004944 RID: 18756 RVA: 0x0018C0C8 File Offset: 0x0018A2C8
		// (set) Token: 0x06004945 RID: 18757 RVA: 0x0018C0F0 File Offset: 0x0018A2F0
		public unsafe ProcessorArchitecture processor_architecture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_processor_architecture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_processor_architecture)) = value;
			}
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06004946 RID: 18758 RVA: 0x0018C114 File Offset: 0x0018A314
		// (set) Token: 0x06004947 RID: 18759 RVA: 0x0018C13C File Offset: 0x0018A33C
		public unsafe AssemblyContentType contentType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_contentType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AssemblyName.NativeFieldInfoPtr_contentType)) = value;
			}
		}

		// Token: 0x04003D8B RID: 15755
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04003D8C RID: 15756
		private static readonly IntPtr NativeFieldInfoPtr_codebase;

		// Token: 0x04003D8D RID: 15757
		private static readonly IntPtr NativeFieldInfoPtr_major;

		// Token: 0x04003D8E RID: 15758
		private static readonly IntPtr NativeFieldInfoPtr_minor;

		// Token: 0x04003D8F RID: 15759
		private static readonly IntPtr NativeFieldInfoPtr_build;

		// Token: 0x04003D90 RID: 15760
		private static readonly IntPtr NativeFieldInfoPtr_revision;

		// Token: 0x04003D91 RID: 15761
		private static readonly IntPtr NativeFieldInfoPtr_cultureinfo;

		// Token: 0x04003D92 RID: 15762
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04003D93 RID: 15763
		private static readonly IntPtr NativeFieldInfoPtr_hashalg;

		// Token: 0x04003D94 RID: 15764
		private static readonly IntPtr NativeFieldInfoPtr_keypair;

		// Token: 0x04003D95 RID: 15765
		private static readonly IntPtr NativeFieldInfoPtr_publicKey;

		// Token: 0x04003D96 RID: 15766
		private static readonly IntPtr NativeFieldInfoPtr_keyToken;

		// Token: 0x04003D97 RID: 15767
		private static readonly IntPtr NativeFieldInfoPtr_versioncompat;

		// Token: 0x04003D98 RID: 15768
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x04003D99 RID: 15769
		private static readonly IntPtr NativeFieldInfoPtr_processor_architecture;

		// Token: 0x04003D9A RID: 15770
		private static readonly IntPtr NativeFieldInfoPtr_contentType;

		// Token: 0x04003D9B RID: 15771
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003D9C RID: 15772
		private static readonly IntPtr NativeMethodInfoPtr_ParseAssemblyName_Private_Static_Boolean_IntPtr_byref_MonoAssemblyName_byref_Boolean_byref_Boolean_0;

		// Token: 0x04003D9D RID: 15773
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04003D9E RID: 15774
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003D9F RID: 15775
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04003DA0 RID: 15776
		private static readonly IntPtr NativeMethodInfoPtr_get_CodeBase_Public_get_String_0;

		// Token: 0x04003DA1 RID: 15777
		private static readonly IntPtr NativeMethodInfoPtr_get_CultureInfo_Public_get_CultureInfo_0;

		// Token: 0x04003DA2 RID: 15778
		private static readonly IntPtr NativeMethodInfoPtr_get_Flags_Public_get_AssemblyNameFlags_0;

		// Token: 0x04003DA3 RID: 15779
		private static readonly IntPtr NativeMethodInfoPtr_get_FullName_Public_get_String_0;

		// Token: 0x04003DA4 RID: 15780
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_get_Version_0;

		// Token: 0x04003DA5 RID: 15781
		private static readonly IntPtr NativeMethodInfoPtr_set_Version_Public_set_Void_Version_0;

		// Token: 0x04003DA6 RID: 15782
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04003DA7 RID: 15783
		private static readonly IntPtr NativeMethodInfoPtr_GetPublicKeyToken_Public_Il2CppStructArray_1_Byte_0;

		// Token: 0x04003DA8 RID: 15784
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPublicKeyValid_Private_get_Boolean_0;

		// Token: 0x04003DA9 RID: 15785
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetPublicKeyToken_Private_Il2CppStructArray_1_Byte_0;

		// Token: 0x04003DAA RID: 15786
		private static readonly IntPtr NativeMethodInfoPtr_get_public_token_Private_Static_Void_ptr_Byte_ptr_Byte_Int32_0;

		// Token: 0x04003DAB RID: 15787
		private static readonly IntPtr NativeMethodInfoPtr_ComputePublicKeyToken_Private_Il2CppStructArray_1_Byte_0;

		// Token: 0x04003DAC RID: 15788
		private static readonly IntPtr NativeMethodInfoPtr_ReferenceMatchesDefinition_Public_Static_Boolean_AssemblyName_AssemblyName_0;

		// Token: 0x04003DAD RID: 15789
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003DAE RID: 15790
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

		// Token: 0x04003DAF RID: 15791
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialization_Public_Virtual_Final_New_Void_Object_0;

		// Token: 0x04003DB0 RID: 15792
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeName_Private_Static_ptr_MonoAssemblyName_IntPtr_0;

		// Token: 0x04003DB1 RID: 15793
		private static readonly IntPtr NativeMethodInfoPtr_FillName_Internal_Void_ptr_MonoAssemblyName_String_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04003DB2 RID: 15794
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_AssemblyName_Assembly_Boolean_0;
	}
}
