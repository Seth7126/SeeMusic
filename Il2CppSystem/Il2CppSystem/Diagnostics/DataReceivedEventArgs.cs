using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000127 RID: 295
	public class DataReceivedEventArgs : EventArgs
	{
		// Token: 0x0600116C RID: 4460 RVA: 0x0005A964 File Offset: 0x00058B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583438, XrefRangeEnd = 583443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataReceivedEventArgs(string data)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataReceivedEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataReceivedEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x0005A9C8 File Offset: 0x00058BC8
		public unsafe string Data
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataReceivedEventArgs.NativeMethodInfoPtr_get_Data_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0005AA14 File Offset: 0x00058C14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 583443, XrefRangeEnd = 583446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataReceivedEventArgs()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataReceivedEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataReceivedEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x0005AA60 File Offset: 0x00058C60
		// Note: this type is marked as 'beforefieldinit'.
		static DataReceivedEventArgs()
		{
			Il2CppClassPointerStore<DataReceivedEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "DataReceivedEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataReceivedEventArgs>.NativeClassPtr);
			DataReceivedEventArgs.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataReceivedEventArgs>.NativeClassPtr, "data");
			DataReceivedEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataReceivedEventArgs>.NativeClassPtr, 100665525);
			DataReceivedEventArgs.NativeMethodInfoPtr_get_Data_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataReceivedEventArgs>.NativeClassPtr, 100665526);
			DataReceivedEventArgs.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataReceivedEventArgs>.NativeClassPtr, 100665527);
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x00031148 File Offset: 0x0002F348
		public DataReceivedEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x0005AAE0 File Offset: 0x00058CE0
		// (set) Token: 0x06001172 RID: 4466 RVA: 0x0005AB09 File Offset: 0x00058D09
		public unsafe string data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataReceivedEventArgs.NativeFieldInfoPtr_data);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataReceivedEventArgs.NativeFieldInfoPtr_data), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000DAC RID: 3500
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04000DAD RID: 3501
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x04000DAE RID: 3502
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Public_get_String_0;

		// Token: 0x04000DAF RID: 3503
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
