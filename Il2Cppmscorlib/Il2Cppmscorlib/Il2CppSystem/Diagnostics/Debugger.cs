using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020006A9 RID: 1705
	public sealed class Debugger : Object
	{
		// Token: 0x060052E4 RID: 21220 RVA: 0x001BF6A4 File Offset: 0x001BD8A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLogging()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Debugger.NativeMethodInfoPtr_IsLogging_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060052E5 RID: 21221 RVA: 0x001BF6E8 File Offset: 0x001BD8E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Log_icall(int level, ref string category, ref string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(category);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Debugger.NativeMethodInfoPtr_Log_icall_Private_Static_Void_Int32_byref_String_byref_String_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			category = IL2CPP.Il2CppStringToManaged(intPtr);
			message = IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x060052E6 RID: 21222 RVA: 0x001BF790 File Offset: 0x001BD990
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355865, RefRangeEnd = 1355866, XrefRangeStart = 1355861, XrefRangeEnd = 1355865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Log(int level, string category, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(category);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Debugger.NativeMethodInfoPtr_Log_Public_Static_Void_Int32_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060052E7 RID: 21223 RVA: 0x001BF808 File Offset: 0x001BDA08
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyOfCrossThreadDependency()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Debugger.NativeMethodInfoPtr_NotifyOfCrossThreadDependency_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060052E8 RID: 21224 RVA: 0x001BF83C File Offset: 0x001BDA3C
		// Note: this type is marked as 'beforefieldinit'.
		static Debugger()
		{
			Il2CppClassPointerStore<Debugger>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "Debugger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Debugger>.NativeClassPtr);
			Debugger.NativeFieldInfoPtr_DefaultCategory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Debugger>.NativeClassPtr, "DefaultCategory");
			Debugger.NativeMethodInfoPtr_IsLogging_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Debugger>.NativeClassPtr, 100674314);
			Debugger.NativeMethodInfoPtr_Log_icall_Private_Static_Void_Int32_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Debugger>.NativeClassPtr, 100674315);
			Debugger.NativeMethodInfoPtr_Log_Public_Static_Void_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Debugger>.NativeClassPtr, 100674316);
			Debugger.NativeMethodInfoPtr_NotifyOfCrossThreadDependency_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Debugger>.NativeClassPtr, 100674317);
		}

		// Token: 0x060052E9 RID: 21225 RVA: 0x0000215C File Offset: 0x0000035C
		public Debugger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x060052EA RID: 21226 RVA: 0x001BF8D0 File Offset: 0x001BDAD0
		// (set) Token: 0x060052EB RID: 21227 RVA: 0x001BF8F0 File Offset: 0x001BDAF0
		public unsafe static string DefaultCategory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Debugger.NativeFieldInfoPtr_DefaultCategory, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Debugger.NativeFieldInfoPtr_DefaultCategory, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04004619 RID: 17945
		private static readonly IntPtr NativeFieldInfoPtr_DefaultCategory;

		// Token: 0x0400461A RID: 17946
		private static readonly IntPtr NativeMethodInfoPtr_IsLogging_Public_Static_Boolean_0;

		// Token: 0x0400461B RID: 17947
		private static readonly IntPtr NativeMethodInfoPtr_Log_icall_Private_Static_Void_Int32_byref_String_byref_String_0;

		// Token: 0x0400461C RID: 17948
		private static readonly IntPtr NativeMethodInfoPtr_Log_Public_Static_Void_Int32_String_String_0;

		// Token: 0x0400461D RID: 17949
		private static readonly IntPtr NativeMethodInfoPtr_NotifyOfCrossThreadDependency_Public_Static_Void_0;
	}
}
