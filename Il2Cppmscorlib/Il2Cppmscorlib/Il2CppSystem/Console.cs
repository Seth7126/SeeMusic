using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Text;

namespace Il2CppSystem
{
	// Token: 0x020001F9 RID: 505
	public static class Console : Object
	{
		// Token: 0x0600192C RID: 6444 RVA: 0x00099CCC File Offset: 0x00097ECC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1282081, RefRangeEnd = 1282082, XrefRangeStart = 1282003, XrefRangeEnd = 1282081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupStreams(Encoding inputEncoding, Encoding outputEncoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputEncoding);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outputEncoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_SetupStreams_Private_Static_Void_Encoding_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x0600192D RID: 6445 RVA: 0x00099D30 File Offset: 0x00097F30
		public unsafe static TextWriter Error
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1282082, XrefRangeEnd = 1282086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_get_Error_Public_Static_get_TextWriter_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextWriter>(intPtr3) : null;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x00099D78 File Offset: 0x00097F78
		public unsafe static TextWriter Out
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1282086, XrefRangeEnd = 1282090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_get_Out_Public_Static_get_TextWriter_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextWriter>(intPtr3) : null;
			}
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x00099DC0 File Offset: 0x00097FC0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1282102, RefRangeEnd = 1282105, XrefRangeStart = 1282090, XrefRangeEnd = 1282102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Stream Open(IntPtr handle, FileAccess access, int bufferSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref access;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_Open_Private_Static_Stream_IntPtr_FileAccess_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x00099E40 File Offset: 0x00098040
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1282113, RefRangeEnd = 1282115, XrefRangeStart = 1282105, XrefRangeEnd = 1282113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Stream OpenStandardError(int bufferSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bufferSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_OpenStandardError_Public_Static_Stream_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x00099E9C File Offset: 0x0009809C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1282123, RefRangeEnd = 1282126, XrefRangeStart = 1282115, XrefRangeEnd = 1282123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Stream OpenStandardInput(int bufferSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bufferSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_OpenStandardInput_Public_Static_Stream_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x00099EF8 File Offset: 0x000980F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1282134, RefRangeEnd = 1282136, XrefRangeStart = 1282126, XrefRangeEnd = 1282134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Stream OpenStandardOutput(int bufferSize)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bufferSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_OpenStandardOutput_Public_Static_Stream_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x00099F54 File Offset: 0x00098154
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1282153, RefRangeEnd = 1282155, XrefRangeStart = 1282136, XrefRangeEnd = 1282153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetOut(TextWriter newOut)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newOut);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_SetOut_Public_Static_Void_TextWriter_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x00099FA0 File Offset: 0x000981A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1282160, RefRangeEnd = 1282161, XrefRangeStart = 1282155, XrefRangeEnd = 1282160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteLine(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x00099FEC File Offset: 0x000981EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1282214, RefRangeEnd = 1282215, XrefRangeStart = 1282161, XrefRangeEnd = 1282214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteLine(string format, Object arg0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001936 RID: 6454 RVA: 0x0009A050 File Offset: 0x00098250
		public unsafe static Encoding InputEncoding
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1282215, XrefRangeEnd = 1282219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_get_InputEncoding_Public_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001937 RID: 6455 RVA: 0x0009A098 File Offset: 0x00098298
		public unsafe static Encoding OutputEncoding
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1282219, XrefRangeEnd = 1282223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_get_OutputEncoding_Public_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x0009A0E0 File Offset: 0x000982E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1282236, RefRangeEnd = 1282237, XrefRangeStart = 1282223, XrefRangeEnd = 1282236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConsoleKeyInfo ReadKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_ReadKey_Public_Static_ConsoleKeyInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x0009A124 File Offset: 0x00098324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1282237, XrefRangeEnd = 1282247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConsoleKeyInfo ReadKey(bool intercept)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref intercept;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_ReadKey_Public_Static_ConsoleKeyInfo_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x0009A178 File Offset: 0x00098378
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1282263, RefRangeEnd = 1282264, XrefRangeStart = 1282247, XrefRangeEnd = 1282263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DoConsoleCancelEvent()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.NativeMethodInfoPtr_DoConsoleCancelEvent_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x0009A1AC File Offset: 0x000983AC
		// Note: this type is marked as 'beforefieldinit'.
		static Console()
		{
			Il2CppClassPointerStore<Console>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Console");
			Console.NativeFieldInfoPtr_stdout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Console>.NativeClassPtr, "stdout");
			Console.NativeFieldInfoPtr_stderr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Console>.NativeClassPtr, "stderr");
			Console.NativeFieldInfoPtr_stdin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Console>.NativeClassPtr, "stdin");
			Console.NativeFieldInfoPtr_IsRunningOnAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Console>.NativeClassPtr, "IsRunningOnAndroid");
			Console.NativeFieldInfoPtr_inputEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Console>.NativeClassPtr, "inputEncoding");
			Console.NativeFieldInfoPtr_outputEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Console>.NativeClassPtr, "outputEncoding");
			Console.NativeFieldInfoPtr_cancel_event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Console>.NativeClassPtr, "cancel_event");
			Console.NativeMethodInfoPtr_SetupStreams_Private_Static_Void_Encoding_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667252);
			Console.NativeMethodInfoPtr_get_Error_Public_Static_get_TextWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667253);
			Console.NativeMethodInfoPtr_get_Out_Public_Static_get_TextWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667254);
			Console.NativeMethodInfoPtr_Open_Private_Static_Stream_IntPtr_FileAccess_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667255);
			Console.NativeMethodInfoPtr_OpenStandardError_Public_Static_Stream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667256);
			Console.NativeMethodInfoPtr_OpenStandardInput_Public_Static_Stream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667257);
			Console.NativeMethodInfoPtr_OpenStandardOutput_Public_Static_Stream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667258);
			Console.NativeMethodInfoPtr_SetOut_Public_Static_Void_TextWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667259);
			Console.NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667260);
			Console.NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667261);
			Console.NativeMethodInfoPtr_get_InputEncoding_Public_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667262);
			Console.NativeMethodInfoPtr_get_OutputEncoding_Public_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667263);
			Console.NativeMethodInfoPtr_ReadKey_Public_Static_ConsoleKeyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667264);
			Console.NativeMethodInfoPtr_ReadKey_Public_Static_ConsoleKeyInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667265);
			Console.NativeMethodInfoPtr_DoConsoleCancelEvent_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console>.NativeClassPtr, 100667266);
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x0000215C File Offset: 0x0000035C
		public Console(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600193D RID: 6461 RVA: 0x0009A38C File Offset: 0x0009858C
		// (set) Token: 0x0600193E RID: 6462 RVA: 0x0009A3B7 File Offset: 0x000985B7
		public unsafe static TextWriter stdout
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Console.NativeFieldInfoPtr_stdout, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextWriter>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Console.NativeFieldInfoPtr_stdout, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x0009A3CC File Offset: 0x000985CC
		// (set) Token: 0x06001940 RID: 6464 RVA: 0x0009A3F7 File Offset: 0x000985F7
		public unsafe static TextWriter stderr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Console.NativeFieldInfoPtr_stderr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextWriter>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Console.NativeFieldInfoPtr_stderr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001941 RID: 6465 RVA: 0x0009A40C File Offset: 0x0009860C
		// (set) Token: 0x06001942 RID: 6466 RVA: 0x0009A437 File Offset: 0x00098637
		public unsafe static TextReader stdin
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Console.NativeFieldInfoPtr_stdin, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Console.NativeFieldInfoPtr_stdin, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001943 RID: 6467 RVA: 0x0009A44C File Offset: 0x0009864C
		// (set) Token: 0x06001944 RID: 6468 RVA: 0x0009A46A File Offset: 0x0009866A
		public unsafe static bool IsRunningOnAndroid
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Console.NativeFieldInfoPtr_IsRunningOnAndroid, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Console.NativeFieldInfoPtr_IsRunningOnAndroid, (void*)(&value));
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x0009A47C File Offset: 0x0009867C
		// (set) Token: 0x06001946 RID: 6470 RVA: 0x0009A4A7 File Offset: 0x000986A7
		public unsafe static Encoding inputEncoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Console.NativeFieldInfoPtr_inputEncoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Console.NativeFieldInfoPtr_inputEncoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x0009A4BC File Offset: 0x000986BC
		// (set) Token: 0x06001948 RID: 6472 RVA: 0x0009A4E7 File Offset: 0x000986E7
		public unsafe static Encoding outputEncoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Console.NativeFieldInfoPtr_outputEncoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Console.NativeFieldInfoPtr_outputEncoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x0009A4FC File Offset: 0x000986FC
		// (set) Token: 0x0600194A RID: 6474 RVA: 0x0009A527 File Offset: 0x00098727
		public unsafe static ConsoleCancelEventHandler cancel_event
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Console.NativeFieldInfoPtr_cancel_event, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConsoleCancelEventHandler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Console.NativeFieldInfoPtr_cancel_event, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400177A RID: 6010
		private static readonly IntPtr NativeFieldInfoPtr_stdout;

		// Token: 0x0400177B RID: 6011
		private static readonly IntPtr NativeFieldInfoPtr_stderr;

		// Token: 0x0400177C RID: 6012
		private static readonly IntPtr NativeFieldInfoPtr_stdin;

		// Token: 0x0400177D RID: 6013
		private static readonly IntPtr NativeFieldInfoPtr_IsRunningOnAndroid;

		// Token: 0x0400177E RID: 6014
		private static readonly IntPtr NativeFieldInfoPtr_inputEncoding;

		// Token: 0x0400177F RID: 6015
		private static readonly IntPtr NativeFieldInfoPtr_outputEncoding;

		// Token: 0x04001780 RID: 6016
		private static readonly IntPtr NativeFieldInfoPtr_cancel_event;

		// Token: 0x04001781 RID: 6017
		private static readonly IntPtr NativeMethodInfoPtr_SetupStreams_Private_Static_Void_Encoding_Encoding_0;

		// Token: 0x04001782 RID: 6018
		private static readonly IntPtr NativeMethodInfoPtr_get_Error_Public_Static_get_TextWriter_0;

		// Token: 0x04001783 RID: 6019
		private static readonly IntPtr NativeMethodInfoPtr_get_Out_Public_Static_get_TextWriter_0;

		// Token: 0x04001784 RID: 6020
		private static readonly IntPtr NativeMethodInfoPtr_Open_Private_Static_Stream_IntPtr_FileAccess_Int32_0;

		// Token: 0x04001785 RID: 6021
		private static readonly IntPtr NativeMethodInfoPtr_OpenStandardError_Public_Static_Stream_Int32_0;

		// Token: 0x04001786 RID: 6022
		private static readonly IntPtr NativeMethodInfoPtr_OpenStandardInput_Public_Static_Stream_Int32_0;

		// Token: 0x04001787 RID: 6023
		private static readonly IntPtr NativeMethodInfoPtr_OpenStandardOutput_Public_Static_Stream_Int32_0;

		// Token: 0x04001788 RID: 6024
		private static readonly IntPtr NativeMethodInfoPtr_SetOut_Public_Static_Void_TextWriter_0;

		// Token: 0x04001789 RID: 6025
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_0;

		// Token: 0x0400178A RID: 6026
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Static_Void_String_Object_0;

		// Token: 0x0400178B RID: 6027
		private static readonly IntPtr NativeMethodInfoPtr_get_InputEncoding_Public_Static_get_Encoding_0;

		// Token: 0x0400178C RID: 6028
		private static readonly IntPtr NativeMethodInfoPtr_get_OutputEncoding_Public_Static_get_Encoding_0;

		// Token: 0x0400178D RID: 6029
		private static readonly IntPtr NativeMethodInfoPtr_ReadKey_Public_Static_ConsoleKeyInfo_0;

		// Token: 0x0400178E RID: 6030
		private static readonly IntPtr NativeMethodInfoPtr_ReadKey_Public_Static_ConsoleKeyInfo_Boolean_0;

		// Token: 0x0400178F RID: 6031
		private static readonly IntPtr NativeMethodInfoPtr_DoConsoleCancelEvent_Private_Static_Void_0;

		// Token: 0x020001FA RID: 506
		public class WindowsConsole : Object
		{
			// Token: 0x0600194B RID: 6475 RVA: 0x0009A53C File Offset: 0x0009873C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281983, XrefRangeEnd = 1281985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetConsoleCP()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.WindowsConsole.NativeMethodInfoPtr_GetConsoleCP_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600194C RID: 6476 RVA: 0x0009A580 File Offset: 0x00098780
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281985, XrefRangeEnd = 1281987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetConsoleOutputCP()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.WindowsConsole.NativeMethodInfoPtr_GetConsoleOutputCP_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600194D RID: 6477 RVA: 0x0009A5C4 File Offset: 0x000987C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1281987, XrefRangeEnd = 1281991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool DoWindowsConsoleCancelEvent(int keyCode)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref keyCode;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.WindowsConsole.NativeMethodInfoPtr_DoWindowsConsoleCancelEvent_Private_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600194E RID: 6478 RVA: 0x0009A618 File Offset: 0x00098818
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1281996, RefRangeEnd = 1281997, XrefRangeStart = 1281991, XrefRangeEnd = 1281996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetInputCodePage()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.WindowsConsole.NativeMethodInfoPtr_GetInputCodePage_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600194F RID: 6479 RVA: 0x0009A65C File Offset: 0x0009885C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1282002, RefRangeEnd = 1282003, XrefRangeStart = 1281997, XrefRangeEnd = 1282002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetOutputCodePage()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.WindowsConsole.NativeMethodInfoPtr_GetOutputCodePage_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001950 RID: 6480 RVA: 0x0009A6A0 File Offset: 0x000988A0
			// Note: this type is marked as 'beforefieldinit'.
			static WindowsConsole()
			{
				Il2CppClassPointerStore<Console.WindowsConsole>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Console>.NativeClassPtr, "WindowsConsole");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Console.WindowsConsole>.NativeClassPtr);
				Console.WindowsConsole.NativeFieldInfoPtr_ctrlHandlerAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Console.WindowsConsole>.NativeClassPtr, "ctrlHandlerAdded");
				Console.WindowsConsole.NativeFieldInfoPtr_cancelHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Console.WindowsConsole>.NativeClassPtr, "cancelHandler");
				Console.WindowsConsole.NativeMethodInfoPtr_GetConsoleCP_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console.WindowsConsole>.NativeClassPtr, 100667267);
				Console.WindowsConsole.NativeMethodInfoPtr_GetConsoleOutputCP_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console.WindowsConsole>.NativeClassPtr, 100667268);
				Console.WindowsConsole.NativeMethodInfoPtr_DoWindowsConsoleCancelEvent_Private_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console.WindowsConsole>.NativeClassPtr, 100667269);
				Console.WindowsConsole.NativeMethodInfoPtr_GetInputCodePage_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console.WindowsConsole>.NativeClassPtr, 100667270);
				Console.WindowsConsole.NativeMethodInfoPtr_GetOutputCodePage_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console.WindowsConsole>.NativeClassPtr, 100667271);
			}

			// Token: 0x06001951 RID: 6481 RVA: 0x0000215C File Offset: 0x0000035C
			public WindowsConsole(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000488 RID: 1160
			// (get) Token: 0x06001952 RID: 6482 RVA: 0x0009A758 File Offset: 0x00098958
			// (set) Token: 0x06001953 RID: 6483 RVA: 0x0009A776 File Offset: 0x00098976
			public unsafe static bool ctrlHandlerAdded
			{
				get
				{
					bool flag;
					IL2CPP.il2cpp_field_static_get_value(Console.WindowsConsole.NativeFieldInfoPtr_ctrlHandlerAdded, (void*)(&flag));
					return flag;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Console.WindowsConsole.NativeFieldInfoPtr_ctrlHandlerAdded, (void*)(&value));
				}
			}

			// Token: 0x17000489 RID: 1161
			// (get) Token: 0x06001954 RID: 6484 RVA: 0x0009A788 File Offset: 0x00098988
			// (set) Token: 0x06001955 RID: 6485 RVA: 0x0009A7B3 File Offset: 0x000989B3
			public unsafe static Console.WindowsConsole.WindowsCancelHandler cancelHandler
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Console.WindowsConsole.NativeFieldInfoPtr_cancelHandler, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Console.WindowsConsole.WindowsCancelHandler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Console.WindowsConsole.NativeFieldInfoPtr_cancelHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001790 RID: 6032
			private static readonly IntPtr NativeFieldInfoPtr_ctrlHandlerAdded;

			// Token: 0x04001791 RID: 6033
			private static readonly IntPtr NativeFieldInfoPtr_cancelHandler;

			// Token: 0x04001792 RID: 6034
			private static readonly IntPtr NativeMethodInfoPtr_GetConsoleCP_Private_Static_Int32_0;

			// Token: 0x04001793 RID: 6035
			private static readonly IntPtr NativeMethodInfoPtr_GetConsoleOutputCP_Private_Static_Int32_0;

			// Token: 0x04001794 RID: 6036
			private static readonly IntPtr NativeMethodInfoPtr_DoWindowsConsoleCancelEvent_Private_Static_Boolean_Int32_0;

			// Token: 0x04001795 RID: 6037
			private static readonly IntPtr NativeMethodInfoPtr_GetInputCodePage_Public_Static_Int32_0;

			// Token: 0x04001796 RID: 6038
			private static readonly IntPtr NativeMethodInfoPtr_GetOutputCodePage_Public_Static_Int32_0;

			// Token: 0x020001FB RID: 507
			public sealed class WindowsCancelHandler : MulticastDelegate
			{
				// Token: 0x06001956 RID: 6486 RVA: 0x0009A7C8 File Offset: 0x000989C8
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 1281976, RefRangeEnd = 1281983, XrefRangeStart = 1281970, XrefRangeEnd = 1281976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe WindowsCancelHandler(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Console.WindowsConsole.WindowsCancelHandler>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.WindowsConsole.WindowsCancelHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06001957 RID: 6487 RVA: 0x0009A840 File Offset: 0x00098A40
				[CallerCount(0)]
				public unsafe bool Invoke(int keyCode)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref keyCode;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Console.WindowsConsole.WindowsCancelHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06001958 RID: 6488 RVA: 0x0009A8A2 File Offset: 0x00098AA2
				// Note: this type is marked as 'beforefieldinit'.
				static WindowsCancelHandler()
				{
					Il2CppClassPointerStore<Console.WindowsConsole.WindowsCancelHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Console.WindowsConsole>.NativeClassPtr, "WindowsCancelHandler");
					Console.WindowsConsole.WindowsCancelHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console.WindowsConsole.WindowsCancelHandler>.NativeClassPtr, 100667273);
					Console.WindowsConsole.WindowsCancelHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Console.WindowsConsole.WindowsCancelHandler>.NativeClassPtr, 100667274);
				}

				// Token: 0x06001959 RID: 6489 RVA: 0x00005EF1 File Offset: 0x000040F1
				public WindowsCancelHandler(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0600195A RID: 6490 RVA: 0x0009A8E0 File Offset: 0x00098AE0
				public static implicit operator Console.WindowsConsole.WindowsCancelHandler(Func<int, bool> A_0)
				{
					return DelegateSupport.ConvertDelegate<Console.WindowsConsole.WindowsCancelHandler>(A_0);
				}

				// Token: 0x0600195B RID: 6491 RVA: 0x0009A8E8 File Offset: 0x00098AE8
				public static Console.WindowsConsole.WindowsCancelHandler operator +(Console.WindowsConsole.WindowsCancelHandler A_0, Console.WindowsConsole.WindowsCancelHandler A_1)
				{
					return Delegate.Combine(A_0, A_1).Cast<Console.WindowsConsole.WindowsCancelHandler>();
				}

				// Token: 0x0600195C RID: 6492 RVA: 0x0009A8F6 File Offset: 0x00098AF6
				public static Console.WindowsConsole.WindowsCancelHandler operator -(Console.WindowsConsole.WindowsCancelHandler A_0, Console.WindowsConsole.WindowsCancelHandler A_1)
				{
					Delegate delegate2;
					Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
					if (@delegate != null)
					{
						delegate2 = @delegate.Cast<Console.WindowsConsole.WindowsCancelHandler>();
					}
					return delegate2;
				}

				// Token: 0x04001797 RID: 6039
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x04001798 RID: 6040
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Int32_0;
			}
		}
	}
}
