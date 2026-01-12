using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem;
using Il2CppSystem.Text;

namespace Il2CppMicrosoft.Win32
{
	// Token: 0x0200007C RID: 124
	public sealed class RegistryKey : MarshalByRefObject
	{
		// Token: 0x060004D6 RID: 1238 RVA: 0x0001BD24 File Offset: 0x00019F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1191916, XrefRangeEnd = 1191921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClosePerfDataKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_ClosePerfDataKey_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0001BD68 File Offset: 0x00019F68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1191925, RefRangeEnd = 1191926, XrefRangeStart = 1191921, XrefRangeEnd = 1191925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlushCore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_FlushCore_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001BDAC File Offset: 0x00019FAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1191933, RefRangeEnd = 1191935, XrefRangeStart = 1191926, XrefRangeEnd = 1191933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKey CreateSubKeyInternalCore(string subkey, RegistryKeyPermissionCheck permissionCheck, Object registrySecurityObj, RegistryOptions registryOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(subkey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref permissionCheck;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(registrySecurityObj);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref registryOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_CreateSubKeyInternalCore_Private_RegistryKey_String_RegistryKeyPermissionCheck_Object_RegistryOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0001BE58 File Offset: 0x0001A058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1191935, XrefRangeEnd = 1191955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegistryKey OpenBaseKeyCore(RegistryHive hKeyHive, RegistryView view)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hKeyHive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref view;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_OpenBaseKeyCore_Private_Static_RegistryKey_RegistryHive_RegistryView_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0001BEC4 File Offset: 0x0001A0C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1191978, RefRangeEnd = 1191980, XrefRangeStart = 1191955, XrefRangeEnd = 1191978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKey InternalOpenSubKeyCore(string name, bool writable, bool throwOnPermissionFailure)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwOnPermissionFailure;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_InternalOpenSubKeyCore_Private_RegistryKey_String_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0001BF58 File Offset: 0x0001A158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1191980, XrefRangeEnd = 1191998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKey InternalOpenSubKeyWithoutSecurityChecksCore(string name, bool writable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_InternalOpenSubKeyWithoutSecurityChecksCore_Internal_RegistryKey_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0001BFD8 File Offset: 0x0001A1D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1191998, XrefRangeEnd = 1192002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InternalSubKeyCountCore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_InternalSubKeyCountCore_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0001C028 File Offset: 0x0001A228
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1192034, RefRangeEnd = 1192036, XrefRangeStart = 1192002, XrefRangeEnd = 1192034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray InternalGetSubKeyNamesCore(int subkeys)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref subkeys;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_InternalGetSubKeyNamesCore_Private_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001C090 File Offset: 0x0001A290
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1192109, RefRangeEnd = 1192111, XrefRangeStart = 1192036, XrefRangeEnd = 1192109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object InternalGetValueCore(string name, Object defaultValue, bool doNotExpand)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref doNotExpand;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_InternalGetValueCore_Private_Object_String_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0001C128 File Offset: 0x0001A328
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192162, RefRangeEnd = 1192163, XrefRangeStart = 1192111, XrefRangeEnd = 1192162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValueCore(string name, Object value, RegistryValueKind valueKind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueKind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_SetValueCore_Private_Void_String_Object_RegistryValueKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001C1AC File Offset: 0x0001A3AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1192252, RefRangeEnd = 1192254, XrefRangeStart = 1192163, XrefRangeEnd = 1192252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Win32Error(int errorCode, string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_Win32Error_Private_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001C218 File Offset: 0x0001A418
		[CallerCount(0)]
		public unsafe static int GetRegistryKeyAccess(bool isWritable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isWritable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_GetRegistryKeyAccess_Private_Static_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001C26C File Offset: 0x0001A46C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1192275, RefRangeEnd = 1192280, XrefRangeStart = 1192254, XrefRangeEnd = 1192275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKey(SafeRegistryHandle hkey, bool writable, bool systemkey, bool remoteKey, bool isPerfData, RegistryView view)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hkey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref systemkey;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref remoteKey;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPerfData;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref view;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr__ctor_Private_Void_SafeRegistryHandle_Boolean_Boolean_Boolean_Boolean_RegistryView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001C330 File Offset: 0x0001A530
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1191925, RefRangeEnd = 1191926, XrefRangeStart = 1191925, XrefRangeEnd = 1191926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_Flush_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001C374 File Offset: 0x0001A574
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192281, RefRangeEnd = 1192282, XrefRangeStart = 1192280, XrefRangeEnd = 1192281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001C3B8 File Offset: 0x0001A5B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192300, RefRangeEnd = 1192301, XrefRangeStart = 1192282, XrefRangeEnd = 1192300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001C3FC File Offset: 0x0001A5FC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1192317, RefRangeEnd = 1192321, XrefRangeStart = 1192301, XrefRangeEnd = 1192317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKey CreateSubKey(string subkey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(subkey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_CreateSubKey_Public_RegistryKey_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001C46C File Offset: 0x0001A66C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192321, XrefRangeEnd = 1192336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKey CreateSubKey(string subkey, RegistryKeyPermissionCheck permissionCheck)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(subkey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref permissionCheck;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_CreateSubKey_Public_RegistryKey_String_RegistryKeyPermissionCheck_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001C4EC File Offset: 0x0001A6EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192336, XrefRangeEnd = 1192349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKey CreateSubKeyInternal(string subkey, RegistryKeyPermissionCheck permissionCheck, Object registrySecurityObj, RegistryOptions registryOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(subkey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref permissionCheck;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(registrySecurityObj);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref registryOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_CreateSubKeyInternal_Private_RegistryKey_String_RegistryKeyPermissionCheck_Object_RegistryOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001C598 File Offset: 0x0001A798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192349, XrefRangeEnd = 1192374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegistryKey OpenBaseKey(RegistryHive hKey, RegistryView view)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hKey;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref view;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_OpenBaseKey_Public_Static_RegistryKey_RegistryHive_RegistryView_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001C604 File Offset: 0x0001A804
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1192382, RefRangeEnd = 1192387, XrefRangeStart = 1192374, XrefRangeEnd = 1192382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKey OpenSubKey(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_OpenSubKey_Public_RegistryKey_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001C674 File Offset: 0x0001A874
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1192395, RefRangeEnd = 1192404, XrefRangeStart = 1192387, XrefRangeEnd = 1192395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKey OpenSubKey(string name, bool writable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_OpenSubKey_Public_RegistryKey_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001C6F4 File Offset: 0x0001A8F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1192428, RefRangeEnd = 1192431, XrefRangeStart = 1192404, XrefRangeEnd = 1192428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKey InternalOpenSubKeyWithoutSecurityChecks(string name, bool writable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_InternalOpenSubKeyWithoutSecurityChecks_Internal_RegistryKey_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegistryKey>(intPtr3) : null;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001C774 File Offset: 0x0001A974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192431, XrefRangeEnd = 1192437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InternalSubKeyCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_InternalSubKeyCount_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001C7C4 File Offset: 0x0001A9C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1192456, RefRangeEnd = 1192458, XrefRangeStart = 1192437, XrefRangeEnd = 1192456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetSubKeyNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_GetSubKeyNames_Public_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001C81C File Offset: 0x0001AA1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1192456, RefRangeEnd = 1192458, XrefRangeStart = 1192456, XrefRangeEnd = 1192458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray InternalGetSubKeyNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_InternalGetSubKeyNames_Private_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001C874 File Offset: 0x0001AA74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192461, RefRangeEnd = 1192462, XrefRangeStart = 1192458, XrefRangeEnd = 1192461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetValue(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_GetValue_Public_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001C8E4 File Offset: 0x0001AAE4
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1192463, RefRangeEnd = 1192476, XrefRangeStart = 1192462, XrefRangeEnd = 1192463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetValue(string name, Object defaultValue, RegistryValueOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_GetValue_Public_Object_String_Object_RegistryValueOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001C97C File Offset: 0x0001AB7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192482, RefRangeEnd = 1192483, XrefRangeStart = 1192476, XrefRangeEnd = 1192482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object InternalGetValue(string name, Object defaultValue, bool doNotExpand, bool checkSecurity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref doNotExpand;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkSecurity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_InternalGetValue_Private_Object_String_Object_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001CA28 File Offset: 0x0001AC28
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1192484, RefRangeEnd = 1192487, XrefRangeStart = 1192483, XrefRangeEnd = 1192484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValue(string name, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_SetValue_Public_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001CA9C File Offset: 0x0001AC9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1192545, RefRangeEnd = 1192547, XrefRangeStart = 1192487, XrefRangeEnd = 1192545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValue(string name, Object value, RegistryValueKind valueKind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueKind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_SetValue_Public_Void_String_Object_RegistryValueKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001CB20 File Offset: 0x0001AD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192547, XrefRangeEnd = 1192556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryValueKind CalculateValueKind(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_CalculateValueKind_Private_RegistryValueKind_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001CB88 File Offset: 0x0001AD88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192556, XrefRangeEnd = 1192559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001CBD4 File Offset: 0x0001ADD4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1192579, RefRangeEnd = 1192584, XrefRangeStart = 1192559, XrefRangeEnd = 1192579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FixupName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_FixupName_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001CC28 File Offset: 0x0001AE28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192584, XrefRangeEnd = 1192593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FixupPath(StringBuilder path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_FixupPath_Private_Static_Void_StringBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001CC74 File Offset: 0x0001AE74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192593, XrefRangeEnd = 1192595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureNotDisposed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_EnsureNotDisposed_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001CCB8 File Offset: 0x0001AEB8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1192599, RefRangeEnd = 1192603, XrefRangeStart = 1192595, XrefRangeEnd = 1192599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureWriteable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_EnsureWriteable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0001CCFC File Offset: 0x0001AEFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192603, XrefRangeEnd = 1192604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegistryKeyPermissionCheck GetSubKeyPermissionCheck(bool subkeyWritable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref subkeyWritable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_GetSubKeyPermissionCheck_Private_RegistryKeyPermissionCheck_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0001CD60 File Offset: 0x0001AF60
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1192621, RefRangeEnd = 1192627, XrefRangeStart = 1192604, XrefRangeEnd = 1192621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateKeyName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_ValidateKeyName_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0001CDAC File Offset: 0x0001AFAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192627, XrefRangeEnd = 1192629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateKeyMode(RegistryKeyPermissionCheck mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_ValidateKeyMode_Private_Static_Void_RegistryKeyPermissionCheck_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001CDF4 File Offset: 0x0001AFF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192629, XrefRangeEnd = 1192631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateKeyOptions(RegistryOptions options)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref options;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_ValidateKeyOptions_Private_Static_Void_RegistryOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001CE3C File Offset: 0x0001B03C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192631, XrefRangeEnd = 1192633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateKeyView(RegistryView view)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref view;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_ValidateKeyView_Private_Static_Void_RegistryView_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001CE84 File Offset: 0x0001B084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192633, XrefRangeEnd = 1192634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDirty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_IsDirty_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0001CED4 File Offset: 0x0001B0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192634, XrefRangeEnd = 1192635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSystemKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_IsSystemKey_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001CF24 File Offset: 0x0001B124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192635, XrefRangeEnd = 1192636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsWritable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_IsWritable_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001CF74 File Offset: 0x0001B174
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192637, RefRangeEnd = 1192638, XrefRangeStart = 1192636, XrefRangeEnd = 1192637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPerfDataKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_IsPerfDataKey_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001CFC4 File Offset: 0x0001B1C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192638, XrefRangeEnd = 1192640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDirty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegistryKey.NativeMethodInfoPtr_SetDirty_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001D008 File Offset: 0x0001B208
		// Note: this type is marked as 'beforefieldinit'.
		static RegistryKey()
		{
			Il2CppClassPointerStore<RegistryKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Microsoft.Win32", "RegistryKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr);
			RegistryKey.NativeFieldInfoPtr_HKEY_CLASSES_ROOT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "HKEY_CLASSES_ROOT");
			RegistryKey.NativeFieldInfoPtr_HKEY_CURRENT_USER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "HKEY_CURRENT_USER");
			RegistryKey.NativeFieldInfoPtr_HKEY_LOCAL_MACHINE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "HKEY_LOCAL_MACHINE");
			RegistryKey.NativeFieldInfoPtr_HKEY_USERS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "HKEY_USERS");
			RegistryKey.NativeFieldInfoPtr_HKEY_PERFORMANCE_DATA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "HKEY_PERFORMANCE_DATA");
			RegistryKey.NativeFieldInfoPtr_HKEY_CURRENT_CONFIG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "HKEY_CURRENT_CONFIG");
			RegistryKey.NativeFieldInfoPtr_HKEY_DYN_DATA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "HKEY_DYN_DATA");
			RegistryKey.NativeFieldInfoPtr_s_hkeyNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "s_hkeyNames");
			RegistryKey.NativeFieldInfoPtr__hkey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "_hkey");
			RegistryKey.NativeFieldInfoPtr__keyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "_keyName");
			RegistryKey.NativeFieldInfoPtr__remoteKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "_remoteKey");
			RegistryKey.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "_state");
			RegistryKey.NativeFieldInfoPtr__checkMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "_checkMode");
			RegistryKey.NativeFieldInfoPtr__regView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, "_regView");
			RegistryKey.NativeMethodInfoPtr_ClosePerfDataKey_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663851);
			RegistryKey.NativeMethodInfoPtr_FlushCore_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663852);
			RegistryKey.NativeMethodInfoPtr_CreateSubKeyInternalCore_Private_RegistryKey_String_RegistryKeyPermissionCheck_Object_RegistryOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663853);
			RegistryKey.NativeMethodInfoPtr_OpenBaseKeyCore_Private_Static_RegistryKey_RegistryHive_RegistryView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663854);
			RegistryKey.NativeMethodInfoPtr_InternalOpenSubKeyCore_Private_RegistryKey_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663855);
			RegistryKey.NativeMethodInfoPtr_InternalOpenSubKeyWithoutSecurityChecksCore_Internal_RegistryKey_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663856);
			RegistryKey.NativeMethodInfoPtr_InternalSubKeyCountCore_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663857);
			RegistryKey.NativeMethodInfoPtr_InternalGetSubKeyNamesCore_Private_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663858);
			RegistryKey.NativeMethodInfoPtr_InternalGetValueCore_Private_Object_String_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663859);
			RegistryKey.NativeMethodInfoPtr_SetValueCore_Private_Void_String_Object_RegistryValueKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663860);
			RegistryKey.NativeMethodInfoPtr_Win32Error_Private_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663861);
			RegistryKey.NativeMethodInfoPtr_GetRegistryKeyAccess_Private_Static_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663862);
			RegistryKey.NativeMethodInfoPtr__ctor_Private_Void_SafeRegistryHandle_Boolean_Boolean_Boolean_Boolean_RegistryView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663863);
			RegistryKey.NativeMethodInfoPtr_Flush_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663864);
			RegistryKey.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663865);
			RegistryKey.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663866);
			RegistryKey.NativeMethodInfoPtr_CreateSubKey_Public_RegistryKey_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663867);
			RegistryKey.NativeMethodInfoPtr_CreateSubKey_Public_RegistryKey_String_RegistryKeyPermissionCheck_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663868);
			RegistryKey.NativeMethodInfoPtr_CreateSubKeyInternal_Private_RegistryKey_String_RegistryKeyPermissionCheck_Object_RegistryOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663869);
			RegistryKey.NativeMethodInfoPtr_OpenBaseKey_Public_Static_RegistryKey_RegistryHive_RegistryView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663870);
			RegistryKey.NativeMethodInfoPtr_OpenSubKey_Public_RegistryKey_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663871);
			RegistryKey.NativeMethodInfoPtr_OpenSubKey_Public_RegistryKey_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663872);
			RegistryKey.NativeMethodInfoPtr_InternalOpenSubKeyWithoutSecurityChecks_Internal_RegistryKey_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663873);
			RegistryKey.NativeMethodInfoPtr_InternalSubKeyCount_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663874);
			RegistryKey.NativeMethodInfoPtr_GetSubKeyNames_Public_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663875);
			RegistryKey.NativeMethodInfoPtr_InternalGetSubKeyNames_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663876);
			RegistryKey.NativeMethodInfoPtr_GetValue_Public_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663877);
			RegistryKey.NativeMethodInfoPtr_GetValue_Public_Object_String_Object_RegistryValueOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663878);
			RegistryKey.NativeMethodInfoPtr_InternalGetValue_Private_Object_String_Object_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663879);
			RegistryKey.NativeMethodInfoPtr_SetValue_Public_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663880);
			RegistryKey.NativeMethodInfoPtr_SetValue_Public_Void_String_Object_RegistryValueKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663881);
			RegistryKey.NativeMethodInfoPtr_CalculateValueKind_Private_RegistryValueKind_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663882);
			RegistryKey.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663883);
			RegistryKey.NativeMethodInfoPtr_FixupName_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663884);
			RegistryKey.NativeMethodInfoPtr_FixupPath_Private_Static_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663885);
			RegistryKey.NativeMethodInfoPtr_EnsureNotDisposed_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663886);
			RegistryKey.NativeMethodInfoPtr_EnsureWriteable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663887);
			RegistryKey.NativeMethodInfoPtr_GetSubKeyPermissionCheck_Private_RegistryKeyPermissionCheck_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663888);
			RegistryKey.NativeMethodInfoPtr_ValidateKeyName_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663889);
			RegistryKey.NativeMethodInfoPtr_ValidateKeyMode_Private_Static_Void_RegistryKeyPermissionCheck_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663890);
			RegistryKey.NativeMethodInfoPtr_ValidateKeyOptions_Private_Static_Void_RegistryOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663891);
			RegistryKey.NativeMethodInfoPtr_ValidateKeyView_Private_Static_Void_RegistryView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663892);
			RegistryKey.NativeMethodInfoPtr_IsDirty_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663893);
			RegistryKey.NativeMethodInfoPtr_IsSystemKey_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663894);
			RegistryKey.NativeMethodInfoPtr_IsWritable_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663895);
			RegistryKey.NativeMethodInfoPtr_IsPerfDataKey_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663896);
			RegistryKey.NativeMethodInfoPtr_SetDirty_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegistryKey>.NativeClassPtr, 100663897);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public RegistryKey(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001D508 File Offset: 0x0001B708
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0001D526 File Offset: 0x0001B726
		public unsafe static IntPtr HKEY_CLASSES_ROOT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegistryKey.NativeFieldInfoPtr_HKEY_CLASSES_ROOT, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegistryKey.NativeFieldInfoPtr_HKEY_CLASSES_ROOT, (void*)(&value));
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0001D538 File Offset: 0x0001B738
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x0001D556 File Offset: 0x0001B756
		public unsafe static IntPtr HKEY_CURRENT_USER
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegistryKey.NativeFieldInfoPtr_HKEY_CURRENT_USER, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegistryKey.NativeFieldInfoPtr_HKEY_CURRENT_USER, (void*)(&value));
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0001D568 File Offset: 0x0001B768
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x0001D586 File Offset: 0x0001B786
		public unsafe static IntPtr HKEY_LOCAL_MACHINE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegistryKey.NativeFieldInfoPtr_HKEY_LOCAL_MACHINE, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegistryKey.NativeFieldInfoPtr_HKEY_LOCAL_MACHINE, (void*)(&value));
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0001D598 File Offset: 0x0001B798
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x0001D5B6 File Offset: 0x0001B7B6
		public unsafe static IntPtr HKEY_USERS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegistryKey.NativeFieldInfoPtr_HKEY_USERS, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegistryKey.NativeFieldInfoPtr_HKEY_USERS, (void*)(&value));
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0001D5C8 File Offset: 0x0001B7C8
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0001D5E6 File Offset: 0x0001B7E6
		public unsafe static IntPtr HKEY_PERFORMANCE_DATA
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegistryKey.NativeFieldInfoPtr_HKEY_PERFORMANCE_DATA, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegistryKey.NativeFieldInfoPtr_HKEY_PERFORMANCE_DATA, (void*)(&value));
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0001D5F8 File Offset: 0x0001B7F8
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x0001D616 File Offset: 0x0001B816
		public unsafe static IntPtr HKEY_CURRENT_CONFIG
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegistryKey.NativeFieldInfoPtr_HKEY_CURRENT_CONFIG, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegistryKey.NativeFieldInfoPtr_HKEY_CURRENT_CONFIG, (void*)(&value));
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0001D628 File Offset: 0x0001B828
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x0001D646 File Offset: 0x0001B846
		public unsafe static IntPtr HKEY_DYN_DATA
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegistryKey.NativeFieldInfoPtr_HKEY_DYN_DATA, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegistryKey.NativeFieldInfoPtr_HKEY_DYN_DATA, (void*)(&value));
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0001D658 File Offset: 0x0001B858
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x0001D683 File Offset: 0x0001B883
		public unsafe static Il2CppStringArray s_hkeyNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegistryKey.NativeFieldInfoPtr_s_hkeyNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegistryKey.NativeFieldInfoPtr_s_hkeyNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001D698 File Offset: 0x0001B898
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x0001D6CC File Offset: 0x0001B8CC
		public unsafe SafeRegistryHandle _hkey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__hkey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafeRegistryHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__hkey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0001D6F4 File Offset: 0x0001B8F4
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x0001D71D File Offset: 0x0001B91D
		public unsafe string _keyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__keyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__keyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0001D744 File Offset: 0x0001B944
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0001D76C File Offset: 0x0001B96C
		public unsafe bool _remoteKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__remoteKey);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__remoteKey)) = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0001D790 File Offset: 0x0001B990
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0001D7B8 File Offset: 0x0001B9B8
		public unsafe RegistryKey.StateFlags _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001D7DC File Offset: 0x0001B9DC
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0001D804 File Offset: 0x0001BA04
		public unsafe RegistryKeyPermissionCheck _checkMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__checkMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__checkMode)) = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001D828 File Offset: 0x0001BA28
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0001D850 File Offset: 0x0001BA50
		public unsafe RegistryView _regView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__regView);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegistryKey.NativeFieldInfoPtr__regView)) = value;
			}
		}

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeFieldInfoPtr_HKEY_CLASSES_ROOT;

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeFieldInfoPtr_HKEY_CURRENT_USER;

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeFieldInfoPtr_HKEY_LOCAL_MACHINE;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeFieldInfoPtr_HKEY_USERS;

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeFieldInfoPtr_HKEY_PERFORMANCE_DATA;

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeFieldInfoPtr_HKEY_CURRENT_CONFIG;

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeFieldInfoPtr_HKEY_DYN_DATA;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeFieldInfoPtr_s_hkeyNames;

		// Token: 0x040004E6 RID: 1254
		private static readonly IntPtr NativeFieldInfoPtr__hkey;

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeFieldInfoPtr__keyName;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeFieldInfoPtr__remoteKey;

		// Token: 0x040004E9 RID: 1257
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x040004EA RID: 1258
		private static readonly IntPtr NativeFieldInfoPtr__checkMode;

		// Token: 0x040004EB RID: 1259
		private static readonly IntPtr NativeFieldInfoPtr__regView;

		// Token: 0x040004EC RID: 1260
		private static readonly IntPtr NativeMethodInfoPtr_ClosePerfDataKey_Private_Void_0;

		// Token: 0x040004ED RID: 1261
		private static readonly IntPtr NativeMethodInfoPtr_FlushCore_Private_Void_0;

		// Token: 0x040004EE RID: 1262
		private static readonly IntPtr NativeMethodInfoPtr_CreateSubKeyInternalCore_Private_RegistryKey_String_RegistryKeyPermissionCheck_Object_RegistryOptions_0;

		// Token: 0x040004EF RID: 1263
		private static readonly IntPtr NativeMethodInfoPtr_OpenBaseKeyCore_Private_Static_RegistryKey_RegistryHive_RegistryView_0;

		// Token: 0x040004F0 RID: 1264
		private static readonly IntPtr NativeMethodInfoPtr_InternalOpenSubKeyCore_Private_RegistryKey_String_Boolean_Boolean_0;

		// Token: 0x040004F1 RID: 1265
		private static readonly IntPtr NativeMethodInfoPtr_InternalOpenSubKeyWithoutSecurityChecksCore_Internal_RegistryKey_String_Boolean_0;

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeMethodInfoPtr_InternalSubKeyCountCore_Private_Int32_0;

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetSubKeyNamesCore_Private_Il2CppStringArray_Int32_0;

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetValueCore_Private_Object_String_Object_Boolean_0;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeMethodInfoPtr_SetValueCore_Private_Void_String_Object_RegistryValueKind_0;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeMethodInfoPtr_Win32Error_Private_Void_Int32_String_0;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeMethodInfoPtr_GetRegistryKeyAccess_Private_Static_Int32_Boolean_0;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SafeRegistryHandle_Boolean_Boolean_Boolean_Boolean_RegistryView_0;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Void_0;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr_CreateSubKey_Public_RegistryKey_String_0;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr_CreateSubKey_Public_RegistryKey_String_RegistryKeyPermissionCheck_0;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr_CreateSubKeyInternal_Private_RegistryKey_String_RegistryKeyPermissionCheck_Object_RegistryOptions_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr_OpenBaseKey_Public_Static_RegistryKey_RegistryHive_RegistryView_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_OpenSubKey_Public_RegistryKey_String_0;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeMethodInfoPtr_OpenSubKey_Public_RegistryKey_String_Boolean_0;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeMethodInfoPtr_InternalOpenSubKeyWithoutSecurityChecks_Internal_RegistryKey_String_Boolean_0;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeMethodInfoPtr_InternalSubKeyCount_Private_Int32_0;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeMethodInfoPtr_GetSubKeyNames_Public_Il2CppStringArray_0;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetSubKeyNames_Private_Il2CppStringArray_0;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Object_String_0;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Object_String_Object_RegistryValueOptions_0;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetValue_Private_Object_String_Object_Boolean_Boolean_0;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Void_String_Object_0;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Void_String_Object_RegistryValueKind_0;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_CalculateValueKind_Private_RegistryValueKind_Object_0;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_FixupName_Private_Static_String_String_0;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_FixupPath_Private_Static_Void_StringBuilder_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_EnsureNotDisposed_Private_Void_0;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_EnsureWriteable_Private_Void_0;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr_GetSubKeyPermissionCheck_Private_RegistryKeyPermissionCheck_Boolean_0;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr_ValidateKeyName_Private_Static_Void_String_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_ValidateKeyMode_Private_Static_Void_RegistryKeyPermissionCheck_0;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_ValidateKeyOptions_Private_Static_Void_RegistryOptions_0;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr_ValidateKeyView_Private_Static_Void_RegistryView_0;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_IsDirty_Private_Boolean_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_IsSystemKey_Private_Boolean_0;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_IsWritable_Private_Boolean_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_IsPerfDataKey_Private_Boolean_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_SetDirty_Private_Void_0;

		// Token: 0x0200007D RID: 125
		[Flags]
		public enum StateFlags
		{
			// Token: 0x0400051C RID: 1308
			Dirty = 1,
			// Token: 0x0400051D RID: 1309
			SystemKey = 2,
			// Token: 0x0400051E RID: 1310
			WriteAccess = 4,
			// Token: 0x0400051F RID: 1311
			PerfData = 8
		}
	}
}
