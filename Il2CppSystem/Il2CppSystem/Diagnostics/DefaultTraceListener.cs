using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000129 RID: 297
	public class DefaultTraceListener : TraceListener
	{
		// Token: 0x0600117C RID: 4476 RVA: 0x0005ADD0 File Offset: 0x00058FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583446, XrefRangeEnd = 583448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPrefix(string var, string target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(var);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_GetPrefix_Private_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x0005AE3C File Offset: 0x0005903C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 583452, RefRangeEnd = 583453, XrefRangeStart = 583448, XrefRangeEnd = 583452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultTraceListener()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x0005AE88 File Offset: 0x00059088
		// (set) Token: 0x0600117F RID: 4479 RVA: 0x0005AED8 File Offset: 0x000590D8
		public unsafe bool AssertUiEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_get_AssertUiEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_set_AssertUiEnabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x0005AF2C File Offset: 0x0005912C
		// (set) Token: 0x06001181 RID: 4481 RVA: 0x0005AF78 File Offset: 0x00059178
		public unsafe string LogFileName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_get_LogFileName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_set_LogFileName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x0005AFD4 File Offset: 0x000591D4
		[CallerCount(0)]
		public unsafe override void Fail(string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultTraceListener.NativeMethodInfoPtr_Fail_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x0005B038 File Offset: 0x00059238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583453, XrefRangeEnd = 583473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Fail(string message, string detailMessage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(detailMessage);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultTraceListener.NativeMethodInfoPtr_Fail_Public_Virtual_Void_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x0005B0B4 File Offset: 0x000592B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583473, XrefRangeEnd = 583474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteWindowsDebugString(char* message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_WriteWindowsDebugString_Private_Static_Void_ptr_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x0005B100 File Offset: 0x00059300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583474, XrefRangeEnd = 583483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteDebugString(string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_WriteDebugString_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x0005B15C File Offset: 0x0005935C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 583512, RefRangeEnd = 583516, XrefRangeStart = 583483, XrefRangeEnd = 583512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteMonoTrace(string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_WriteMonoTrace_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x0005B1B8 File Offset: 0x000593B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583516, XrefRangeEnd = 583523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WritePrefix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_WritePrefix_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x0005B1FC File Offset: 0x000593FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 583549, RefRangeEnd = 583551, XrefRangeStart = 583523, XrefRangeEnd = 583549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteImpl(string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_WriteImpl_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x0005B258 File Offset: 0x00059458
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 583565, RefRangeEnd = 583567, XrefRangeStart = 583551, XrefRangeEnd = 583565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteLogFile(string message, string logFile)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(logFile);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultTraceListener.NativeMethodInfoPtr_WriteLogFile_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x0005B2CC File Offset: 0x000594CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583567, XrefRangeEnd = 583598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Write(string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultTraceListener.NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x0005B330 File Offset: 0x00059530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583598, XrefRangeEnd = 583601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteLine(string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultTraceListener.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x0005B394 File Offset: 0x00059594
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultTraceListener()
		{
			Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "DefaultTraceListener");
			DefaultTraceListener.NativeFieldInfoPtr_OnWin32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, "OnWin32");
			DefaultTraceListener.NativeFieldInfoPtr_ConsoleOutTrace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, "ConsoleOutTrace");
			DefaultTraceListener.NativeFieldInfoPtr_ConsoleErrorTrace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, "ConsoleErrorTrace");
			DefaultTraceListener.NativeFieldInfoPtr_MonoTracePrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, "MonoTracePrefix");
			DefaultTraceListener.NativeFieldInfoPtr_MonoTraceFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, "MonoTraceFile");
			DefaultTraceListener.NativeFieldInfoPtr_logFileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, "logFileName");
			DefaultTraceListener.NativeFieldInfoPtr_assertUiEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, "assertUiEnabled");
			DefaultTraceListener.NativeMethodInfoPtr_GetPrefix_Private_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665533);
			DefaultTraceListener.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665534);
			DefaultTraceListener.NativeMethodInfoPtr_get_AssertUiEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665535);
			DefaultTraceListener.NativeMethodInfoPtr_set_AssertUiEnabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665536);
			DefaultTraceListener.NativeMethodInfoPtr_get_LogFileName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665537);
			DefaultTraceListener.NativeMethodInfoPtr_set_LogFileName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665538);
			DefaultTraceListener.NativeMethodInfoPtr_Fail_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665539);
			DefaultTraceListener.NativeMethodInfoPtr_Fail_Public_Virtual_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665540);
			DefaultTraceListener.NativeMethodInfoPtr_WriteWindowsDebugString_Private_Static_Void_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665541);
			DefaultTraceListener.NativeMethodInfoPtr_WriteDebugString_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665542);
			DefaultTraceListener.NativeMethodInfoPtr_WriteMonoTrace_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665543);
			DefaultTraceListener.NativeMethodInfoPtr_WritePrefix_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665544);
			DefaultTraceListener.NativeMethodInfoPtr_WriteImpl_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665545);
			DefaultTraceListener.NativeMethodInfoPtr_WriteLogFile_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665546);
			DefaultTraceListener.NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665547);
			DefaultTraceListener.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultTraceListener>.NativeClassPtr, 100665548);
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x00049C64 File Offset: 0x00047E64
		public DefaultTraceListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600118E RID: 4494 RVA: 0x0005B588 File Offset: 0x00059788
		// (set) Token: 0x0600118F RID: 4495 RVA: 0x0005B5A6 File Offset: 0x000597A6
		public unsafe static bool OnWin32
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(DefaultTraceListener.NativeFieldInfoPtr_OnWin32, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultTraceListener.NativeFieldInfoPtr_OnWin32, (void*)(&value));
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x0005B5B8 File Offset: 0x000597B8
		// (set) Token: 0x06001191 RID: 4497 RVA: 0x0005B5D8 File Offset: 0x000597D8
		public unsafe static string ConsoleOutTrace
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultTraceListener.NativeFieldInfoPtr_ConsoleOutTrace, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultTraceListener.NativeFieldInfoPtr_ConsoleOutTrace, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x0005B5F0 File Offset: 0x000597F0
		// (set) Token: 0x06001193 RID: 4499 RVA: 0x0005B610 File Offset: 0x00059810
		public unsafe static string ConsoleErrorTrace
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultTraceListener.NativeFieldInfoPtr_ConsoleErrorTrace, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultTraceListener.NativeFieldInfoPtr_ConsoleErrorTrace, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x0005B628 File Offset: 0x00059828
		// (set) Token: 0x06001195 RID: 4501 RVA: 0x0005B648 File Offset: 0x00059848
		public unsafe static string MonoTracePrefix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultTraceListener.NativeFieldInfoPtr_MonoTracePrefix, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultTraceListener.NativeFieldInfoPtr_MonoTracePrefix, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x0005B660 File Offset: 0x00059860
		// (set) Token: 0x06001197 RID: 4503 RVA: 0x0005B680 File Offset: 0x00059880
		public unsafe static string MonoTraceFile
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultTraceListener.NativeFieldInfoPtr_MonoTraceFile, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultTraceListener.NativeFieldInfoPtr_MonoTraceFile, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x0005B698 File Offset: 0x00059898
		// (set) Token: 0x06001199 RID: 4505 RVA: 0x0005B6C1 File Offset: 0x000598C1
		public unsafe string logFileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTraceListener.NativeFieldInfoPtr_logFileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTraceListener.NativeFieldInfoPtr_logFileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x0005B6E8 File Offset: 0x000598E8
		// (set) Token: 0x0600119B RID: 4507 RVA: 0x0005B710 File Offset: 0x00059910
		public unsafe bool assertUiEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTraceListener.NativeFieldInfoPtr_assertUiEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultTraceListener.NativeFieldInfoPtr_assertUiEnabled)) = value;
			}
		}

		// Token: 0x04000DB4 RID: 3508
		private static readonly IntPtr NativeFieldInfoPtr_OnWin32;

		// Token: 0x04000DB5 RID: 3509
		private static readonly IntPtr NativeFieldInfoPtr_ConsoleOutTrace;

		// Token: 0x04000DB6 RID: 3510
		private static readonly IntPtr NativeFieldInfoPtr_ConsoleErrorTrace;

		// Token: 0x04000DB7 RID: 3511
		private static readonly IntPtr NativeFieldInfoPtr_MonoTracePrefix;

		// Token: 0x04000DB8 RID: 3512
		private static readonly IntPtr NativeFieldInfoPtr_MonoTraceFile;

		// Token: 0x04000DB9 RID: 3513
		private static readonly IntPtr NativeFieldInfoPtr_logFileName;

		// Token: 0x04000DBA RID: 3514
		private static readonly IntPtr NativeFieldInfoPtr_assertUiEnabled;

		// Token: 0x04000DBB RID: 3515
		private static readonly IntPtr NativeMethodInfoPtr_GetPrefix_Private_Static_String_String_String_0;

		// Token: 0x04000DBC RID: 3516
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000DBD RID: 3517
		private static readonly IntPtr NativeMethodInfoPtr_get_AssertUiEnabled_Public_get_Boolean_0;

		// Token: 0x04000DBE RID: 3518
		private static readonly IntPtr NativeMethodInfoPtr_set_AssertUiEnabled_Public_set_Void_Boolean_0;

		// Token: 0x04000DBF RID: 3519
		private static readonly IntPtr NativeMethodInfoPtr_get_LogFileName_Public_get_String_0;

		// Token: 0x04000DC0 RID: 3520
		private static readonly IntPtr NativeMethodInfoPtr_set_LogFileName_Public_set_Void_String_0;

		// Token: 0x04000DC1 RID: 3521
		private static readonly IntPtr NativeMethodInfoPtr_Fail_Public_Virtual_Void_String_0;

		// Token: 0x04000DC2 RID: 3522
		private static readonly IntPtr NativeMethodInfoPtr_Fail_Public_Virtual_Void_String_String_0;

		// Token: 0x04000DC3 RID: 3523
		private static readonly IntPtr NativeMethodInfoPtr_WriteWindowsDebugString_Private_Static_Void_ptr_Char_0;

		// Token: 0x04000DC4 RID: 3524
		private static readonly IntPtr NativeMethodInfoPtr_WriteDebugString_Private_Void_String_0;

		// Token: 0x04000DC5 RID: 3525
		private static readonly IntPtr NativeMethodInfoPtr_WriteMonoTrace_Private_Void_String_0;

		// Token: 0x04000DC6 RID: 3526
		private static readonly IntPtr NativeMethodInfoPtr_WritePrefix_Private_Void_0;

		// Token: 0x04000DC7 RID: 3527
		private static readonly IntPtr NativeMethodInfoPtr_WriteImpl_Private_Void_String_0;

		// Token: 0x04000DC8 RID: 3528
		private static readonly IntPtr NativeMethodInfoPtr_WriteLogFile_Private_Void_String_String_0;

		// Token: 0x04000DC9 RID: 3529
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0;

		// Token: 0x04000DCA RID: 3530
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0;
	}
}
