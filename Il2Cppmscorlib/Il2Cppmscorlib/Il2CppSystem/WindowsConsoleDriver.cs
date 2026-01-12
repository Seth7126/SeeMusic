using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000239 RID: 569
	public class WindowsConsoleDriver : Object
	{
		// Token: 0x06001C07 RID: 7175 RVA: 0x000A84D0 File Offset: 0x000A66D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1287437, RefRangeEnd = 1287438, XrefRangeStart = 1287431, XrefRangeEnd = 1287437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WindowsConsoleDriver()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsConsoleDriver.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x000A851C File Offset: 0x000A671C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287438, XrefRangeEnd = 1287442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ConsoleKeyInfo ReadKey(bool intercept)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref intercept;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsConsoleDriver.NativeMethodInfoPtr_ReadKey_Public_Virtual_Final_New_ConsoleKeyInfo_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x000A8580 File Offset: 0x000A6780
		[CallerCount(0)]
		public unsafe static bool IsModifierKey(short virtualKeyCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref virtualKeyCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsConsoleDriver.NativeMethodInfoPtr_IsModifierKey_Private_Static_Boolean_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x000A85D4 File Offset: 0x000A67D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1287445, RefRangeEnd = 1287447, XrefRangeStart = 1287442, XrefRangeEnd = 1287445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetStdHandle(Handles handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsConsoleDriver.NativeMethodInfoPtr_GetStdHandle_Private_Static_IntPtr_Handles_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x000A8628 File Offset: 0x000A6828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287447, XrefRangeEnd = 1287450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetConsoleScreenBufferInfo(IntPtr handle, out ConsoleScreenBufferInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &info;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsConsoleDriver.NativeMethodInfoPtr_GetConsoleScreenBufferInfo_Private_Static_Boolean_IntPtr_byref_ConsoleScreenBufferInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x000A8690 File Offset: 0x000A6890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287450, XrefRangeEnd = 1287453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ReadConsoleInput(IntPtr handle, out InputRecord record, int length, out int nread)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &record;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nread;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsConsoleDriver.NativeMethodInfoPtr_ReadConsoleInput_Private_Static_Boolean_IntPtr_byref_InputRecord_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x000A8720 File Offset: 0x000A6920
		// Note: this type is marked as 'beforefieldinit'.
		static WindowsConsoleDriver()
		{
			Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "WindowsConsoleDriver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr);
			WindowsConsoleDriver.NativeFieldInfoPtr_inputHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr, "inputHandle");
			WindowsConsoleDriver.NativeFieldInfoPtr_outputHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr, "outputHandle");
			WindowsConsoleDriver.NativeFieldInfoPtr_defaultAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr, "defaultAttribute");
			WindowsConsoleDriver.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr, 100667615);
			WindowsConsoleDriver.NativeMethodInfoPtr_ReadKey_Public_Virtual_Final_New_ConsoleKeyInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr, 100667616);
			WindowsConsoleDriver.NativeMethodInfoPtr_IsModifierKey_Private_Static_Boolean_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr, 100667617);
			WindowsConsoleDriver.NativeMethodInfoPtr_GetStdHandle_Private_Static_IntPtr_Handles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr, 100667618);
			WindowsConsoleDriver.NativeMethodInfoPtr_GetConsoleScreenBufferInfo_Private_Static_Boolean_IntPtr_byref_ConsoleScreenBufferInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr, 100667619);
			WindowsConsoleDriver.NativeMethodInfoPtr_ReadConsoleInput_Private_Static_Boolean_IntPtr_byref_InputRecord_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsConsoleDriver>.NativeClassPtr, 100667620);
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x0000215C File Offset: 0x0000035C
		public WindowsConsoleDriver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001C0F RID: 7183 RVA: 0x000A8804 File Offset: 0x000A6A04
		// (set) Token: 0x06001C10 RID: 7184 RVA: 0x000A882C File Offset: 0x000A6A2C
		public unsafe IntPtr inputHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsConsoleDriver.NativeFieldInfoPtr_inputHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsConsoleDriver.NativeFieldInfoPtr_inputHandle)) = value;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001C11 RID: 7185 RVA: 0x000A8850 File Offset: 0x000A6A50
		// (set) Token: 0x06001C12 RID: 7186 RVA: 0x000A8878 File Offset: 0x000A6A78
		public unsafe IntPtr outputHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsConsoleDriver.NativeFieldInfoPtr_outputHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsConsoleDriver.NativeFieldInfoPtr_outputHandle)) = value;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001C13 RID: 7187 RVA: 0x000A889C File Offset: 0x000A6A9C
		// (set) Token: 0x06001C14 RID: 7188 RVA: 0x000A88C4 File Offset: 0x000A6AC4
		public unsafe short defaultAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsConsoleDriver.NativeFieldInfoPtr_defaultAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsConsoleDriver.NativeFieldInfoPtr_defaultAttribute)) = value;
			}
		}

		// Token: 0x04001B82 RID: 7042
		private static readonly IntPtr NativeFieldInfoPtr_inputHandle;

		// Token: 0x04001B83 RID: 7043
		private static readonly IntPtr NativeFieldInfoPtr_outputHandle;

		// Token: 0x04001B84 RID: 7044
		private static readonly IntPtr NativeFieldInfoPtr_defaultAttribute;

		// Token: 0x04001B85 RID: 7045
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001B86 RID: 7046
		private static readonly IntPtr NativeMethodInfoPtr_ReadKey_Public_Virtual_Final_New_ConsoleKeyInfo_Boolean_0;

		// Token: 0x04001B87 RID: 7047
		private static readonly IntPtr NativeMethodInfoPtr_IsModifierKey_Private_Static_Boolean_Int16_0;

		// Token: 0x04001B88 RID: 7048
		private static readonly IntPtr NativeMethodInfoPtr_GetStdHandle_Private_Static_IntPtr_Handles_0;

		// Token: 0x04001B89 RID: 7049
		private static readonly IntPtr NativeMethodInfoPtr_GetConsoleScreenBufferInfo_Private_Static_Boolean_IntPtr_byref_ConsoleScreenBufferInfo_0;

		// Token: 0x04001B8A RID: 7050
		private static readonly IntPtr NativeMethodInfoPtr_ReadConsoleInput_Private_Static_Boolean_IntPtr_byref_InputRecord_Int32_byref_Int32_0;
	}
}
