using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.IO
{
	// Token: 0x02000756 RID: 1878
	[StructLayout(2)]
	public struct DisableMediaInsertionPrompt
	{
		// Token: 0x06005BE8 RID: 23528 RVA: 0x001F4B90 File Offset: 0x001F2D90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1365980, RefRangeEnd = 1365981, XrefRangeStart = 1365975, XrefRangeEnd = 1365980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DisableMediaInsertionPrompt Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisableMediaInsertionPrompt.NativeMethodInfoPtr_Create_Public_Static_DisableMediaInsertionPrompt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005BE9 RID: 23529 RVA: 0x001F4BD4 File Offset: 0x001F2DD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1365982, RefRangeEnd = 1365984, XrefRangeStart = 1365981, XrefRangeEnd = 1365982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisableMediaInsertionPrompt.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BEA RID: 23530 RVA: 0x001F4C08 File Offset: 0x001F2E08
		// Note: this type is marked as 'beforefieldinit'.
		static DisableMediaInsertionPrompt()
		{
			Il2CppClassPointerStore<DisableMediaInsertionPrompt>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "DisableMediaInsertionPrompt");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisableMediaInsertionPrompt>.NativeClassPtr);
			DisableMediaInsertionPrompt.NativeFieldInfoPtr__disableSuccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisableMediaInsertionPrompt>.NativeClassPtr, "_disableSuccess");
			DisableMediaInsertionPrompt.NativeFieldInfoPtr__oldMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisableMediaInsertionPrompt>.NativeClassPtr, "_oldMode");
			DisableMediaInsertionPrompt.NativeFieldInfoPtr_useUWPFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisableMediaInsertionPrompt>.NativeClassPtr, "useUWPFallback");
			DisableMediaInsertionPrompt.NativeMethodInfoPtr_Create_Public_Static_DisableMediaInsertionPrompt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisableMediaInsertionPrompt>.NativeClassPtr, 100675630);
			DisableMediaInsertionPrompt.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisableMediaInsertionPrompt>.NativeClassPtr, 100675631);
		}

		// Token: 0x06005BEB RID: 23531 RVA: 0x001F4C9C File Offset: 0x001F2E9C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DisableMediaInsertionPrompt>.NativeClassPtr, ref this));
		}

		// Token: 0x17001751 RID: 5969
		// (get) Token: 0x06005BEC RID: 23532 RVA: 0x001F4CB0 File Offset: 0x001F2EB0
		// (set) Token: 0x06005BED RID: 23533 RVA: 0x001F4CCE File Offset: 0x001F2ECE
		public unsafe static bool useUWPFallback
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(DisableMediaInsertionPrompt.NativeFieldInfoPtr_useUWPFallback, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DisableMediaInsertionPrompt.NativeFieldInfoPtr_useUWPFallback, (void*)(&value));
			}
		}

		// Token: 0x04004CC7 RID: 19655
		private static readonly IntPtr NativeFieldInfoPtr__disableSuccess;

		// Token: 0x04004CC8 RID: 19656
		private static readonly IntPtr NativeFieldInfoPtr__oldMode;

		// Token: 0x04004CC9 RID: 19657
		private static readonly IntPtr NativeFieldInfoPtr_useUWPFallback;

		// Token: 0x04004CCA RID: 19658
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_DisableMediaInsertionPrompt_0;

		// Token: 0x04004CCB RID: 19659
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04004CCC RID: 19660
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool _disableSuccess;

		// Token: 0x04004CCD RID: 19661
		[FieldOffset(4)]
		public uint _oldMode;
	}
}
