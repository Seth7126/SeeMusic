using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Crosstales.Common.Util
{
	// Token: 0x0200007C RID: 124
	public static class NativeMethods : Object
	{
		// Token: 0x060007BD RID: 1981 RVA: 0x0002604C File Offset: 0x0002424C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036422, XrefRangeEnd = 1036427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateProcess(string lpApplicationName, string lpCommandLine, ref NativeMethods.SECURITY_ATTRIBUTES lpProcessAttributes, ref NativeMethods.SECURITY_ATTRIBUTES lpThreadAttributes, bool bInheritHandles, uint dwCreationFlags, IntPtr lpEnvironment, string lpCurrentDirectory, [In] ref NativeMethods.ValueTypeNInternalSealedObStInlpUnique lpStartupInfo, out NativeMethods.PROCESS_INFORMATION lpProcessInformation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lpApplicationName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpCommandLine);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpProcessAttributes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpThreadAttributes;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bInheritHandles;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwCreationFlags;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lpEnvironment;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpCurrentDirectory);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lpStartupInfo);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpProcessInformation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_CreateProcess_Internal_Static_Boolean_String_String_byref_SECURITY_ATTRIBUTES_byref_SECURITY_ATTRIBUTES_Boolean_UInt32_IntPtr_String_byref_ValueTypeNInternalSealedObStInlpUnique_byref_PROCESS_INFORMATION_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00026164 File Offset: 0x00024364
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1036430, RefRangeEnd = 1036432, XrefRangeStart = 1036427, XrefRangeEnd = 1036430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CloseHandle(IntPtr hObject)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hObject;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_CloseHandle_Internal_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x000261B8 File Offset: 0x000243B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036432, XrefRangeEnd = 1036435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetExitCodeProcess(IntPtr process, ref uint exitCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref process;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &exitCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetExitCodeProcess_Internal_Static_Boolean_IntPtr_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00026220 File Offset: 0x00024420
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1036438, RefRangeEnd = 1036440, XrefRangeStart = 1036435, XrefRangeEnd = 1036438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint WaitForSingleObject(IntPtr handle, uint milliseconds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref milliseconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_WaitForSingleObject_Internal_Static_UInt32_IntPtr_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00026288 File Offset: 0x00024488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036440, XrefRangeEnd = 1036443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TerminateProcess(IntPtr hProcess, ref uint exitCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hProcess;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &exitCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_TerminateProcess_Internal_Static_Boolean_IntPtr_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000262F0 File Offset: 0x000244F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036443, XrefRangeEnd = 1036445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetLastError()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethods.NativeMethodInfoPtr_GetLastError_Internal_Static_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00026334 File Offset: 0x00024534
		// Note: this type is marked as 'beforefieldinit'.
		static NativeMethods()
		{
			Il2CppClassPointerStore<NativeMethods>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "NativeMethods");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr);
			NativeMethods.NativeMethodInfoPtr_CreateProcess_Internal_Static_Boolean_String_String_byref_SECURITY_ATTRIBUTES_byref_SECURITY_ATTRIBUTES_Boolean_UInt32_IntPtr_String_byref_ValueTypeNInternalSealedObStInlpUnique_byref_PROCESS_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664149);
			NativeMethods.NativeMethodInfoPtr_CloseHandle_Internal_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664150);
			NativeMethods.NativeMethodInfoPtr_GetExitCodeProcess_Internal_Static_Boolean_IntPtr_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664151);
			NativeMethods.NativeMethodInfoPtr_WaitForSingleObject_Internal_Static_UInt32_IntPtr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664152);
			NativeMethods.NativeMethodInfoPtr_TerminateProcess_Internal_Static_Boolean_IntPtr_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664153);
			NativeMethods.NativeMethodInfoPtr_GetLastError_Internal_Static_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, 100664154);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x000027A0 File Offset: 0x000009A0
		public NativeMethods(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400058E RID: 1422
		private static readonly IntPtr NativeMethodInfoPtr_CreateProcess_Internal_Static_Boolean_String_String_byref_SECURITY_ATTRIBUTES_byref_SECURITY_ATTRIBUTES_Boolean_UInt32_IntPtr_String_byref_ValueTypeNInternalSealedObStInlpUnique_byref_PROCESS_INFORMATION_0;

		// Token: 0x0400058F RID: 1423
		private static readonly IntPtr NativeMethodInfoPtr_CloseHandle_Internal_Static_Boolean_IntPtr_0;

		// Token: 0x04000590 RID: 1424
		private static readonly IntPtr NativeMethodInfoPtr_GetExitCodeProcess_Internal_Static_Boolean_IntPtr_byref_UInt32_0;

		// Token: 0x04000591 RID: 1425
		private static readonly IntPtr NativeMethodInfoPtr_WaitForSingleObject_Internal_Static_UInt32_IntPtr_UInt32_0;

		// Token: 0x04000592 RID: 1426
		private static readonly IntPtr NativeMethodInfoPtr_TerminateProcess_Internal_Static_Boolean_IntPtr_byref_UInt32_0;

		// Token: 0x04000593 RID: 1427
		private static readonly IntPtr NativeMethodInfoPtr_GetLastError_Internal_Static_UInt32_0;

		// Token: 0x0200007D RID: 125
		[ObfuscatedName("Crosstales.Common.Util.NativeMethods/STARTUPINFOEX")]
		[StructLayout(3, CharSet = 3)]
		public sealed class ValueTypeNInternalSealedObStInlpUnique : ValueType
		{
			// Token: 0x060007C5 RID: 1989 RVA: 0x000263DC File Offset: 0x000245DC
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeNInternalSealedObStInlpUnique()
			{
				Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedObStInlpUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, "STARTUPINFOEX");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedObStInlpUnique>.NativeClassPtr);
				NativeMethods.ValueTypeNInternalSealedObStInlpUnique.NativeFieldInfoPtr_StartupInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedObStInlpUnique>.NativeClassPtr, "StartupInfo");
				NativeMethods.ValueTypeNInternalSealedObStInlpUnique.NativeFieldInfoPtr_lpAttributeList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedObStInlpUnique>.NativeClassPtr, "lpAttributeList");
			}

			// Token: 0x060007C6 RID: 1990 RVA: 0x00002827 File Offset: 0x00000A27
			public ValueTypeNInternalSealedObStInlpUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060007C7 RID: 1991 RVA: 0x0002642F File Offset: 0x0002462F
			public ValueTypeNInternalSealedObStInlpUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedObStInlpUnique>.NativeClassPtr))
			{
			}

			// Token: 0x1700026E RID: 622
			// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00026444 File Offset: 0x00024644
			// (set) Token: 0x060007C9 RID: 1993 RVA: 0x00026476 File Offset: 0x00024676
			public NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique StartupInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedObStInlpUnique.NativeFieldInfoPtr_StartupInfo);
					return new NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedObStInlpUnique.NativeFieldInfoPtr_StartupInfo), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700026F RID: 623
			// (get) Token: 0x060007CA RID: 1994 RVA: 0x000264AC File Offset: 0x000246AC
			// (set) Token: 0x060007CB RID: 1995 RVA: 0x000264D4 File Offset: 0x000246D4
			public unsafe IntPtr lpAttributeList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedObStInlpUnique.NativeFieldInfoPtr_lpAttributeList);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedObStInlpUnique.NativeFieldInfoPtr_lpAttributeList)) = value;
				}
			}

			// Token: 0x04000594 RID: 1428
			private static readonly IntPtr NativeFieldInfoPtr_StartupInfo;

			// Token: 0x04000595 RID: 1429
			private static readonly IntPtr NativeFieldInfoPtr_lpAttributeList;
		}

		// Token: 0x0200007E RID: 126
		[ObfuscatedName("Crosstales.Common.Util.NativeMethods/STARTUPINFO")]
		[StructLayout(3, CharSet = 3)]
		public sealed class ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique : ValueType
		{
			// Token: 0x060007CC RID: 1996 RVA: 0x000264F8 File Offset: 0x000246F8
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique()
			{
				Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, "STARTUPINFO");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr);
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_cb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "cb");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpReserved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "lpReserved");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpDesktop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "lpDesktop");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpTitle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "lpTitle");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "dwX");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "dwY");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwXSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "dwXSize");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwYSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "dwYSize");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwXCountChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "dwXCountChars");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwYCountChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "dwYCountChars");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwFillAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "dwFillAttribute");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "dwFlags");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_wShowWindow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "wShowWindow");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_cbReserved2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "cbReserved2");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpReserved2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "lpReserved2");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_hStdInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "hStdInput");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_hStdOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "hStdOutput");
				NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_hStdError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr, "hStdError");
			}

			// Token: 0x060007CD RID: 1997 RVA: 0x00002827 File Offset: 0x00000A27
			public ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060007CE RID: 1998 RVA: 0x0002668B File Offset: 0x0002488B
			public ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique>.NativeClassPtr))
			{
			}

			// Token: 0x17000270 RID: 624
			// (get) Token: 0x060007CF RID: 1999 RVA: 0x000266A0 File Offset: 0x000248A0
			// (set) Token: 0x060007D0 RID: 2000 RVA: 0x000266C8 File Offset: 0x000248C8
			public unsafe int cb
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_cb);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_cb)) = value;
				}
			}

			// Token: 0x17000271 RID: 625
			// (get) Token: 0x060007D1 RID: 2001 RVA: 0x000266EC File Offset: 0x000248EC
			// (set) Token: 0x060007D2 RID: 2002 RVA: 0x00026715 File Offset: 0x00024915
			public unsafe string lpReserved
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpReserved);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpReserved), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000272 RID: 626
			// (get) Token: 0x060007D3 RID: 2003 RVA: 0x0002673C File Offset: 0x0002493C
			// (set) Token: 0x060007D4 RID: 2004 RVA: 0x00026765 File Offset: 0x00024965
			public unsafe string lpDesktop
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpDesktop);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpDesktop), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000273 RID: 627
			// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0002678C File Offset: 0x0002498C
			// (set) Token: 0x060007D6 RID: 2006 RVA: 0x000267B5 File Offset: 0x000249B5
			public unsafe string lpTitle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpTitle);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpTitle), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000274 RID: 628
			// (get) Token: 0x060007D7 RID: 2007 RVA: 0x000267DC File Offset: 0x000249DC
			// (set) Token: 0x060007D8 RID: 2008 RVA: 0x00026804 File Offset: 0x00024A04
			public unsafe int dwX
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwX);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwX)) = value;
				}
			}

			// Token: 0x17000275 RID: 629
			// (get) Token: 0x060007D9 RID: 2009 RVA: 0x00026828 File Offset: 0x00024A28
			// (set) Token: 0x060007DA RID: 2010 RVA: 0x00026850 File Offset: 0x00024A50
			public unsafe int dwY
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwY);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwY)) = value;
				}
			}

			// Token: 0x17000276 RID: 630
			// (get) Token: 0x060007DB RID: 2011 RVA: 0x00026874 File Offset: 0x00024A74
			// (set) Token: 0x060007DC RID: 2012 RVA: 0x0002689C File Offset: 0x00024A9C
			public unsafe int dwXSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwXSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwXSize)) = value;
				}
			}

			// Token: 0x17000277 RID: 631
			// (get) Token: 0x060007DD RID: 2013 RVA: 0x000268C0 File Offset: 0x00024AC0
			// (set) Token: 0x060007DE RID: 2014 RVA: 0x000268E8 File Offset: 0x00024AE8
			public unsafe int dwYSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwYSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwYSize)) = value;
				}
			}

			// Token: 0x17000278 RID: 632
			// (get) Token: 0x060007DF RID: 2015 RVA: 0x0002690C File Offset: 0x00024B0C
			// (set) Token: 0x060007E0 RID: 2016 RVA: 0x00026934 File Offset: 0x00024B34
			public unsafe int dwXCountChars
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwXCountChars);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwXCountChars)) = value;
				}
			}

			// Token: 0x17000279 RID: 633
			// (get) Token: 0x060007E1 RID: 2017 RVA: 0x00026958 File Offset: 0x00024B58
			// (set) Token: 0x060007E2 RID: 2018 RVA: 0x00026980 File Offset: 0x00024B80
			public unsafe int dwYCountChars
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwYCountChars);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwYCountChars)) = value;
				}
			}

			// Token: 0x1700027A RID: 634
			// (get) Token: 0x060007E3 RID: 2019 RVA: 0x000269A4 File Offset: 0x00024BA4
			// (set) Token: 0x060007E4 RID: 2020 RVA: 0x000269CC File Offset: 0x00024BCC
			public unsafe int dwFillAttribute
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwFillAttribute);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwFillAttribute)) = value;
				}
			}

			// Token: 0x1700027B RID: 635
			// (get) Token: 0x060007E5 RID: 2021 RVA: 0x000269F0 File Offset: 0x00024BF0
			// (set) Token: 0x060007E6 RID: 2022 RVA: 0x00026A18 File Offset: 0x00024C18
			public unsafe int dwFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_dwFlags)) = value;
				}
			}

			// Token: 0x1700027C RID: 636
			// (get) Token: 0x060007E7 RID: 2023 RVA: 0x00026A3C File Offset: 0x00024C3C
			// (set) Token: 0x060007E8 RID: 2024 RVA: 0x00026A64 File Offset: 0x00024C64
			public unsafe short wShowWindow
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_wShowWindow);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_wShowWindow)) = value;
				}
			}

			// Token: 0x1700027D RID: 637
			// (get) Token: 0x060007E9 RID: 2025 RVA: 0x00026A88 File Offset: 0x00024C88
			// (set) Token: 0x060007EA RID: 2026 RVA: 0x00026AB0 File Offset: 0x00024CB0
			public unsafe short cbReserved2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_cbReserved2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_cbReserved2)) = value;
				}
			}

			// Token: 0x1700027E RID: 638
			// (get) Token: 0x060007EB RID: 2027 RVA: 0x00026AD4 File Offset: 0x00024CD4
			// (set) Token: 0x060007EC RID: 2028 RVA: 0x00026AFC File Offset: 0x00024CFC
			public unsafe IntPtr lpReserved2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpReserved2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_lpReserved2)) = value;
				}
			}

			// Token: 0x1700027F RID: 639
			// (get) Token: 0x060007ED RID: 2029 RVA: 0x00026B20 File Offset: 0x00024D20
			// (set) Token: 0x060007EE RID: 2030 RVA: 0x00026B48 File Offset: 0x00024D48
			public unsafe IntPtr hStdInput
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_hStdInput);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_hStdInput)) = value;
				}
			}

			// Token: 0x17000280 RID: 640
			// (get) Token: 0x060007EF RID: 2031 RVA: 0x00026B6C File Offset: 0x00024D6C
			// (set) Token: 0x060007F0 RID: 2032 RVA: 0x00026B94 File Offset: 0x00024D94
			public unsafe IntPtr hStdOutput
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_hStdOutput);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_hStdOutput)) = value;
				}
			}

			// Token: 0x17000281 RID: 641
			// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00026BB8 File Offset: 0x00024DB8
			// (set) Token: 0x060007F2 RID: 2034 RVA: 0x00026BE0 File Offset: 0x00024DE0
			public unsafe IntPtr hStdError
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_hStdError);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeMethods.ValueTypeNInternalSealedIncbStlpdwStlpInwSdwUnique.NativeFieldInfoPtr_hStdError)) = value;
				}
			}

			// Token: 0x04000596 RID: 1430
			private static readonly IntPtr NativeFieldInfoPtr_cb;

			// Token: 0x04000597 RID: 1431
			private static readonly IntPtr NativeFieldInfoPtr_lpReserved;

			// Token: 0x04000598 RID: 1432
			private static readonly IntPtr NativeFieldInfoPtr_lpDesktop;

			// Token: 0x04000599 RID: 1433
			private static readonly IntPtr NativeFieldInfoPtr_lpTitle;

			// Token: 0x0400059A RID: 1434
			private static readonly IntPtr NativeFieldInfoPtr_dwX;

			// Token: 0x0400059B RID: 1435
			private static readonly IntPtr NativeFieldInfoPtr_dwY;

			// Token: 0x0400059C RID: 1436
			private static readonly IntPtr NativeFieldInfoPtr_dwXSize;

			// Token: 0x0400059D RID: 1437
			private static readonly IntPtr NativeFieldInfoPtr_dwYSize;

			// Token: 0x0400059E RID: 1438
			private static readonly IntPtr NativeFieldInfoPtr_dwXCountChars;

			// Token: 0x0400059F RID: 1439
			private static readonly IntPtr NativeFieldInfoPtr_dwYCountChars;

			// Token: 0x040005A0 RID: 1440
			private static readonly IntPtr NativeFieldInfoPtr_dwFillAttribute;

			// Token: 0x040005A1 RID: 1441
			private static readonly IntPtr NativeFieldInfoPtr_dwFlags;

			// Token: 0x040005A2 RID: 1442
			private static readonly IntPtr NativeFieldInfoPtr_wShowWindow;

			// Token: 0x040005A3 RID: 1443
			private static readonly IntPtr NativeFieldInfoPtr_cbReserved2;

			// Token: 0x040005A4 RID: 1444
			private static readonly IntPtr NativeFieldInfoPtr_lpReserved2;

			// Token: 0x040005A5 RID: 1445
			private static readonly IntPtr NativeFieldInfoPtr_hStdInput;

			// Token: 0x040005A6 RID: 1446
			private static readonly IntPtr NativeFieldInfoPtr_hStdOutput;

			// Token: 0x040005A7 RID: 1447
			private static readonly IntPtr NativeFieldInfoPtr_hStdError;
		}

		// Token: 0x0200007F RID: 127
		[StructLayout(2)]
		public struct PROCESS_INFORMATION
		{
			// Token: 0x060007F3 RID: 2035 RVA: 0x00026C04 File Offset: 0x00024E04
			// Note: this type is marked as 'beforefieldinit'.
			static PROCESS_INFORMATION()
			{
				Il2CppClassPointerStore<NativeMethods.PROCESS_INFORMATION>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, "PROCESS_INFORMATION");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMethods.PROCESS_INFORMATION>.NativeClassPtr);
				NativeMethods.PROCESS_INFORMATION.NativeFieldInfoPtr_hProcess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.PROCESS_INFORMATION>.NativeClassPtr, "hProcess");
				NativeMethods.PROCESS_INFORMATION.NativeFieldInfoPtr_hThread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.PROCESS_INFORMATION>.NativeClassPtr, "hThread");
				NativeMethods.PROCESS_INFORMATION.NativeFieldInfoPtr_dwProcessId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.PROCESS_INFORMATION>.NativeClassPtr, "dwProcessId");
				NativeMethods.PROCESS_INFORMATION.NativeFieldInfoPtr_dwThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.PROCESS_INFORMATION>.NativeClassPtr, "dwThreadId");
			}

			// Token: 0x060007F4 RID: 2036 RVA: 0x00026C7F File Offset: 0x00024E7F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeMethods.PROCESS_INFORMATION>.NativeClassPtr, ref this));
			}

			// Token: 0x040005A8 RID: 1448
			private static readonly IntPtr NativeFieldInfoPtr_hProcess;

			// Token: 0x040005A9 RID: 1449
			private static readonly IntPtr NativeFieldInfoPtr_hThread;

			// Token: 0x040005AA RID: 1450
			private static readonly IntPtr NativeFieldInfoPtr_dwProcessId;

			// Token: 0x040005AB RID: 1451
			private static readonly IntPtr NativeFieldInfoPtr_dwThreadId;

			// Token: 0x040005AC RID: 1452
			[FieldOffset(0)]
			public IntPtr hProcess;

			// Token: 0x040005AD RID: 1453
			[FieldOffset(8)]
			public IntPtr hThread;

			// Token: 0x040005AE RID: 1454
			[FieldOffset(16)]
			public int dwProcessId;

			// Token: 0x040005AF RID: 1455
			[FieldOffset(20)]
			public int dwThreadId;
		}

		// Token: 0x02000080 RID: 128
		[StructLayout(2)]
		public struct SECURITY_ATTRIBUTES
		{
			// Token: 0x060007F5 RID: 2037 RVA: 0x00026C94 File Offset: 0x00024E94
			// Note: this type is marked as 'beforefieldinit'.
			static SECURITY_ATTRIBUTES()
			{
				Il2CppClassPointerStore<NativeMethods.SECURITY_ATTRIBUTES>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeMethods>.NativeClassPtr, "SECURITY_ATTRIBUTES");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeMethods.SECURITY_ATTRIBUTES>.NativeClassPtr);
				NativeMethods.SECURITY_ATTRIBUTES.NativeFieldInfoPtr_nLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.SECURITY_ATTRIBUTES>.NativeClassPtr, "nLength");
				NativeMethods.SECURITY_ATTRIBUTES.NativeFieldInfoPtr_lpSecurityDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.SECURITY_ATTRIBUTES>.NativeClassPtr, "lpSecurityDescriptor");
				NativeMethods.SECURITY_ATTRIBUTES.NativeFieldInfoPtr_bInheritHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeMethods.SECURITY_ATTRIBUTES>.NativeClassPtr, "bInheritHandle");
			}

			// Token: 0x060007F6 RID: 2038 RVA: 0x00026CFB File Offset: 0x00024EFB
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeMethods.SECURITY_ATTRIBUTES>.NativeClassPtr, ref this));
			}

			// Token: 0x040005B0 RID: 1456
			private static readonly IntPtr NativeFieldInfoPtr_nLength;

			// Token: 0x040005B1 RID: 1457
			private static readonly IntPtr NativeFieldInfoPtr_lpSecurityDescriptor;

			// Token: 0x040005B2 RID: 1458
			private static readonly IntPtr NativeFieldInfoPtr_bInheritHandle;

			// Token: 0x040005B3 RID: 1459
			[FieldOffset(0)]
			public int nLength;

			// Token: 0x040005B4 RID: 1460
			[FieldOffset(8)]
			public IntPtr lpSecurityDescriptor;

			// Token: 0x040005B5 RID: 1461
			[FieldOffset(16)]
			public int bInheritHandle;
		}
	}
}
