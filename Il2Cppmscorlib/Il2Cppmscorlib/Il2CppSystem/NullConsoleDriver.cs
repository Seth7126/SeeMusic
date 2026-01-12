using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000214 RID: 532
	public class NullConsoleDriver : Object
	{
		// Token: 0x06001A4D RID: 6733 RVA: 0x0009F798 File Offset: 0x0009D998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1284597, XrefRangeEnd = 1284601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ConsoleKeyInfo ReadKey(bool intercept)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref intercept;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullConsoleDriver.NativeMethodInfoPtr_ReadKey_Public_Virtual_Final_New_ConsoleKeyInfo_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x0009F7FC File Offset: 0x0009D9FC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullConsoleDriver()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullConsoleDriver>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullConsoleDriver.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x0009F848 File Offset: 0x0009DA48
		// Note: this type is marked as 'beforefieldinit'.
		static NullConsoleDriver()
		{
			Il2CppClassPointerStore<NullConsoleDriver>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "NullConsoleDriver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullConsoleDriver>.NativeClassPtr);
			NullConsoleDriver.NativeFieldInfoPtr_EmptyConsoleKeyInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullConsoleDriver>.NativeClassPtr, "EmptyConsoleKeyInfo");
			NullConsoleDriver.NativeMethodInfoPtr_ReadKey_Public_Virtual_Final_New_ConsoleKeyInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullConsoleDriver>.NativeClassPtr, 100667396);
			NullConsoleDriver.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullConsoleDriver>.NativeClassPtr, 100667397);
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x0000215C File Offset: 0x0000035C
		public NullConsoleDriver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x0009F8B4 File Offset: 0x0009DAB4
		// (set) Token: 0x06001A52 RID: 6738 RVA: 0x0009F8D2 File Offset: 0x0009DAD2
		public unsafe static ConsoleKeyInfo EmptyConsoleKeyInfo
		{
			get
			{
				ConsoleKeyInfo consoleKeyInfo;
				IL2CPP.il2cpp_field_static_get_value(NullConsoleDriver.NativeFieldInfoPtr_EmptyConsoleKeyInfo, (void*)(&consoleKeyInfo));
				return consoleKeyInfo;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NullConsoleDriver.NativeFieldInfoPtr_EmptyConsoleKeyInfo, (void*)(&value));
			}
		}

		// Token: 0x04001845 RID: 6213
		private static readonly IntPtr NativeFieldInfoPtr_EmptyConsoleKeyInfo;

		// Token: 0x04001846 RID: 6214
		private static readonly IntPtr NativeMethodInfoPtr_ReadKey_Public_Virtual_Final_New_ConsoleKeyInfo_Boolean_0;

		// Token: 0x04001847 RID: 6215
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
