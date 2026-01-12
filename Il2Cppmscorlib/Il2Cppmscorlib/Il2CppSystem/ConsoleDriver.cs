using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001FC RID: 508
	public static class ConsoleDriver : Object
	{
		// Token: 0x0600195D RID: 6493 RVA: 0x0009A908 File Offset: 0x00098B08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1282267, RefRangeEnd = 1282268, XrefRangeStart = 1282264, XrefRangeEnd = 1282267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IConsoleDriver CreateNullConsoleDriver()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleDriver.NativeMethodInfoPtr_CreateNullConsoleDriver_Private_Static_IConsoleDriver_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IConsoleDriver>(intPtr3) : null;
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x0009A950 File Offset: 0x00098B50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1282272, RefRangeEnd = 1282273, XrefRangeStart = 1282268, XrefRangeEnd = 1282272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IConsoleDriver CreateWindowsConsoleDriver()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleDriver.NativeMethodInfoPtr_CreateWindowsConsoleDriver_Private_Static_IConsoleDriver_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IConsoleDriver>(intPtr3) : null;
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x0009A998 File Offset: 0x00098B98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1282277, RefRangeEnd = 1282278, XrefRangeStart = 1282273, XrefRangeEnd = 1282277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IConsoleDriver CreateTermInfoDriver(string term)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(term);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleDriver.NativeMethodInfoPtr_CreateTermInfoDriver_Private_Static_IConsoleDriver_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IConsoleDriver>(intPtr3) : null;
			}
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x0009A9F8 File Offset: 0x00098BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1282278, XrefRangeEnd = 1282285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConsoleKeyInfo ReadKey(bool intercept)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref intercept;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleDriver.NativeMethodInfoPtr_ReadKey_Public_Static_ConsoleKeyInfo_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001961 RID: 6497 RVA: 0x0009AA4C File Offset: 0x00098C4C
		public unsafe static bool IsConsole
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1282308, RefRangeEnd = 1282311, XrefRangeStart = 1282285, XrefRangeEnd = 1282308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleDriver.NativeMethodInfoPtr_get_IsConsole_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x0009AA90 File Offset: 0x00098C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1282311, XrefRangeEnd = 1282312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Isatty(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleDriver.NativeMethodInfoPtr_Isatty_Private_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x0009AAE4 File Offset: 0x00098CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int InternalKeyAvailable(int ms_timeout)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ms_timeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleDriver.NativeMethodInfoPtr_InternalKeyAvailable_Internal_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x0009AB38 File Offset: 0x00098D38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1282312, XrefRangeEnd = 1282331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TtySetup(string keypadXmit, string teardown, out Il2CppStructArray<byte> control_characters, out int* address)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keypadXmit);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(teardown);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &address;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConsoleDriver.NativeMethodInfoPtr_TtySetup_Internal_Static_Boolean_String_String_byref_Il2CppStructArray_1_Byte_byref_ptr_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			control_characters = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x0009ABEC File Offset: 0x00098DEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1282331, XrefRangeEnd = 1282341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetEcho(bool wantEcho)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref wantEcho;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConsoleDriver.NativeMethodInfoPtr_SetEcho_Internal_Static_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x0009AC40 File Offset: 0x00098E40
		// Note: this type is marked as 'beforefieldinit'.
		static ConsoleDriver()
		{
			Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ConsoleDriver");
			ConsoleDriver.NativeFieldInfoPtr_driver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, "driver");
			ConsoleDriver.NativeFieldInfoPtr_is_console = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, "is_console");
			ConsoleDriver.NativeFieldInfoPtr_called_isatty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, "called_isatty");
			ConsoleDriver.NativeMethodInfoPtr_CreateNullConsoleDriver_Private_Static_IConsoleDriver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, 100667276);
			ConsoleDriver.NativeMethodInfoPtr_CreateWindowsConsoleDriver_Private_Static_IConsoleDriver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, 100667277);
			ConsoleDriver.NativeMethodInfoPtr_CreateTermInfoDriver_Private_Static_IConsoleDriver_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, 100667278);
			ConsoleDriver.NativeMethodInfoPtr_ReadKey_Public_Static_ConsoleKeyInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, 100667279);
			ConsoleDriver.NativeMethodInfoPtr_get_IsConsole_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, 100667280);
			ConsoleDriver.NativeMethodInfoPtr_Isatty_Private_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, 100667281);
			ConsoleDriver.NativeMethodInfoPtr_InternalKeyAvailable_Internal_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, 100667282);
			ConsoleDriver.NativeMethodInfoPtr_TtySetup_Internal_Static_Boolean_String_String_byref_Il2CppStructArray_1_Byte_byref_ptr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, 100667283);
			ConsoleDriver.NativeMethodInfoPtr_SetEcho_Internal_Static_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConsoleDriver>.NativeClassPtr, 100667284);
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x0000215C File Offset: 0x0000035C
		public ConsoleDriver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x0009AD58 File Offset: 0x00098F58
		// (set) Token: 0x06001969 RID: 6505 RVA: 0x0009AD83 File Offset: 0x00098F83
		public unsafe static IConsoleDriver driver
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConsoleDriver.NativeFieldInfoPtr_driver, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IConsoleDriver>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConsoleDriver.NativeFieldInfoPtr_driver, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600196A RID: 6506 RVA: 0x0009AD98 File Offset: 0x00098F98
		// (set) Token: 0x0600196B RID: 6507 RVA: 0x0009ADB6 File Offset: 0x00098FB6
		public unsafe static bool is_console
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ConsoleDriver.NativeFieldInfoPtr_is_console, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConsoleDriver.NativeFieldInfoPtr_is_console, (void*)(&value));
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x0600196C RID: 6508 RVA: 0x0009ADC8 File Offset: 0x00098FC8
		// (set) Token: 0x0600196D RID: 6509 RVA: 0x0009ADE6 File Offset: 0x00098FE6
		public unsafe static bool called_isatty
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ConsoleDriver.NativeFieldInfoPtr_called_isatty, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConsoleDriver.NativeFieldInfoPtr_called_isatty, (void*)(&value));
			}
		}

		// Token: 0x04001799 RID: 6041
		private static readonly IntPtr NativeFieldInfoPtr_driver;

		// Token: 0x0400179A RID: 6042
		private static readonly IntPtr NativeFieldInfoPtr_is_console;

		// Token: 0x0400179B RID: 6043
		private static readonly IntPtr NativeFieldInfoPtr_called_isatty;

		// Token: 0x0400179C RID: 6044
		private static readonly IntPtr NativeMethodInfoPtr_CreateNullConsoleDriver_Private_Static_IConsoleDriver_0;

		// Token: 0x0400179D RID: 6045
		private static readonly IntPtr NativeMethodInfoPtr_CreateWindowsConsoleDriver_Private_Static_IConsoleDriver_0;

		// Token: 0x0400179E RID: 6046
		private static readonly IntPtr NativeMethodInfoPtr_CreateTermInfoDriver_Private_Static_IConsoleDriver_String_0;

		// Token: 0x0400179F RID: 6047
		private static readonly IntPtr NativeMethodInfoPtr_ReadKey_Public_Static_ConsoleKeyInfo_Boolean_0;

		// Token: 0x040017A0 RID: 6048
		private static readonly IntPtr NativeMethodInfoPtr_get_IsConsole_Public_Static_get_Boolean_0;

		// Token: 0x040017A1 RID: 6049
		private static readonly IntPtr NativeMethodInfoPtr_Isatty_Private_Static_Boolean_IntPtr_0;

		// Token: 0x040017A2 RID: 6050
		private static readonly IntPtr NativeMethodInfoPtr_InternalKeyAvailable_Internal_Static_Int32_Int32_0;

		// Token: 0x040017A3 RID: 6051
		private static readonly IntPtr NativeMethodInfoPtr_TtySetup_Internal_Static_Boolean_String_String_byref_Il2CppStructArray_1_Byte_byref_ptr_Int32_0;

		// Token: 0x040017A4 RID: 6052
		private static readonly IntPtr NativeMethodInfoPtr_SetEcho_Internal_Static_Boolean_Boolean_0;
	}
}
