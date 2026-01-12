using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Security.Cryptography;

namespace Il2CppMono.Security.Cryptography
{
	// Token: 0x02000066 RID: 102
	public class KeyPairPersistence : Object
	{
		// Token: 0x06000349 RID: 841 RVA: 0x0001380C File Offset: 0x00011A0C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1189599, RefRangeEnd = 1189604, XrefRangeStart = 1189583, XrefRangeEnd = 1189599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyPairPersistence(CspParameters parameters)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr__ctor_Public_Void_CspParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00013870 File Offset: 0x00011A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189604, XrefRangeEnd = 1189620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyPairPersistence(CspParameters parameters, string keyPair)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(keyPair);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr__ctor_Public_Void_CspParameters_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600034B RID: 843 RVA: 0x000138EC File Offset: 0x00011AEC
		public unsafe string Filename
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1189650, RefRangeEnd = 1189655, XrefRangeStart = 1189620, XrefRangeEnd = 1189650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_get_Filename_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00013938 File Offset: 0x00011B38
		// (set) Token: 0x0600034D RID: 845 RVA: 0x00013984 File Offset: 0x00011B84
		public unsafe string KeyValue
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_get_KeyValue_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1189656, RefRangeEnd = 1189658, XrefRangeStart = 1189655, XrefRangeEnd = 1189656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_set_KeyValue_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000139E0 File Offset: 0x00011BE0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1189680, RefRangeEnd = 1189683, XrefRangeStart = 1189658, XrefRangeEnd = 1189680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Load()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_Load_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00013A30 File Offset: 0x00011C30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1189702, RefRangeEnd = 1189704, XrefRangeStart = 1189683, XrefRangeEnd = 1189702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Save()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_Save_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00013A74 File Offset: 0x00011C74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1189706, RefRangeEnd = 1189708, XrefRangeStart = 1189704, XrefRangeEnd = 1189706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_Remove_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00013AB8 File Offset: 0x00011CB8
		public unsafe static string UserPath
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1189766, RefRangeEnd = 1189767, XrefRangeStart = 1189708, XrefRangeEnd = 1189766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_get_UserPath_Private_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00013AF4 File Offset: 0x00011CF4
		public unsafe static string MachinePath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189767, XrefRangeEnd = 1189825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_get_MachinePath_Private_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00013B30 File Offset: 0x00011D30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool _CanSecure(char* root)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr__CanSecure_Internal_Static_Boolean_ptr_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00013B88 File Offset: 0x00011D88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool _ProtectUser(char* path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr__ProtectUser_Internal_Static_Boolean_ptr_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00013BE0 File Offset: 0x00011DE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool _ProtectMachine(char* path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr__ProtectMachine_Internal_Static_Boolean_ptr_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00013C38 File Offset: 0x00011E38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool _IsUserProtected(char* path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr__IsUserProtected_Internal_Static_Boolean_ptr_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00013C90 File Offset: 0x00011E90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool _IsMachineProtected(char* path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr__IsMachineProtected_Internal_Static_Boolean_ptr_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00013CE8 File Offset: 0x00011EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189825, XrefRangeEnd = 1189831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanSecure(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_CanSecure_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00013D40 File Offset: 0x00011F40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1189840, RefRangeEnd = 1189842, XrefRangeStart = 1189831, XrefRangeEnd = 1189840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProtectUser(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_ProtectUser_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00013D98 File Offset: 0x00011F98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1189851, RefRangeEnd = 1189852, XrefRangeStart = 1189842, XrefRangeEnd = 1189851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProtectMachine(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_ProtectMachine_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00013DF0 File Offset: 0x00011FF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1189861, RefRangeEnd = 1189863, XrefRangeStart = 1189852, XrefRangeEnd = 1189861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsUserProtected(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_IsUserProtected_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00013E48 File Offset: 0x00012048
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1189872, RefRangeEnd = 1189874, XrefRangeStart = 1189863, XrefRangeEnd = 1189872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMachineProtected(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_IsMachineProtected_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00013EA0 File Offset: 0x000120A0
		public unsafe bool CanChange
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 588952, RefRangeEnd = 588955, XrefRangeStart = 588952, XrefRangeEnd = 588955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_get_CanChange_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00013EF0 File Offset: 0x000120F0
		public unsafe bool UseDefaultKeyContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_get_UseDefaultKeyContainer_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00013F40 File Offset: 0x00012140
		public unsafe bool UseMachineKeyStore
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_get_UseMachineKeyStore_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00013F90 File Offset: 0x00012190
		public unsafe string ContainerName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1189881, RefRangeEnd = 1189883, XrefRangeStart = 1189874, XrefRangeEnd = 1189881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_get_ContainerName_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00013FDC File Offset: 0x000121DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189883, XrefRangeEnd = 1189888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CspParameters Copy(CspParameters p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_Copy_Private_CspParameters_CspParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CspParameters>(intPtr3) : null;
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0001404C File Offset: 0x0001224C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1189888, XrefRangeEnd = 1189900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FromXml(string xml)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xml);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_FromXml_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000140A8 File Offset: 0x000122A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1189934, RefRangeEnd = 1189935, XrefRangeStart = 1189900, XrefRangeEnd = 1189934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToXml()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyPairPersistence.NativeMethodInfoPtr_ToXml_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000140F4 File Offset: 0x000122F4
		// Note: this type is marked as 'beforefieldinit'.
		static KeyPairPersistence()
		{
			Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Security.Cryptography", "KeyPairPersistence");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr);
			KeyPairPersistence.NativeFieldInfoPtr__userPathExists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, "_userPathExists");
			KeyPairPersistence.NativeFieldInfoPtr__userPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, "_userPath");
			KeyPairPersistence.NativeFieldInfoPtr__machinePathExists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, "_machinePathExists");
			KeyPairPersistence.NativeFieldInfoPtr__machinePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, "_machinePath");
			KeyPairPersistence.NativeFieldInfoPtr__params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, "_params");
			KeyPairPersistence.NativeFieldInfoPtr__keyvalue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, "_keyvalue");
			KeyPairPersistence.NativeFieldInfoPtr__filename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, "_filename");
			KeyPairPersistence.NativeFieldInfoPtr__container = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, "_container");
			KeyPairPersistence.NativeFieldInfoPtr_lockobj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, "lockobj");
			KeyPairPersistence.NativeMethodInfoPtr__ctor_Public_Void_CspParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663646);
			KeyPairPersistence.NativeMethodInfoPtr__ctor_Public_Void_CspParameters_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663647);
			KeyPairPersistence.NativeMethodInfoPtr_get_Filename_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663648);
			KeyPairPersistence.NativeMethodInfoPtr_get_KeyValue_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663649);
			KeyPairPersistence.NativeMethodInfoPtr_set_KeyValue_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663650);
			KeyPairPersistence.NativeMethodInfoPtr_Load_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663651);
			KeyPairPersistence.NativeMethodInfoPtr_Save_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663652);
			KeyPairPersistence.NativeMethodInfoPtr_Remove_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663653);
			KeyPairPersistence.NativeMethodInfoPtr_get_UserPath_Private_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663654);
			KeyPairPersistence.NativeMethodInfoPtr_get_MachinePath_Private_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663655);
			KeyPairPersistence.NativeMethodInfoPtr__CanSecure_Internal_Static_Boolean_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663656);
			KeyPairPersistence.NativeMethodInfoPtr__ProtectUser_Internal_Static_Boolean_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663657);
			KeyPairPersistence.NativeMethodInfoPtr__ProtectMachine_Internal_Static_Boolean_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663658);
			KeyPairPersistence.NativeMethodInfoPtr__IsUserProtected_Internal_Static_Boolean_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663659);
			KeyPairPersistence.NativeMethodInfoPtr__IsMachineProtected_Internal_Static_Boolean_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663660);
			KeyPairPersistence.NativeMethodInfoPtr_CanSecure_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663661);
			KeyPairPersistence.NativeMethodInfoPtr_ProtectUser_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663662);
			KeyPairPersistence.NativeMethodInfoPtr_ProtectMachine_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663663);
			KeyPairPersistence.NativeMethodInfoPtr_IsUserProtected_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663664);
			KeyPairPersistence.NativeMethodInfoPtr_IsMachineProtected_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663665);
			KeyPairPersistence.NativeMethodInfoPtr_get_CanChange_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663666);
			KeyPairPersistence.NativeMethodInfoPtr_get_UseDefaultKeyContainer_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663667);
			KeyPairPersistence.NativeMethodInfoPtr_get_UseMachineKeyStore_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663668);
			KeyPairPersistence.NativeMethodInfoPtr_get_ContainerName_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663669);
			KeyPairPersistence.NativeMethodInfoPtr_Copy_Private_CspParameters_CspParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663670);
			KeyPairPersistence.NativeMethodInfoPtr_FromXml_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663671);
			KeyPairPersistence.NativeMethodInfoPtr_ToXml_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyPairPersistence>.NativeClassPtr, 100663672);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000215C File Offset: 0x0000035C
		public KeyPairPersistence(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000366 RID: 870 RVA: 0x000143F4 File Offset: 0x000125F4
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00014412 File Offset: 0x00012612
		public unsafe static bool _userPathExists
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(KeyPairPersistence.NativeFieldInfoPtr__userPathExists, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KeyPairPersistence.NativeFieldInfoPtr__userPathExists, (void*)(&value));
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00014424 File Offset: 0x00012624
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00014444 File Offset: 0x00012644
		public unsafe static string _userPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KeyPairPersistence.NativeFieldInfoPtr__userPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KeyPairPersistence.NativeFieldInfoPtr__userPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0001445C File Offset: 0x0001265C
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0001447A File Offset: 0x0001267A
		public unsafe static bool _machinePathExists
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(KeyPairPersistence.NativeFieldInfoPtr__machinePathExists, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KeyPairPersistence.NativeFieldInfoPtr__machinePathExists, (void*)(&value));
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0001448C File Offset: 0x0001268C
		// (set) Token: 0x0600036D RID: 877 RVA: 0x000144AC File Offset: 0x000126AC
		public unsafe static string _machinePath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KeyPairPersistence.NativeFieldInfoPtr__machinePath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KeyPairPersistence.NativeFieldInfoPtr__machinePath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600036E RID: 878 RVA: 0x000144C4 File Offset: 0x000126C4
		// (set) Token: 0x0600036F RID: 879 RVA: 0x000144F8 File Offset: 0x000126F8
		public unsafe CspParameters _params
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyPairPersistence.NativeFieldInfoPtr__params);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CspParameters>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyPairPersistence.NativeFieldInfoPtr__params), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00014520 File Offset: 0x00012720
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00014549 File Offset: 0x00012749
		public unsafe string _keyvalue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyPairPersistence.NativeFieldInfoPtr__keyvalue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyPairPersistence.NativeFieldInfoPtr__keyvalue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00014570 File Offset: 0x00012770
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00014599 File Offset: 0x00012799
		public unsafe string _filename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyPairPersistence.NativeFieldInfoPtr__filename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyPairPersistence.NativeFieldInfoPtr__filename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000145C0 File Offset: 0x000127C0
		// (set) Token: 0x06000375 RID: 885 RVA: 0x000145E9 File Offset: 0x000127E9
		public unsafe string _container
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyPairPersistence.NativeFieldInfoPtr__container);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyPairPersistence.NativeFieldInfoPtr__container), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00014610 File Offset: 0x00012810
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0001463B File Offset: 0x0001283B
		public unsafe static Object lockobj
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KeyPairPersistence.NativeFieldInfoPtr_lockobj, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KeyPairPersistence.NativeFieldInfoPtr_lockobj, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeFieldInfoPtr__userPathExists;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeFieldInfoPtr__userPath;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeFieldInfoPtr__machinePathExists;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeFieldInfoPtr__machinePath;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeFieldInfoPtr__params;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeFieldInfoPtr__keyvalue;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeFieldInfoPtr__filename;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeFieldInfoPtr__container;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeFieldInfoPtr_lockobj;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CspParameters_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CspParameters_String_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_get_Filename_Public_get_String_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyValue_Public_get_String_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_set_KeyValue_Public_set_Void_String_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Boolean_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_Save_Public_Void_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_0;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeMethodInfoPtr_get_UserPath_Private_Static_get_String_0;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeMethodInfoPtr_get_MachinePath_Private_Static_get_String_0;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr__CanSecure_Internal_Static_Boolean_ptr_Char_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr__ProtectUser_Internal_Static_Boolean_ptr_Char_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr__ProtectMachine_Internal_Static_Boolean_ptr_Char_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr__IsUserProtected_Internal_Static_Boolean_ptr_Char_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr__IsMachineProtected_Internal_Static_Boolean_ptr_Char_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_CanSecure_Private_Static_Boolean_String_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_ProtectUser_Private_Static_Boolean_String_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr_ProtectMachine_Private_Static_Boolean_String_0;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeMethodInfoPtr_IsUserProtected_Private_Static_Boolean_String_0;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeMethodInfoPtr_IsMachineProtected_Private_Static_Boolean_String_0;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr_get_CanChange_Private_get_Boolean_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr_get_UseDefaultKeyContainer_Private_get_Boolean_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr_get_UseMachineKeyStore_Private_get_Boolean_0;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr_get_ContainerName_Private_get_String_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Private_CspParameters_CspParameters_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_FromXml_Private_Void_String_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_ToXml_Private_String_0;
	}
}
