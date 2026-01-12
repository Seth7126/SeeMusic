using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem
{
	// Token: 0x020001F2 RID: 498
	public static class Environment : Object
	{
		// Token: 0x060018B1 RID: 6321 RVA: 0x00097BCC File Offset: 0x00095DCC
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetResourceString(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetResourceString_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x00097C20 File Offset: 0x00095E20
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 1281346, RefRangeEnd = 1281388, XrefRangeStart = 1281341, XrefRangeEnd = 1281346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetResourceString(string key, Il2CppReferenceArray<Object> values = null)
		{
			if (values == null)
			{
				values = new Il2CppReferenceArray<Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetResourceString_Internal_Static_String_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x00097CA0 File Offset: 0x00095EA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281397, RefRangeEnd = 1281398, XrefRangeStart = 1281388, XrefRangeEnd = 1281397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetResourceStringEncodingName(int codePage)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codePage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetResourceStringEncodingName_Internal_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x00097CF0 File Offset: 0x00095EF0
		public unsafe static string CurrentDirectory
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1281399, RefRangeEnd = 1281400, XrefRangeStart = 1281398, XrefRangeEnd = 1281399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_CurrentDirectory_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x00097D2C File Offset: 0x00095F2C
		public unsafe static int CurrentManagedThreadId
		{
			[CallerCount(124)]
			[CachedScanResults(RefRangeStart = 579011, RefRangeEnd = 579135, XrefRangeStart = 579011, XrefRangeEnd = 579135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_CurrentManagedThreadId_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x060018B6 RID: 6326 RVA: 0x00097D70 File Offset: 0x00095F70
		public unsafe static bool HasShutdownStarted
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1281401, RefRangeEnd = 1281405, XrefRangeStart = 1281400, XrefRangeEnd = 1281401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_HasShutdownStarted_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x00097DB4 File Offset: 0x00095FB4
		public unsafe static string MachineName
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1281406, RefRangeEnd = 1281413, XrefRangeStart = 1281405, XrefRangeEnd = 1281406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_MachineName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x00097DF0 File Offset: 0x00095FF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281413, XrefRangeEnd = 1281414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetNewLine()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetNewLine_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x00097E2C File Offset: 0x0009602C
		public unsafe static string NewLine
		{
			[CallerCount(121)]
			[CachedScanResults(RefRangeStart = 1281421, RefRangeEnd = 1281542, XrefRangeStart = 1281414, XrefRangeEnd = 1281421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_NewLine_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x00097E68 File Offset: 0x00096068
		public unsafe static PlatformID Platform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281542, XrefRangeEnd = 1281543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_Platform_Internal_Static_get_PlatformID_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x00097EAC File Offset: 0x000960AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281543, XrefRangeEnd = 1281544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetOSVersionString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetOSVersionString_Internal_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x00097EE8 File Offset: 0x000960E8
		public unsafe static OperatingSystem OSVersion
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1281557, RefRangeEnd = 1281573, XrefRangeStart = 1281544, XrefRangeEnd = 1281557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_OSVersion_Public_Static_get_OperatingSystem_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OperatingSystem>(intPtr3) : null;
			}
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x00097F30 File Offset: 0x00096130
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281591, RefRangeEnd = 1281592, XrefRangeStart = 1281573, XrefRangeEnd = 1281591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Version CreateVersionFromString(string info)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_CreateVersionFromString_Internal_Static_Version_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Version>(intPtr3) : null;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x00097F90 File Offset: 0x00096190
		public unsafe static string StackTrace
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1281597, RefRangeEnd = 1281599, XrefRangeStart = 1281592, XrefRangeEnd = 1281597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_StackTrace_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x00097FCC File Offset: 0x000961CC
		public unsafe static string SystemDirectory
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1281646, RefRangeEnd = 1281647, XrefRangeStart = 1281599, XrefRangeEnd = 1281646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_SystemDirectory_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x00098008 File Offset: 0x00096208
		public unsafe static int TickCount
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 1281648, RefRangeEnd = 1281693, XrefRangeStart = 1281647, XrefRangeEnd = 1281648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_TickCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x0009804C File Offset: 0x0009624C
		public unsafe static string UserDomainName
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1281406, RefRangeEnd = 1281413, XrefRangeStart = 1281406, XrefRangeEnd = 1281413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_UserDomainName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x00098088 File Offset: 0x00096288
		public unsafe static string UserName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1281694, RefRangeEnd = 1281695, XrefRangeStart = 1281693, XrefRangeEnd = 1281694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_UserName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x000980C4 File Offset: 0x000962C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281695, XrefRangeEnd = 1281696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Exit(int exitCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref exitCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_Exit_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x0009810C File Offset: 0x0009630C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281728, RefRangeEnd = 1281729, XrefRangeStart = 1281696, XrefRangeEnd = 1281728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ExpandEnvironmentVariables(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_ExpandEnvironmentVariables_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x00098160 File Offset: 0x00096360
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1281730, RefRangeEnd = 1281736, XrefRangeStart = 1281729, XrefRangeEnd = 1281730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetCommandLineArgs()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetCommandLineArgs_Public_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x000981A8 File Offset: 0x000963A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281736, XrefRangeEnd = 1281737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string internalGetEnvironmentVariable_native(IntPtr variable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref variable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_internalGetEnvironmentVariable_native_Internal_Static_String_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x000981F8 File Offset: 0x000963F8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1281743, RefRangeEnd = 1281757, XrefRangeStart = 1281737, XrefRangeEnd = 1281743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string internalGetEnvironmentVariable(string variable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(variable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_internalGetEnvironmentVariable_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x0009824C File Offset: 0x0009644C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1281758, RefRangeEnd = 1281766, XrefRangeStart = 1281757, XrefRangeEnd = 1281758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetEnvironmentVariable(string variable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(variable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetEnvironmentVariable_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x000982A0 File Offset: 0x000964A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281766, XrefRangeEnd = 1281775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Hashtable GetEnvironmentVariablesNoCase()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetEnvironmentVariablesNoCase_Private_Static_Hashtable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x000982E8 File Offset: 0x000964E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281782, RefRangeEnd = 1281783, XrefRangeStart = 1281775, XrefRangeEnd = 1281782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDictionary GetEnvironmentVariables()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetEnvironmentVariables_Public_Static_IDictionary_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x00098330 File Offset: 0x00096530
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1281787, RefRangeEnd = 1281804, XrefRangeStart = 1281783, XrefRangeEnd = 1281787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFolderPath(Environment.SpecialFolder folder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref folder;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetFolderPath_Public_Static_String_SpecialFolder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00098380 File Offset: 0x00096580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281804, XrefRangeEnd = 1281805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetWindowsFolderPath(int folder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref folder;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetWindowsFolderPath_Private_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x000983D0 File Offset: 0x000965D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281805, XrefRangeEnd = 1281809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFolderPath(Environment.SpecialFolder folder, Environment.SpecialFolderOption option)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref folder;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref option;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetFolderPath_Public_Static_String_SpecialFolder_SpecialFolderOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x00098434 File Offset: 0x00096634
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281857, RefRangeEnd = 1281858, XrefRangeStart = 1281809, XrefRangeEnd = 1281857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ReadXdgUserDir(string config_dir, string home_dir, string key, string fallback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(config_dir);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(home_dir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_ReadXdgUserDir_Private_Static_String_String_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x000984D0 File Offset: 0x000966D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1281913, RefRangeEnd = 1281915, XrefRangeStart = 1281858, XrefRangeEnd = 1281913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string UnixGetFolderPath(Environment.SpecialFolder folder, Environment.SpecialFolderOption option)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref folder;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref option;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_UnixGetFolderPath_Internal_Static_String_SpecialFolder_SpecialFolderOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x00098534 File Offset: 0x00096734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281915, XrefRangeEnd = 1281916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FailFast(string message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_FailFast_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x00098580 File Offset: 0x00096780
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281917, RefRangeEnd = 1281918, XrefRangeStart = 1281916, XrefRangeEnd = 1281917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FailFast(string message, Exception exception)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exception);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_FailFast_Public_Static_Void_String_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x000985E4 File Offset: 0x000967E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281918, XrefRangeEnd = 1281919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FailFast(string message, Exception exception, string errorSource)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exception);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(errorSource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_FailFast_Internal_Static_Void_String_Exception_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x00098660 File Offset: 0x00096860
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 604808, RefRangeEnd = 604815, XrefRangeStart = 604808, XrefRangeEnd = 604815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetIs64BitOperatingSystem()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetIs64BitOperatingSystem_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x000986A4 File Offset: 0x000968A4
		public unsafe static bool Is64BitOperatingSystem
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 604808, RefRangeEnd = 604815, XrefRangeStart = 604808, XrefRangeEnd = 604815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_Is64BitOperatingSystem_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x000986E8 File Offset: 0x000968E8
		public unsafe static bool Is64BitProcess
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_Is64BitProcess_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x0009872C File Offset: 0x0009692C
		public unsafe static int ProcessorCount
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1281920, RefRangeEnd = 1281925, XrefRangeStart = 1281919, XrefRangeEnd = 1281920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_ProcessorCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x00098770 File Offset: 0x00096970
		public unsafe static bool IsRunningOnWindows
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1281926, RefRangeEnd = 1281936, XrefRangeStart = 1281925, XrefRangeEnd = 1281926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_IsRunningOnWindows_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x000987B4 File Offset: 0x000969B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281936, XrefRangeEnd = 1281937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetEnvironmentVariableNames()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetEnvironmentVariableNames_Private_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x000987FC File Offset: 0x000969FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1281938, RefRangeEnd = 1281939, XrefRangeStart = 1281937, XrefRangeEnd = 1281938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMachineConfigPath()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetMachineConfigPath_Internal_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x00098838 File Offset: 0x00096A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281939, XrefRangeEnd = 1281940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string internalGetHome()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_internalGetHome_Internal_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x00098874 File Offset: 0x00096A74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1281941, RefRangeEnd = 1281943, XrefRangeStart = 1281940, XrefRangeEnd = 1281941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPageSize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetPageSize_Internal_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x000988B8 File Offset: 0x00096AB8
		public unsafe static bool IsUnix
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1281944, RefRangeEnd = 1281947, XrefRangeStart = 1281943, XrefRangeEnd = 1281944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_get_IsUnix_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x000988FC File Offset: 0x00096AFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1281955, RefRangeEnd = 1281959, XrefRangeStart = 1281947, XrefRangeEnd = 1281955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetStackTrace(Exception e, bool needFileInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needFileInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Environment.NativeMethodInfoPtr_GetStackTrace_Internal_Static_String_Exception_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x00098962 File Offset: 0x00096B62
		public static string GetResourceString(string key, params Object[] values)
		{
			return Environment.GetResourceString(key, new Il2CppReferenceArray<Object>(values));
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x00098978 File Offset: 0x00096B78
		// Note: this type is marked as 'beforefieldinit'.
		static Environment()
		{
			Il2CppClassPointerStore<Environment>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Environment");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Environment>.NativeClassPtr);
			Environment.NativeFieldInfoPtr_mono_corlib_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Environment>.NativeClassPtr, "mono_corlib_version");
			Environment.NativeFieldInfoPtr_nl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Environment>.NativeClassPtr, "nl");
			Environment.NativeFieldInfoPtr_os = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Environment>.NativeClassPtr, "os");
			Environment.NativeMethodInfoPtr_GetResourceString_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667201);
			Environment.NativeMethodInfoPtr_GetResourceString_Internal_Static_String_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667202);
			Environment.NativeMethodInfoPtr_GetResourceStringEncodingName_Internal_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667203);
			Environment.NativeMethodInfoPtr_get_CurrentDirectory_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667204);
			Environment.NativeMethodInfoPtr_get_CurrentManagedThreadId_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667205);
			Environment.NativeMethodInfoPtr_get_HasShutdownStarted_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667206);
			Environment.NativeMethodInfoPtr_get_MachineName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667207);
			Environment.NativeMethodInfoPtr_GetNewLine_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667208);
			Environment.NativeMethodInfoPtr_get_NewLine_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667209);
			Environment.NativeMethodInfoPtr_get_Platform_Internal_Static_get_PlatformID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667210);
			Environment.NativeMethodInfoPtr_GetOSVersionString_Internal_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667211);
			Environment.NativeMethodInfoPtr_get_OSVersion_Public_Static_get_OperatingSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667212);
			Environment.NativeMethodInfoPtr_CreateVersionFromString_Internal_Static_Version_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667213);
			Environment.NativeMethodInfoPtr_get_StackTrace_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667214);
			Environment.NativeMethodInfoPtr_get_SystemDirectory_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667215);
			Environment.NativeMethodInfoPtr_get_TickCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667216);
			Environment.NativeMethodInfoPtr_get_UserDomainName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667217);
			Environment.NativeMethodInfoPtr_get_UserName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667218);
			Environment.NativeMethodInfoPtr_Exit_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667219);
			Environment.NativeMethodInfoPtr_ExpandEnvironmentVariables_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667220);
			Environment.NativeMethodInfoPtr_GetCommandLineArgs_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667221);
			Environment.NativeMethodInfoPtr_internalGetEnvironmentVariable_native_Internal_Static_String_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667222);
			Environment.NativeMethodInfoPtr_internalGetEnvironmentVariable_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667223);
			Environment.NativeMethodInfoPtr_GetEnvironmentVariable_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667224);
			Environment.NativeMethodInfoPtr_GetEnvironmentVariablesNoCase_Private_Static_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667225);
			Environment.NativeMethodInfoPtr_GetEnvironmentVariables_Public_Static_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667226);
			Environment.NativeMethodInfoPtr_GetFolderPath_Public_Static_String_SpecialFolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667227);
			Environment.NativeMethodInfoPtr_GetWindowsFolderPath_Private_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667228);
			Environment.NativeMethodInfoPtr_GetFolderPath_Public_Static_String_SpecialFolder_SpecialFolderOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667229);
			Environment.NativeMethodInfoPtr_ReadXdgUserDir_Private_Static_String_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667230);
			Environment.NativeMethodInfoPtr_UnixGetFolderPath_Internal_Static_String_SpecialFolder_SpecialFolderOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667231);
			Environment.NativeMethodInfoPtr_FailFast_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667232);
			Environment.NativeMethodInfoPtr_FailFast_Public_Static_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667233);
			Environment.NativeMethodInfoPtr_FailFast_Internal_Static_Void_String_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667234);
			Environment.NativeMethodInfoPtr_GetIs64BitOperatingSystem_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667235);
			Environment.NativeMethodInfoPtr_get_Is64BitOperatingSystem_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667236);
			Environment.NativeMethodInfoPtr_get_Is64BitProcess_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667237);
			Environment.NativeMethodInfoPtr_get_ProcessorCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667238);
			Environment.NativeMethodInfoPtr_get_IsRunningOnWindows_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667239);
			Environment.NativeMethodInfoPtr_GetEnvironmentVariableNames_Private_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667240);
			Environment.NativeMethodInfoPtr_GetMachineConfigPath_Internal_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667241);
			Environment.NativeMethodInfoPtr_internalGetHome_Internal_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667242);
			Environment.NativeMethodInfoPtr_GetPageSize_Internal_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667243);
			Environment.NativeMethodInfoPtr_get_IsUnix_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667244);
			Environment.NativeMethodInfoPtr_GetStackTrace_Internal_Static_String_Exception_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Environment>.NativeClassPtr, 100667245);
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x0000215C File Offset: 0x0000035C
		public Environment(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x060018E1 RID: 6369 RVA: 0x00098D68 File Offset: 0x00096F68
		// (set) Token: 0x060018E2 RID: 6370 RVA: 0x00098D88 File Offset: 0x00096F88
		public unsafe static string mono_corlib_version
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Environment.NativeFieldInfoPtr_mono_corlib_version, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Environment.NativeFieldInfoPtr_mono_corlib_version, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x00098DA0 File Offset: 0x00096FA0
		// (set) Token: 0x060018E4 RID: 6372 RVA: 0x00098DC0 File Offset: 0x00096FC0
		public unsafe static string nl
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Environment.NativeFieldInfoPtr_nl, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Environment.NativeFieldInfoPtr_nl, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x00098DD8 File Offset: 0x00096FD8
		// (set) Token: 0x060018E6 RID: 6374 RVA: 0x00098E03 File Offset: 0x00097003
		public unsafe static OperatingSystem os
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Environment.NativeFieldInfoPtr_os, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OperatingSystem>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Environment.NativeFieldInfoPtr_os, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040016ED RID: 5869
		private static readonly IntPtr NativeFieldInfoPtr_mono_corlib_version;

		// Token: 0x040016EE RID: 5870
		private static readonly IntPtr NativeFieldInfoPtr_nl;

		// Token: 0x040016EF RID: 5871
		private static readonly IntPtr NativeFieldInfoPtr_os;

		// Token: 0x040016F0 RID: 5872
		private static readonly IntPtr NativeMethodInfoPtr_GetResourceString_Internal_Static_String_String_0;

		// Token: 0x040016F1 RID: 5873
		private static readonly IntPtr NativeMethodInfoPtr_GetResourceString_Internal_Static_String_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040016F2 RID: 5874
		private static readonly IntPtr NativeMethodInfoPtr_GetResourceStringEncodingName_Internal_Static_String_Int32_0;

		// Token: 0x040016F3 RID: 5875
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentDirectory_Public_Static_get_String_0;

		// Token: 0x040016F4 RID: 5876
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentManagedThreadId_Public_Static_get_Int32_0;

		// Token: 0x040016F5 RID: 5877
		private static readonly IntPtr NativeMethodInfoPtr_get_HasShutdownStarted_Public_Static_get_Boolean_0;

		// Token: 0x040016F6 RID: 5878
		private static readonly IntPtr NativeMethodInfoPtr_get_MachineName_Public_Static_get_String_0;

		// Token: 0x040016F7 RID: 5879
		private static readonly IntPtr NativeMethodInfoPtr_GetNewLine_Private_Static_String_0;

		// Token: 0x040016F8 RID: 5880
		private static readonly IntPtr NativeMethodInfoPtr_get_NewLine_Public_Static_get_String_0;

		// Token: 0x040016F9 RID: 5881
		private static readonly IntPtr NativeMethodInfoPtr_get_Platform_Internal_Static_get_PlatformID_0;

		// Token: 0x040016FA RID: 5882
		private static readonly IntPtr NativeMethodInfoPtr_GetOSVersionString_Internal_Static_String_0;

		// Token: 0x040016FB RID: 5883
		private static readonly IntPtr NativeMethodInfoPtr_get_OSVersion_Public_Static_get_OperatingSystem_0;

		// Token: 0x040016FC RID: 5884
		private static readonly IntPtr NativeMethodInfoPtr_CreateVersionFromString_Internal_Static_Version_String_0;

		// Token: 0x040016FD RID: 5885
		private static readonly IntPtr NativeMethodInfoPtr_get_StackTrace_Public_Static_get_String_0;

		// Token: 0x040016FE RID: 5886
		private static readonly IntPtr NativeMethodInfoPtr_get_SystemDirectory_Public_Static_get_String_0;

		// Token: 0x040016FF RID: 5887
		private static readonly IntPtr NativeMethodInfoPtr_get_TickCount_Public_Static_get_Int32_0;

		// Token: 0x04001700 RID: 5888
		private static readonly IntPtr NativeMethodInfoPtr_get_UserDomainName_Public_Static_get_String_0;

		// Token: 0x04001701 RID: 5889
		private static readonly IntPtr NativeMethodInfoPtr_get_UserName_Public_Static_get_String_0;

		// Token: 0x04001702 RID: 5890
		private static readonly IntPtr NativeMethodInfoPtr_Exit_Public_Static_Void_Int32_0;

		// Token: 0x04001703 RID: 5891
		private static readonly IntPtr NativeMethodInfoPtr_ExpandEnvironmentVariables_Public_Static_String_String_0;

		// Token: 0x04001704 RID: 5892
		private static readonly IntPtr NativeMethodInfoPtr_GetCommandLineArgs_Public_Static_Il2CppStringArray_0;

		// Token: 0x04001705 RID: 5893
		private static readonly IntPtr NativeMethodInfoPtr_internalGetEnvironmentVariable_native_Internal_Static_String_IntPtr_0;

		// Token: 0x04001706 RID: 5894
		private static readonly IntPtr NativeMethodInfoPtr_internalGetEnvironmentVariable_Internal_Static_String_String_0;

		// Token: 0x04001707 RID: 5895
		private static readonly IntPtr NativeMethodInfoPtr_GetEnvironmentVariable_Public_Static_String_String_0;

		// Token: 0x04001708 RID: 5896
		private static readonly IntPtr NativeMethodInfoPtr_GetEnvironmentVariablesNoCase_Private_Static_Hashtable_0;

		// Token: 0x04001709 RID: 5897
		private static readonly IntPtr NativeMethodInfoPtr_GetEnvironmentVariables_Public_Static_IDictionary_0;

		// Token: 0x0400170A RID: 5898
		private static readonly IntPtr NativeMethodInfoPtr_GetFolderPath_Public_Static_String_SpecialFolder_0;

		// Token: 0x0400170B RID: 5899
		private static readonly IntPtr NativeMethodInfoPtr_GetWindowsFolderPath_Private_Static_String_Int32_0;

		// Token: 0x0400170C RID: 5900
		private static readonly IntPtr NativeMethodInfoPtr_GetFolderPath_Public_Static_String_SpecialFolder_SpecialFolderOption_0;

		// Token: 0x0400170D RID: 5901
		private static readonly IntPtr NativeMethodInfoPtr_ReadXdgUserDir_Private_Static_String_String_String_String_String_0;

		// Token: 0x0400170E RID: 5902
		private static readonly IntPtr NativeMethodInfoPtr_UnixGetFolderPath_Internal_Static_String_SpecialFolder_SpecialFolderOption_0;

		// Token: 0x0400170F RID: 5903
		private static readonly IntPtr NativeMethodInfoPtr_FailFast_Public_Static_Void_String_0;

		// Token: 0x04001710 RID: 5904
		private static readonly IntPtr NativeMethodInfoPtr_FailFast_Public_Static_Void_String_Exception_0;

		// Token: 0x04001711 RID: 5905
		private static readonly IntPtr NativeMethodInfoPtr_FailFast_Internal_Static_Void_String_Exception_String_0;

		// Token: 0x04001712 RID: 5906
		private static readonly IntPtr NativeMethodInfoPtr_GetIs64BitOperatingSystem_Private_Static_Boolean_0;

		// Token: 0x04001713 RID: 5907
		private static readonly IntPtr NativeMethodInfoPtr_get_Is64BitOperatingSystem_Public_Static_get_Boolean_0;

		// Token: 0x04001714 RID: 5908
		private static readonly IntPtr NativeMethodInfoPtr_get_Is64BitProcess_Public_Static_get_Boolean_0;

		// Token: 0x04001715 RID: 5909
		private static readonly IntPtr NativeMethodInfoPtr_get_ProcessorCount_Public_Static_get_Int32_0;

		// Token: 0x04001716 RID: 5910
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRunningOnWindows_Internal_Static_get_Boolean_0;

		// Token: 0x04001717 RID: 5911
		private static readonly IntPtr NativeMethodInfoPtr_GetEnvironmentVariableNames_Private_Static_Il2CppStringArray_0;

		// Token: 0x04001718 RID: 5912
		private static readonly IntPtr NativeMethodInfoPtr_GetMachineConfigPath_Internal_Static_String_0;

		// Token: 0x04001719 RID: 5913
		private static readonly IntPtr NativeMethodInfoPtr_internalGetHome_Internal_Static_String_0;

		// Token: 0x0400171A RID: 5914
		private static readonly IntPtr NativeMethodInfoPtr_GetPageSize_Internal_Static_Int32_0;

		// Token: 0x0400171B RID: 5915
		private static readonly IntPtr NativeMethodInfoPtr_get_IsUnix_Internal_Static_get_Boolean_0;

		// Token: 0x0400171C RID: 5916
		private static readonly IntPtr NativeMethodInfoPtr_GetStackTrace_Internal_Static_String_Exception_Boolean_0;

		// Token: 0x020001F3 RID: 499
		public enum SpecialFolder
		{
			// Token: 0x0400171E RID: 5918
			MyDocuments = 5,
			// Token: 0x0400171F RID: 5919
			Desktop = 0,
			// Token: 0x04001720 RID: 5920
			MyComputer = 17,
			// Token: 0x04001721 RID: 5921
			Programs = 2,
			// Token: 0x04001722 RID: 5922
			Personal = 5,
			// Token: 0x04001723 RID: 5923
			Favorites,
			// Token: 0x04001724 RID: 5924
			Startup,
			// Token: 0x04001725 RID: 5925
			Recent,
			// Token: 0x04001726 RID: 5926
			SendTo,
			// Token: 0x04001727 RID: 5927
			StartMenu = 11,
			// Token: 0x04001728 RID: 5928
			MyMusic = 13,
			// Token: 0x04001729 RID: 5929
			DesktopDirectory = 16,
			// Token: 0x0400172A RID: 5930
			Templates = 21,
			// Token: 0x0400172B RID: 5931
			ApplicationData = 26,
			// Token: 0x0400172C RID: 5932
			LocalApplicationData = 28,
			// Token: 0x0400172D RID: 5933
			InternetCache = 32,
			// Token: 0x0400172E RID: 5934
			Cookies,
			// Token: 0x0400172F RID: 5935
			History,
			// Token: 0x04001730 RID: 5936
			CommonApplicationData,
			// Token: 0x04001731 RID: 5937
			System = 37,
			// Token: 0x04001732 RID: 5938
			ProgramFiles,
			// Token: 0x04001733 RID: 5939
			MyPictures,
			// Token: 0x04001734 RID: 5940
			CommonProgramFiles = 43,
			// Token: 0x04001735 RID: 5941
			MyVideos = 14,
			// Token: 0x04001736 RID: 5942
			NetworkShortcuts = 19,
			// Token: 0x04001737 RID: 5943
			Fonts,
			// Token: 0x04001738 RID: 5944
			CommonStartMenu = 22,
			// Token: 0x04001739 RID: 5945
			CommonPrograms,
			// Token: 0x0400173A RID: 5946
			CommonStartup,
			// Token: 0x0400173B RID: 5947
			CommonDesktopDirectory,
			// Token: 0x0400173C RID: 5948
			PrinterShortcuts = 27,
			// Token: 0x0400173D RID: 5949
			Windows = 36,
			// Token: 0x0400173E RID: 5950
			UserProfile = 40,
			// Token: 0x0400173F RID: 5951
			SystemX86,
			// Token: 0x04001740 RID: 5952
			ProgramFilesX86,
			// Token: 0x04001741 RID: 5953
			CommonProgramFilesX86 = 44,
			// Token: 0x04001742 RID: 5954
			CommonTemplates,
			// Token: 0x04001743 RID: 5955
			CommonDocuments,
			// Token: 0x04001744 RID: 5956
			CommonAdminTools,
			// Token: 0x04001745 RID: 5957
			AdminTools,
			// Token: 0x04001746 RID: 5958
			CommonMusic = 53,
			// Token: 0x04001747 RID: 5959
			CommonPictures,
			// Token: 0x04001748 RID: 5960
			CommonVideos,
			// Token: 0x04001749 RID: 5961
			Resources,
			// Token: 0x0400174A RID: 5962
			LocalizedResources,
			// Token: 0x0400174B RID: 5963
			CommonOemLinks,
			// Token: 0x0400174C RID: 5964
			CDBurning
		}

		// Token: 0x020001F4 RID: 500
		public enum SpecialFolderOption
		{
			// Token: 0x0400174E RID: 5966
			None,
			// Token: 0x0400174F RID: 5967
			DoNotVerify = 16384,
			// Token: 0x04001750 RID: 5968
			Create = 32768
		}
	}
}
